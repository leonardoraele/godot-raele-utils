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
			node.TreeExiting += canceller.Cancel;
			return canceller.Token;
		}
	}
}
