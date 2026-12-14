using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Godot;
using Raele.GodotUtils.Extensions;

namespace Raele.GodotUtils;

/// <summary>
/// A wrapper around a Task that integrates with Godot's signal system.
/// </summary>
public partial class GodotTask : GodotObject, IAwaiter<Variant>, INotifyCompletion, IAwaitable<Variant>
{
	public readonly Task Task;

	public GodotTask(Task task)
	{
		this.Task = task.ContinueWith(task =>
		{
			this.EmitSignal(SignalName.Completed);
			switch (task.Status)
			{
				case TaskStatus.RanToCompletion:
					this.EmitSignal(SignalName.Succeeded);
					break;
				case TaskStatus.Canceled:
					this.EmitSignal(SignalName.Canceled);
					break;
				case TaskStatus.Faulted:
					this.EmitSignal(SignalName.Faulted);
					break;
			}
		});
	}

	[Signal] public delegate void CompletedEventHandler();
	[Signal] public delegate void SucceededEventHandler();
	[Signal] public delegate void FaultedEventHandler();
	[Signal] public delegate void CanceledEventHandler();

	public bool IsCompleted => this.Task.IsCompleted;

	public IAwaiter<Variant> GetAwaiter()
	{
		return this;
	}

	public virtual Variant GetResult()
	{
		this.Task.GetAwaiter().GetResult();
		return Variant.NULL;
	}

	public void OnCompleted(Action continuation)
	{
		this.Task.ContinueWith(_ => continuation());
	}
}

public static class GodotTaskExtensions
{
	extension(Task self)
	{
		public GodotTask ToGodotTask()
		{
			return new GodotTask(self);
		}
	}
}
