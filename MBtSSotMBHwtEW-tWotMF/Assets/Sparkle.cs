using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sparkle : MonoBehaviour
{
    private Vector3 shootDirection;
    public float damageAmount;
    public void Setup(Vector3 shootDirection)
    {
        damageAmount = 7f;
        this.shootDirection = shootDirection;
        transform.eulerAngles = new Vector3(0, 0, GetAngleFromVectorFloat(shootDirection));
        Destroy(gameObject, 3f);
    }

    public float moveSpeed = 40f;

    /*private void Update()
    {
        
        transform.position += shootDirection * moveSpeed * Time.deltaTime;

        float hitDetectionSize = 10f;
        Target target = Target.GetClosest(transform.position, hitDetectionSize);
        if(target != null)
        {
            Destroy(gameObject);
        }
    }*/
    private void Update()
    {
        transform.position += shootDirection * moveSpeed * Time.deltaTime;

        float hitDetectionSize = 5f;
        Collider2D[] colliders = Physics2D.OverlapBoxAll(transform.position, new Vector2(hitDetectionSize, hitDetectionSize), 0f);

        foreach (Collider2D collider in colliders)
        {
            if (collider.CompareTag("Boss"))
            {
                Debug.Log("Hit");
                BossStats boss = collider.GetComponent<BossStats>();
                if (boss != null)
                {
                    boss.TakeDamage(damageAmount);
                }
                Destroy(gameObject);
                break;
            }
        }
    }

    public static float GetAngleFromVectorFloat(Vector3 dir)
    {
        dir = dir.normalized;
        float n = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if (n < 0)
        { 
            n += 360; 
        }
        return n;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Boss"))
        {
            Debug.Log("Hit");
            BossStats boss = collision.GetComponent<BossStats>();
            if(boss != null) {
                boss.TakeDamage(damageAmount);
            }
            Destroy(gameObject);
        }
    }
}
