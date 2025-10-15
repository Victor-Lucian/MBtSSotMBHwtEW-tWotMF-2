using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class RainStarter : MonoBehaviour
{
    BossStats bs;

    private bool rainStarted = false;

    [SerializeField] private GameObject RainSpawnerObj;
    [SerializeField] Background bg;

    private void Start()
    {
        bs = GetComponent<BossStats>();
    }

    private void Update()
    {
        if(bs.currentHealth <= bs.maxHealth / 2 && !rainStarted)
        {
            GameObject Rain0 = Instantiate(RainSpawnerObj);
            rainStarted = true;
        }
    }
}
