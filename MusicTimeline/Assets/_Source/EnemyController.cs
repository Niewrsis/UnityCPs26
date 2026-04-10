using UnityEngine;

public class EnemyController : CombatCharacter
{
    [SerializeField] private Transform playerTarget;

    private void Update()
    {
        if (playerTarget != null)
        {
            Vector3 direction = playerTarget.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }

    public void SetShieldActive(bool active)
    {
        isShieldActive = active;
        if (shieldVisual != null)
            shieldVisual.SetActive(active);
    }

    public void Shoot(GameObject projectilePrefab, float speed, int damage, Transform firePoint)
    {
        if (playerTarget == null) return;

        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Projectile projComponent = projectile.GetComponent<Projectile>();

        if (projComponent != null)
            projComponent.Initialize(playerTarget, speed, damage, false);
    }

    protected override void Die()
    {
        BattleManager.Instance?.EndBattle(true);
        enabled = false;
    }
}