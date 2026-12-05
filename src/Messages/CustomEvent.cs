using Godot;

namespace Raele.GodotUtils.Messages;

public partial class CustomEvent : Event
{
	public override string Name { get; }
	public Variant[] Arguments { get; init; } = [];

	public CustomEvent(string name, params Variant[] arguments)
	{
		this.Name = name;
		this.Arguments = arguments;
	}
}
