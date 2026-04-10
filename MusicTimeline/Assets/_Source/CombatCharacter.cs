using UnityEngine;
using UnityEngine.Events;

public abstract class CombatCharacter : MonoBehaviour
{
    [SerializeField] protected int maxHealth = 100;
    [SerializeField] protected int currentHealth;
    [SerializeField] protected bool isShieldActive;
    [SerializeField] protected float shieldDuration = 1.5f;
    [SerializeField] protected float shieldCooldown = 3f;
    [SerializeField] protected GameObject shieldVisual;

    protected float lastShieldTime;
    protected MusicClock musicClock;

    public int CurrentHealth => currentHealth;
    public bool IsShieldActive => isShieldActive;
    public UnityEvent<int, int> OnHealthChanged;
    public UnityEvent OnShieldActivated;
    public UnityEvent OnShieldDeactivated;
    public UnityEvent OnDeath;

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        musicClock = FindAnyObjectByType<MusicClock>();
        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }

    public virtual void TakeDamage(int amount)
    {
        if (isShieldActive)
        {
            amount = Mathf.RoundToInt(amount * 0.3f);
        }

        currentHealth = Mathf.Max(0, currentHealth - amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        Debug.Log($"{gameObject.name} took {amount} damage, health: {currentHealth}");

        if (currentHealth <= 0)
        {
            OnDeath?.Invoke();
            Die();
        }
    }

    public virtual void ActivateShield()
    {
        if (Time.time - lastShieldTime < shieldCooldown)
        {
            Debug.Log("Shield on cooldown");
            return;
        }

        isShieldActive = true;
        lastShieldTime = Time.time;
        if (shieldVisual != null)
            shieldVisual.SetActive(true);
        OnShieldActivated?.Invoke();

        CancelInvoke(nameof(DeactivateShield));
        Invoke(nameof(DeactivateShield), shieldDuration);
        Debug.Log($"{gameObject.name} activated shield");
    }

    protected virtual void DeactivateShield()
    {
        isShieldActive = false;
        if (shieldVisual != null)
            shieldVisual.SetActive(false);
        OnShieldDeactivated?.Invoke();
        Debug.Log($"{gameObject.name} deactivated shield");
    }

    protected abstract void Die();
}