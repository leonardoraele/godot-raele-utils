using System;
using System.Threading;
using System.Threading.Tasks;
using Godot;

namespace Raele.GodotUtils.Extensions;

public static class GodotSignalMethods
{
	extension(IAwaiter<Variant[]> self)
	{
		public Task<Variant[]> ToTask(CancellationToken? token = null)
		{
			TaskCompletionSource<Variant[]> source = new();
			token?.Register(source.SetCanceled);
			if (self.IsCompleted)
				HandleCompletion();
			else
				self.OnCompleted(HandleCompletion);
			return source.Task;

			void HandleCompletion()
			{
				try
				{
					source.SetResult(self.GetResult());
				}
				catch (Exception ex)
				{
					source.SetException(ex);
				}
			}
		}
	}

	extension(Signal self)
	{
		public Task<Variant[]> ToTask() => self.GetAwaiter().ToTask();
	}

	extension(Task self)
	{
		public Signal ToSignal()
		{
			return new Signal(self.ToGodotTask(), GodotTask.SignalName.Completed);
		}
		public SignalAwaiter ToSignalAwaiter(GodotObject? owner = null)
		{
			GodotTask task = self.ToGodotTask();
			return new SignalAwaiter(owner ?? task, GodotTask.SignalName.Completed, task);
		}
	}
}
