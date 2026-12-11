using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class LevelData
{
    public int maxPuntos;
    public int estrellas;
    public bool puenteAbierto;
}
public class SaveLoadManager : MonoBehaviour
{
    private string filePath;
    [SerializeField] public Dictionary<string, LevelData> niveles;
    public bool loaded;
    private void Start()
    {
        filePath = Application.persistentDataPath + "/savefile.json";

        Load();
    }
    void Load()
    {
        SaveData loadedData = LoadGame();
        if (loadedData != null) 
        {
            niveles = loadedData.levels;
        }
        loaded = true;
    }
    public void SaveGame()
    {
        SaveData data = new SaveData();

        data.levels = niveles;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(filePath, json);

        Debug.Log("Guardo en : " + filePath);
    }
    public SaveData LoadGame()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            Debug.Log("Cargado");
            return data;
        }
        else
        {
            Debug.LogWarning("No hay archivo");
            return null;
        }
    }
}
