using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public static class ContentLoader
{
    // Base URL for course content (hardcoded for now)
    public const string BaseUrl = "https://vercabory.github.io/Ficademy-content";

    // Fetch JSON text from remote path relative to BaseUrl
    public static IEnumerator FetchJson(string relativePath, Action<string> onSuccess, Action<string> onError = null)
    {
        string courseUrl = CombineUrl(BaseUrl, "Courses");
        string url = CombineUrl(courseUrl, relativePath);
        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {
            yield return www.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            if (www.result != UnityWebRequest.Result.Success)
#else
            if (www.isNetworkError || www.isHttpError)
#endif
            {
                string msg = $"Failed to fetch JSON from {url}: {www.error} (code {www.responseCode})";
                Debug.LogWarning(msg);
                onError?.Invoke(msg);
            }
            else
            {
                Debug.Log("Fetched JSON: " + url);
                onSuccess?.Invoke(www.downloadHandler.text);
            }
        }
    }

    // Fetch Texture from remote path relative to BaseUrl
    public static IEnumerator FetchTexture(string relativePath, Action<Texture2D> onSuccess, Action<string> onError = null)
    {
        string url = CombineUrl(BaseUrl, relativePath);
        using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(url))
        {
            yield return www.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            if (www.result != UnityWebRequest.Result.Success)
#else
            if (www.isNetworkError || www.isHttpError)
#endif
            {
                string msg = $"Failed to fetch texture from {url}: {www.error} (code {www.responseCode})";
                Debug.LogWarning(msg);
                onError?.Invoke(msg);
            }
            else
            {
                Texture2D tex = DownloadHandlerTexture.GetContent(www);
                Debug.Log("Fetched texture: " + url);
                onSuccess?.Invoke(tex);
            }
        }
    }

    private static string CombineUrl(string baseUrl, string relative)
    {
        if (string.IsNullOrEmpty(relative)) return baseUrl;
        string r = relative.Replace("\\", "/");
        if (r.StartsWith("/")) r = r.Substring(1);
        if (baseUrl.EndsWith("/")) return baseUrl + r;
        return baseUrl + "/" + r;
    }
}
