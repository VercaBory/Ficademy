using UnityEngine;
using TMPro;
using System.Collections.Generic;

[ExecuteAlways] // Runs in edit mode too
public class ResizeParentToFitText : MonoBehaviour
{
    public TMP_Text textToFit;
    public List<GameObject> extraIcons;
    public RectTransform parentRect;
    public int padding = 15;
    public int separatorDist = 10;



    void Update()
    {
        if (textToFit == null || parentRect == null) return;

        int iconsWidth = 0;
        for (int i = 0; i < extraIcons.Count; i++)
        {
            if (extraIcons[i] != null)
            {
                RectTransform iconRect = extraIcons[i].GetComponent<RectTransform>();
                if (iconRect != null)
                {
                    iconsWidth += (int)iconRect.rect.width + separatorDist;
                }
            }
        }

        // Get the new size of the text
        Vector2 newSize = new Vector2(
            textToFit.preferredWidth + iconsWidth + 2 * padding + separatorDist,
            //textToFit.preferredHeight
            textToFit.rectTransform.rect.height
        );


        // Apply it to the parent's size
        parentRect.sizeDelta = new Vector2(
            newSize.x,
            newSize.y
        );
    }
}
