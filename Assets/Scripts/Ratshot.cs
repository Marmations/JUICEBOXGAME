using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ratshot : MonoBehaviour
{
    public float yOffset;
    float prog;

    void Start()
    {
        gameObject.SetActive(false);
    }

    void FixedUpdate()
    {
        if (RunManager.instance?.state == RunManager.GameState.PLAYING && Time.timeScale != 0 && transform.childCount == 0)   //scramble around until we're a parent
        {
            prog += Time.deltaTime;

            transform.position = new Vector3(Mathf.Sin(prog) * 7 , yOffset + (Mathf.Sin(transform.position.x * 3) / 21), transform.position.z);
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (Time.timeScale == 0) { return; }
        if (RunManager.instance?.state != RunManager.GameState.PLAYING) { return; }

        if (col.gameObject.CompareTag("Froot"))
        {
            if (transform.childCount != 0) { return; }
            Froot frufru = col.GetComponent<Froot>();
            if (!frufru.isVisible()) { return; }
            if (TheBox.instance.batch.Contains(frufru)) { return; }

            frufru.col.isTrigger = true;
            frufru.rb.gravityScale = 0;
            frufru.rb.velocity = Vector2.zero;
            frufru.transform.SetParent(transform);
        }
    }
}
