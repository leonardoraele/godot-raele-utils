using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Godot;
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
		}).CallDeferred();
	}

	public Task PublishAsync(EventType @event)
	{
		this.Publish(@event);
		return (@event as AsyncEvent)?.WhenCompleted() ?? Task.CompletedTask;
	}
}
