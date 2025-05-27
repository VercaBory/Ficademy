using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public GameObject homePanel, coursesPanel, practicePanel, factSheetsPanel;

    void Start()
    {
        ShowTab(MainWindowLaunchContext.targetTab);
        //ShowTab(NavigationTab.Home);
    }

    public void ShowTab(NavigationTab tab)
    {
        homePanel.SetActive(tab == NavigationTab.Home);
        coursesPanel.SetActive(tab == NavigationTab.Courses);
        practicePanel.SetActive(tab == NavigationTab.Practice);
        factSheetsPanel.SetActive(tab == NavigationTab.FactSheets);
    }
}
