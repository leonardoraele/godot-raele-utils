using System;
using System.Collections.Generic;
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
		public async Task WhenEmitted(CancellationToken? token = null)
		{
			await self.WhenEmittedUntyped(token);
		}

		public async Task<T> WhenEmitted<[MustBeVariant] T>(CancellationToken? token = null)
		{
			Variant[] result = await self.WhenEmittedUntyped(token);
			return result.Single().As<T>();
		}

		public async Task<(T1, T2)> WhenEmitted<[MustBeVariant] T1, [MustBeVariant] T2>(CancellationToken? token = null)
		{
			Variant[] result = await self.WhenEmittedUntyped(token);
			return (result[0].As<T1>(), result[1].As<T2>());
		}

		public async Task<(T1, T2, T3)> WhenEmitted<
			[MustBeVariant] T1,
			[MustBeVariant] T2,
			[MustBeVariant] T3
		>(CancellationToken? token = null)
		{
			Variant[] result = await self.WhenEmittedUntyped(token);
			return (result[0].As<T1>(), result[1].As<T2>(), result[2].As<T3>());
		}

		public async Task<(T1, T2, T3, T4)> WhenEmitted<
			[MustBeVariant] T1,
			[MustBeVariant] T2,
			[MustBeVariant] T3,
			[MustBeVariant] T4
		>(CancellationToken? token = null)
		{
			Variant[] result = await self.WhenEmittedUntyped(token);
			return (result[0].As<T1>(), result[1].As<T2>(), result[2].As<T3>(), result[3].As<T4>());
		}

		public async Task<Variant[]> WhenEmittedUntyped(CancellationToken? token = null)
		{
			if (token == null)
				return await self;
			HashSet<Callable> before = self.Owner.GetSignalConnectionList(self.Name)
				.Select(connection => connection["callable"].AsCallable())
				.ToHashSet();
			SignalAwaiter awaiter = (SignalAwaiter) self.GetAwaiter();
			HashSet<Callable> after = self.Owner.GetSignalConnectionList(self.Name)
				.Select(connection => connection["callable"].AsCallable())
				.ToHashSet();
			Callable callback = after.Except(before).Single();
			token?.Register(() => self.Disconnect(callback));
			Variant[] result = await awaiter;
			return result;
		}

		public Error Connect(Callable callable, GodotObject.ConnectFlags flags = 0u)
		{
			return self.Owner.Connect(self.Name, callable, (uint) flags);
		}

		public void Disconnect(Callable callable)
		{
			self.Owner.Disconnect(self.Name, callable);
		}

	}
}
