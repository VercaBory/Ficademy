using UnityEngine;
using System.Collections.Generic;

public static class GridSectionHandler
{
    public static void Handle(Step step, CatchThemAllManager manager)
    {
        
        var gridComponent = manager.gridPanel.GetComponent<GeometryGrid>();


        if(step.hasGridData && gridComponent != null){
            // Stars
            if (step.gridData.stars != null && step.gridData.stars.Count > 0)
            {
                foreach (var star in step.gridData.stars){
                    Vector3 starPos = new Vector3(
                        star.position[0],
                        star.position[1],
                        0
                    );
                    Debug.Log("star: " + starPos.x + " " + starPos.y);
                    GameObject starInstance = gridComponent.GenerateObject(manager.GridSection, starPos, manager.starPrefab);
                    manager.addStarInstance(starInstance);
                }
            }

            // Rocket
            Vector3 rocketPos = new Vector3(
                step.gridData.rocket[0],
                step.gridData.rocket[1],
                0
            );
            manager.setRocketInstance(gridComponent.GenerateObject(manager.GridSection, rocketPos, manager.rocketPrefab));
        } else {
            Debug.Log("no data");
        }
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