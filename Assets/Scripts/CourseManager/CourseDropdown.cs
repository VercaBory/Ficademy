using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class CourseDropdown : MonoBehaviour
{
    public TMP_Dropdown dropdown;
    private List<string> courseIds = new List<string>();

    // Populate dropdown with available courses on startup
    void Start()
    {
        if (CourseManager.Instance == null)
        {
            Debug.LogError("CourseManager instance not found for CourseDropdown.");
            return;
        }

        var courses = CourseManager.Instance.AllCourses();
        if (courses == null || courses.Count == 0)
        {
            // Courses not yet loaded; subscribe to event
            CourseManager.Instance.OnCoursesLoaded += OnCoursesLoadedHandler;
        }
        else
        {
            PopulateDropdown(courses);
        }

        dropdown.onValueChanged.AddListener(OnCourseSelected);
    }

    private void OnCoursesLoadedHandler()
    {
        CourseManager.Instance.OnCoursesLoaded -= OnCoursesLoadedHandler;
        var courses = CourseManager.Instance.AllCourses();
        PopulateDropdown(courses);
    }


    // Fill dropdown options from loaded courses
    private void PopulateDropdown(Dictionary<string, CourseMetaData> courses)
    {
        dropdown.ClearOptions();
        List<string> names = new List<string>();
        courseIds.Clear();

        foreach (var course in courses)
        {
            names.Add(course.Value.name);
            courseIds.Add(course.Value.id);
        }

        dropdown.AddOptions(names);

        // Set the current active course to the dropdown
        if (CourseManager.Instance.GetActiveCourseId() != null)
        {
            int index = courseIds.IndexOf(CourseManager.Instance.GetActiveCourseId());
            if (index >= 0)
            {
                dropdown.value = index;
                dropdown.RefreshShownValue();
            }
            else
            {
                Debug.LogWarning("Active course ID not found in dropdown options: " + CourseManager.Instance.GetActiveCourseId());
            }
        }
        else
        {
            Debug.LogWarning("No active course ID set in CourseManager.");
        }
    }

    // Handle course selection from dropdown
    void OnCourseSelected(int index)
    {
        string selectedId = courseIds[index];
        string selectedName = dropdown.options[index].text;

        CourseManager.Instance.SetActiveCourse(selectedId);
        Logger.LogCourseChanged(selectedId, selectedName);
    }
}
