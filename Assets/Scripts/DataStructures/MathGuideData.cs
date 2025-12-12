using System.Collections.Generic;

[System.Serializable]
public class MathGuideData
{
    public string title;
    public string description;
    public string pathToSources; // Folder where images, videos etc. are stored // TODO implement this
    public List<Step> steps;
}


