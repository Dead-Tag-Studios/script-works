using UnityEngine;

namespace DeadTag.ScriptWorks
{
	public class Easer
	{
		public delegate float CurveFunction(float valueToCurve);
		public CurveFunction Curve = Curves.Linear;

		private float startTime;
		private readonly float easeSeconds;

		public bool IsEasing => Progress <= 1.0f;
		public float Progress => (Time.time - startTime) / easeSeconds;
		public float CurveProgress => Curve(Progress);

		public Easer(float easeSeconds)
		{
			Restart();
			this.easeSeconds = easeSeconds;
		}

		public Easer(float easeSeconds, CurveFunction curve)
		{
			Restart();
			this.easeSeconds = easeSeconds;
			Curve = curve;
		}

		public void Restart()
		{
			startTime = Time.time;
		}

		public float EaseFloat(float from, float to)
		{
			return Mathf.LerpUnclamped(from, to, CurveProgress);
		}

		public Vector3 EaseVector(Vector3 from, Vector3 to)
		{
			return Vector3.LerpUnclamped(from, to, CurveProgress);
		}

		public Quaternion EaseQuaternion(Quaternion from, Quaternion to)
		{
			return Quaternion.LerpUnclamped(from, to, CurveProgress);
		}

		public Color EaseColor(Color from, Color to)
		{
			return Color.LerpUnclamped(from, to, CurveProgress);
		}

		public Color32 EaseColor32(Color32 from, Color32 to)
		{
			return Color32.LerpUnclamped(from, to, CurveProgress);
		}
	}
}
