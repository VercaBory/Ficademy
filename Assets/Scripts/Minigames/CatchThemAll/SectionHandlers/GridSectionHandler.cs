using UnityEngine;
using System.Collections.Generic;
using System.IO;
using UnityEngine.UI;
using TMPro;
using System.Numerics;

// TODO this needs huge refactoring to use GeometryDataModel and to be reusable in other games

public static class GridSectionHandler
{
    private static GameObject lastGeneratedCurve;

    public static void Handle(CatchThemAllData.Step step, CatchThemAllManager manager)
    {

        // Generate teacher message
        Transform teacherMessage = manager.GridSection.transform.Find("TeacherMessage");
        teacherMessage.GetComponentInChildren<TMP_Text>().text = step.message;
        // TODO handle other speakers


        //awaitingResponse = true;

        switch (step.interaction)
        {
            case Interaction.MultipleChoice:
                manager.continueButton.SetActive(false);
                manager.optionsPanel.SetActive(true);
                InstantiateMultipleChoice(step, manager);
                break;
            case Interaction.Continue:
                manager.continueButton.SetActive(true);
                // if continue button has functionality from CatchThemAllManager, then here we can just set it to active
                break;
            /*
            // TODO this needs to be handled as ContentType.Transformation
            case "launch":
                manager.continueButton.SetActive(false);
                manager.launchRocketButton.SetActive(true);
                HandleLaunch(step, manager);
                break;*/
            default:
                Debug.LogWarning("Unknown type of interaction");
                break;

        }


        /*ConfirmButton.SetActive(false);
        ContinueButton.SetActive(false);*/



        // Generate the rocket and the stars
        if (step.contentType == ContentType.Geometry)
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
        // Setup the multiple choice options
        /*
        // TODO
        var panel = Instantiate(multipleChoicePrefab, messageContainer);
        multipleChoiceManager.Setup(
            step.multipleChoice,
            (isCorrect) => { awaitingResponse = false; },
            false, // NOTE: we want to invoke only on correct answer
            panel.transform
        );*/
    }

    public static void HandleOptionSelected(Answer option, CatchThemAllManager manager)
    {

        Button clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>();
        Transform teacherMessage = manager.GridSection.transform.Find("TeacherMessage");
        teacherMessage.GetComponentInChildren<TMP_Text>().text = option.feedback;

        if (option.isCorrect)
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

        //TODO if (option.type == "curve_with_error")
        //TODO sth like if(step.geometry.geometryObjects.functionData.objectsErrorType == ErrorType.Total)
        {
            if (lastGeneratedCurve != null)
            {
                Object.Destroy(lastGeneratedCurve);
            }

            // Generate the new curve and store its reference
            //TODO lastGeneratedCurve = generateCurve(option, manager, Color.magenta, showLabel: false, showError: true);

        }

    }

    static void GenerateObjects(CatchThemAllData.Step step, CatchThemAllManager manager)
    {
        var gridComponent = manager.gridPanel.GetComponent<GeometryGrid>();

        if (gridComponent != null)
        {
            // Stars
            /*
            // TODO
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
            manager.setRocketInstance(rocketInstance);*/
        }
        else
        {
            Debug.Log("no grid component");
        }
    }

    static GameObject generateCurve(CatchThemAllData.Step step, CatchThemAllManager manager, Color curveColor, bool showLabel = false, bool showError = false)
    {
        GameObject curve = new GameObject("Curve");

        /*
        // TODO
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
            //textMesh.transform.position = new Vector3(0, 0, 0); // TODO set the position
            //textMesh.transform.localPosition = new Vector3(0, 0, 0); // TODO set the position
            //textMesh.transform.localScale = new Vector3(1, 1, 1); // TODO set the scale
            //textMesh.transform.localRotation = Quaternion.Euler(0, 0, 0); // TODO set the rotation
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

        }*/

        return curve;
    }

    static void HandleLaunch(CatchThemAllData.Step step, CatchThemAllManager manager)
    {
        /* 
        // TODO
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
        generateCurve(option, manager, Color.blue, showLabel: false, showError: false);*/
    }

}