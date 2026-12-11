using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flasher : MonoBehaviour
{
    public List<Material> parts = new List<Material>();
    private Coroutine flashCoroutine;
    Color def => new Color(1, 2, 3);

    public void Flash(float dur, Color col = default(Color))
    {
        if (!gameObject.activeSelf) { return; }
        if (col == default(Color)) col = Color.white;
        flashCoroutine = StartCoroutine(FlashC(dur, col));
    }

    IEnumerator FlashC(float dur, Color col)
    {
        float elapzed = 0;

        while (elapzed < dur)
        {
            elapzed += Time.deltaTime;
            float inf = Mathf.Lerp(1, 0, elapzed / dur);

            foreach (Material matty in parts)
            {
                matty.SetColor("_FlashColor", col);
                matty.SetFloat("_FlashStrength", inf);
            }
            yield return null;
        }

        foreach (Material matty in parts)
        {
            matty.SetFloat("_FlashStrength", 0);
        }
    }
}
