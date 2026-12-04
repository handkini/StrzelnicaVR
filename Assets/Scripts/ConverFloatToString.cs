using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ConverFloatToString : MonoBehaviour
{
    [SerializeField] string Format = "F3";
    [SerializeField] UnityEvent<string> stringEvent = new UnityEvent<string>();
    [SerializeField] public string CurrentString;

    public void FloatToString(float valueToConvert)
    {
        CurrentString = valueToConvert.ToString(Format);
        stringEvent.Invoke(CurrentString);
    }
}
