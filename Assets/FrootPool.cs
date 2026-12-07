using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrootPool : MonoBehaviour
{
    public GameObject frootPrefab;
    public FrootData[] flavors;
    private Queue<GameObject> pool = new Queue<GameObject>();

    public GameObject pegPrefab;
    private Queue<GameObject> pegPool = new Queue<GameObject>();      //a pool I'd love to get invited to

    public GameObject farticlePrefab;
    private Queue<GameObject> farticlePool = new Queue<GameObject>();        //yeaaaah no thanks

    public GameObject getFroot(Transform parent = null)
    {
        if (pool.Count > 0)
        {
            GameObject obj = pool.Dequeue();
            obj.transform.SetParent(parent);

            Froot frufru = obj.GetComponent<Froot>();
            frufru.Init(flavors[Random.Range(0, flavors.Length)]);
            return obj; //yoink!!!
        }

        GameObject newObj = Instantiate(frootPrefab, parent); //okay we didn't really have enough so we birthed another one

        Froot frufru2 = newObj.GetComponent<Froot>();
        frufru2.Init(flavors[Random.Range(0, flavors.Length)]);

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
            obj.SetActive(true);
            return obj;
        }

        GameObject newObj = Instantiate(pegPrefab, parent);
        newObj.SetActive(true);
        return newObj;
    }

    public void returnPeg(GameObject obj)
    {
        obj.SetActive(false);
        pegPool.Enqueue(obj);
    }
}
