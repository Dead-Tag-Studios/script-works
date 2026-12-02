using UnityEngine;

namespace DeadTag.ScriptWorks
{
	public class Cancellable
	{
		public bool IsCancelled => isCancelled || handler == null;
		private bool isCancelled;
		private readonly MonoBehaviour handler;

		public Cancellable(MonoBehaviour handler)
		{
			this.handler = handler;
		}

		public void Cancel()
		{
			isCancelled = true;
		}
	}
}