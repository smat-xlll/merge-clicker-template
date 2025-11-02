using UnityEngine;
using System.IO;

public static class JsonUtils
{
    public static void SaveToJson<T>(T obj, string path)
    {
        string json = JsonUtility.ToJson(obj, true);
        File.WriteAllText(path, json);
        Debug.Log($"Saved JSON to {path}");
    }

    public static T LoadFromJson<T>(string path)
    {
        if (!File.Exists(path))
        {
            Debug.LogWarning($"JSON file not found: {path}");
            return default;
        }
        string json = File.ReadAllText(path);
        return JsonUtility.FromJson<T>(json);
    }
}

