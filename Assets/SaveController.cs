using System.IO;
using Unity.Cinemachine;
using UnityEngine;

public class SaveController : MonoBehaviour
{
    private string saveLocation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        saveLocation = Path.Combine(Application.persistentDataPath,"saveData.json");
        LoadGame();
    }

public void SaveGame()
    {
        SaveData saveData = new SaveData
        {
            playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
            mapBoundary = Object.FindFirstObjectByType<CinemachineConfiner2D>().BoundingShape2D.gameObject.name
        };
        File.WriteAllText(saveLocation,JsonUtility.ToJson(saveData));
    }

public void LoadGame()
{
    if (File.Exists(saveLocation))
    {
        SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) player.transform.position = saveData.playerPosition;

        // Use the newer FindFirstObjectByType to fix your previous warnings
        CinemachineConfiner2D confiner = Object.FindFirstObjectByType<CinemachineConfiner2D>();
        GameObject boundaryObj = GameObject.Find(saveData.mapBoundary);

        if (confiner != null && boundaryObj != null)
        {
            confiner.BoundingShape2D = boundaryObj.GetComponent<PolygonCollider2D>();
        }
    }
    else
    {
        SaveGame();
    }
}
}
