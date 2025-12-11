using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ObjectManager : MonoBehaviour
{
    public static ObjectManager Instance;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    public Text objectCountText; // обычный UI Text

    private void Awake()
    {
        Instance = this;
        UpdateObjectCount();
    }

    public void RegisterObject(GameObject obj)
    {
        spawnedObjects.Add(obj);
        UpdateObjectCount();
    }

    public void DeleteLastObject()
    {
        if (spawnedObjects.Count == 0) return;
        Destroy(spawnedObjects[spawnedObjects.Count - 1]);
        spawnedObjects.RemoveAt(spawnedObjects.Count - 1);
        UpdateObjectCount();
    }

    public void ScatterObjects()
    {
        foreach (var obj in spawnedObjects)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(-0.5f, 0.5f),
                0,
                Random.Range(-0.5f, 0.5f)
            );
            obj.transform.position += randomPos;
        }
    }

    private void UpdateObjectCount()
    {
        if (objectCountText != null)
            objectCountText.text = "Objects: " + spawnedObjects.Count;
    }
}
