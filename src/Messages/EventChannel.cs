using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Raele.GodotUtils.Messages;

namespace Raele.GodotUtils;

public class EventChannel<T> : EventChannel<T>.IObserver where T : AsyncEvent<T>
{
	//==================================================================================================================
	// FIELDS
	//==================================================================================================================

	private readonly HashSet<Action<T>> Listeners = [];

	//==================================================================================================================
	// COMPUTED PROPERTIES
	//==================================================================================================================

	public IObserver Observer => this;

	//======================================================================================================================
	// INTERNAL TYPES
	//======================================================================================================================

	public interface IObserver
	{
		public void Subscribe(Action<T> listener);
		public void Subscribe(Action<T> listener, CancellationToken? token);
		public void Unsubscribe(Action<T> listener);
	}

	//======================================================================================================================
	// METHODS
	//======================================================================================================================

	public void Subscribe(Action<T> listener)
		=> this.Subscribe(listener, null);

	public void Subscribe(Action<T> listener, CancellationToken? token)
	{
		this.Listeners.Add(listener);
		token?.Register(() => this.Unsubscribe(listener));
	}

	public void Unsubscribe(Action<T> listener)
	{
		this.Listeners.Remove(listener);
	}

	public Task Publish(T @event)
	{
		foreach (Action<T> listener in this.Listeners)
			listener.Invoke(@event);
		return @event.WhenCompleted();
	}
}
