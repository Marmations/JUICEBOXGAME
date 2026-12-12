using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Peg : MonoBehaviour
{
    public float prog;
    public float scrollSpeed = .1f;
    float xOffset;
    float yOffset;
    bool inited;

    SpriteRenderer visual => GetComponent<SpriteRenderer>();
    Collider2D col => GetComponent<Collider2D>();

    public Color on, off;

    public void RandomToggle()
    {
        bool exists = (Random.Range(0f, 1f) > .5f);

        visual.color = exists ? on : off;
        col.isTrigger = !exists;
    }

    void FixedUpdate() 
    {
        transform.position -= new Vector3(Time.deltaTime * (scrollSpeed * RunManager.instance.pegSpeed), 0, 0);

        if (transform.position.x <= -9.4f)
        {
            transform.position = new Vector3(9.4f, transform.position.y, 0);
            RandomToggle();
        }
    }
}
