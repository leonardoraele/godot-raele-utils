namespace Raele.GodotUtils.Messages;

public partial class Event<PayloadType> : Event
{
	public Event(PayloadType payload)
	{
		this.Payload = payload;
	}

	public Event(string name, PayloadType payload)
	{
		this.EventName = name;
		this.Payload = payload;
	}

	public readonly PayloadType Payload;
	private readonly string? EventName = null;

	public override string Name => this.EventName ?? base.Name;
}
