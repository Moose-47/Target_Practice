using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HuD : MonoBehaviour
{
    public GameObject[] arrowIcons;

    public Slider powerSlider;
    public TMP_Text angleText;
    public TMP_Text scoreText;

    

    private PlayerController player;
    void Start()
    {
        GameManager.Instance.OnArrowsChanged.AddListener(UpdateArrowDisplay);
        UpdateArrowDisplay(GameManager.Instance.ArrowsRemaining);

        player = FindAnyObjectByType<PlayerController>();

        if (player != null)
        {
            if (powerSlider != null)
            {
                powerSlider.minValue = player.minPower;
                powerSlider.maxValue = player.maxPower;
            }
        }
    }

    private void Update()
    {
        powerSlider.value = player.power;

        if (angleText != null)
        {
            angleText.text = Mathf.Round(player.angle).ToString() + "°";
        }
        if (GameManager.Instance != null && scoreText != null)
        {
            scoreText.text = ("Score: " + GameManager.Instance.Score.ToString());
        }

        
    }

    private void UpdateArrowDisplay(int arrowsLeft)
    {
        for (int i = 0; i < arrowIcons.Length; i++)
        {
            arrowIcons[i].SetActive(i < arrowsLeft);
        }
    }
}
