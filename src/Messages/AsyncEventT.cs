using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Raele.GodotUtils.Messages;

public partial class AsyncEvent<T> : AsyncEvent where T : AsyncEvent<T>
{
	public static IAsyncEnumerable<T> Subscribe(CancellationToken token)
		=> MessageBus.Singleton.Subscribe<T>(token);

	public static Task Publish(T @event)
	{
		MessageBus.Singleton.PublishEvent(@event);
		return @event.WhenCompleted();
	}
}
