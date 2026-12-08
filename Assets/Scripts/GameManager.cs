using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    public CanvasGroup settingsMenu;
    public int rsDifficulty; //gs as in "Run Setting"

    public Animator transition;
    public Image loadStraw;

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

    IEnumerator SwitchScene(string scene)
    {
        transition.SetBool("Loading", true);

        var operation = SceneManager.LoadSceneAsync(scene);
        float loadingProgress = 0;

        while (!operation.isDone)
        {
            loadingProgress = operation.progress;

            loadStraw.fillAmount = loadingProgress;

            yield return null;
        }

        loadingProgress = 1;
        transition.SetBool("Loading", false);
    }
}
