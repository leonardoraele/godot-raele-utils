namespace Raele.GodotUtils.Messages;

public partial class AsyncEvent<PayloadType> : AsyncEvent
{
	public AsyncEvent(PayloadType payload)
	{
		this.Payload = payload;
	}

	public AsyncEvent(string eventName, PayloadType payload)
	{
		this.EventName = eventName;
		this.Payload = payload;
	}

	public readonly PayloadType Payload;
	private readonly string? EventName = null;

	public override string Name => this.EventName ?? base.Name;
}
