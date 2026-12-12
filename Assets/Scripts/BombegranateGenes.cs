using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombegranateGenes : MonoBehaviour
{
    Froot frufru => GetComponent<Froot>();

    public AudioClip tick;
    public AudioClip boom;
    public ParticleSystem boomParticles;
    public SpriteRenderer blastZone;

    bool sploded;
    float blastRadius;

    public void Reset() 
    {
        sploded = false;
        blastZone.enabled = false;
        blastZone.transform.localScale = Vector3.one * blastRadius;
        blastRadius = GameManager.instance.difficulty().bombBlastRadius;
    }
    
    public void BringTheBoom() // perhaps I am "unc" for even referencing that.
    {
        StartCoroutine(Countdown());
    }

    void Tick()
    {
        frufru.Bounce();
        frufru.Flash(.5f, Color.red);
        //blastZone.GetComponent<Flasher>().Flash(.5f);
        blastZone.transform.localScale = (Vector3.one * blastRadius) + (Vector3.one * .25f);
        blastZone.enabled = true;
        frufru.source.PlayOneShot(tick);
    }

    IEnumerator Countdown()
    {
        for (int i = 0; i < 3; i++)
        {
            Tick();
            yield return new WaitForSeconds(.5f);
        }
        ASplode();
    }

    public void FixedUpdate()
    {
        if (blastZone.enabled) blastZone.transform.localScale = Vector3.Lerp(blastZone.transform.localScale, Vector3.one * blastRadius, 10 * Time.deltaTime);
    }

    public void ASplode() // okay yeah this reference is a lot worse
    {
        if (!frufru.isVisible()) { return; }
        if (sploded) { return; }
        sploded = true;
        StopAllCoroutines();

        TheBox.instance.flinchDelay = 0;
        boomParticles.Play();
        frufru.source.PlayOneShot(boom);
        CameraManager.instance.shake += .3f;

        frufru.SquarshMe(false, true);

        //RaycastHit2D[] victims = Physics2D.CircleCastAll(transform.position, blastRadius, Vector2.one * blastRadius, 0, LayerMask.NameToLayer("Froot"));
        List<Collider2D> victims = new List<Collider2D>();
        ContactFilter2D filter = new ContactFilter2D().NoFilter();
        blastZone.GetComponent<Collider2D>().OverlapCollider(filter, victims);

        foreach (Collider2D uhOh in victims)
        {
            if (uhOh.gameObject.GetComponent<Froot>())     //something something get
            {
                Froot victimFroot = uhOh.gameObject.GetComponent<Froot>();
                if (victimFroot.data.ID == 5 || victimFroot == frufru) return;
                victimFroot.SquarshMe(false, true); //I may be an asshole but atleast I'm not shaking your camera as bad as I could be
            }
        }
        blastZone.enabled = false;
        //frufru.SquarshMe(false, true);
        //StartCoroutine(frufru.Return(2f));
    }
}
