using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TheBox : MonoBehaviour
{
    public static TheBox instance { get; private set; }

    public Rigidbody2D rb => GetComponent<Rigidbody2D>();
    public int yOffset; 
    public int headTilt = 8;

    public float flinchDelay = 5;
    public SpriteRenderer face;
    public Sprite[] faces;

    public List<Froot> batch = new List<Froot>();
    public List<int> batchInt()
    {
        List<int> recordedBatch = new List<int>();
        foreach (Froot fruity in batch) { recordedBatch.Add(fruity.data.ID); }     // converts all that nonsense into integers
        return recordedBatch;
    }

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

    void Update()
    {
        Vector2 playa = CameraManager.instance.cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y));

        if (playa.x > -8 && playa.x < 7)
        {
            Vector2 direction = playa - rb.position;
            Vector2 force = direction * 45;
            force -= rb.velocity * 5;
            force.y = 0;
            rb.AddForce(force);

            float tiltyHead = -direction.x * headTilt;
            transform.eulerAngles = new Vector3(0, 0, tiltyHead);
        }

        transform.position = new Vector3(transform.position.x, yOffset + (Mathf.Sin(transform.position.x * 3) / 21), transform.position.z);

        flinchDelay += Time.deltaTime;
        face.sprite = (flinchDelay <= .5f) ? faces[2] : (RunManager.instance.favor <= 30) ? faces[1] : faces[0];
    }

    void OnMouseDragg()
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
            AddToBatch(frufru);
            frufru.joint.connectedBody = rb;
            frufru.joint.enabled = true;

            PlayerHUD.instance.PopulateQuotaList();
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        return;
        if (col.gameObject.CompareTag("Froot"))
        {
            Froot frufru = col.GetComponent<Froot>();
            if (!frufru.isVisible()) { return; }

            col.transform.SetParent(null);
            col.gameObject.layer = 0;
            frufru.SetFace(1);
            batch.Remove(frufru);

            PlayerHUD.instance.PopulateQuotaList();
        }
    }

    public void AddToBatch(Froot frufru)
    {
        if (Time.timeScale == 0) { return; }
        if (batch.Contains(frufru)) return;
        if (!frufru.isVisible()) { return; }

        frufru.gameObject.layer = LayerMask.NameToLayer("Boxed");  //I wanna stop this shit now.
        frufru.Boxed();
        batch.Add(frufru);

        PlayerHUD.instance.PopulateQuotaList();
    }

    public void RemoveFromBatch(Froot frufru)
    {
        if (!batch.Contains(frufru)) return;

        frufru.transform.SetParent(null);
        frufru.gameObject.layer = 0;
        batch.Remove(frufru);

        PlayerHUD.instance.PopulateQuotaList();
    }

    public void SetFace(int ind) { face.sprite = faces[ind]; }
}
