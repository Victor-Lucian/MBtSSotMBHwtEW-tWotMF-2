using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SolomonarSpawn : MonoBehaviour
{

    [SerializeField] private GameObject All;
    private GameObject Player;
    private Damageable ResetHp;
    [SerializeField] private GameObject finish;
    private BossStats bs;

    SolomonarMovement checkDead;

    void Start()
    {
        //GameObject Solomon = Instantiate(All, new Vector3(0, 5, 0), transform.rotation);
        GameObject Solomon = Instantiate(All);
        Solomon.transform.localScale = new Vector3(7f, 7f, 7f);
        Player = GameObject.Find("Player");
        ResetHp = Player.GetComponent<Damageable>();
        bs = Solomon.GetComponent<BossStats>();

        ResetHp.HealFull();

        checkDead = Solomon.GetComponent<SolomonarMovement>();
        checkDead.gonnaDieSoon = false;
    }

    private bool screenShown = false;
    

    void Update()
    {
        if (checkDead != null && checkDead.gonnaDieSoon == true && screenShown == false)
        {
            screenShown = true;
            StartCoroutine(ShowFinish());
        }
    }

    private IEnumerator ShowFinish()
    {
        yield return new WaitForSeconds(2f);
        finish.SetActive(true);
    }

}
