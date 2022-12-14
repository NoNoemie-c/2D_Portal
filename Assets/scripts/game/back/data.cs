using UnityEngine;
using System.Collections.Generic;
namespace portalBan 
{
    public sealed class data : ScriptableObject, ISerializationCallbackReceiver
    {


        public void OnBeforeSerialize() {}
        public void OnAfterDeserialize() {}
    }
}