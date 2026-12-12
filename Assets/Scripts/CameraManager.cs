using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager instance { get; private set; }

    public Camera cam => GetComponent<Camera>();
    public float goal = 0;
    public float shake = 0;
    float vel;

    public UnityEngine.Rendering.Volume panicVolume;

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

    void Update()
    {
        if ((RunManager.instance?.state == RunManager.GameState.PLAYING) && (Time.timeScale != 0)) goal += Input.mouseScrollDelta.y;
        panicVolume.weight = Mathf.Lerp(1, 0, RunManager.instance.favor / 100);
    }

    void FixedUpdate()
    {
        shake = Mathf.Lerp(shake, 0, 5 * Time.deltaTime);
        //if (Mathf.Abs(shake) < .1f) shake = 0;
        shake *= PlayerPrefs.GetInt("ScreenShake", 1);

        Vector3 vectorShake = new Vector3(Random.Range(shake, -shake), Random.Range(shake, -shake), Random.Range(shake, -shake));

        goal = Mathf.Clamp(goal, -6, 1);
        transform.position = Vector3.Lerp(transform.position, new Vector3(0, goal, -10), 5 * Time.deltaTime) + vectorShake;

        cam.orthographicSize = 5 - (shake * 2.5f);  //annoying little camera zoom 
    }

    public Vector2 GetMouse(Vector2 limitsX = default(Vector2), Vector2 limitsY = default(Vector2))
    {
        if (limitsX == default(Vector2)) limitsX = new Vector2(float.NegativeInfinity, float.PositiveInfinity);
        if (limitsY == default(Vector2)) limitsY = new Vector2(float.NegativeInfinity, float.PositiveInfinity);
        Vector2 playa = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y));

        Vector2 faux = new Vector2(
            Mathf.Clamp(playa.x, limitsX.x, limitsX.y),
            Mathf.Clamp(playa.y, limitsY.x, limitsY.y));
        return playa;
    }

    public Vector2 GetMouseLimited()
    {
        Vector2 playa = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y));
        Vector2 faux = new Vector2(Mathf.Clamp(playa.x, -7.4f, 7.4f), Mathf.Clamp(playa.y, -11f, 4.7f));
        return faux;
    }
}
