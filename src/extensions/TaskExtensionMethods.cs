using System;
using System.Threading;
using System.Threading.Tasks;
using Godot;

namespace Raele.GodotUtils.Extensions;

public static class TaskExtensionMethods
{
	extension(Task)
	{
		public static async Task<(T1, T2)> WhenAll<T1, T2>((Task<T1>, Task<T2>) tasks)
		{
			return (await tasks.Item1, await tasks.Item2);
		}

		public static async Task<(T1, T2, T3)> WhenAll<T1, T2, T3>((Task<T1>, Task<T2>, Task<T3>) tasks)
		{
			return (await tasks.Item1, await tasks.Item2, await tasks.Item3);
		}

		public static async Task<(T1, T2, T3, T4)> WhenAll<T1, T2, T3, T4>(
			(Task<T1>, Task<T2>, Task<T3>, Task<T4>) tasks
		)
		{
			return (await tasks.Item1, await tasks.Item2, await tasks.Item3, await tasks.Item4);
		}

		public static async Task<(T1, T2, T3, T4, T5)> WhenAll<T1, T2, T3, T4, T5>(
			(Task<T1>, Task<T2>, Task<T3>, Task<T4>, Task<T5>) tasks
		)
		{
			return (await tasks.Item1, await tasks.Item2, await tasks.Item3, await tasks.Item4, await tasks.Item5);
		}

		public static async Task<(T1, T2, T3, T4, T5, T6)> WhenAll<T1, T2, T3, T4, T5, T6>(
			(Task<T1>, Task<T2>, Task<T3>, Task<T4>, Task<T5>, Task<T6>) tasks
		)
		{
			return (await tasks.Item1, await tasks.Item2, await tasks.Item3, await tasks.Item4,
				await tasks.Item5, await tasks.Item6);
		}

		public static async Task<(T1, T2, T3, T4, T5, T6, T7)> WhenAll<T1, T2, T3, T4, T5, T6, T7>(
			(Task<T1>, Task<T2>, Task<T3>, Task<T4>, Task<T5>, Task<T6>, Task<T7>) tasks
		)
		{
			return (await tasks.Item1, await tasks.Item2, await tasks.Item3, await tasks.Item4,
				await tasks.Item5, await tasks.Item6, await tasks.Item7);
		}

		public static async Task<(T1, T2, T3, T4, T5, T6, T7, T8)> WhenAll<T1, T2, T3, T4, T5, T6, T7, T8>(
			(Task<T1>, Task<T2>, Task<T3>, Task<T4>, Task<T5>, Task<T6>, Task<T7>, Task<T8>) tasks
		)
		{
			return (await tasks.Item1, await tasks.Item2, await tasks.Item3, await tasks.Item4,
				await tasks.Item5, await tasks.Item6, await tasks.Item7, await tasks.Item8);
		}
	}

	extension(Task self)
	{
		public async Task OnSucceeded(Action action)
		{
			await self;
			action();
		}

		public async Task OnSucceededAsync(Func<Task> action)
		{
			await self;
			await action();
		}

		public async Task<TNext> OnSucceeded<TNext>(Func<TNext> action)
		{
			await self;
			return action();
		}

		public async Task<TNext> OnSucceededAsync<TNext>(Func<Task<TNext>> action)
		{
			await self;
			return await action();
		}

		public Task OnFaulted(Action<Exception> action)
		{
			return self.ContinueWith(task =>
			{
				if (!task.IsFaulted)
					return;
				action(task.Exception);
			});
		}

		public Task OnFaulted<E>(Action<E> action) where E : Exception
		{
			return self.ContinueWith(task =>
			{
				if (!task.IsFaulted)
					return;
				if (task.Exception is E e)
					action(e);
			});
		}

		public Task OnFaultedAsync(Func<Exception, Task> action)
		{
			return self.ContinueWith(async task =>
			{
				if (!task.IsFaulted)
					return;
				await action(task.Exception);
			});
		}

		public Task OnFaultedAsync<E>(Func<E, Task> action) where E : Exception
		{
			return self.ContinueWith(async task =>
			{
				if (!task.IsFaulted)
					return;
				if (task.Exception is E e)
					await action(e);
			});
		}

		public Task OnCanceled(Action action)
		{
			return self.ContinueWith(task =>
			{
				if (task.IsCanceled)
					action();
			});
		}

		public Task OnCanceledAsync(Func<Task> action)
		{
			return self.ContinueWith(async task =>
			{
				if (task.IsCanceled)
					await action();
			});
		}
	}

	extension<T>(Task<T> self)
	{
		public async Task OnSucceeded(Action<T> action)
		{
			await self;
			action(self.Result);
		}

		public async Task OnSucceededAsync(Func<T, Task> action)
		{
			await self;
			await action(self.Result);
		}

		public async Task<TNext> OnSucceeded<TNext>(Func<T, TNext> action)
		{
			await self;
			return action(self.Result);
		}

		public async Task<TNext> OnSucceededAsync<TNext>(Func<T, Task<TNext>> action)
		{
			await self;
			return await action(self.Result);
		}

		public async Task<T> OnFaulted(Action<Exception> action)
		{
			try
			{
				return await self;
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				action(ex);
				throw;
			}
		}

		public async Task<T> OnFaultedAsync(Func<Exception, Task> action)
		{
			try
			{
				return await self;
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				await action(ex);
				throw;
			}
		}

		public async Task<T> OnFaulted(Func<Exception, T> callback)
		{
			try
			{
				return await self;
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				return callback(ex);
			}
		}

		public async Task<T> OnFaultedAsync(Func<Exception, Task<T>> callback)
		{
			try
			{
				return await self;
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				return await callback(ex);
			}
		}

		public async Task<T> OnFaulted<E>(Action<E> action) where E : Exception
		{
			try
			{
				return await self;
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				if (ex is E e)
					action(e);
				throw;
			}
		}

		public async Task<T> OnFaultedAsync<E>(Func<E, Task> action) where E : Exception
		{
			try
			{
				return await self;
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				if (ex is E e)
					await action(e);
				throw;
			}
		}

		public async Task<T> OnFaulted<E>(Func<E, T> callback) where E : Exception
		{
			try
			{
				return await self;
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				if (ex is E e)
					return callback(e);
				throw;
			}
		}

		public async Task<T> OnFaultedAsync<E>(Func<E, Task<T>> callback) where E : Exception
		{
			try
			{
				return await self;
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				if (ex is E e)
					return await callback(e);
				throw;
			}
		}

		public async Task<T> OnCanceled(Func<T> callback)
		{
			try
			{
				return await self;
			}
			catch (OperationCanceledException)
			{
				return callback();
			}
		}

		public async Task<T> OnCanceledAsync(Func<Task<T>> callback)
		{
			try
			{
				return await self;
			}
			catch (OperationCanceledException)
			{
				return await callback();
			}
		}
	}

	extension (CancellationToken self)
	{
		public SignalAwaiter ToSignal()
		{
			GodotObject source = new();
			source.AddUserSignal("cancelled");
			self.Register(() => source.EmitSignal("cancelled"));
			return source.ToSignal(source, "cancelled");
		}
	}
}
