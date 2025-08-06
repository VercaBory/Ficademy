using System;
using System.Collections.Generic;

[Serializable]
public class CourseProgress
{
    public string courseId;
    public Dictionary<string, ChapterProgress> chaptersProgress = new Dictionary<string, ChapterProgress>();
    public string lastActive;
    public int completedChapters = 0;
}

[Serializable]
public class ChapterProgress
{
    public bool completed = false;
    public Dictionary<string, LessonProgress> lessonsProgress = new Dictionary<string, LessonProgress>();
    public int completedLessons = 0;
    public int totalLessons = 0;

}

[Serializable]
public class LessonProgress
{
    public bool completed = false;
    public string lastVisited;
}