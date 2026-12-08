using UnityEngine;
using System.Collections.Generic;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private WeaponTypes.Weapons weapon;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private AudioSource attackSource;
    [SerializeField] private WeaponsConfig weaponsConfig;

    [Header("Attack")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private LayerMask hitLayers;
    [SerializeField] private string enemyLayerName = "Enemy";

    [Header("Range Attack")]
    [SerializeField] private float fireRange = 100f;

    [Header("Melee Attack")]
    [SerializeField] private float meleeRange = 2.5f;

    [Header("Debug")]
    [SerializeField] private bool drawDebug = true;

    private float timeBetweenAttack;
    private int enemyLayer;

    private void Awake()
    {
        enemyLayer = LayerMask.NameToLayer(enemyLayerName);

        if (enemyLayer == -1)
            Debug.LogError($"Слой \"{enemyLayerName}\" не найден. Создайте его в Project Settings -> Tags and Layers.");
    }

    private void Update()
    {
        if (timeBetweenAttack > 0)
        {
            timeBetweenAttack -= Time.deltaTime;
            return;
        }

        if (!Input.GetMouseButtonDown(0))
            return;

        if (!TryGetWeaponStats(out float damage, out float reloadTime))
            return;

        if (weapon == WeaponTypes.Weapons.Gun)
        {
            ToFire(damage);
        }
        else
        {
            ToSmash(damage);
        }

        timeBetweenAttack = reloadTime;
    }

    private void ToFire(float damage)
    {
        MakeRandomSound();
        playerAnimator.CrossFade($"{weapon}Attack", 0f, 0);

        DealDamage(damage, fireRange);
    }

    private void ToSmash(float damage)
    {
        MakeRandomSound();
        playerAnimator.CrossFade($"{weapon}Attack", 0f, 0);

        DealDamage(damage, meleeRange);
    }

    // Луч из центра камеры: попали во врага с нужным слоем — наносим урон
    private void DealDamage(float damage, float range)
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        bool hitSomething = Physics.Raycast(ray, out RaycastHit hit, range, hitLayers, QueryTriggerInteraction.Ignore);

        if (drawDebug)
            DrawShotDebug(ray, range, hitSomething, hit);

        if (!hitSomething)
            return;

        if (hit.collider.gameObject.layer != enemyLayer)
            return;

        // Коллайдер может висеть на дочернем объекте, поэтому ищем вверх по иерархии
        MonsterAI enemy = hit.collider.GetComponentInParent<MonsterAI>();

        if (enemy != null)
            enemy.TakeDamage(damage);
    }

    // Рисует выстрел в окне Scene: зелёный — попали, красный — мимо
    private void DrawShotDebug(Ray ray, float range, bool hitSomething, RaycastHit hit)
    {
        Vector3 end = hitSomething ? hit.point : ray.origin + ray.direction * range;
        Debug.DrawLine(ray.origin, end, hitSomething ? Color.green : Color.red, 3f);

        if (hitSomething)
        {
            Debug.Log($"Попали в \"{hit.collider.name}\", слой: {LayerMask.LayerToName(hit.collider.gameObject.layer)}");
            return;
        }

        // Промах по маске: проверяем, что лежит на пути луча вообще без учёта маски
        if (Physics.Raycast(ray, out RaycastHit anyHit, range, ~0, QueryTriggerInteraction.Ignore))
        {
            Debug.LogWarning(
                $"По маске Hit Layers ничего нет, но луч упирается в \"{anyHit.collider.name}\" " +
                $"(слой: {LayerMask.LayerToName(anyHit.collider.gameObject.layer)}). " +
                "Добавьте этот слой в Hit Layers.");
        }
        else
        {
            Debug.LogWarning(
                "Луч не попал вообще ни во что, даже без маски. " +
                "Проверьте дальность и наличие коллайдера у цели.");
        }
    }

    // Показывает направление и длину луча в Scene, пока объект с скриптом выделен
    private void OnDrawGizmosSelected()
    {
        if (!drawDebug || playerCamera == null)
            return;

        float range = weapon == WeaponTypes.Weapons.Gun ? fireRange : meleeRange;
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(ray.origin, ray.direction * range);
    }

    // Берём урон и задержку между ударами из конфига для текущего оружия
    private bool TryGetWeaponStats(out float damage, out float reloadTime)
    {
        foreach (var gun in weaponsConfig.guns)
        {
            if (gun.weapon == weapon)
            {
                damage = gun.damage;
                reloadTime = gun.reloadTime;
                return true;
            }
        }

        foreach (var melee in weaponsConfig.meleeWeapons)
        {
            if (melee.weapon == weapon)
            {
                damage = melee.damage;
                reloadTime = melee.reloadTime;
                return true;
            }
        }

        Debug.LogWarning($"Оружие {weapon} не найдено в WeaponsConfig.");
        damage = 0f;
        reloadTime = 0f;
        return false;
    }

    private void MakeRandomSound()
    {
        foreach (var gun in weaponsConfig.guns)
        {
            if (gun.weapon == weapon)
            {
                PlayRandomSound(gun.attackSound);
                return;
            }
        }

        foreach (var melee in weaponsConfig.meleeWeapons)
        {
            if (melee.weapon == weapon)
            {
                PlayRandomSound(melee.attackSound);
                return;
            }
        }
    }

    private void PlayRandomSound(List<AudioClip> sounds)
    {
        if (sounds == null || sounds.Count == 0)
            return;

        int randomNumber = Random.Range(0, sounds.Count);

        attackSource.clip = sounds[randomNumber];
        attackSource.Play();
    }
}