using UnityEngine;

public class ClickLogic : MonoBehaviour
{
    public void AddScore() 
    {
        ClickData.instance.Score += ClickData.instance.ScoreIncrease;
    }
}
