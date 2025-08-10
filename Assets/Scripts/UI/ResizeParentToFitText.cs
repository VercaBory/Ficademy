using UnityEngine;
using TMPro;

[ExecuteAlways] // Runs in edit mode too
public class ResizeParentToFitText : MonoBehaviour
{
    public TMP_Text textToFit;
    public GameObject arrowIcon;
    public RectTransform parentRect;
    private int padding = 15;
    private int separatorDist = 10;



    void Update()
    {
        if (textToFit == null || parentRect == null) return;

        // Get the new size of the text
        Vector2 newSize = new Vector2(
            textToFit.rectTransform.rect.width + arrowIcon.GetComponent<RectTransform>().rect.width + 2 * padding + separatorDist,
            textToFit.rectTransform.rect.height
        );


        // Apply it to the parent's size
        parentRect.sizeDelta = new Vector2(
            newSize.x,
            newSize.y
        );
    }
}
