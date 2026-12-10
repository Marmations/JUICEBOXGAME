using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombegranateGenes : MonoBehaviour
{
    Froot frufru => GetComponent<Froot>();

    public AudioClip tick;
    public AudioClip boom;
    public ParticleSystem boomParticles;

    public void Reset() 
    {
    }
    
    public void BringTheBoom() // perhaps I am "unc" for even referencing that.
    {
        StartCoroutine(Countdown());
    }

    void Tick()
    {
        frufru.Bounce();
        frufru.Flash(.5f, Color.red);
        frufru.source.PlayOneShot(tick);
    }

    IEnumerator Countdown()
    {
        for (int i = 0; i < 4; i++)
        {
            Tick();
            yield return new WaitForSeconds(.5f);
        }
        ASplode();
    }

    public void ASplode() // okay yeah this reference is a lot worse
    {
        TheBox.instance.flinchDelay = 0;
        boomParticles.Play();
        frufru.source.PlayOneShot(boom);
        CameraManager.instance.shake += .3f;

        RaycastHit2D[] victims = Physics2D.CircleCastAll(transform.position, 3, Vector2.one, 0, LayerMask.NameToLayer("Froot"));

        foreach (RaycastHit2D uhOh in victims)
        {
            if (uhOh.collider.gameObject.GetComponent<Froot>())
            {
                uhOh.collider.gameObject.GetComponent<Froot>().SquarshMe(false); //I may be an asshole but atleast I'm not shaking your camera as bad as I could be
            }
        }

        //StartCoroutine(frufru.Return(2f));
    }
}
