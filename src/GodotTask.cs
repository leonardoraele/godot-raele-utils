using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Godot;

namespace Raele.GodotUtils;

/// <summary>
/// A wrapper around a Task that integrates with Godot's signal system.
/// </summary>
public partial class GodotTask : GodotObject, IAwaiter, INotifyCompletion, IAwaitable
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

	public IAwaiter GetAwaiter()
	{
		return this;
	}

	public void GetResult()
	{
		this.Task.GetAwaiter().GetResult();
	}

	public void OnCompleted(Action continuation)
	{
		this.Task.GetAwaiter().OnCompleted(continuation);
	}
}

public static class GodotTaskExtensions
{
	public static GodotTask ToGodotTask(this Task task)
	{
		return new GodotTask(task);
	}
}
