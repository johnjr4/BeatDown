using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "DifficultyRamp", menuName = "ScriptableObjects/DifficultySettingRamp")]
public class DifficultySettingRamp : ScriptableObject
{
    [SerializeField] private List<DifficultySetting> difficultySettings;

    public int Count
    {
        get { return difficultySettings.Count; }
    }

    public DifficultySetting GetDifficulty(int index)
    {
        if (index < 0 || index > Count)
        {
            Debug.LogError("Index out of difficulty setting range!");
            return null;
        }
        return difficultySettings[index];
    }
}
