using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class JsonHelper
{
    public static List<T> FromJson<T>(string json)
    {
        Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(WrapArray(json));
        return new List<T>(wrapper.Items);
    }

    [System.Serializable]
    private class Wrapper<T>
    {
        public T[] Items;
    }

    private static string WrapArray(string json)
    {
        return "{\"Items\":" + json + "}";
    }
}
