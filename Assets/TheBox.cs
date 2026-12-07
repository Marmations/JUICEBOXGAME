using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TheBox : MonoBehaviour
{
    public static TheBox instance { get; private set; }

    public Rigidbody2D rb => GetComponent<Rigidbody2D>();

    public List<Froot> batch = new List<Froot>();

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        //DontDestroyOnLoad(gameObject);
    }

    void OnMouseDrag()
    {
        Vector2 playa = CameraManager.instance.cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y));

        //float dist = Vector3.Distance(transform.position, playa)
        Vector2 direction = playa - rb.position;
        Vector2 force = direction * 45;
        force -= rb.velocity * 5;
        force.y = 0;
        rb.AddForce(force);

        //Vector3 goal = new Vector3(playa.x, -10, 0);
        //transform.position = Vector3.Lerp(transform.position, goal, 10 * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (Time.timeScale == 0) { return; } //for the one time I got a froot in at exactly the right fucking time

        if (col.gameObject.CompareTag("Froot"))
        {
            Froot frufru = col.GetComponent<Froot>();
            if (!frufru.isVisible()) { return; }

            //col.transform.SetParent(transform);
            col.gameObject.layer = LayerMask.NameToLayer("Boxed");
            frufru.Boxed();
            batch.Add(frufru);
        }
    }

    public void AddToBatch(Froot frufru)
    {
        frufru.gameObject.layer = LayerMask.NameToLayer("Boxed");
        frufru.Boxed();
        batch.Add(frufru);
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Froot"))
        {
            Froot frufru = col.GetComponent<Froot>();
            if (!frufru.isVisible()) { return; }

            col.transform.SetParent(null);
            col.gameObject.layer = 0;
            frufru.SetFace(1);
            batch.Remove(frufru);
        }
    }
}
