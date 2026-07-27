using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class ShopLogic : MonoBehaviour
{
    public void AddScoreIncrease() 
    {
        if(ClickData.instance.Score < 10)
        {
            return;
        }
        ClickData.instance.ScoreIncrease += 1;
        ClickData.instance.Score -= 10;
    }
}
