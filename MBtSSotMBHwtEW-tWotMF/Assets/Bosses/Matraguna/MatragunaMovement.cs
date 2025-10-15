using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class MatragunaMovement : MonoBehaviour
{

    int phase = 0;

    private GameObject bigParent;
    [SerializeField] private GameObject Proj1;
    [SerializeField] private float p1Speed = 15f;
    //bile mari
    [SerializeField] private GameObject Proj2;
    [SerializeField] private float p2Speed = 25f;
    //bile mici
    [SerializeField] private GameObject Proj3;
    [SerializeField] private float p3Speed = 15f;
    //frunze

    private BossStats bs;

    private float timer = 0, timerSmall = 0;

    private Camera mainCamera;
    public bool ALIVING = false;

    void Start()
    {
        mainCamera = Camera.main;

        bigParent = new GameObject("BigProjParent");
        //ca sa le putem sterge mai usor

        bs = GetComponent<BossStats>();
    }
    
    void LateUpdate()
    {
        transform.position = new Vector3(mainCamera.transform.position.x + 17, mainCamera.transform.position.y + 22, transform.position.z);
    }

    //timers for phase 2
    float timerDiag = 0;

    private void Update()
    {
        timerSmall += Time.deltaTime;

        if(phase == 0)
        {
            if (timer < 1)
                timer += Time.deltaTime;
            else
            {
                AttkBig();
                timer = 0;
            }

            if(bs.currentHealth < (bs.maxHealth / 3) * 2)
            {
                phase = 1;
                Destroy(GameObject.Find("BigProjParent"));
                timerSmall = 0;
            }
        }else if(phase == 1)
        {

             if (timer < 0.6)
                timer += Time.deltaTime;
             else
             {
                AttkSmall1();
                timer = 0;
             }

            if (bs.currentHealth < bs.maxHealth / 3)
            {
                Debug.Log("phase2");
                phase = 2;
                timerSmall = 0;
            }

        }
        else if(phase == 2)
        {
            Debug.Log("phase2");
            if (timerDiag < 0.3)
                timerDiag += Time.deltaTime;
            else
            {
                diagAttack(23, 9, -1, -0.7f); //stanga sus
                diagAttack(25, -15, 1, 0.7f); //dreapta jos

                if(bs.currentHealth < 250 && bs.currentHealth > 150)
                {
                    vertAttack(4, -15, -1); //stanga player
                    vertAttack(5, -15, 1); //dreapta player
                    
                }
                else if(bs.currentHealth < 150)
                {
                    vertAttack(4, -15, -1); //stanga player
                    vertAttack(5, -15, 1); //dreapta player
                    horizAttack(-25, -5, -1); //jos player
                    horizAttack(-25, 2, 1); //sus player
                }

                timerDiag = 0;

            }
            
        }

        if (bs.currentHealth < 20)
            ALIVING = true;
    }

    

    int alt = 1;
    //alterneaza intre stanga si dreapta

    void AttkBig()
    {
        alt *= -1;

        GameObject BigProj = Instantiate(Proj1);
        BigProj.transform.position = new Vector3(mainCamera.transform.position.x + alt * 25, mainCamera.transform.position.y + 5, transform.position.z);
        BigProj.transform.parent = bigParent.transform;
        Rigidbody2D rb = BigProj.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            // Set the velocity to achieve left downward movement
            Vector2 velocity = new Vector2(alt * -1f, -0.5f).normalized * p1Speed;
            rb.velocity = velocity;
        }

        Destroy(BigProj, 10f);
    }

    void AttkSmall1()
    {
        //trebuie sa fie o metoda mai buna de a face asta xd
        //randomizare dar incat sa apara pe ecran
        //(mainCamera.transform.position.y -3, mainCamera.transform.position.y + 15)


        alt *= -1;
        GameObject SmallProj1 = Instantiate(Proj2);
        GameObject SmallProj2 = Instantiate(Proj2);
        GameObject SmallProj3 = Instantiate(Proj2);

        SmallProj1.transform.position = new Vector3(mainCamera.transform.position.x + alt * 34, Random.Range(mainCamera.transform.position.y - 10, mainCamera.transform.position.y + 15), transform.position.z);
        SmallProj2.transform.position = new Vector3(mainCamera.transform.position.x + alt * 40, Random.Range(mainCamera.transform.position.y - 10, mainCamera.transform.position.y + 15), transform.position.z);
        SmallProj3.transform.position = new Vector3(mainCamera.transform.position.x + alt * 27, Random.Range(mainCamera.transform.position.y - 10, mainCamera.transform.position.y + 15), transform.position.z);

        Rigidbody2D rb1 = SmallProj1.GetComponent<Rigidbody2D>();
        Rigidbody2D rb2 = SmallProj2.GetComponent<Rigidbody2D>();
        Rigidbody2D rb3 = SmallProj3.GetComponent<Rigidbody2D>();

        if (rb1 != null && rb2 != null && rb3 != null)
        {
            // Set the velocity to achieve left downward movement
            Vector2 velocity = new Vector2(alt * -1f, 0f).normalized * p2Speed;
            rb1.velocity = velocity;
            rb2.velocity = velocity;
            rb3.velocity = velocity;
        }

        Destroy(SmallProj1, 10f);
        Destroy(SmallProj2, 10f);
        Destroy(SmallProj3, 10f);
    }

    void diagAttack(int x, int y, int lr, float angle)
    {
        //lr -> -1 or 1 -> left or right
        GameObject diagProj = Instantiate(Proj2);

        

        diagProj.transform.position = new Vector3(mainCamera.transform.position.x + lr * x, mainCamera.transform.position.y + y, transform.position.z);

        Rigidbody2D rb = diagProj.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            // Set the velocity to achieve left downward movement
            Vector2 velocity = new Vector2(lr * -1f, (float)angle).normalized * p2Speed * 1.5f;
            rb.velocity = velocity;
        }

        Destroy(diagProj, 5f);
    }

    void vertAttack(int x, int y, int lr)
    {
        GameObject vertProj = Instantiate(Proj2);

        vertProj.transform.position = new Vector3(mainCamera.transform.position.x + lr * x, mainCamera.transform.position.y + y, transform.position.z);

        Rigidbody2D rb = vertProj.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            // Set the velocity to achieve left downward movement
            Vector2 velocity = new Vector2(0f, 1f).normalized * p2Speed * 1.5f;
            rb.velocity = velocity;
        }

        Destroy(vertProj, 5f);
    }

    void horizAttack(int x, int y, int lr)
    {
        GameObject horizProj = Instantiate(Proj2);

        horizProj.transform.position = new Vector3(mainCamera.transform.position.x + lr * x, mainCamera.transform.position.y + y, transform.position.z);

        Rigidbody2D rb = horizProj.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            // Set the velocity to achieve left downward movement
            Vector2 velocity = new Vector2(lr * 1f, 0f).normalized * p2Speed * 1.5f;
            rb.velocity = velocity;
        }

        Destroy(horizProj, 5f);
    }

    void AttkSmall2()
    {
        diagAttack(23, 9, -1, -0.7f); //stanga sus
        diagAttack(25, -15, 1, 0.7f); //dreapta jos
        vertAttack(4, -15, -1); //stanga player
        vertAttack(5, -15, 1); //dreapta player
        horizAttack(-25, -5, -1); //jos player
        horizAttack(-25, 2, 1); //sus player
    }

    void AttkSmall3()
    {

    }

}
