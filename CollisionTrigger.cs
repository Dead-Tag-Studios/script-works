using System;
using UnityEngine;

namespace DeadTag.ScriptWorks
{
	public class CollisionTrigger : MonoBehaviour
	{
		public event Action<Collider> Triggered;
		private void OnTriggerEnter(Collider otherCollider)
		{
			Triggered?.Invoke(otherCollider);
		}

		public event Action<Collision> Collided;
		private void OnCollisionEnter(Collision collision)
		{
			Collided?.Invoke(collision);
		}

		// Fires Triggered for anything already inside, since OnTriggerEnter misses it
		public void TriggerOverlaps()
		{
			Collider selfCollider = GetComponent<Collider>();
			foreach (Collider otherCollider in Physics.OverlapBox(selfCollider.bounds.center, selfCollider.bounds.extents))
			{
				if (otherCollider == selfCollider) continue;
				Triggered?.Invoke(otherCollider);
			}
		}
	}
}
