namespace Raele.GodotUtils.Messages;

public partial class AsyncEvent<PayloadType> : AsyncEvent
{
	public AsyncEvent(PayloadType payload)
	{
		this.Payload = payload;
	}

	public PayloadType Payload { get; }
}
