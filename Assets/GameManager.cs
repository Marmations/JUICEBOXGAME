using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    public GameState state;

    public GameObject FrootHolder;
    public FrootPool pool;
    public Transform stage;

    public float squarshTime;
    public float squarshMaxTime;
    public float squarshRatio() { return squarshTime / squarshMaxTime; }

    float r_favor;
    public float favor
    {
        get { return r_favor; }

        set
        {
            var target = Mathf.Clamp(value, 0, 100);

            if (r_favor != target)
            {
                r_favor = target;
                FavorUpdated?.Invoke();
            }
        }
    }
    public float favorDrain = 2f;

    private List<int> quota = new List<int>();    //very original

    public AudioSource source => GetComponent<AudioSource>();
    public AudioClip[] squarshSFX;
    public AudioClip preSquarshSFX;

    UnityEvent FavorUpdated;

    void GenerateQuota()
    {
        quota.Clear();

        for(int i = 0; i < Random.Range(1, 4); i++)
        {
            quota.Add(0);
        }
        for (int i = 0; i < Random.Range(0, 2); i++)
        {
            quota.Add(1);
        }
    }

    bool VerifyQuota(List<int> result)
    {
        bool veriFlag = true;

        for (int i = 0; i < pool.flavors.Length; i++)
        {
            List<int> quotaThis = quota.FindAll(q => q == i);
            List<int> resultThis = result.FindAll(r => r == i);

            if (resultThis.Count < quotaThis.Count) veriFlag = false; //NNNNOPE!
        }
        return veriFlag;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        //DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        StartGame();
    }

    void StartGame()
    {
        Time.timeScale = 1;

        state = GameState.INTRO;
        StartCoroutine(spawnHolders());
        SpawnPegs();

        squarshTime = 20;
        squarshMaxTime = squarshTime;
        favor = 100;

        GenerateQuota();
        PlayerHUD.instance.PopulateQuotaList(quota); //display our quota!

        StartCoroutine(Intro());
    }

    void Update()
    {
        Vector2 playa = CameraManager.instance.cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y));

        RaycastHit2D hit = Physics2D.Raycast(playa, -Vector2.up, .1f);
        //if (hit) Debug.Log(hit.collider.gameObject.name);
    }

    void FixedUpdate()
    {
        if (state == GameState.PLAYING)
        {
            squarshTime -= Time.deltaTime * 1;
            if (squarshTime <= 0)
            {
                StartCoroutine(SQUARSH());
            }

            if (favor <= 0)
            {
                //die.
            }
            else
            {
                favor -= favorDrain * Time.deltaTime; 
            }
        }
    }

    private IEnumerator Intro()
    {
        yield return new WaitForSecondsRealtime(.4f);
        yield return new WaitForSecondsRealtime(.4f);
        yield return new WaitForSecondsRealtime(.4f);
        yield return new WaitForSecondsRealtime(.4f);

        state = GameState.PLAYING;
        yield break;
    }

    private IEnumerator SQUARSH()
    {
        Time.timeScale = 0;

        foreach (Froot thingy in TheBox.instance.batch)
        {
            source.PlayOneShot(preSquarshSFX);
            source.pitch += .1f;

            thingy.PreSquarshMe();
            yield return new WaitForSecondsRealtime(.069f);
        }

        List<int> recordedBatch = new List<int>();
        foreach (Froot fruity in TheBox.instance.batch) { recordedBatch.Add(fruity.data.ID); }     // converts all that nonsense into integers
        if (!VerifyQuota(recordedBatch))
        {
            favor -= recordedBatch.Count * 3;
        }
        else
        {
            favor += recordedBatch.Count * 3f;
        }

        foreach (Froot thingy in TheBox.instance.batch)
        {
            thingy.SquarshMe();
        }

        source.pitch = 1;
        if (TheBox.instance.batch.Count > 0) source.PlayOneShot(squarshSFX[Random.Range(0, squarshSFX.Length)]);

        Time.timeScale = 1;
        TheBox.instance.batch.Clear();

        squarshTime = squarshMaxTime - .2f;
        squarshMaxTime = squarshTime;

        GenerateQuota();
        PlayerHUD.instance.PopulateQuotaList(quota);
        //CameraManager.instance.shake = .3f;
    }

    private IEnumerator spawnHolders()
    {
        int bruh = 0;
        while (bruh < 10)
        {
            GameObject newHolder = Instantiate(FrootHolder);
            newHolder.transform.position = new Vector3(10, 2.5f, 0);
            bruh++;

            yield return new WaitForSeconds(1f);
        }
        yield break;
    }

    private void SpawnPegs()    //we're just gonna consider y-level 1 to be the "top" of the stage
    {
        float gapBetweenPegz = 1.735f;
        float gapBetweenLayers = 1f;

        for (int l = 0; l < 7; l++) // layers...
        {
            for (int r = 0; r < 15; r++) // ...and rows!
            {
                GameObject peg = pool.getPeg(stage);
                float shift = ((l % 2) == 0) ? 0 : gapBetweenPegz / 2;
                peg.transform.position = new Vector3(-7.4f + (gapBetweenPegz * r + shift), 1 - (l * gapBetweenLayers), 0);

                //peg.transform.position += new Vector3(Random.Range(.1f, -.1f), Random.Range(.1f, -.1f), 0);
                if (Random.Range(0f, 1f) > .5f) { pool.returnPeg(peg); } //right back atcha
            }
        }
    }

    public enum GameState
    {
        INTRO,
        PLAYING,
        DONE
    }
}
