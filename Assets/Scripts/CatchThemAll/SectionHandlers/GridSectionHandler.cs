using UnityEngine;
using System.Collections.Generic;
using System.IO;
using UnityEngine.UI;
using TMPro;
using System.Numerics;

// TODO maybe refactor this to use GeometryDataModel and to be reusable in other games

public static class GridSectionHandler
{
    private static GameObject lastGeneratedCurve;

    public static void Handle(CatchThemAllData.Step step, CatchThemAllManager manager)
    {

        // Generate teacher message
        Transform teacherMessage = manager.GridSection.transform.Find("TeacherMessage");
        teacherMessage.GetComponentInChildren<TMP_Text>().text = step.text;
        // TODO handle other speakers


        //awaitingResponse = true;

        switch (step.interaction)
        {
            case "multiple_choice":
                manager.continueButton.SetActive(false);
                manager.optionsPanel.SetActive(true);
                InstantiateMultipleChoice(step, manager);
                break;
            case "continue":
                manager.continueButton.SetActive(true);
                // if continue button has functionality from CatchThemAllManager, then here we can just set it to active
                break;
            case "launch":
                manager.continueButton.SetActive(false);
                manager.launchRocketButton.SetActive(true);
                HandleLaunch(step, manager);
                break;
            default:
                Debug.LogWarning("Unknown type of interaction");
                break;

        }


        /*ConfirmButton.SetActive(false);
        ContinueButton.SetActive(false);*/



        // Generate the rocket and the stars
        if (step.hasGridData)
        {
            var gridComponent = manager.gridPanel.GetComponent<GeometryGrid>();
            gridComponent.GenerateGrid(); // TODO with objectsPos
            GenerateObjects(step, manager);
        }
        else
        {
            Debug.Log("no data");
        }

    }

    static void InstantiateMultipleChoice(CatchThemAllData.Step step, CatchThemAllManager manager)
    {
        // Clean optionPanel
        foreach (Transform child in manager.optionsPanel.transform)
        {
            Object.Destroy(child.gameObject);
        }

        List<Color> colors = new List<Color> { Color.green, Color.blue, Color.cyan, Color.magenta, Color.yellow, Color.red }; // TODO better colors

        // Add option buttons
        for (int i = 0; i < step.options.Count; i++)
        {
            var option = step.options[i];
            var color = colors[i % colors.Count];
            if (option.type == "show_curve")
            {
                generateCurve(option, manager, color, showLabel: true, showError: false);
            }
            GameObject button = Object.Instantiate(manager.optionButtonPrefab, manager.optionsPanel.transform);
            var buttonText = button.GetComponentInChildren<TMP_Text>();
            buttonText.text = option.text;
            button.GetComponent<Button>().onClick.AddListener(() => HandleOptionSelected(option, manager));
        }


        /*//var multipleChoicePanel = Instantiate(multipleChoicePrefab, messageContainer);
        var multipleChoicePanel = Instantiate(multipleChoicePrefab, messageContainer);
        var allButtons = CreateButtonsHorizontally(multipleChoicePanel, step.options.Length); // TODO tohle asi muzu dat dovnitr te fce at nemam dva for loopy
        var options = allButtons.GetComponentsInChildren<Button>();
        Debug.Log("correctIndex: " + step.correctIndex);
        for (int i = 0; i < options.Length && i < step.options.Length; i++)
        {
            options[i].GetComponentInChildren<TextMeshProUGUI>().text = step.options[i];
            int index = i; // IMPORTANT: Capture the current value of i
            options[i].onClick.AddListener(() => HandleAnswer(index == step.correctIndex ? true : false, step));
        }
        StartCoroutine(ScrollToBottom());*/
    }

    public static void HandleOptionSelected(CatchThemAllData.SelectOption option, CatchThemAllManager manager)
    {

        Button clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>();
        Transform teacherMessage = manager.GridSection.transform.Find("TeacherMessage");
        teacherMessage.GetComponentInChildren<TMP_Text>().text = option.feedback;

        if (option.correct)
        {
            clickedButton.GetComponent<Image>().color = Color.green;
            foreach (Transform btn in manager.optionsPanel.transform)
            {
                btn.GetComponent<Button>().interactable = false;
            }
            manager.continueButton.SetActive(true);

        }
        else
        {
            clickedButton.GetComponent<Image>().color = Color.red;
            clickedButton.interactable = false;
            // TODO change my answer button
            // TODO show feedback --> show curve and the error
        }

        if (option.type == "curve_with_error")
        {
            if (lastGeneratedCurve != null)
            {
                Object.Destroy(lastGeneratedCurve);
            }

            // Generate the new curve and store its reference
            lastGeneratedCurve = generateCurve(option, manager, Color.magenta, showLabel: false, showError: true);

        }

    }

