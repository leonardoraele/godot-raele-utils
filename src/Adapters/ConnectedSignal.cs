using Godot;

namespace Raele.GodotUtils.Adapters;

public record ConnectedSignal
{
	public required Signal Signal { get; init; }
	public required Callable Callable { get; init; }
	public required GodotObject.ConnectFlags Flags { get; init; }

	public static ConnectedSignal FromDictionary(Godot.Collections.Dictionary dict)
	{
		long flags = dict["flags"].AsInt64();
		return new ConnectedSignal
		{
			Signal = dict["signal"].AsSignal(),
			Callable = dict["callable"].AsCallable(),
			Flags = (GodotObject.ConnectFlags) dict["flags"].AsInt64(),
		};
	}
}
