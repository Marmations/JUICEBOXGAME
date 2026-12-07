using UnityEngine;

[CreateAssetMenu]
public class FrootData : ScriptableObject
{
    public int ID;
    public Color color = Color.white;
    public Sprite headSprite;
    public Sprite[] faceSprites;
    public Sprite handSprite;
    public Sprite stemSprite;

    public AudioClip[] grabSFX;
}