using System.Threading;
using System.Threading.Tasks;
using Godot;

namespace Raele.GodotUtils.Extensions;

public static class CancellationTokenExtensionMethods
{
	extension(CancellationToken)
	{
		public static CancellationToken FromTask(Task task)
		{
			CancellationTokenSource canceller = new();
			task.ContinueWith(_ => canceller.Cancel());
			return canceller.Token;
		}

		public static CancellationToken FromSignal(GodotObject @object, StringName signalName)
		{
			return FromSignal(new Signal(@object, signalName));
		}

		public static CancellationToken FromSignal(Signal signal)
		{
			CancellationTokenSource canceller = new();
			signal.Connect(Callable.From(canceller.Cancel), GodotObject.ConnectFlags.OneShot);
			return canceller.Token;
		}
	}
}
