using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public enum BtnType
{
	Normal,
	Return
}

public class UIButton : MonoBehaviour, ISelectHandler, IPointerEnterHandler
{
	private Button btn;
	private Toggle tog;
	private TMP_InputField fie;
	public BtnType type;

	private void Awake()
	{
		if (TryGetComponent(out btn))
		{
			btn.onClick.AddListener(() => MusicManager.Play(type.ToString().ToLower() + "UI", MusicManager.MixerTarget.UI));
		}
		if (TryGetComponent(out tog))
		{
			tog.onValueChanged.AddListener((WHICHIS) => MusicManager.Play(WHICHIS ? "toggleYesUI" : "toggleNoUI", MusicManager.MixerTarget.UI));
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (fie && fie.interactable) MusicManager.Play("click", MusicManager.MixerTarget.UI);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!btn || btn.interactable) MusicManager.Play("hover", MusicManager.MixerTarget.UI);
	}

	public void OnSelect(BaseEventData eventData)
	{
		if (eventData is PointerEventData) return;

		if (!btn || btn.interactable) MusicManager.Play("hover", MusicManager.MixerTarget.UI);
	}
}
