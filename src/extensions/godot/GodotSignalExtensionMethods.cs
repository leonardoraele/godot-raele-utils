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
		public Task<Godot.Collections.Array> WhenEmitted(CancellationToken? token = null)
		{
			// TODO // FIXME The implementation below was commented because it is broken. The issue is that it assumes
			// the Callable callback will receive an array of Variants as a single argument, but it actually receives
			// the signal arguments as separate parameters, not as a single array of Variants. This causes an argument
			// count mismatch and throws an exception. To fix this, we need separate implementations of this method with
			// different number of generic parameters so that the caller can specify the parameter types of the signal.
			return Task.FromResult(new Godot.Collections.Array());
			// TaskCompletionSource<Godot.Collections.Array> tcs = new();

			// Callable callback = Callable.From<Godot.Collections.Array>(tcs.SetResult);
			// Error error = self.Owner.Connect(self.Name, callback, (uint) GodotObject.ConnectFlags.OneShot);
			// if (error != Error.Ok)
			// 	tcs.SetException(new InvalidOperationException($"Failed to connect signal. Error: {error}. Owner: {self.Owner} ({self.Owner.GetType().FullName}). Signal: {self.Name}"));
			// token?.Register(() =>
			// {
			// 	self.Owner.Disconnect(self.Name, callback);
			// 	tcs.SetCanceled();
			// });
			// return tcs.Task;
		}
	}
}
