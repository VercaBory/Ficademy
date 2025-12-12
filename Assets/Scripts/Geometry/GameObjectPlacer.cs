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

    public GameObject PlaceObject(GameObject instance, GameObject parent, Vector3 pos, Vector3 scale, float angle = 0f) // TODO void?
    {
        Debug.Log($"Placing object at {pos} with scale {scale} and rotation {angle}");
        instance.transform.SetParent(parent.transform);
        instance.GetComponent<RectTransform>().anchoredPosition = gridManager.PosToScreen(pos);
        instance.transform.rotation = Quaternion.Euler(0, 0, angle);
        instance.transform.localScale = scale;
        return instance;
    }
    public GameObject PlaceIcon(GameObject parent, IconData iconData)
    {
        GameObject instance;

        if (iconData.tag == Tag.Star)
        {
            instance = Instantiate(starPrefab);
            instance.transform.SetParent(parent.transform);
        }
        else if (iconData.tag == Tag.Rocket)
        {
            instance = Instantiate(rocketPrefab);
            instance.transform.SetParent(parent.transform);
        }
        else if (iconData.tag == Tag.Runway)
        {
            instance = Instantiate(runwayPrefab);
            instance.transform.SetParent(parent.transform);
        }
        else if (iconData.tag == Tag.Airplane)
        {
            instance = Instantiate(airplanePrefab);
            instance.transform.SetParent(parent.transform);
        }
        else if (iconData.tag == Tag.Meteor)
        {
            instance = Instantiate(meteorPrefab);
            instance.transform.SetParent(parent.transform);
        }
        else
        {
            Debug.LogError("Unknown tag: " + iconData.tag);
            return null; // TODO maybe just do a default icon? (star?)
        }

        Vector2 pos = new Vector2(iconData.position[0], iconData.position[1]);
        //Vector3 scale = new Vector3(iconData.scale[0], iconData.scale[1], 1);
        return PlaceObject(instance, parent, pos, iconData.scale, iconData.rotation);
    }

    // TODO: Add more advanced placement logic if needed
}
