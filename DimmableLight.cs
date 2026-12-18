using System;
using UnityEngine;

namespace DeadTag.ScriptWorks
{
	[RequireComponent(typeof(Light))]
	public class DimmableLight : MonoBehaviour
	{
		// Inspector
		[SerializeField] private Renderer lightRenderer;
		[SerializeField] private int lightMaterialIndex;
		
		private Light light;
		private float baseIntensity;
		private float brightness = 1f;
		private static readonly int shaderBrightnessID = Shader.PropertyToID("_Brightness");
		
		private void Awake()
		{
			light = GetComponent<Light>();
			baseIntensity = light.intensity;
		}

		public void SetBrightness(float brightness)
		{
			this.brightness = brightness;
			if (!enabled) return;
			UpdateIntensity();
		}

		private void UpdateIntensity()
		{
			light.intensity = baseIntensity * brightness;
			lightRenderer.materials[lightMaterialIndex].SetFloat(shaderBrightnessID, brightness);
		}

		private void OnEnable()
		{
			UpdateIntensity();
		}

		private void OnDisable()
		{
			light.intensity = baseIntensity;
			lightRenderer.materials[lightMaterialIndex].SetFloat(shaderBrightnessID, baseIntensity);
		}
	}
}