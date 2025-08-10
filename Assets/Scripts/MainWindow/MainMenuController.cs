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
        coursesPanel.SetActive(tab == NavigationTab.Lectures);
        practicePanel.SetActive(tab == NavigationTab.Practice);
        factSheetsPanel.SetActive(tab == NavigationTab.FactSheets);
    }

    public NavigationTab GetCurrentTab()
    {
        if (homePanel.activeSelf) return NavigationTab.Home;
        if (coursesPanel.activeSelf) return NavigationTab.Lectures;
        if (practicePanel.activeSelf) return NavigationTab.Practice;
        if (factSheetsPanel.activeSelf) return NavigationTab.FactSheets;

        return NavigationTab.Home; // Default case
    }
}
