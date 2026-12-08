using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public CanvasGroup settingsMenu;

    public static GameManager instance { get; private set; }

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
        settingsMenu.alpha = on ? 1 : 0;
        settingsMenu.blocksRaycasts = on;
        settingsMenu.interactable = on;
    }
}
