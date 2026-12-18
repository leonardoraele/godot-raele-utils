using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using Raele.GodotUtils.Extensions;
using Raele.GodotUtils.Messages;

namespace Raele.GodotUtils;

public class AsyncEventChannel<EventType> : AsyncEventChannel<EventType>.IObserver where EventType : AsyncEvent
{
	//==================================================================================================================
	// FIELDS
	//==================================================================================================================

	private readonly HashSet<Action<EventType>> Listeners = [];

	//==================================================================================================================
	// COMPUTED PROPERTIES
	//==================================================================================================================

	public IObserver Observer => this;

	//======================================================================================================================
	// INTERNAL TYPES
	//======================================================================================================================

	public interface IObserver
	{
		public void Subscribe(Action<EventType> listener);
		public void Subscribe(Action<EventType> listener, CancellationToken? token);
		public void Unsubscribe(Action<EventType> listener);
	}

	//======================================================================================================================
	// METHODS
	//======================================================================================================================

	public void Subscribe(Action<EventType> listener)
		=> this.Subscribe(listener, null);

	public void Subscribe(Action<EventType> listener, CancellationToken? token)
	{
		this.Listeners.Add(listener);
		token?.Register(() => this.Unsubscribe(listener));
	}

	public void Unsubscribe(Action<EventType> listener)
	{
		this.Listeners.Remove(listener);
	}

	public Task Publish(EventType @event)
	{
		TaskCompletionSource tcs = new();
		Callable.From(() =>
		{
			foreach (Action<EventType> listener in this.Listeners)
			{
				try
				{
					listener.Invoke(@event);
				}
				catch (Exception e)
				{
					GD.PushError(e);
				}
			}
			tcs.SetResult();
		});
		return tcs.Task.OnSucceeded(() => @event.WhenCompleted());
	}
}
