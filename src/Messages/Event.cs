namespace Raele.GodotUtils.Messages;

/// <summary>
/// A message representing an event that has occurred.
/// </summary>
public abstract partial class Event : Message
{
	public virtual string Name => field ??= this.GetType().FullName ?? this.GetType().Name;

	protected override void _Publish()
		=> MessageBus.Singleton.PublishEvent(this);

	// public override string ToString()
	// {
	// 	return $"{base.ToString()} {{ {nameof(Name)} = \"{this.Name}\" }}";
	// }
}
