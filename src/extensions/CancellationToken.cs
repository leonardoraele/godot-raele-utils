using System.Threading;
using Godot;

namespace Raele.GodotUtils.Extensions;

public static class CancellationTokenExtensions
{
	extension(CancellationToken)
	{
		public static CancellationToken WhenTreeExiting(Node node)
		{
			CancellationTokenSource canceller = new();
			node.Connect(
				Node.SignalName.TreeExiting,
				Callable.From(canceller.Cancel),
				(uint) GodotObject.ConnectFlags.OneShot
			);
			return canceller.Token;
		}
	}
}
