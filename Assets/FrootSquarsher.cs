using UnityEngine;

public class FrootSquarsher : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Froot"))
        {
            Froot frufru = col.GetComponent<Froot>();
            frufru.SquarshMe();
        }
    }
}
