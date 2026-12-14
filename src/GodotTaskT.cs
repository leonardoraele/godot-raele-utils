using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Godot;
using Raele.GodotUtils.Extensions;

namespace Raele.GodotUtils;

public partial class GodotTask<[MustBeVariant] T> : GodotTask, IAwaiter<T>, INotifyCompletion, IAwaitable<T>
{
	public new readonly Task<T> Task;

	public GodotTask(Task<T> task)
		: base(task)
	{
		this.Task = task.OnSucceeded(result =>
		{
			this.EmitSignal(SignalName.SucceededWithResult, Variant.From(result));
			return result;
		});
	}

	[Signal] public delegate void SucceededWithResultEventHandler(Variant result);

	IAwaiter<T> IAwaitable<T>.GetAwaiter()
	{
		return this;
	}

	T IAwaiter<T>.GetResult()
	{
		return this.Task.GetAwaiter().GetResult();
	}

	public override Variant GetResult()
	{
		base.GetResult();
		return Variant.From(this.Task.GetAwaiter().GetResult());
	}
}

public static class GodotTaskTExtensions
{
	extension<[MustBeVariant] T>(Task<T> self)
	{
		public GodotTask<T> ToGodotTask()
		{
			return new GodotTask<T>(self);
		}
	}
}
