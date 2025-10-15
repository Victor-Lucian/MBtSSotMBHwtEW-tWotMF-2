using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rage : MonoBehaviour
{
    [SerializeField] Sparkle sparkle;
    [SerializeField] private float chargeTime = 20;
    [SerializeField] private float buffTime = 9;

    public float timer = 0;
    private bool rageActive = false;

    public RageBar rageBar;

    private void Start() 
    {
        rageBar.MaxRage((int)chargeTime);
    }

    private void Update()
    {
        if (timer < chargeTime)
        {
            timer += Time.deltaTime;
            rageBar.SetRage((int)timer);
        }
        else if(timer >= chargeTime && Input.GetKeyDown(KeyCode.Q) && !rageActive)
        {
            StartCoroutine(RageBuff());
        }
    }

    private IEnumerator RageBuff()
    {
        rageActive = true;
        float damage = sparkle.damageAmount;
        sparkle.damageAmount += (damage * 35 / 100);
        yield return new WaitForSeconds(9);
        sparkle.damageAmount -= (damage * 35 / 100);
        timer = 0;
        rageActive = false;
    }
}
