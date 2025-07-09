using UnityEngine;

public class GameObjectPlacer : MonoBehaviour
{

    public GridManager gridManager;

    [Header("GameObject Prefabs")]
    public GameObject airplanePrefab;
    public GameObject runwayPrefab;
    public GameObject rocketPrefab;
    public GameObject starPrefab;
    public GameObject meteorPrefab;

    public GameObject PlaceObject(GameObject parent, Vector3 pos, GameObject prefab, float angle = 0f) // TODO void?
    {
        GameObject instance = Instantiate(prefab);
        instance.transform.SetParent(parent.transform);
        instance.transform.position = gridManager.PlaceInGrid(pos);
        instance.transform.rotation = Quaternion.Euler(0, 0, angle);
        instance.transform.localScale = new Vector3(0.5f, 0.5f, 1);
        return instance;
    }
    public GameObject PlaceIcon(GameObject parent, IconData iconData) // TODO void? nebo mozna lepsi to vracet, at si drzim nekde ty objekty, aby se lepe mazaly
    {
        GameObject iconInstance;

        if (iconData.tag == Tag.Star)
        {
            iconInstance = Instantiate(starPrefab);
            iconInstance.transform.SetParent(parent.transform);
        }
        else if (iconData.tag == Tag.Rocket)
        {
            iconInstance = Instantiate(rocketPrefab);
            iconInstance.transform.SetParent(parent.transform);
        }
        else if (iconData.tag == Tag.Runway)
        {
            iconInstance = Instantiate(runwayPrefab);
            iconInstance.transform.SetParent(parent.transform);
        }
        else if (iconData.tag == Tag.Airplane)
        {
            iconInstance = Instantiate(airplanePrefab);
            iconInstance.transform.SetParent(parent.transform);
        }
        else if (iconData.tag == Tag.Meteor)
        {
            iconInstance = Instantiate(meteorPrefab);
            iconInstance.transform.SetParent(parent.transform);
        }
        else
        {
            Debug.LogError("Unknown tag: " + iconData.tag);
            return null; // TODO maybe just do a default icon? (star?)
        }

        Vector2 pos = new Vector2(iconData.position[0], iconData.position[1]);
        Vector3 position = gridManager.PlaceInGrid(pos);
        return PlaceObject(parent, position, iconInstance, iconData.rotation);
    }

    // TODO: Add more advanced placement logic if needed
}
