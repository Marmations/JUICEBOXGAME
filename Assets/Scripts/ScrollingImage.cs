using UnityEngine;
using UnityEngine.UI;

public class ScrollingImage : MonoBehaviour
{
    private RawImage image => GetComponent<RawImage>();
    public float x, y;
    public bool moveWhenFrozen;

    void Update()
    {
        if (moveWhenFrozen) image.uvRect = new Rect(image.uvRect.position + new Vector2(x, y) * Time.unscaledDeltaTime, image.uvRect.size);
        else image.uvRect = new Rect(image.uvRect.position + new Vector2(x, y) * Time.deltaTime, image.uvRect.size);
    }
}
