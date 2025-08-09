
[System.Serializable]
public class Step
{
    //public string type; // NOT USED
    public string speaker;
    public string message; // TODO jak vyresit, ze multiple choice question ma message uz v sobe? 
    public ContentType contentType = ContentType.OnlyText; // NOTE: not every content is allowed here
    public Interaction interaction = Interaction.Continue;
    public FactType factType = FactType.NotToSave;


    // Optional data for different content types and interactions
    public MultipleChoice multipleChoice; // Data for Interaction.MultipleChoice (many activities work with this)
    public Pair[] pairs; // Data for ContentType.Pairing with Interaction.Pairing
    public Flashcard[] flashcards; // Data for ContentType.Flashcards with Interaction.Flashcards
    public GeometrySceneData geometry; // Data for ContentType.Geometry (multiple options of interactions here)
    public TransformationData transformation; // Data for ContentType.Transformation (multiple options of interactions here)
    public TableData table; // Data for ContentType.Table (multiple options of interactions here)
    public ImageData imageData; // Data for ContentType.Image
    public string latexDef; // Data for ContentType.MathExpression (used in Geometry and Transformation)
}