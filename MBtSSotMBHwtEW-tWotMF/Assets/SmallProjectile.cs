using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmallProjectile : MonoBehaviour
{ 
    public float hitDetectionRadius = 1f;
    public int damageAmount = 10;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            Debug.Log("Boss projectile hit the player");
            // Handle player getting hit by the boss projectile
            Damageable player = collision.GetComponent<Damageable>();
            Movement movement = collision.GetComponent<Movement>();
            if (!movement.isInvincible)
            {
                if (player != null)
                {
                    player.TakeDamage(damageAmount);
                }
                Destroy(gameObject);
            }
            else
                Physics2D.IgnoreCollision(collision, GetComponent<Collider2D>());
        }
    }
}
