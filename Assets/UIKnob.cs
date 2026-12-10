using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class UIKnob : MonoBehaviour, ISelectHandler, IPointerEnterHandler, IPointerExitHandler
{
    RectTransform tran => GetComponent<RectTransform>();
    public bool hovered;

    public float realFill;

    public UnityEvent<int> valChanged;

    public void OnPointerEnter(PointerEventData eventData) { hovered = true; }
    public void OnPointerExit(PointerEventData eventData) { hovered = false; }
    public void OnSelect(BaseEventData eventData) { }

    void Start()
    {
        valChanged.Invoke(1);
    }

    void Update()
    {
        if (hovered)
        {
            //realFill += (Input.mouseScrollDelta.y * 9) * Time.unscaledDeltaTime;
            //realFill = Mathf.Clamp(realFill, -90f, 90f);

            if (Input.GetMouseButtonDown(0))
            {
                if (realFill == 90)
                {
                    realFill = 45;
                    GameManager.instance.chosenDifficulty = 2;
                    //valChanged.Invoke(3);
                }
                else if (realFill == 45)
                {
                    realFill = 135;
                    GameManager.instance.chosenDifficulty = 0;
                    //valChanged.Invoke(1);
                }
                else if (realFill == 135)
                {
                    realFill = 90;
                    GameManager.instance.chosenDifficulty = 1;
                    //valChanged.Invoke(2);
                }
                MusicManager.Play("toggleYesUI", MusicManager.MixerTarget.UI);
            }
        }
        else
        {
            
        }

        tran.localEulerAngles = Vector3.Lerp(tran.localEulerAngles, new Vector3(0, 0, realFill), Time.unscaledDeltaTime * 12);   
    }
}
