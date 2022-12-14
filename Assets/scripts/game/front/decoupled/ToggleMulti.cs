using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))] [ExecuteAlways]
public sealed class ToggleMulti : MonoBehaviour
{
    public Graphic[] On = new Graphic[]{null}, Off = new Graphic[]{null};
    
    public void Toggle(bool b)
    {
        On.Foreach(x => x.enabled = b);
        Off.Foreach(x => x.enabled = !b);
    }
}
