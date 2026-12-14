using System;
using System.Linq;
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
		public Task<Variant[]> WhenEmitted(CancellationToken? token = null)
		{
			TaskCompletionSource<Variant[]> tcs = new();
			Callable callback = Callable.From((Variant[] args) => tcs.SetResult(args));
			Error error = self.Owner.Connect(self.Name, callback, (uint) GodotObject.ConnectFlags.OneShot);
			if (error != Error.Ok)
				tcs.SetException(new InvalidOperationException($"Failed to connect signal. Error: {error}. Owner: {self.Owner} ({self.Owner.GetType().FullName}). Signal: {self.Name}"));
			token?.Register(() =>
			{
				self.Owner.Disconnect(self.Name, callback);
				tcs.SetCanceled();
			});
			return tcs.Task;
		}
	}
}
