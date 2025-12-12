using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NavigationHandler : MonoBehaviour // TODO rename this class 
{
    public void NavigateTo(NavigationTab tabName)
    {
        if (SceneManager.GetActiveScene().name != "MainWindow")
        {
            MainWindowLaunchContext.targetTab = tabName;
            SceneManager.LoadScene("MainWindow");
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

    public void GoToLectures()
    {
        Logger.LogLectureTabClicked();
        MainWindowLaunchContext.targetTab = NavigationTab.Lectures;
        NavigateTo(NavigationTab.Lectures);
    }

    public void GoToHome()
    {
        Logger.LogHomeTabClicked();
        MainWindowLaunchContext.targetTab = NavigationTab.Home;
        NavigateTo(NavigationTab.Home);

    }

    public void GoToPractice()
    {
        Logger.LogPracticeTabClicked();
        MainWindowLaunchContext.targetTab = NavigationTab.Practice;
        NavigateTo(NavigationTab.Practice);
    }

    public void GoToFactSheets()
    {
        Logger.LogFactSheetTabClicked();
        MainWindowLaunchContext.targetTab = NavigationTab.FactSheets;
        NavigateTo(NavigationTab.FactSheets);
    }

    // TODO GoToSettings
}
