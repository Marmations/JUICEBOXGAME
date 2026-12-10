using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunBlast : MonoBehaviour
{
    public Collider2D col => GetComponent<Collider2D>();
    public AudioSource source => GetComponent<AudioSource>();
    List<Froot> victims = new List<Froot>();
    public ParticleSystem particles;

    public float delay;

    void Update()
    {
        if ((RunManager.instance?.state == RunManager.GameState.PLAYING) && (Time.timeScale != 0))
        {
            if (Input.GetMouseButtonDown(0) && delay >= .2f)
            {
                Blast();
            }

            delay += Time.deltaTime;

            foreach (Froot uhOh in victims)
            {
                uhOh.UpdateTrajectoryLine(transform.localPosition, true);
            }
        }

        Vector2 playa = CameraManager.instance.cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y));
        transform.position = Vector3.Lerp(transform.position, playa, 10 * Time.deltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, 8 * Time.deltaTime);
        transform.eulerAngles -= new Vector3(0, 0, 65) * Time.deltaTime;
    }

    void Blast()
    {
        Vector2 playa = CameraManager.instance.cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y));

        delay = 0;
        particles.Play();
        source.Play();
        CameraManager.instance.shake += .3f;
        transform.localScale = Vector3.one * 0.6f;

        RaycastHit2D[] victims = Physics2D.CircleCastAll(playa, 1, Vector2.one, 0, LayerMask.NameToLayer("Froot"));

        TheBox.instance.flinchDelay = 0;

        foreach (RaycastHit2D uhOh in victims)
        {
            if (uhOh.collider.gameObject.GetComponent<Froot>())
            {
                uhOh.collider.gameObject.GetComponent<Froot>().Shoot(transform.position);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Froot"))
        {
            Froot frufru = col.GetComponent<Froot>();
            if (!frufru.isVisible()) { return; }
            victims.Add(frufru);
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Froot"))
        {
            Froot frufru = col.GetComponent<Froot>();
            if (!frufru.isVisible()) { return; }
            victims.Remove(frufru);
            frufru.UpdateTrajectoryLine(transform.localPosition, false);
        }
    }
}
