using UnityEngine;

[CreateAssetMenu]
public class RunDifficulty : ScriptableObject
{
    public int ID;
    public float quotaTimeMult = 1;
    public float bombChance = .2f;
    public float bombBlastRadius = 4f;
    public float favorDrain = 1f;
}