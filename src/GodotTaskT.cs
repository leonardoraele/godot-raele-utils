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
		this.Task = task;
		_ = task.OnSucceeded(result =>
		{
			this.EmitSignal(SignalName.SucceededWithResult, Variant.From(result));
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
}

public static class GodotTaskTExtensions
{
	public static GodotTask<T> ToGodotTask<[MustBeVariant] T>(this Task<T> task)
	{
		return new GodotTask<T>(task);
	}
}
