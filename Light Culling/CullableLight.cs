using System;
using UnityEngine;

namespace DeadTag.ScriptWorks
{
	[RequireComponent(typeof(Light))]
	public class CullableLight : MonoBehaviour
	{
		[SerializeField] private bool disableOnAwake;
		
		public Light Source { get; private set; }
		public LightShadows ShadowState => Source.shadows;
		
		private LightCuller lightCuller;

		private void Awake()
		{
			Source = GetComponent<Light>();
			if (disableOnAwake) Source.enabled = false;
		}

		private void OnEnable()
		{
			lightCuller = Singleton.Get<LightCuller>();
			lightCuller.Add(this);
		}

		public void SetState(bool enabled, LightShadows shadowType)
		{
			Source.enabled = enabled;
			Source.shadows = shadowType;
		}

		public BoundingSphere GetBoundingSphere() => new(transform.position, Source.range);

		private void OnDisable()
		{
			if (lightCuller != null) lightCuller.TryRemove(this);
		}
	}
}
