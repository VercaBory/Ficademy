
[System.Serializable]
public class Step
{
    //public string type; // NOT USED
    public Speaker speaker = Speaker.Teacher; // Speaker of the message, used for UI icons
    public string message;
    public ContentType contentType = ContentType.OnlyText; // NOTE: not every content is allowed here
    public Interaction interaction = Interaction.Continue;
    public bool saveFact = false; // Whether to enable saving a fact from this step

    // Optional data for different content types and interactions
    public MultipleChoice multipleChoice; // Data for Interaction.MultipleChoice (many activities work with this)
    public Pair[] pairs; // Data for ContentType.Pairing with Interaction.Pairing
    public Flashcard[] flashcards; // Data for ContentType.Flashcards with Interaction.Flashcards
    public GeometrySceneData geometry; // Data for ContentType.Geometry (multiple options of interactions here)
    public TransformationData transformation; // Data for ContentType.Transformation (multiple options of interactions here)
    public TableData table; // Data for ContentType.Table (multiple options of interactions here)
    public ImageData imageData; // Data for ContentType.Image
    public string latexDef; // Data for ContentType.Latex (used in Geometry and Transformation)
    public FactEntry factData = new FactEntry(); // Data for saveFact == true
}