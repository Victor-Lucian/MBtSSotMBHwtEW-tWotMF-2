using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;

public class Damageable : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;
    private bool isAlive = true;

    public float damageReduction = 0;

    [SerializeField] private float iFramesDuration;
    [SerializeField] private int numberOfFlashes;
    private SpriteRenderer spriteRend;

    public HealthBar healthBar;
    public Adrenaline adrenaline;
    public Movement movement;
    private GameObject dead;

    private void Awake()
    {
        currentHealth = maxHealth;
        spriteRend = GetComponent<SpriteRenderer>();
        healthBar.MaxHealth((int)maxHealth);
        dead = GameObject.Find("Display - Death");
        dead.SetActive(false);
    }

    public void TakeDamage(float _damage)
    {
        float healthAfterDamage = currentHealth - (_damage - (_damage * damageReduction / 100));
        currentHealth = Mathf.Clamp(healthAfterDamage, 0, maxHealth);
        adrenaline.timer = 0;
        healthBar.SetHealth((int)currentHealth);
        if (currentHealth > 0)
        {
            StartCoroutine(Invulnerability());
        }
        else if(isAlive)
        {
            GetComponent<Movement>().enabled = false;
            movement.canDash = false;
            isAlive = false;
        }

        if(!isAlive)
        {
            dead.SetActive(true);
        }
    }

    float timerRegen = 0;

    private void Update()
    {
        if (isAlive && Input.GetKeyDown(KeyCode.F))
        {
            TakeDamage(10);
        }

        if(timerRegen < 1f)
        {
            timerRegen += Time.deltaTime;
        }
        else
        {
            if(currentHealth < maxHealth - 5 && isAlive == true)
            {
                currentHealth += 1;
                healthBar.SetHealth((int)currentHealth);
            }
            timerRegen = 0;
        }
    }

    private IEnumerator Invulnerability()
    {
        Physics2D.IgnoreLayerCollision(10, 11, true);
        for (int i = 0; i < numberOfFlashes; i++)
        {
            spriteRend.color = new Color(1, 0, 0, 0.5f);
            yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes));
            spriteRend.color = Color.white;
            yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes));
        }
        Physics2D.IgnoreLayerCollision(10, 11, false);
    }

    public void HealFull()
    {
        currentHealth = maxHealth;
        healthBar.SetHealth((int)maxHealth);
    }

}
