using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SolomonarMovement : MonoBehaviour
{

    int phase = 0, phaseSpeed = 0;
    //0 = cad bile cu fulger din cer vertical (gravitatie), cu un spatiu liber, vulnerabil
    //1 = proiectile bile care nu au gravitatie si merg in spirala, invulnerabil
    //2 = atac cu linii fulgere, invulnerabil

    [SerializeField] private GameObject Proj1;
    [SerializeField] private GameObject Smite;
    [SerializeField] private GameObject WarnV;
    [SerializeField] private GameObject WarnH;
    [SerializeField] private float a1Speed = 15f;
    [SerializeField] private float a2Speed = 20f;

    private BossStats bs;

    private float timer1 = 0;

    float timerTP = 3;
    //cand se teleporteaza

    private Camera mainCamera;
    Animator animator;

    private bool _isVulnerable;

    public bool gonnaDieSoon = false;

    private bool IsVulnerable
    {
        get
        {
            return _isVulnerable; 
        }
        set
        {
            _isVulnerable = value;
            animator.SetBool("IsVulnerable", value);
        }
    }

    void Start()
    {
        mainCamera = Camera.main;
        animator = GetComponent<Animator>();
        bs = GetComponent<BossStats>();
    }

    int attk1empty = 0;
    bool phaseStarted = false;
    bool smiteStarted = false;

    void Update()
    {
        if (bs.currentHealth < 20)
            gonnaDieSoon = true;

        if(timerTP < 2.5)
        {
            timerTP += Time.deltaTime;
        }
        else
        {
            timerTP = 0;
            tp();
        }

        if(phase == 0)
        {
            CancelInvoke("attk2");
            CancelInvoke("startupV");
            phaseStarted = false;
            smiteStarted = false;
            if (timer1 <= 2.5)
            {
                timer1 += Time.deltaTime;
            }
            else
            {
                timer1 = 0;
                attk1(Random.Range(0, 3));

                //attk1empty++;

                if (attk1empty > 2)
                    attk1empty = 0;
            }

            if(bs.currentHealth < 1500)
            {
                phase = 1;
            }

        }else if(phase == 1 && phaseStarted == false)
        {
            phaseStarted = true;
            CancelInvoke("startupV");
            InvokeRepeating("attk2", 0, 0.15f);

            //attk1empty++;
            //if (attk1empty > 2)
                //attk1empty = 0;
        }else if(phase == 2 && smiteStarted == false)
        {
            CancelInvoke("attk2");
            smiteStarted = true;
            InvokeRepeating("startup", 0, 0.5f);
            
        }
    }
    void tp()
    {

        if(mainCamera.transform.position.y < 7)
            transform.position = new Vector3(Random.Range(mainCamera.transform.position.x - 25, mainCamera.transform.position.x + 25), Random.Range(mainCamera.transform.position.y, mainCamera.transform.position.y + 15), 0);
        else
            transform.position = new Vector3(Random.Range(mainCamera.transform.position.x - 25, mainCamera.transform.position.x + 25), Random.Range(mainCamera.transform.position.y - 30, mainCamera.transform.position.y + 30), 0);
    }

    int alt = -1;

    private void attk1(int empty)
    {
        //empty = 0 -> spatiu liber in dreapta
        //empty = 1 -> spatiu liber in stanga
        //empty = 2 -> spatiu liber fix deaspura playerului

        IsVulnerable = false;

        GameObject[] projectilesLine = new GameObject[20];
        Rigidbody2D[] rbs = new Rigidbody2D[20];
        
        if (empty == 0)
            empty = 5;
        else if (empty == 1)
            empty = 10;
        else
            empty = 15;

        int dir = Random.Range(0, 2);

        for (int i = 0; i < 20; i++){
            if(i != empty)
            {
                projectilesLine[i] = new GameObject();
                projectilesLine[i] = Instantiate(Proj1);

                if(dir == 0)
                    projectilesLine[i].transform.position = new Vector3((mainCamera.transform.position.x + (20 - i) * 4) - 40, mainCamera.transform.position.y + 15 + i * 2, transform.position.z);
                else
                    projectilesLine[i].transform.position = new Vector3((mainCamera.transform.position.x + i * 4) - 40, mainCamera.transform.position.y + 15 + i * 2, transform.position.z);

                rbs[i] = projectilesLine[i].GetComponent<Rigidbody2D>();

                if (rbs[i] != null)
                {
                    Vector2 velocity = new Vector2(0f, -1f).normalized * a1Speed * (phaseSpeed + 1);
                    rbs[i].velocity = velocity;
                }

                Destroy(projectilesLine[i], 5f);
            }
        }
    }

    private float angle1 = 0f;
    private float angle2 = 180f;

    public float spiralRadius = 1f;
    public float projectileSpeed = 5f;

    private void attk2()
    {

        if (bs.currentHealth < 750)
            phase = 2;

        IsVulnerable = true;

        Vector3 mainObjPosition = transform.position;

        float projDirX1 = Mathf.Sin((angle1 * Mathf.Deg2Rad));
        float projDirY1 = Mathf.Cos((angle1 * Mathf.Deg2Rad));

        float projDirX2 = Mathf.Sin((angle2 * Mathf.Deg2Rad));
        float projDirY2 = Mathf.Cos((angle2 * Mathf.Deg2Rad));

        Vector3 projMoveVector1 = mainObjPosition + new Vector3(projDirX1, projDirY1, 0f);
        Vector3 projMoveVector2 = mainObjPosition + new Vector3(projDirX2, projDirY2, 0f);

        Vector3 projDir1 = (projMoveVector1 - mainObjPosition).normalized;
        Vector3 projDir2 = (projMoveVector2 - mainObjPosition).normalized;

        projDir1 *= spiralRadius * angle1;
        projDir2 *= spiralRadius * angle2;

        GameObject projSpir1 = Instantiate(Proj1);
        GameObject projSpir2 = Instantiate(Proj1);

        Destroy(projSpir1, 5f);
        Destroy(projSpir2, 5f);

        Rigidbody2D rb1 = projSpir1.GetComponent<Rigidbody2D>();
        Rigidbody2D rb2 = projSpir2.GetComponent<Rigidbody2D>();

        projSpir1.transform.position = mainObjPosition;
        projSpir2.transform.position = mainObjPosition;

        projSpir1.transform.rotation = transform.rotation;
        projSpir2.transform.rotation = transform.rotation;

        projSpir1.SetActive(true);
        projSpir2.SetActive(true);

        rb1.velocity = projDir1.normalized * a2Speed * (phaseSpeed + 1);
        rb2.velocity = projDir2.normalized * a2Speed * (phaseSpeed + 1);

        angle1 += 10f;
        angle2 += 10f;
    }

    float altWarn = 1;

    void warnV()
    {
        altWarn *= -1;

        //float smiteX = Random.Range(mainCamera.transform.position.x - 56, mainCamera.transform.position.x - 16);
        //nu mergea bine ptc playerul se tot misca ^
        float smiteX;

        if (altWarn == -1)
            smiteX = -460f;
        else
            smiteX = -465f;

        //xd
        GameObject[] WarnArr = new GameObject[100];

        for (int i = 0; i < 100; i++)
        {
            WarnArr[i] = new GameObject();
            WarnArr[i] = Instantiate(WarnV);

            WarnArr[i].transform.position = new Vector3(smiteX + i * 10, 2, transform.position.z);

            Destroy(WarnArr[i], 0.3f);
        }
    }

    float altSmite = 1;

    void attk3V()
    {
        IsVulnerable = false;
        altSmite *= -1;

        //float smiteX = Random.Range(mainCamera.transform.position.x - 56, mainCamera.transform.position.x - 16);
        //nu mergea bine ptc playerul se tot misca ^
        float smiteX;

        if (altSmite == -1)
            smiteX = -460f;
        else
            smiteX = -465f;

        //xd
        GameObject[] SmiteArr = new GameObject[100];

        for (int i = 0; i < 100; i++)
        {

            SmiteArr[i] = new GameObject();
            SmiteArr[i] = Instantiate(Smite);

            SmiteArr[i].transform.position = new Vector3(smiteX + i * 10, 16, transform.position.z);

            Destroy(SmiteArr[i], 0.6f);
        }

        //Debug.Log(smiteX);

    }

    List<Vector3> savedWarnPos1 = new List<Vector3>();
    List<Vector3> savedWarnPos2 = new List<Vector3>();
    List<Vector3> savedWarnPos3 = new List<Vector3>();
    private void warnH()
    {

        savedWarnPos1.Clear();
        savedWarnPos2.Clear();
        savedWarnPos3.Clear();

        altWarn *= -1;

        //float smiteX = Random.Range(mainCamera.transform.position.x - 56, mainCamera.transform.position.x - 16);
        //nu mergea bine ptc playerul se tot misca ^
        float smiteY;

        if (altWarn == -1)
            smiteY = -30f;
        else
            smiteY = -35f;

        //xd
        GameObject[] WarnArr = new GameObject[10];

        for (int i = 0; i < 10; i++)
        {
            WarnArr[i] = new GameObject();
            WarnArr[i] = Instantiate(WarnH);

            WarnArr[i].transform.position = new Vector3(mainCamera.transform.position.x, smiteY + i * 10, transform.position.z);
            savedWarnPos1.Add(WarnArr[i].transform.position);
            Destroy(WarnArr[i], 0.3f);
        }

        for (int i = 0; i < 10; i++)
        {
            WarnArr[i] = new GameObject();
            WarnArr[i] = Instantiate(WarnH);

            WarnArr[i].transform.position = new Vector3(mainCamera.transform.position.x - 40f, (smiteY - 5f) + i * 10, transform.position.z);
            savedWarnPos2.Add(WarnArr[i].transform.position);
            Destroy(WarnArr[i], 0.3f);
        }

        for (int i = 0; i < 10; i++)
        {
            WarnArr[i] = new GameObject();
            WarnArr[i] = Instantiate(WarnH);

            WarnArr[i].transform.position = new Vector3(mainCamera.transform.position.x + 40f, (smiteY - 5f) + i * 10, transform.position.z);
            savedWarnPos3.Add(WarnArr[i].transform.position);
            Destroy(WarnArr[i], 0.3f);
        }
    }

    private void attk3H()
    {
        altSmite *= -1;

        //float smiteX = Random.Range(mainCamera.transform.position.x - 56, mainCamera.transform.position.x - 16);
        //nu mergea bine ptc playerul se tot misca ^
        float smiteY;

        if (altSmite == -1)
            smiteY = -30f;
        else
            smiteY = -35f;

        //xd
        GameObject[] WarnArr = new GameObject[10];

        for (int i = 0; i < 10; i++)
        {
            WarnArr[i] = new GameObject();
            WarnArr[i] = Instantiate(Smite, savedWarnPos1[i], Quaternion.Euler(0f, 0f, altSmite * 90f));

            //WarnArr[i].transform.position = new Vector3(mainCamera.transform.position.x, smiteY + i * 10, transform.position.z);

            Destroy(WarnArr[i], 0.3f);
        }

        for (int i = 0; i < 10; i++)
        {
            WarnArr[i] = new GameObject();
            WarnArr[i] = Instantiate(Smite, savedWarnPos2[i], Quaternion.Euler(0f, 0f, altSmite * 90f));

            //WarnArr[i].transform.position = new Vector3(mainCamera.transform.position.x - 30f, (smiteY - 5f) + i * 10, transform.position.z);

            Destroy(WarnArr[i], 0.3f);
        }

        for (int i = 0; i < 10; i++)
        {
            WarnArr[i] = new GameObject();
            WarnArr[i] = Instantiate(Smite, savedWarnPos3[i], Quaternion.Euler(0f, 0f, altSmite * 90f));

            //WarnArr[i].transform.position = new Vector3(mainCamera.transform.position.x + 30f, (smiteY - 5f) + i * 10, transform.position.z);

            Destroy(WarnArr[i], 0.3f);
        }
    }

    int isFunctionA = 1;
    int before = 0;
    //scuffed random
    void startup()
    {
        if (before == 1)
        {
            before = 0;
            attk3V();
            isFunctionA++;
        }else if (before == 2)
        {
            before = 0;
            attk3H();
            isFunctionA++;
        }
        else
        {
            int x = Random.Range(0, 2);
            if (x == 0)
            {
                before = 1;
                warnV();
                isFunctionA++;
            }
        
            else if (x == 1)
            {
                before = 2;
                warnH();
                isFunctionA++;
            }
        }

        
        
    }
}