    static void GenerateObjects(CatchThemAllData.Step step, CatchThemAllManager manager)
    {
        var gridComponent = manager.gridPanel.GetComponent<GeometryGrid>();

        if (gridComponent != null)
        {
            // Stars
            if (step.gridData.stars != null && step.gridData.stars.Count > 0)
            {
                foreach (var star in step.gridData.stars)
                {
                    UnityEngine.Vector3 starPos = new UnityEngine.Vector3(
                        star.position[0],
                        star.position[1],
                        0
                    );
                    Debug.Log("star: " + starPos.x + " " + starPos.y);
                    manager.addStarPosition(starPos);
                    GameObject starInstance = gridComponent.GenerateObject(manager.GridSection, starPos, manager.starPrefab);
                    starInstance.transform.localScale = new UnityEngine.Vector3(0.35f, 0.35f, 1);
                    manager.addStarInstance(starInstance);
                }
            }

            // Rocket
            UnityEngine.Vector3 rocketPos = new UnityEngine.Vector3(
                step.gridData.rocket[0],
                step.gridData.rocket[1],
                0
            );
            manager.setRocketPosition(rocketPos);
            GameObject rocketInstance = gridComponent.GenerateObject(manager.GridSection, rocketPos, manager.rocketPrefab);
            rocketInstance.transform.localScale = new UnityEngine.Vector3(0.25f, 0.25f, 1);
            manager.setRocketInstance(rocketInstance);
        }
        else
        {
            Debug.Log("no grid component");
        }
    }

    static GameObject generateCurve(CatchThemAllData.SelectOption option, CatchThemAllManager manager, Color curveColor, bool showLabel = false, bool showError = false)
    {
        GameObject curve;

        if (lastGeneratedCurve != null)
        {
            Object.Destroy(lastGeneratedCurve);
        }

        var gridComponent = manager.gridPanel.GetComponent<GeometryGrid>();
        if (gridComponent == null)
        {
            return null;
        }

        Debug.Log("Generating curve: " + option.curve_def);
        curve = gridComponent.GenerateCurve(manager.gridPanel, option.curve_def, curveColor);
        //gridComponent.GenerateCurve(manager.gridPanel, "-x^2 + 8.9x - 17.4", curveColor);
        //gridComponent.GenerateCurve(manager.GridSection, "x^2 - 8.9x + 17.4 + sin(x)", Color.magenta);

        // TODO pass showLabel and showError as parameters to gridComponent.GenerateCurve and do everything there
        // otherwise the label won't be placed correctly on the curve

        if (showLabel)
        {
            // Get the position for the label
            //Transform lastChild = curve.transform.GetChild(curve.transform.childCount / 2);
            //UnityEngine.Vector3 lastChildPos = lastChild.position;
            UnityEngine.Vector4 bounds = gridComponent.GetBounds();
            float minX = bounds.x;
            float maxX = bounds.y;
            float minY = bounds.z;
            float maxY = bounds.w;
            Debug.Log("bounds: " + minX + " " + maxX + " " + minY + " " + maxY);
            float y = SimpleFunctionParser.Evaluate(option.curve_def, minX);
            //UnityEngine.Vector3 labelPos = new UnityEngine.Vector3(0, y, 0);
            y = Mathf.Clamp(y, minY, maxY - 1f);
            UnityEngine.Vector3 labelPos = gridComponent.placeInGrid(new UnityEngine.Vector3(minX, y + 0.5f, 1));
            Debug.Log("y: " + y + " labelPos: " + labelPos.x + " " + labelPos.y);

            // Generate the label
            GameObject labelObject = new GameObject("Label");
            labelObject.transform.SetParent(curve.transform);
            labelObject.transform.position = labelPos;
            //labelObject.transform.localPosition = labelPos;
            var textMesh = labelObject.AddComponent<TextMeshProUGUI>();
            textMesh.text = option.text;
            textMesh.fontSize = 40;
            textMesh.color = curveColor;
            textMesh.alignment = TextAlignmentOptions.Center;
            /*textMesh.transform.position = new Vector3(0, 0, 0); // TODO set the position
            textMesh.transform.localPosition = new Vector3(0, 0, 0); // TODO set the position
            textMesh.transform.localScale = new Vector3(1, 1, 1); // TODO set the scale
            //textMesh.transform.localRotation = Quaternion.Euler(0, 0, 0); // TODO set the rotation*/
        }
        //if (showError) TODO
        if (showError && option.correct == false) // keep this for now
        {
            Debug.Log("Generating error: ");
            Color errorColor = option.correct ? Color.green : Color.red;
            float thickness = 10f; // TODO make this a parameter
            foreach (var starPos in manager.getStarPositions())
            {
                if (option.error_type == "total")
                {
                    GameObject errorLine = gridComponent.GenerateTotalError(manager.gridPanel, option.curve_def, starPos, errorColor, thickness);
                    errorLine.transform.SetParent(curve.transform);
                }
                else if (option.error_type == "vertical")
                {
                    GameObject errorLine = gridComponent.GenerateVerticalError(manager.gridPanel, option.curve_def, starPos, errorColor, thickness);
                    errorLine.transform.SetParent(curve.transform);
                }
            }
            // TODO fix the order of the objects, so the error is on top of the curve

        }

        return curve;
    }

