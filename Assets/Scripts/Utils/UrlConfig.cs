using System;
using UnityEngine;

public static class UrlConfig
{
    // Default fallback base URL
    private const string DefaultBase = "https://vercabory.github.io/Ficademy-content/";

    private static string _baseUrl;

    public static string BaseUrl
    {
        get
        {
            if (_baseUrl == null) _baseUrl = DetermineBaseUrl();
            return _baseUrl;
        }
    }

    private static string DetermineBaseUrl()
    {
        if (Application.isEditor)
        {
            return DefaultBase;
        }

        string abs = Application.absoluteURL ?? string.Empty;
        if (string.IsNullOrEmpty(abs)) return DefaultBase;

        // Extract query string (part after '?') and strip fragment
        int qIdx = abs.IndexOf('?');
        if (qIdx < 0) return DefaultBase;

        string qs = abs.Substring(qIdx + 1);
        int hashIdx = qs.IndexOf('#');
        if (hashIdx >= 0) qs = qs.Substring(0, hashIdx);

        // Parse query parameters
        string[] parts = qs.Split(new[] { '&' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var p in parts)
        {
            int eq = p.IndexOf('=');
            if (eq <= 0) continue;
            string key = Uri.UnescapeDataString(p.Substring(0, eq));
            if (!string.Equals(key, "content", StringComparison.OrdinalIgnoreCase)) continue;
            string val = Uri.UnescapeDataString(p.Substring(eq + 1));
            if (string.IsNullOrEmpty(val)) continue;

            // Ensure trailing slash
            if (!val.EndsWith("/")) val += "/";
            return val;
        }

        return DefaultBase;
    }
}
