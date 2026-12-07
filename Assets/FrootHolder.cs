using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrootHolder : MonoBehaviour
{
    public float prog;
    public float scrollSpeed = .1f;

    public AudioClip grabSFX;

    void Start()
    {
        SupplyFroot();
    }

    void SupplyFroot()
    {
        if (transform.childCount == 0)
        {
            GameObject baby = GameManager.instance.pool.getFroot(transform);
            baby.GetComponent<Froot>().col.isTrigger = true;
            baby.GetComponent<Froot>().rb.gravityScale = 0;
            baby.GetComponent<Froot>().SetFace(0);
        }
        else
        {
            FrootData[] flavors = GameManager.instance.pool.flavors;
            transform.GetChild(0).GetComponent<Froot>().Init(flavors[Random.Range(0, flavors.Length)]);
            transform.GetChild(0).GetComponent<Froot>().SetFace(0);
        }
    }

    void FixedUpdate() //completely forgot the fuckin' difference but whatever man
    {
        prog += Time.deltaTime * scrollSpeed;
        float realX = 10 - (prog);
        float realY = (Mathf.Sin(prog) * .5f) + 3; //sliiiight offset
        transform.position = new Vector3(realX, realY, 0);
        if (prog >= 20)
        {
            prog = 0;
            SupplyFroot();
        }

        if (transform.childCount != 0) { transform.GetChild(0).localPosition = new Vector3(0, 0, 0); }
    }

    public void Pluck()
    {
        GetComponent<AudioSource>().PlayOneShot(grabSFX);
    }
}
