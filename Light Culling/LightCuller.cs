using System;
using System.Collections.Generic;
using UnityEngine;

namespace DeadTag.ScriptWorks
{
	[DefaultExecutionOrder(-500)]
	public class LightCuller : MonoBehaviour
	{
		// General
		private CullingGroup cullingGroup;
		private int lightCount;

		// Collections
		private CullableLight[] lights;
		private BoundingSphere[] boundingSpheres;
		private LightShadows[] shadowTypes;

		// Settings
		private const int baseLightCount = 16;
		private const float shadowDistance = 15f;
		private const float lightDistance = 30f;

		private void Awake()
		{
			// Allocate data
			lights = new CullableLight[baseLightCount];
			boundingSpheres = new BoundingSphere[baseLightCount];
			shadowTypes = new LightShadows[baseLightCount];

			// Initialize light culling
			cullingGroup = new CullingGroup();
			cullingGroup.SetBoundingDistances(new[] { shadowDistance, lightDistance });
			cullingGroup.onStateChanged = OnStateChanged;
		}

		public void RefreshPositions()
		{
			for (int lightIndex = 0; lightIndex < lightCount; lightIndex++)
			{
				CullableLight cullableLight = lights[lightIndex];
				boundingSpheres[lightIndex] = cullableLight.GetBoundingSphere();
			}
		}

		public void SetCamera(Camera camera)
		{
			cullingGroup.targetCamera = camera;
			cullingGroup.SetDistanceReferencePoint(camera.transform);
		}

		public void Add(CullableLight cullableLight)
		{
			// Check if a resize is necessary
			if (lightCount == lights.Length)
			{
				int newLightCount = lights.Length * 2;
				Array.Resize(ref lights, newLightCount);
				Array.Resize(ref boundingSpheres, newLightCount);
				Array.Resize(ref shadowTypes, newLightCount);
			}
			
			// Populate light data
			lights[lightCount] = cullableLight;
			boundingSpheres[lightCount] = cullableLight.GetBoundingSphere();
			shadowTypes[lightCount] = cullableLight.ShadowState;
			lightCount++;
		
			// Update light data
			cullingGroup.SetBoundingSpheres(boundingSpheres);
			cullingGroup.SetBoundingSphereCount(lightCount);
		}

		public void TryRemove(CullableLight cullableLight)
		{
			// Loop through lights
			for (int lightIndex = lightCount - 1; lightIndex >= 0; lightIndex--)
			{
				// Try to remove light if it matches
				CullableLight currentLight = lights[lightIndex];
				if (currentLight == cullableLight)
				{
					RemoveAt(lightIndex);
					return;
				}
			}
		}

		public void RemoveAt(int index)
		{
			// Move light from end of list
			int lastIndex = lightCount - 1;
			lights[index] = lights[lastIndex];
			boundingSpheres[index] = boundingSpheres[lastIndex];
			shadowTypes[index] = shadowTypes[lastIndex];
			
			// Clear slot
			lights[lastIndex] = null;
			lightCount--;
			
			// Update culling group
			cullingGroup.SetBoundingSpheres(boundingSpheres);
			cullingGroup.SetBoundingSphereCount(lightCount);
			
			// Update state of light now in place
			if (index == lightCount) return;
			int distanceBand = cullingGroup.GetDistance(index);
			UpdateState(index, distanceBand);
		}

		private void OnStateChanged(CullingGroupEvent cullingEvent)
		{
			// Get light
			int lightIndex = cullingEvent.index;
			int distanceBand = cullingEvent.currentDistance;

			// Update light state
			UpdateState(lightIndex, distanceBand);
		}

		private void UpdateState(int index, int distanceBand)
		{
			bool lightEnabled = distanceBand < 2;
			LightShadows shadowState = distanceBand == 0 ? shadowTypes[index] : LightShadows.None;
			lights[index].SetState(lightEnabled, shadowState);
		}

		private void OnDestroy()
		{
			cullingGroup.Dispose();
		}
	}
}