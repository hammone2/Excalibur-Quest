using UnityEngine;
using UnityEngine.Events;

public class HealthComponent : MonoBehaviour, IDamageable
{
    public int healthPoints = 3;
    public int maxHealth = 3;

    public UnityEvent OnTakeDamage;
    public UnityEvent OnDeath;

    public void TakeDamage(DamageInfo damage)
    {
        if (healthPoints <= 0) return;
        
        //HitStop.Instance.Play(0.1f); //disabling this temporarily until I find a way to have be for the player only

        healthPoints -= damage.amount;

        Debug.Log($"{name} took {damage.amount} damage from {damage.attacker.name} at {damage.hitPoint}. {name} has {healthPoints} remaining");

        if (healthPoints <= 0)
        {
            OnDeath?.Invoke();
            return;
        }

        OnTakeDamage?.Invoke();
    }

    public void Heal(int amount)
    {
        healthPoints += amount;
        if (healthPoints > maxHealth) healthPoints = maxHealth;
        Debug.Log($"{name} healed {amount} points. Current health: {healthPoints}");
    }
}
