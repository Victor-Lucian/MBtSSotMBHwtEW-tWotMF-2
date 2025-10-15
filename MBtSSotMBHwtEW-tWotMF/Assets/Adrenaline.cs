using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Adrenaline : MonoBehaviour
{
    [SerializeField] Sparkle sparkle;
    [SerializeField] Damageable damageable;
    [SerializeField] private float chargeTime = 25;
    [SerializeField] private float buffTime = 5;

    public float timer = 0;

    public AdrenalineBar adrenalineBar;
    private bool adrenalineActive = false;

    private void Start()
    {
        adrenalineBar.MaxAdrenaline((int)chargeTime);
    }

    private void Update()
    {
        if (timer < chargeTime)
        {
            damageable.damageReduction = 0;
            timer += Time.deltaTime;
            adrenalineBar.SetAdrenaline((int)timer);
        }
        else if (timer >= chargeTime)
        {
            damageable.damageReduction = 50;
            if(Input.GetKeyDown(KeyCode.R) && !adrenalineActive)
            {
                StartCoroutine(AdrenalineBuff());
            }
        }
    }

    private IEnumerator AdrenalineBuff()
    {
        adrenalineActive = true;
        float damage = sparkle.damageAmount;
        sparkle.damageAmount += (damage * 2);
        yield return new WaitForSeconds(9);
        sparkle.damageAmount -= (damage * 2);
        timer = 0;
        adrenalineActive = false;
    }
}
