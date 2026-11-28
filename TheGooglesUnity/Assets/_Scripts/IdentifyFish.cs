using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IdentifyFish : MonoBehaviour
{
    [SerializeField] private RawImage _crosshair;
    [SerializeField] private FishData _currentFishData;
    [SerializeField] private GameObject _informationPanels;
    [SerializeField] private TextMeshProUGUI _fishNameText;
    [SerializeField] private TextMeshProUGUI _fishDescriptionText;

    private float _timeToCheck = 0.2f;
    private float _timer;
    private float _lastFishSeenTime;

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= _timeToCheck)
        {
            FishInSight();
            _timer = 0f;
        }
    }

    private void FishInSight()
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            Debug.Log("Hit: " + hit.collider.name);
            FishIdentifier fishIdentifier = hit.collider.GetComponent<FishIdentifier>();
            if (fishIdentifier != null)
            {
                _lastFishSeenTime = Time.time;
                _crosshair.color = new Color(0.149f, 0.588f, 0.753f); //2696C0
                _informationPanels.SetActive(true);

                FishData fishData = fishIdentifier.GetFishData();
                if (_currentFishData != fishData)
                {
                    _currentFishData = fishData;
                    ChangeInformationPanel(_currentFishData);
                }
                return;
            }
        }
        Debug.Log("No fish in sight");
        _crosshair.color = new Color(0.094f, 0.243f, 0.475f); //183E79

        if (_currentFishData != null && Time.time - _lastFishSeenTime > 5f)
        {
            DeactivateText();
        }
    }

    private void ChangeInformationPanel(FishData fishData)
    {
        _fishNameText.text = fishData.fishName;
        _fishDescriptionText.text = fishData.fishDescription;
    }

    private void DeactivateText()
    {
        _fishNameText.text = "";
        _fishDescriptionText.text = "";
        _informationPanels.SetActive(false);
        _currentFishData = null;
    }
}
