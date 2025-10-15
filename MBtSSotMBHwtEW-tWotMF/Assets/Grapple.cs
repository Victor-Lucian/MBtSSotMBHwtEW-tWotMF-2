using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Grapple : MonoBehaviour
{
    public Camera cam;
    public LineRenderer lr;

    public LayerMask grappleMask; //what you can grapple to
    public float moveSpeed = 2;
    public float grappleLength = 10;

    public int maxPoints = 3; //de cate puncte te poti conecta

    private Rigidbody2D rb; //character
    private List<Vector2> points = new List<Vector2>();

    public Movement MoveJC;

    public bool isAttached = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        MoveJC = rb.GetComponent<Movement>();
        lr.positionCount = 0;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Vector2 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = (mousePos - (Vector2)transform.position).normalized; //normalized returneaza o valoare intre 0 si 1

            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, grappleLength, grappleMask);

            if(hit.collider != null) //daca a lovit ceva
            {
                Vector2 hitPoint = hit.point;
                points.Add(hitPoint);

                if(points.Count > maxPoints)
                {
                    points.RemoveAt(0);
                }

            } 

        }

        if(points.Count > 0)
        {
            isAttached = true;
            rb.velocity = Vector2.zero;
            Vector2 moveTo = centroid(points.ToArray());

            rb.MovePosition(Vector2.MoveTowards(transform.position, moveTo, Time.deltaTime * moveSpeed));

            lr.positionCount = 0;
            lr.positionCount = points.Count * 2;

            for(int n = 0, j = 0; n < points.Count * 2; n += 2, j++)
            {
                lr.SetPosition(n, transform.position);
                lr.SetPosition(n + 1, points[j]);
            }
        }

        float grappleDistance = 0;
        if (points.Count != 0)
        {
            grappleDistance = Vector2.Distance(transform.position, points[points.Count - 1]);
        }

        if (isAttached == true && Input.GetKeyDown(KeyCode.Space)) 
        {
            Detach();
            if(grappleDistance <= 0.55f)
                rb.velocity = new Vector2(rb.velocity.x, MoveJC.jumpImpulse);
            MoveJC.jumpCount = 0;
        }
    }

    void Detach()
    {
        lr.positionCount = 0;
        points.Clear();
        isAttached = false;
    }

    Vector2 centroid(Vector2[] points) //functie ca sa aflam centrul punctelor daca se lipeste cu mai multe hook-uri
    {
        Vector2 center = Vector2.zero;
        foreach(Vector2 point in points)
        {
            center += point;
        }

        center /= points.Length;
        
        return center; 
    }
}
