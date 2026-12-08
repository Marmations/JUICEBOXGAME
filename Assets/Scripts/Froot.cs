using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Froot : MonoBehaviour
{
    public FrootData data;
    public SpriteRenderer head, hand1, hand2, face;
    public Rigidbody2D rb => GetComponent<Rigidbody2D>();
    public Collider2D col => GetComponent<Collider2D>();
    public AudioSource source => GetComponent<AudioSource>();
    public TrailRenderer trail => GetComponent<TrailRenderer>();
    public Transform visuals => transform.GetChild(0);
    public ParticleSystem squarshFarticles, boxedFarticles, grabFarticles, preSquarshFarticles, spoilFarticles;

    AudioClip[] grabSFX;
    public AudioClip doinkSFX, boxedSFX, spoilSFX;
    Sprite[] myFaces; //I definitely could've just had one sprite for all the faces and just use a shader to cycle thru them, but I'm on a fuckin' time constraint here man

    float wobbleBaby;
    List<Material> myParts = new List<Material>();

    private Coroutine flashCoroutine;

    public bool isVisible() { return visuals.gameObject.activeSelf; }

    public void Init(FrootData ourEntireIdentity)
    {
        data = ourEntireIdentity;

        //anim.runtimeAnimatorController = data.anims;
        head.sprite = data.headSprite;
        hand1.sprite = data.handSprite;
        hand2.sprite = data.handSprite;
        myFaces = data.faceSprites;
        trail.startColor = data.color;
        trail.endColor = data.color;

        grabSFX = data.grabSFX;

        if (transform.parent != null)
        {
            if (transform.parent.GetComponent<SpriteRenderer>()) transform.parent.GetComponent<SpriteRenderer>().sprite = data.stemSprite;
        }

        spoilFarticles.startColor = data.color;
        squarshFarticles.startColor = data.color;
        squarshFarticles.transform.GetChild(0).GetComponent<ParticleSystem>().startColor = data.color;

        //EXTRA STUFF not regarding the data : )
        trail.enabled = false;
        visuals.gameObject.SetActive(true);
        rb.simulated = true;
        gameObject.layer = 0;
        gameObject.SetActive(true);
        transform.eulerAngles = new Vector3(0, 0, 0);

        if (myParts.Count == 0)
        {
            myParts.Add(head.material);
            myParts.Add(hand1.material);
            myParts.Add(hand2.material);
            myParts.Add(face.material);
        }
        Flash(0);
    }

    public void SetFace(int whichOneDude)
    {
        face.sprite = myFaces[whichOneDude];
    }

    public void Boink()
    {
        rb.AddForce(new Vector2(Random.Range(-1f, 1f), 2f), ForceMode2D.Impulse);
        rb.angularVelocity = Random.Range(-8f, 8f);
        source.pitch = Random.Range(.95f, 1.05f);
        source.PlayOneShot(grabSFX[Random.Range(0, grabSFX.Length)]);

        SetFace(1);
        trail.enabled = true;
    }

    void FixedUpdate()
    {
        wobbleBaby += Time.unscaledDeltaTime * 2f;

        Vector3 wobbleHead = new Vector3(-Mathf.Sin(wobbleBaby) / 100, Mathf.Sin(wobbleBaby) / 100, 0);
        head.transform.localScale = Vector3.Lerp(head.transform.localScale + wobbleHead, Vector3.one, 4 * Time.deltaTime);
        face.transform.localPosition = new Vector3(Mathf.Sin(wobbleBaby * 1.2f) * .015f, Mathf.Sin(wobbleBaby) * .015f, 0);

        if (transform.position.y <= -11 && rb.simulated) { Spoil(); }
    }

    void Spoil()
    {
        RunManager.instance.favor -= 1.5f;
        //RunManager.instance.score -= 5;

        visuals.gameObject.SetActive(false);
        rb.simulated = false;
        transform.eulerAngles = new Vector3(0, 0, 0);

        spoilFarticles.Play();
        source.PlayOneShot(spoilSFX);
        StartCoroutine(Return(2f));
    }

    public void Bounce()
    {
        head.transform.localScale = new Vector3(1.25f, 1.25f, 1.25f);
        Flash(.2f);
    }

    public void Boxed()
    {
        Bounce();
        SetFace(0);
        boxedFarticles.Play();
        source.PlayOneShot(boxedSFX);
        trail.enabled = false;
    }

    public void Unboxed()
    {
        SetFace(1);
        trail.enabled = true;
    }

    public void PreSquarshMe()
    {
        Bounce();
        SetFace(1);
        preSquarshFarticles.Play();
    }

    public void SquarshMe()
    {
        squarshFarticles.Play();
        CameraManager.instance.shake += .1f;

        //transform.setParent(null);
        visuals.gameObject.SetActive(false);
        rb.simulated = false;
        gameObject.layer = 0;

        StartCoroutine(Return(2f));
    }

    IEnumerator Return(float wait)
    {
        trail.enabled = false;
        yield return new WaitForSeconds(.1f);
        transform.position += new Vector3(0, 999, 0); //lazy much?
        yield return new WaitForSeconds(wait);

        RunManager.instance.pool.returnFroot(gameObject);
        yield break;
    }

    void Pluck()
    {
        if (transform.parent)
        {
            if (transform.parent.GetComponent<FrootHolder>())
            {
                transform.parent.GetComponent<FrootHolder>().Pluck();

                transform.SetParent(null);
                col.isTrigger = false;
                rb.gravityScale = 1;
                grabFarticles.Play();
                Boink();
                Bounce();
            }
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Peg"))
        {
            source.pitch = Random.Range(.95f, 1.05f);
            source.PlayOneShot(doinkSFX);
        }
    }

    void OnMouseDrag()
    {
        Pluck();

        Vector2 playa = CameraManager.instance.cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y));

        Vector2 direction = playa - rb.position;
        Vector2 force = direction * 45;
        force -= rb.velocity * 5;
        rb.AddForce(force);
    }

    void OnMouseUp()
    {
        Boink();
        Bounce();
    }

    void Flash(float dur)
    {
        flashCoroutine = StartCoroutine(FlashC(dur));
    }

    IEnumerator FlashC(float dur)
    {
        float elapzed = 0;

        while (elapzed < dur)
        {
            elapzed += Time.deltaTime;
            float inf = Mathf.Lerp(1, 0, elapzed / dur);

            foreach (Material matty in myParts)
            {
                matty.SetFloat("_FlashStrength", inf);
            }
            yield return null;
        }

        foreach (Material matty in myParts)
        {
            matty.SetFloat("_FlashStrength", 0);
        }
    }
}
