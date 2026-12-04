using UnityEngine;
using UnityEngine.Events;

public class HealthComponent : MonoBehaviour, IDamageable
{
    public int healthPoints = 3;
    public int maxHealth = 3;

    public UnityEvent OnTakeDamage;
    public UnityEvent OnDeath;

    [SerializeField] private GameObject bloodSplatterPrefab;
    [SerializeField] private AudioArrayObject hitAudioClips;
    [SerializeField] private AudioArrayObject deathAudioClips;

    public void TakeDamage(DamageInfo damage)
    {
        if (healthPoints <= 0) return;
        
        //HitStop.Instance.Play(0.1f); //disabling this temporarily until I find a way to have it for the player only

        healthPoints -= damage.amount;

        Debug.Log($"{name} took {damage.amount} damage from {damage.attacker.name} at {damage.hitPoint}. {name} has {healthPoints} remaining");

        if (damage.bloodSplatter && bloodSplatterPrefab != null)
        {
            GameObject splatter = Instantiate(bloodSplatterPrefab, damage.hitPoint, Quaternion.LookRotation(damage.hitDirection));
            Destroy(splatter, 2f);
        }


        if (healthPoints <= 0)
        {
            OnDeath?.Invoke();
            deathAudioClips?.PlayRandomAudioClip(transform);
            return;
        }

        OnTakeDamage?.Invoke();
        hitAudioClips?.PlayRandomAudioClip(transform);
    }

    public void Heal(int amount)
    {
        healthPoints += amount;
        if (healthPoints > maxHealth) healthPoints = maxHealth;
        Debug.Log($"{name} healed {amount} points. Current health: {healthPoints}");
    }
}
