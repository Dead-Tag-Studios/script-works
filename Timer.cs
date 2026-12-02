using UnityEngine;

namespace DeadTag.ScriptWorks
{
	public class Timer
	{
		private readonly float durationSeconds;
		private readonly float startSeconds;
		
		public float ElapsedSeconds { get; private set; }
		public bool IsRunning { get; private set; } = true;
		public bool IsFinished { get; private set; }
		
		public Timer(float seconds)
		{
			durationSeconds = seconds;
			startSeconds = Time.time;
			Run();
		}

		private async void Run()
		{
			while (IsRunning)
			{
				ElapsedSeconds = Time.time - startSeconds;
				IsRunning = ElapsedSeconds < durationSeconds;
				await Awaitable.NextFrameAsync();
			}
			IsFinished = true;
		}
	}
}