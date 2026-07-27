using TMPro;
using UnityEngine;

public class ClickView : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI ScoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ScoreText.text = ClickData.instance.Score.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        ScoreText.text = ClickData.instance.Score.ToString();
    }
}
