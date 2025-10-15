using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudManager : MonoBehaviour
{

    [SerializeField] private GameObject cloudBig;
    [SerializeField] private GameObject cloudMed;
    [SerializeField] private GameObject cloudSmall;

    private float timerC = 0;
    private float spawnRate = 1f;

    void Start()
    {

    }

    void Update()
    {
        if(timerC < spawnRate)
            timerC += Time.deltaTime;
        else
        {
            switch(Random.Range(0, 2))
            {
                case 0:
                    GameObject cSmall = Instantiate(cloudSmall, new Vector3(transform.position.x + 50, Random.Range(transform.position.y - 50, transform.position.y + 80), 55), transform.rotation);
                    timerC = 0;
                    break;
                case 1:
                    GameObject cMed = Instantiate(cloudMed, new Vector3(transform.position.x + 50, Random.Range(transform.position.y - 50, transform.position.y + 80), 55), transform.rotation);
                    timerC = 0;
                    break;
                case 2:
                    GameObject cBig = Instantiate(cloudBig, new Vector3(transform.position.x + 50, Random.Range(transform.position.y - 50, transform.position.y + 80), 55), transform.rotation);
                    timerC = 0;
                    break;
            }
        }
    }
}
