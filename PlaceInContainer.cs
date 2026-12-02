using System;
using UnityEngine;

namespace DeadTag.ScriptWorks
{
    public class PlaceInContainer : MonoBehaviour
    {
        [SerializeField] private new string name;
        
        private void Awake()
        {
            transform.SetContainer(name);
        }
    }
}
