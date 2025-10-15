using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using TMPro;

public class MatragunaSpawn : MonoBehaviour
{
    [SerializeField] private GameObject All;

    private BossStats bs;
    public GameObject SolomonarulSpawner;
    SolomonarSpawn ALIVEYOURSELFNOW;
    MatragunaMovement checkAlive;
    private GameObject StatusText;
    public TextMeshProUGUI tmp;

    void Start()
    {
        GameObject Matraguna = Instantiate(All);
        Matraguna.transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);

        bs = Matraguna.GetComponent<BossStats>();
        checkAlive = Matraguna.GetComponent<MatragunaMovement>();
        ALIVEYOURSELFNOW = FindObjectOfType<SolomonarSpawn>();
        StatusText = GameObject.Find("Foreshadow");
        StatusText.SetActive(false);
        checkAlive.ALIVING = false;

        tmp.text = "Matraguna";
    }

    bool alived = false;

    void Update()
    {

        if(checkAlive != null && checkAlive.ALIVING == true && alived == false) {
            alived = true;
            tmp.text = "";
            StartCoroutine(SpawnDelay());
        }


    }

    private IEnumerator SpawnDelay()
    {

        Debug.Log("10 seconds");

        yield return new WaitForSeconds(5f);

        if (StatusText != null)
            StatusText.SetActive(true);

        yield return new WaitForSeconds(5f);

        if (StatusText != null)
            StatusText.SetActive(false);


        yield return new WaitForSeconds(5f);

        if (ALIVEYOURSELFNOW != null)
        {
            ALIVEYOURSELFNOW.enabled = true;
            Debug.Log("real");
        }
    }

}
