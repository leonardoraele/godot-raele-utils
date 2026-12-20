using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using Raele.GodotUtils.Extensions;
using Raele.GodotUtils.Messages;

namespace Raele.GodotUtils;

public class EventChannel<EventType> : EventChannel<EventType>.IObserver where EventType : Event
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

	public void Publish(EventType @event)
	{
		Callable.From(() => this.PublishSync(@event)).CallDeferred();
	}

	public void PublishSync(EventType @event)
	{
		this.DebugLog($"Event published: {@event}");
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
	}

	public Task PublishAsync(EventType @event)
	{
		this.Publish(@event);
		if (@event is not AsyncEvent async)
		{
			GD.PushWarning($"{nameof(EventChannel<>)}.{nameof(PublishAsync)}() called with an event that is not an {nameof(AsyncEvent)}. Did you called the wrong method? Event: \"{@event}\" ({@event.GetType()})");
			return Task.CompletedTask;
		}
		return async.WhenCompleted();
	}
}
