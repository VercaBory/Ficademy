using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class CourseDropdown : MonoBehaviour
{
    public TMP_Dropdown dropdown;
    private List<string> courseIds = new List<string>();

    void Start()
    {
        // Example: Load courses from somewhere // TODO loadovat z index.json
        // List<(string id, string name)> courses = new List<(string, string)>
        // {
        //     ("math101", "Mathematics 101"),
        //     ("phys202", "Physics 202"),
        //     ("cs303", "Computer Science 303")
        // };

        var courses = CourseManager.Instance.AllCourses();
        PopulateDropdown(courses);
        // maybe add this? CourseManager.Instance.OnCoursesLoaded += PopulateDropdown;
        dropdown.onValueChanged.AddListener(OnCourseSelected);
    }


    private void PopulateDropdown(Dictionary<string, CourseIndex> courses)
    {
        dropdown.ClearOptions();
        List<string> names = new List<string>();
        courseIds.Clear();

        foreach (var course in courses)
        {
            names.Add(course.Value.name);
            courseIds.Add(course.Value.id);
            //Debug.Log("Populating with course: " + course.Value.id + " " + course.Key);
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

    void OnCourseSelected(int index)
    {
        string selectedId = courseIds[index];
        string selectedName = dropdown.options[index].text;

        CourseManager.Instance.SetActiveCourse(selectedId);
        Logger.LogCourseChanged(selectedId, selectedName);
    }
}
