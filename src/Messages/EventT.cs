using System.Collections.Generic;
using System.Threading;

namespace Raele.GodotUtils.Messages;

public partial class Event<T> : Event where T : Event
{
	public static IAsyncEnumerable<T> Subscribe(CancellationToken token)
		=> MessageBus.Singleton.Subscribe<T>(token);

	public static void Publish(T @event)
		=> MessageBus.Singleton.PublishEvent(@event);
}
