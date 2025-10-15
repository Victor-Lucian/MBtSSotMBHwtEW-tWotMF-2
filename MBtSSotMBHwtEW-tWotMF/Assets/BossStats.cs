using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossStats : MonoBehaviour
{
    [SerializeField] public float maxHealth = 100f;
    public float currentHealth = 0;

    public BossBar healthBar;

    void Start()
    {
        healthBar = FindObjectOfType<BossBar>();
        currentHealth = maxHealth;
        healthBar.MaxHealth((int)maxHealth);
    }

    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        healthBar.SetHealth((int)currentHealth);
        if (currentHealth <= 0) {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}
