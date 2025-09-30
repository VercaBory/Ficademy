using UnityEngine;
using UnityEngine.UI;
using System.IO;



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
    public void ShowImage(ImageData imageData)
    {
        if (currentImagePanel == null)
        {
            Debug.LogWarning("No current image object set.");
            return;
        }

        var imageComponent = currentImagePanel.GetComponent<UnityEngine.UI.RawImage>();
        string imgPath = Path.Combine(Application.streamingAssetsPath, pathToSources + imageData.imageName);
        if (File.Exists(imgPath))
        {
            SetImage(imageComponent, imgPath, (float)imageData.height);
        }
        else
        {
            Debug.LogError("Image file not found: " + imgPath);
            return;
        }
    }


    void SetImage(RawImage imageComponent, string imgPath, float newHeight = -1f)
    {
        // Get max size from the image place holder
        RectTransform rt = imageComponent.GetComponent<RectTransform>();
        float maxHeight = rt.rect.height;
        float maxWidth = rt.rect.width;

        // Load image
        Debug.Log("Image file found: " + imgPath);
        byte[] imgData = File.ReadAllBytes(imgPath);
        Texture2D tex = new Texture2D(2, 2); // Create texture for the image
        tex.LoadImage(imgData);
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

        // // Only shrink if image is larger than the display area
        // if (displayWidth > maxWidth || displayHeight > maxHeight)
        // {
        //     float widthRatio = maxWidth / displayWidth;
        //     float heightRatio = maxHeight / displayHeight;
        //     float scale = Mathf.Min(widthRatio, heightRatio);
        //     displayWidth = displayWidth * scale;
        //     displayHeight = displayHeight * scale;
        // }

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
