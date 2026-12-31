using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using Raele.GodotUtils.Extensions;
using Raele.GodotUtils.Messages;

namespace Raele.GodotUtils;

public class EventChannel<[MustBeVariant] EventType>(string? Name = null) : EventChannel<EventType>.IObserver where EventType : Event
{
	//==================================================================================================================
	// STATICS & CONSTRUCTORS
	//==================================================================================================================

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

	public void PublishDeferred(EventType @event)
	{
		Callable.From(() => this.Publish(@event)).CallDeferred();
	}

	public void Publish(EventType @event)
	{
		this.LogDebug(Name ?? @event.Name, @event);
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

	public override string ToString()
	{
		string name = Name != null ? $"\"{Name}\"" : "unnamed";
		string eventType = this.GetType().GenericTypeArguments.First().Name;
		return $"{nameof(EventChannel<>)}<{eventType}>({name})";
	}
}

public class AsyncEventChannel<[MustBeVariant] EventType>(string? Name = null) : EventChannel<EventType>(Name)
	where EventType : AsyncEvent
{
	public Task PublishAndWait(EventType @event)
	{
		this.Publish(@event);
		return @event.WhenCompleted();
	}
}
