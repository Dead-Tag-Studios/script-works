using System;
using System.Collections.Generic;
using UnityEngine;

namespace DeadTag.ScriptWorks
{
    public class MaterialSwapper : MonoBehaviour
    {
        // Inspector
        [SerializeField] private MaterialItem[] materialItems;

        // General
        private readonly Dictionary<string, MaterialItem> materialsByAlias = new();
        
        private void Awake()
        {
            foreach (MaterialItem materialItem in materialItems) materialsByAlias[materialItem.Alias] = materialItem;
        }

        public void Apply(string materialAlias)
        {
            MaterialItem materialItem = materialsByAlias[materialAlias];
            materialItem.Apply();
        }
    }
}
