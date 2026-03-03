using UnityEngine;

namespace MenuSystem.Scripts.Utility
{
    /// <summary>
    /// A simple utility class to offer a Log function that can be used by a UnityEvent
    /// Use this to debug your Menu!
    /// </summary>
    public class Logger : MonoBehaviour
    {
        public void Log(string msg)
        {
            Debug.Log(msg);
        }
    }
}
