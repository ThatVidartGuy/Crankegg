using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    //LevelID, Estado
    [SerializeField]public Dictionary<string, LevelData> levels;
    public string lastLevel;
}
