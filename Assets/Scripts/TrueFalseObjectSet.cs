using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrueFalseObjectSet : MonoBehaviour
{
    [SerializeField] List<GameObject> TrueObjects = new List<GameObject>();
    [SerializeField] List<GameObject> FalseObjects = new List<GameObject>();
    [SerializeField] bool currentBoolValue;

    public bool CurrentBoolValue { get => currentBoolValue; }

    public void SwitchObjectsBool(bool value)
    {
        currentBoolValue = value;
        foreach (GameObject obj in TrueObjects)
        {
            obj.SetActive(value);
        }
        foreach (GameObject obj in FalseObjects)
        {
            obj.SetActive(!value);
        }
    }
}
