using System;
using System.Collections.Generic;

[Serializable]
public class CourseProgress
{
    public string courseId;
    public Dictionary<string, ChapterProgress> chaptersProgress = new Dictionary<string, ChapterProgress>();
    //nice to have: public string lastActive;
    //nice to have: public int completedChapters = 0;
}

[Serializable]
public class ChapterProgress
{
    public bool completed = false;
    public Dictionary<string, ExerciseProgress> lessonsProgress = new Dictionary<string, ExerciseProgress>();
    public Dictionary<string, ExerciseProgress> practiceProgress = new Dictionary<string, ExerciseProgress>();
    public int completedLessons = 0;
    public int totalLessons = 0;

}

[Serializable]
public class ExerciseProgress
{
    public bool completed = false;
    public string lastVisited;
}