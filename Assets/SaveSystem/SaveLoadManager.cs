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
    public string lastLevel;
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

            if (loadedData.lastLevel != null)
                lastLevel = loadedData.lastLevel;
        }

        loaded = true;
    }
    public void SaveGame()
    {
        SaveData data = new SaveData();

        data.levels = niveles;
        data.lastLevel = lastLevel;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(filePath, json);
    }
    public SaveData LoadGame()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            return data;
        }
        else
        {
            return null;
        }
    }
}
