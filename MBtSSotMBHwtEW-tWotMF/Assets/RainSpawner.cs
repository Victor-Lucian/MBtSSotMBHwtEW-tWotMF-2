using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class RainSpawner : MonoBehaviour
{
    [SerializeField] private GameObject RainObj;
    [SerializeField] private Camera cam;

    private float timerC = 0;
    private float spawnRate = 0.75f;

    private void Start()
    {
        cam = Camera.main;
    }

    private void Update()
    {
        if (timerC < spawnRate)
            timerC += Time.deltaTime;
        else
        {
            GameObject Rain1 = Instantiate(RainObj, new Vector3(cam.transform.position.x + 40, cam.transform.position.y + 80, 10), transform.rotation);
            GameObject Rain2 = Instantiate(RainObj, new Vector3(cam.transform.position.x + 20, cam.transform.position.y + 80, 10), transform.rotation);
            GameObject Rain3 = Instantiate(RainObj, new Vector3(cam.transform.position.x, cam.transform.position.y + 80, 10), transform.rotation);
            GameObject Rain4 = Instantiate(RainObj, new Vector3(cam.transform.position.x - 20, cam.transform.position.y + 80, 10), transform.rotation);
            GameObject Rain5 = Instantiate(RainObj, new Vector3(cam.transform.position.x - 40, cam.transform.position.y + 80, 10), transform.rotation);
            GameObject Rain6 = Instantiate(RainObj, new Vector3(cam.transform.position.x - 60, cam.transform.position.y + 80, 10), transform.rotation);
            timerC = 0;
        }
    }
    

}
