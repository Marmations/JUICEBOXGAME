using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrootPool : MonoBehaviour
{
    public GameObject frootPrefab;
    public FrootData[] flavors;
    private Queue<GameObject> pool = new Queue<GameObject>();
    public FrootData bombegranate;

    public GameObject pegPrefab;
    private Queue<GameObject> pegPool = new Queue<GameObject>();      //a pool I'd love to get invited to

    public GameObject farticlePrefab;
    private Queue<GameObject> farticlePool = new Queue<GameObject>();        //yeaaaah no thanks

    public int whichFroot() { return Random.Range(0, Mathf.Clamp(RunManager.instance.level + 2, 0, flavors.Length)); } //  more pain and torture
    public int whichFrootFromQuota() 
    {
        List<int> welp = new List<int>();
        foreach(int request in RunManager.instance.quota)
        {
            if (!welp.Contains(request)) { welp.Add(request); }
        }
        return welp[Random.Range(0, welp.Count)];
    } 
    public GameObject getFroot(Transform parent = null, FrootData flavor = null)
    {
        if (Random.Range(0f, 1f) <= GameManager.instance.difficulty().bombChance) flavor = bombegranate; //YOU GOT THE DUD!!!!

        if (pool.Count > 0)
        {
            GameObject obj = pool.Dequeue();
            obj.transform.SetParent(parent);

            Froot frufru = obj.GetComponent<Froot>();
            frufru.Init((flavor == null) ? flavors[whichFroot()] : flavor);
            return obj; //yoink!!!
        }

        GameObject newObj = Instantiate(frootPrefab, parent); //okay we didn't really have enough so we birthed another one

        Froot frufru2 = newObj.GetComponent<Froot>();
        frufru2.Init((flavor == null) ? flavors[whichFroot()] : flavor);

        return newObj;
    }

    public void returnFroot(GameObject obj)
    {
        obj.SetActive(false);
        pool.Enqueue(obj);
    }

    public GameObject getPeg(Transform parent = null)
    {
        if (pegPool.Count > 0)
        {
            GameObject obj = pegPool.Dequeue();
            obj.transform.SetParent(parent);
            obj.transform.eulerAngles = new Vector3(0, 0, 0);

            Peg pegy = obj.GetComponent<Peg>();
            //pegy.Init();

            obj.SetActive(true);
            return obj;
        }

        GameObject newObj = Instantiate(pegPrefab, parent);

        Peg pegy2 = newObj.GetComponent<Peg>();
        //pegy2.Init();

        newObj.SetActive(true);
        return newObj;
    }

    public void returnPeg(GameObject obj)
    {
        obj.SetActive(false);
        pegPool.Enqueue(obj);
    }
}
