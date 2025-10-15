using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rage : MonoBehaviour
{
    [SerializeField] Sparkle sparkle;
    [SerializeField] private float chargeTime = 20;
    [SerializeField] private float buffTime = 9;

    public float timer = 0;


    private void Update()
    {
        if (timer < chargeTime)
        {
            timer += Time.deltaTime;
        }
        else if(timer >= chargeTime && Input.GetKeyDown(KeyCode.Q))
        {
            StartCoroutine(RageBuff());
        }
    }

    private IEnumerator RageBuff()
    {
        float damage = sparkle.damageAmount;
        sparkle.damageAmount += (damage * 35 / 100);
        yield return new WaitForSeconds(9);
        sparkle.damageAmount -= (damage * 35 / 100);
        timer = 0;
    }
}
