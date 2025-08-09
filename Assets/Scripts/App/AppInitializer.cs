using System.Globalization;
using System.Threading;
using UnityEngine;

public class AppInitializer : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        // Set both thread and UI culture to InvariantCulture (same as en-US)
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;

        Debug.Log("Culture forced to Invariant (en-US)");
    }
}
