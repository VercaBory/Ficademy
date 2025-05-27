using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum NavigationTab { Home, Courses, Practice, FactSheets }

public static class MainWindowLaunchContext
{
    public static NavigationTab targetTab = NavigationTab.Home;
}