    static void HandleLaunch(CatchThemAllData.Step step, CatchThemAllManager manager)
    {
        manager.setFlightTrajectory(step.curve_def);

        // Clear all previous curves
        foreach (Transform child in manager.gridPanel.transform)
        {
            if (child.name == "Curve" || child.name == "Error")
            {
                Object.Destroy(child.gameObject);
            }
        }

        // Generate the curve
        CatchThemAllData.SelectOption option = new CatchThemAllData.SelectOption();
        option.curve_def = step.curve_def;
        generateCurve(option, manager, Color.blue, showLabel: false, showError: false);
    }

}



// Destroy the graph
/*GraphHandler oldGraph = manager.GridSection.GetComponentInChildren<GraphHandler>();
Object.Destroy(oldGraph.gameObject);*/

// Destroy the whole Graph Panel
//GraphHandler oldGraph = manager.GridSection.GetComponentInChildren<GraphHandler>();
/*for (float x = -30f; x <= -10f; x += 0.5f)
    {
        float y = Mathf.Sin(x);
        oldGraph.CreatePoint(new Vector2(x, y));
    }*/
/*if (oldGraph != null && oldGraph.transform.parent != null)
{
    Object.Destroy(oldGraph.transform.parent.gameObject);
}*/



// Create a new graph
/*GameObject graphPanel = Object.Instantiate(manager.GraphPanelPrefab, manager.GridSection.transform);
GraphHandler graph = graphPanel.GetComponentInChildren<GraphHandler>();
if (graph != null)
{
    // Clear previous points
    //graph.ClearAllPoints(); // NOTE: this can't call graph.UpdateGraph()

    // Optionally resize the graph
    //graph.SetGraphSize(new Vector2(1000f, 600f));

    // Example curve
    for (float x = -10f; x <= 10f; x += 0.5f)
    {
        float y = Mathf.Sin(x);
        graph.CreatePoint(new Vector2(x, y));
    }
    graph.UpdateGraph();
} else {
    Debug.Log("graph handler not found");
}*/



/*
// Temer funkcni:

     GraphHandler graph = manager.GridSection.GetComponentInChildren<GraphHandler>();
            //graph.SetCornerValues(new Vector2(-5f, -5f), new Vector2(15f, 15f));


            // Rocket
            Debug.Log($"Rocket at: {step.gridData.rocket}");
            // Instantiate rocket
            GameObject rocketInstance = Object.Instantiate(manager.rocketPrefab, graph.transform);
            Vector2 graphCenter = graph.GetGraphSize() / 2;
            Debug.Log("graph size: " + graphCenter.x * 2 + " " + graphCenter.y * 2);
            Vector2 cellSize = graph.GetCellSize();
            rocketInstance.transform.position += new Vector3(graphCenter.x + 1.0f * cellSize.x, graphCenter.y + 1.0f * cellSize.y, 0);
            //rocketInstance.transform.position = new Vector3(graphCenter.x, -graphCenter.y, 0);
            //rocketInstance.transform.position = new Vector3(graphCenter.x + 5.0f * cellSize.x, graphCenter.y + 8.0f * cellSize.y, 0);
            //rocketInstance.transform.SetParent(graph.transform);
            //rocketInstance.transform.position = new Vector3(0,0,0); // world coords
            //rocketInstance.transform.rotation = Quaternion.Euler(0, 0, gameData.geometry.runway.rotation);
            //rocketInstance.transform.localScale = new Vector3(0.5f, 0.5f, 1);




*/