using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Collections;




public class ImageManager : MonoBehaviour
{
    private GameObject currentImagePanel;
    private string pathToSources;

    // Sets the current image GameObject
    public void SetupImagePanel(GameObject imageObject, string pathToSources)
    {
        currentImagePanel = imageObject;
        this.pathToSources = pathToSources;
    }

    // Set new image
    public void ShowImage(ImageData imageData, System.Action onLoaded = null)
    {
        if (currentImagePanel == null)
        {
            Debug.LogWarning("No current image object set.");
            return;
        }

        var imageComponent = currentImagePanel.GetComponent<UnityEngine.UI.RawImage>();
        imageComponent.color = new Color(1f, 1f, 1f, 0f); // hide until texture is ready
        string relative = pathToSources.Replace("\\", "/").TrimEnd('/') + "/" + imageData.imageName;
        StartCoroutine(LoadAndSetImage(relative, imageComponent, (float)imageData.height, onLoaded));
    }

    private IEnumerator LoadAndSetImage(string relativePath, RawImage imageComponent, float newHeight, System.Action onLoaded = null)
    {
        bool finished = false;
        Texture2D tex = null;
        yield return ContentLoader.FetchTexture(relativePath, (t) => { tex = t; finished = true; }, (err) => { Debug.LogError(err); finished = true; });
        while (!finished) yield return null;

        if (tex == null)
        {
            Debug.LogError("Failed to load texture: " + relativePath);
            yield break;
        }

        SetImage(imageComponent, tex, newHeight);
        imageComponent.color = Color.white; // reveal now that texture is set
        onLoaded?.Invoke();
    }


    void SetImage(RawImage imageComponent, Texture2D tex, float newHeight = -1f)
    {
        // Get max size from the image place holder
        RectTransform rt = imageComponent.GetComponent<RectTransform>();
        float maxHeight = rt.rect.height;
        float maxWidth = rt.rect.width;

        // Load image
        Debug.Log("Image texture loaded");
        imageComponent.texture = tex;

        // Compute aspect ratio
        float aspect = (float)tex.width / tex.height;

        // Set initial display size to original image size
        float displayWidth = tex.width;
        float displayHeight = tex.height;

        // Set height to newHeight and adjust width to maintain aspect ratio
        if (newHeight != -1f)
        {
            displayHeight = newHeight;
            displayWidth = newHeight * aspect;
        }

        Debug.Log($"Setting image size: {displayWidth}x{displayHeight}");

        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, displayWidth);
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, displayHeight);

        // Set height of the parent panel to match the image height
        RectTransform parentRect = currentImagePanel.transform.parent.GetComponent<RectTransform>();
        if (parentRect != null)
        {
            float parentHeight = displayHeight + 20f; // Add some padding
            parentRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, parentHeight);
        }
        else
        {
            Debug.LogWarning("Parent RectTransform not found for current activity panel.");
        }
    }
}
