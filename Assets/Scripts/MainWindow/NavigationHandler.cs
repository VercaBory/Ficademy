using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NavigationHandler : MonoBehaviour // TODO rename this class 
{
    public void NavigateTo(NavigationTab tabName)
    {
        if (SceneManager.GetActiveScene().name != "CourseScene")
        {
            MainWindowLaunchContext.targetTab = tabName;
            SceneManager.LoadScene("CourseScene");
        }
        else
        {
            // Already in MainWindow, just switch tab
            var manager = FindObjectOfType<MainMenuController>();
            if (manager != null)
            {
                manager.ShowTab(tabName);
            }
        }
    }

    public void GoToCourses()
    {
        MainWindowLaunchContext.targetTab = NavigationTab.Courses;
        NavigateTo(NavigationTab.Courses);
    }

    public void GoToHome()
    {
        MainWindowLaunchContext.targetTab = NavigationTab.Home;
        NavigateTo(NavigationTab.Home);

    }

    public void GoToPractice()
    {
        MainWindowLaunchContext.targetTab = NavigationTab.Practice;
        NavigateTo(NavigationTab.Practice);
    }

    public void GoToFactSheets()
    {
        MainWindowLaunchContext.targetTab = NavigationTab.FactSheets;
        NavigateTo(NavigationTab.FactSheets);
    }

    // TODO GoToSettings
}
