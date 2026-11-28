using UnityEngine;

public class FishIdentifier : MonoBehaviour
{
    [SerializeField] private FishData fishData;

    public FishData GetFishData()
    {
        return fishData;
    }
}
