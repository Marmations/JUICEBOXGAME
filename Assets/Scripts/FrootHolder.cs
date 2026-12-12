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
            GameObject baby = RunManager.instance.pool.getFroot(transform);
            baby.GetComponent<Froot>().col.isTrigger = true;
            baby.GetComponent<Froot>().rb.gravityScale = 0;
        }
        else
        {
            FrootPool pool = RunManager.instance.pool;
            transform.GetChild(0).GetComponent<Froot>().Init(pool.flavors[pool.whichFrootFromQuota()]);
        }
    }

    public void RerollFroot()
    {
        if (transform.childCount != 0)
        {
            FrootPool pool = RunManager.instance.pool;
            transform.GetChild(0).GetComponent<Froot>().Init(pool.flavors[pool.whichFrootFromQuota()]);
        }
    }

    void FixedUpdate() //completely forgot the fuckin' difference but whatever man
    {
        prog += Time.deltaTime * (scrollSpeed * RunManager.instance.stemSpeed);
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
