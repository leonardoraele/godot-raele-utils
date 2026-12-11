using System;
using System.Threading;
using System.Threading.Tasks;
using Godot;

namespace Raele.GodotUtils.Extensions;

public static class TaskExtensionMethods
{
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
