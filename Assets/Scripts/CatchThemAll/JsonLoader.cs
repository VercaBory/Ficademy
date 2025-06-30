using UnityEngine;
using System.IO;

public static class JsonLoader
{
    public static CatchThemAllData.StepsWrapper LoadGameData(string fileName)
    {
        string path = Path.Combine(Application.streamingAssetsPath, fileName);
        if (!File.Exists(path))
        {
            Debug.LogError("Game data file not found at: " + path);
            return null;
        }

        string json = File.ReadAllText(path);
        return JsonUtility.FromJson<CatchThemAllData.StepsWrapper>(json);
    }
}
