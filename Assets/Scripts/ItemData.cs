using UnityEngine;

[CreateAssetMenu]
public class ItemData : ScriptableObject
{
    public string ID;
    public string displayName;
    [TextArea] public string desc;
    public Sprite icon;
    public float cooldown;
    public bool stackable;
}