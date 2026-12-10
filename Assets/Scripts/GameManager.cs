using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    public CanvasGroup settingsMenu;

    public RunDifficulty[] difficulties;
    public int chosenDifficulty;
    public RunDifficulty difficulty() { return difficulties[chosenDifficulty]; }

    public Animator transition;
    public Image loadStraw;

    public bool warningShown;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void ToggleSettings(bool on)
    {
        ToggleGroup(settingsMenu, on);
    }

    public void ToggleGroup(CanvasGroup groop, bool on)
    {
        groop.alpha = on ? 1 : 0;
        groop.blocksRaycasts = on;
        groop.interactable = on;
    }

    public void SceneSwitch(string scene) { StartCoroutine(SwitchScene(scene)); } //yeah, name them almost identically, what's the worse that can happen dipfuck

    IEnumerator SwitchScene(string scene)
    {
        transition.SetBool("Loading", true);
        loadStraw.fillAmount = 0;

        float hahaFuckYou = 0;
        while (hahaFuckYou < 1f) //needa give the transition animation time to pop up
        {
            hahaFuckYou += Time.unscaledDeltaTime;
            MusicManager.Instance.SetMuffle(Mathf.RoundToInt(Mathf.Lerp(22000, 0, hahaFuckYou)));

            yield return null;
        }

        yield return new WaitForSecondsRealtime(1.5f);

        MusicManager.StopMusic();

        var operation = SceneManager.LoadSceneAsync(scene);
        float loadingProgress = 0;

        while (!operation.isDone)
        {
            loadingProgress = operation.progress;
            loadStraw.fillAmount = loadingProgress;

            yield return null;
        }

        MusicManager.Instance.SetMuffle(22000);

        loadingProgress = 1;
        transition.SetBool("Loading", false);
    }
}
