using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DeadTag.ScriptWorks
{
	[DefaultExecutionOrder(-1000)]
    public class Singleton : MonoBehaviour
    {
	    // Populate self if self does not exist
	    private static Singleton instance;
	    private static Singleton Instance
	    {
		    get
		    {
			    if (instance == null)
			    {
				    GameObject gameObject = new("Singleton");
				    instance = gameObject.AddComponent<Singleton>();
			    }
			    return instance;
		    }
	    }
	    
	    // General
	    private readonly Dictionary<Type, MonoBehaviour> cachedScripts = new();
	    private static bool isUnloadingScene;

	    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	    private static void OnFirstLoad()
	    {
		    isUnloadingScene = false;
		    SceneManager.sceneUnloaded -= OnSceneUnloaded;
		    SceneManager.sceneUnloaded += OnSceneUnloaded;
	    }

	    // Find or uncache a reference to a single script
	    public static BehaviourType Get<BehaviourType>() where BehaviourType : MonoBehaviour
	    {
		    // Check if scene has been cleaned up
		    if (isUnloadingScene) return null;
		    
		    // Check for cached script
		    Type type = typeof(BehaviourType);
		    bool isCached = Instance.cachedScripts.TryGetValue(type, out MonoBehaviour behaviour) && behaviour != null;
		    
		    // Return cached script or find the script
		    if (isCached) return (BehaviourType)behaviour; // return cached script
		    else
		    {
			    // Find script and cache it
			    BehaviourType foundBehaviour = FindAnyObjectByType<BehaviourType>();
			    Instance.cachedScripts[type] = foundBehaviour;
			    return foundBehaviour;
		    }
	    }

	    // Useful when making existence checks
	    public static bool TryGet<BehaviourType>(out BehaviourType foundBehaviour) where BehaviourType : MonoBehaviour
	    {
		    foundBehaviour = Get<BehaviourType>();
		    return foundBehaviour != null;
	    }

	    private static void OnSceneUnloaded(Scene scene)
	    {
		    isUnloadingScene = false;
	    }

	    private void OnDestroy()
	    {
		    isUnloadingScene = true;
	    }
    }
}