using UnityEngine;

public class ClickData : MonoBehaviour
{
    public static ClickData instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }else
        {
            Destroy(this.transform.gameObject);
        }
    }
    //クリッカーに必要な変数
    public int Score = 0;
    public int ScoreIncrease = 1;
}
