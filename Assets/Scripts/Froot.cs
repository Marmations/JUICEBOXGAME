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
    public Joint2D joint => GetComponent<Joint2D>();
    public Flasher flasher => GetComponent<Flasher>();
    public BombegranateGenes bomb => GetComponent<BombegranateGenes>();
    public Transform visuals => transform.GetChild(0);
    public ParticleSystem squarshFarticles, boxedFarticles, grabFarticles, preSquarshFarticles, spoilFarticles;
    public LineRenderer traject;
    public bool splashZoned;

    AudioClip[] grabSFX;
    public AudioClip doinkSFX, boxedSFX, spoilSFX;
    Sprite[] myFaces; //I definitely could've just had one sprite for all the faces and just use a shader to cycle thru them, but I'm on a fuckin' time constraint here man

    float wobbleBaby;

    private Coroutine flashCoroutine;

    float spoilImmunityTime;
    bool spoilImmunityTriggered;

    public bool isVisible() { return visuals.gameObject.activeSelf; }
    public bool isStemmed()
    {
        if (transform.parent)
        {
            if (transform.parent.GetComponent<FrootHolder>() || transform.parent.GetComponent<Ratshot>())
            {
                return true;
            }
        }
        return false;
    }
    public void Flash(float dur, Color col = default(Color)) { flasher.Flash(dur, col); }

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
            if (transform.parent.GetComponent<SpriteRenderer>() && transform.parent.GetComponent<FrootHolder>()) transform.parent.GetComponent<SpriteRenderer>().sprite = data.stemSprite;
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
        joint.enabled = false;
        bomb.Reset();

        if (flasher.parts.Count == 0)
        {
            flasher.parts.Add(head.material);
            flasher.parts.Add(hand1.material);
            flasher.parts.Add(hand2.material);
            flasher.parts.Add(face.material);
            flasher.parts.Add(bomb.blastZone.material);
        }

        SetFace(0);

        spoilImmunityTriggered = false;
        spoilImmunityTime = 0;
    }

    public void SetFace(int whichOneDude)
    {
        face.sprite = myFaces[whichOneDude];
    }

    public void RandomLaunch()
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
        spoilImmunityTime -= Time.deltaTime;
        
        wobbleBaby += Time.unscaledDeltaTime * ((data.ID == 5) ? 32f : 2f); //if we're a bomb, we're gonna be wigglin' like crazy

        Vector3 wobbleHead = new Vector3(-Mathf.Sin(wobbleBaby) / 100, Mathf.Sin(wobbleBaby) / 100, 0);
        head.transform.localScale = Vector3.Lerp(head.transform.localScale + wobbleHead, Vector3.one, 4 * Time.deltaTime);
        face.transform.localPosition = new Vector3(Mathf.Sin(wobbleBaby * 1.2f) * .015f, Mathf.Sin(wobbleBaby) * .015f, 0);

        if (transform.position.y <= -11 && rb.simulated && spoilImmunityTime <= 0) { Spoil(); }
        traject.startColor = Color.Lerp(traject.startColor, splashZoned ? Color.white : Color.clear, 15 * Time.deltaTime);
        traject.endColor = Color.Lerp(traject.endColor, splashZoned ? Color.white : Color.clear, 15 * Time.deltaTime);
    }

    public void Shoot(Vector2 spot)
    {
        Pluck();
        Flash(0.4f);
        rb.AddForce((rb.position - spot).normalized * 8, ForceMode2D.Impulse);
    }

    void Spoil()
    {
        if (RunManager.instance.passivesNAMES().Contains("CHANCE") && !spoilImmunityTriggered) 
        {
            spoilImmunityTriggered = true;
            spoilImmunityTime = .5f;
            rb.velocity = Vector2.zero;
            rb.AddForce(Vector2.up * 9, ForceMode2D.Impulse);

            return;
        }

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
    }

    public void Boxed()
    {
        Bounce();
        SetFace(0);
        boxedFarticles.Play();
        source.PlayOneShot(boxedSFX);
        trail.enabled = false;
        Flash(0.6f);
    }

    public void Unboxed()
    {
        SetFace(1);
        trail.enabled = true;
    }

    public void PreSquarshMe()
    {
        Bounce();
        Flash(0.1f);
        preSquarshFarticles.Play();
    }

    public void SquarshMe(bool shake = true, bool removeFromBatch = false)
    {
        if (!isVisible()) return;
        if (data.ID == 5) bomb.ASplode();
        squarshFarticles.Play();
        if (shake) CameraManager.instance.shake += .1f;

        transform.SetParent(null);
        if (removeFromBatch) TheBox.instance.RemoveFromBatch(this);
        visuals.gameObject.SetActive(false);
        rb.simulated = false;
        gameObject.layer = 0;

        StartCoroutine(Return(2f));
    }

    public IEnumerator Return(float wait)
    {
        trail.enabled = false;
        visuals.gameObject.SetActive(false);

        yield return new WaitForSeconds(.1f);
        transform.position += new Vector3(0, 999, 0); //lazy much?
        yield return new WaitForSeconds(wait);

        RunManager.instance.pool.returnFroot(gameObject);
        yield break;
    }

    void Pluck()
    {
        if (!isStemmed()) return;

        if (transform.parent.GetComponent<FrootHolder>()) transform.parent.GetComponent<FrootHolder>().Pluck();

        transform.SetParent(null);
        col.isTrigger = false;
        rb.gravityScale = 1;
        grabFarticles.Play();
        RandomLaunch();
        Bounce();

        if (data.ID == 5) { bomb.BringTheBoom(); }   //bomb check babyyy
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Peg"))
        {
            source.pitch = Random.Range(.95f, 1.05f);
            source.PlayOneShot(doinkSFX);
        }

        if (col.gameObject.layer == LayerMask.NameToLayer("Boxed"))
        {
            if (TheBox.instance.batch.Contains(this)) return;
            TheBox.instance.AddToBatch(this);
            joint.connectedBody = col.gameObject.GetComponent<Rigidbody2D>();
            joint.enabled = true;
        }
    }

    public void UpdateTrajectoryLine(Vector3 origin, bool windowsG)
    {
        traject.SetPosition(0, transform.localPosition);
        //traject.SetPosition(1, Vector3.ClampMagnitude(((transform.position - origin) + transform.position), 2));
        //traject.SetPosition(1, transform.localPosition - origin) + transform.position));

        //traject.SetPosition(0, transform.localPosition + transform.position);
        traject.SetPosition(1, (transform.position - origin));

        //splashZoned = windowsG;
    }
}
