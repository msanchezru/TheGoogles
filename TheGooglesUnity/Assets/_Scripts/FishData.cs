using UnityEngine;

[CreateAssetMenu(fileName = "FishData", menuName = "Scriptable Objects/FishData")]
public class FishData : ScriptableObject
{
    [SerializeField] public string fishName;
    [SerializeField] public string fishDescription;
}
