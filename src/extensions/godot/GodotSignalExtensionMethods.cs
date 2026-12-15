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
		public Error Connect(Callable callable, GodotObject.ConnectFlags flags)
		{
			return self.Owner.Connect(self.Name, callable, (uint) flags);
		}

		public void Disconnect(Callable callable)
		{
			self.Owner.Disconnect(self.Name, callable);
		}

		public async Task<Variant[]> WhenEmitted()
		{
			return await self;
		}

		public Task WhenEmitted(CancellationToken token)
		{
			TaskCompletionSource tcs = new();
			Callable callback = Callable.From(tcs.SetResult);
			Error error = self.Connect(callback, GodotObject.ConnectFlags.OneShot);
			if (error != Error.Ok)
				throw new InvalidOperationException($"Failed to connect signal. Error: {error}. Owner: {self.Owner} ({self.Owner.GetType().FullName}). Signal: {self.Name}");
			token.Register(() =>
			{
				self.Owner.Disconnect(self.Name, callback);
				tcs.SetCanceled();
			});
			return tcs.Task;
		}

		public Task<T> WhenEmitted<[MustBeVariant] T>(CancellationToken? token = null)
		{
			TaskCompletionSource<T> tcs = new();
			Callable callback = Callable.From<T>(tcs.SetResult);
			Error error = self.Connect(callback, GodotObject.ConnectFlags.OneShot);
			if (error != Error.Ok)
				throw new InvalidOperationException($"Failed to connect signal. Error: {error}. Owner: {self.Owner} ({self.Owner.GetType().FullName}). Signal: {self.Name}");
			token?.Register(() =>
			{
				self.Owner.Disconnect(self.Name, callback);
				tcs.SetCanceled();
			});
			return tcs.Task;
		}

		public Task<(T1, T2)> WhenEmitted<[MustBeVariant] T1, [MustBeVariant] T2>(CancellationToken? token = null)
		{
			TaskCompletionSource<(T1, T2)> tcs = new();
			Callable callback = Callable.From<T1, T2>((t1, t2) => tcs.SetResult((t1, t2)));
			Error error = self.Connect(callback, GodotObject.ConnectFlags.OneShot);
			if (error != Error.Ok)
				throw new InvalidOperationException($"Failed to connect signal. Error: {error}. Owner: {self.Owner} ({self.Owner.GetType().FullName}). Signal: {self.Name}");
			token?.Register(() =>
			{
				self.Owner.Disconnect(self.Name, callback);
				tcs.SetCanceled();
			});
			return tcs.Task;
		}

		public Task<(T1, T2, T3)> WhenEmitted<
			[MustBeVariant] T1,
			[MustBeVariant] T2,
			[MustBeVariant] T3
		>(CancellationToken? token = null)
		{
			TaskCompletionSource<(T1, T2, T3)> tcs = new();
			Callable callback = Callable.From<T1, T2, T3>((t1, t2, t3) => tcs.SetResult((t1, t2, t3)));
			Error error = self.Connect(callback, GodotObject.ConnectFlags.OneShot);
			if (error != Error.Ok)
				throw new InvalidOperationException($"Failed to connect signal. Error: {error}. Owner: {self.Owner} ({self.Owner.GetType().FullName}). Signal: {self.Name}");
			token?.Register(() =>
			{
				self.Owner.Disconnect(self.Name, callback);
				tcs.SetCanceled();
			});
			return tcs.Task;
		}

		public Task<(T1, T2, T3, T4)> WhenEmitted<
			[MustBeVariant] T1,
			[MustBeVariant] T2,
			[MustBeVariant] T3,
			[MustBeVariant] T4
		>(CancellationToken? token = null)
		{
			TaskCompletionSource<(T1, T2, T3, T4)> tcs = new();
			Callable callback = Callable.From<T1, T2, T3, T4>((t1, t2, t3, t4) => tcs.SetResult((t1, t2, t3, t4)));
			Error error = self.Connect(callback, GodotObject.ConnectFlags.OneShot);
			if (error != Error.Ok)
				throw new InvalidOperationException($"Failed to connect signal. Error: {error}. Owner: {self.Owner} ({self.Owner.GetType().FullName}). Signal: {self.Name}");
			token?.Register(() =>
			{
				self.Owner.Disconnect(self.Name, callback);
				tcs.SetCanceled();
			});
			return tcs.Task;
		}
	}
}
