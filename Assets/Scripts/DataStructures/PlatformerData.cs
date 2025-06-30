using System.Collections.Generic;

public class PlatformerData
{
    [System.Serializable]
    public class QuestionListWrapper // TODO maybe refactor this to have same structure as MathGuideData.Step
    {
        public List<MultipleChoiceQuestion> questions;
    }
}
