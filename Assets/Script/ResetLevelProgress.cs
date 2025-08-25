using UnityEngine;

public class ResetLevelProgress : MonoBehaviour
{
    public void ResetLevelOnlyProgress()
    {
        string[] keysToDelete = new string[]
        {
            // Level 1
            "lv1Mins", "lv1Secs", "lv1Time", "lv1Coin",
            "lv1hMins", "lv1hSecs", "lv1hTime", "lv1hCoin",

            // Level 2
            "lv2Mins", "lv2Secs", "lv2Time", "lv2Coin",
            "lv2hMins", "lv2hSecs", "lv2hTime", "lv2hCoin",

            // Level 3
            "lv3Mins", "lv3Secs", "lv3Time", "lv3Coin",
            "lv3hMins", "lv3hSecs", "lv3hTime", "lv3hCoin",

            // Level 4
            "lv4Mins", "lv4Secs", "lv4Time", "lv4Coin",
            "lv4hMins", "lv4hSecs", "lv4hTime", "lv4hCoin",

            // Level 5
            "lv5Mins", "lv5Secs", "lv5Time", "lv5Coin",
            "lv5hMins", "lv5hSecs", "lv5hTime", "lv5hCoin",
        };

        foreach (string key in keysToDelete)
        {
            if (PlayerPrefs.HasKey(key))
            {
                PlayerPrefs.DeleteKey(key);
                Debug.Log($"Deleted£º{key}");
            }
        }

        PlayerPrefs.Save();
        Debug.Log("All data are reseted");
    }
}
