using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

public sealed class maps : ScriptableObject, ISerializationCallbackReceiver 
{
    public List<level> Maps;
    public level? temp;
    public static maps instance;

    public void OnBeforeSerialize() {}
    public void OnAfterDeserialize() 
    {
        Maps = Maps
            .Select(x => x.asMap())
            .Select(x => new level(x.Root.name, x.ToString()))
            .ToList();
    } 

    public static void Setup()
    {
        instance ??= Resources.Load<maps>("maps");
    }
}