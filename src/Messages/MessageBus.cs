using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Raele.GodotUtils.Extensions;

namespace Raele.GodotUtils.Messages;

public partial class MessageBus : Node
{
	//==================================================================================================================
		#region STATICS
	//==================================================================================================================

	public static MessageBus Singleton
	{
		get
		{
			if (field == null)
			{
				field = new() { Name = nameof(MessageBus) };
				Engine.GetSceneTree().Root.CallDeferred(Node.MethodName.AddChild, field);
			}
			return field;
		}
		private set;
	}

	//==================================================================================================================
		#endregion
	//==================================================================================================================
		#region FIELDS
	//==================================================================================================================

	// TODO Create a way to enable/disable debug logging without having to recompile the project
	public bool DebugEnabled = true;
	// private readonly PresentationEventsState _PresentationEvents = new();
	private Dictionary<string, ChannelBroker<Event>> EventChannels = [];

	//==================================================================================================================
		#endregion
	//==================================================================================================================
		#region COMPUTED PROPERTIES
	//==================================================================================================================

	// public IPublicPresentationEventsState PresentationEvents => this._PresentationEvents;

	//==================================================================================================================
		#endregion
	//==================================================================================================================
		#region EVENTS & SIGNALS
	//==================================================================================================================

	// [Signal] public delegate void MessagePublishedEventHandler(Message message);
	// [Signal] public delegate void BeforeCommandPublishedEventHandler(Command commnad);
	// [Signal] public delegate void CommandPublishedEventHandler(Command commnad);

	// [Signal] public delegate void PresentationSequenceStartedEventHandler();
	// [Signal] public delegate void PresentationEventStartedEventHandler(AsyncEvent @event);
	// [Signal] public delegate void PresentationEventFinishedEventHandler(AsyncEvent @event);
	// [Signal] public delegate void PresentationSequenceFinishedEventHandler();

	//==================================================================================================================
		#endregion
	//==================================================================================================================
		#region INTERNAL TYPES
	//==================================================================================================================

	// public interface IPublicPresentationEventsState
	// {
	// 	public TimeSpan Timeout { get; set; }
	// 	public void Stop();
	// 	public Task WaitSettled();
	// 	public Task StopAndWait();
	// }

	// private partial class PresentationEventsState : GodotObject, IPublicPresentationEventsState
	// {
	// 	public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(10);
	// 	public readonly HashSet<AsyncEvent> Ongoing = [];
	// 	public readonly List<AsyncEvent> Queue = [];
	// 	public bool IsSettled => this.Queue.Count == 0 && this.Ongoing.Count == 0;
	// 	public void Stop()
	// 	{
	// 		this.Ongoing.ForEach(@event => @event.Cancel());
	// 		this.Ongoing.Clear();
	// 		this.Queue.Clear();
	// 	}
	// 	public async Task StopAndWait()
	// 	{
	// 		this.Stop();
	// 		await this.WaitSettled();
	// 	}
	// 	public async Task WaitSettled()
	// 		=> await Singleton.ToSignal(Singleton, MessageBus.SignalName.PresentationSequenceFinished);
	// }

	//==================================================================================================================
		#endregion
	//==================================================================================================================
		#region OVERRIDES & VIRTUALS
	//==================================================================================================================

	// public override void _Ready()
	// {
	// 	base._Ready();
	// }

	//==================================================================================================================
		#endregion
	//==================================================================================================================
		#region METHODS
	//==================================================================================================================

	public void AddEventListener<TEvent>(Action<TEvent> listener, CancellationToken token)
		where TEvent : Event
	{
		_ = this.Subscribe<TEvent>(token).ForEach(listener);
	}

	public async IAsyncEnumerable<TEvent> Subscribe<TEvent>(
		[EnumeratorCancellation] CancellationToken token
	) where TEvent : Event
	{
		string eventName = typeof(TEvent).FullName
			?? throw new Exception("Failed to subscribe to events channel. Cause: Failed to intuit event name from event type; type.FullName is null. Type: " + typeof(TEvent));
		await foreach (TEvent @event in this.Subscribe(eventName, token).OfType<TEvent>())
			yield return @event;
	}

	public async IAsyncEnumerable<Event> Subscribe(
		string eventName,
		[EnumeratorCancellation] CancellationToken token
	)
	{
		ChannelBroker<Event> broker = this.GetOrCreateEventBroker(eventName);
		await foreach (Event @event in broker.Fork(token).ReadAllAsync())
			yield return @event;
		if (broker.ForkCount == 0)
			this.EventChannels.Remove(eventName);
	}

	public void PublishEvent(Event @event)
	{
		if (this.DebugEnabled)
			this.LogDebug($"[{nameof(MessageBus)}] Event dispatched: {@event.Name}");
		this.GetOrCreateEventBroker(@event.Name).Write(@event);
	}

	private ChannelBroker<Event> GetOrCreateEventBroker(string eventName)
	{
		if (!this.EventChannels.TryGetValue(eventName, out ChannelBroker<Event>? broker))
			this.EventChannels[eventName] = broker = new();
		return broker;
	}

	public void Dispatch(Message message)
	{
		if (this.DebugEnabled)
			this.LogDebug($"[{nameof(MessageBus)}] Dispatching message: {message}");
		// this.CallDeferred(GodotObject.MethodName.EmitSignal, SignalName.MessagePublished, message);
	}

	public void DispatchCommand(Command command)
	{
		if (this.DebugEnabled)
			this.LogDebug($"[{nameof(MessageBus)}] Dispatching command: {command}");
	// 	Callable.From(_DispatchCommand).CallDeferred();
	// 	void _DispatchCommand()
	// 	{
	// 		this.CallSafe(GodotObject.MethodName.EmitSignal, [SignalName.BeforeCommandPublished, command]);
	// 		if (command.Cancelled)
	// 			return;
	// 		this.CallDeferred(GodotObject.MethodName.EmitSignal, SignalName.CommandPublished, command);
	// 		command.Execute();
	// 	}
	}

	// private void DispatchPresentationEvent(AsyncEvent @event)
	// {
	// 	this.Dispatch(@event);
	// 	lock (this._PresentationEvents)
	// 	{
	// 		if (this._PresentationEvents.IsSettled)
	// 		{
	// 			this.CallDeferred(GodotObject.MethodName.EmitSignal, SignalName.PresentationSequenceStarted);
	// 			this.CallDeferred(MethodName.ProcessPresentationEvent, @event);
	// 		}
	// 		else if (@event.Parallel && this._PresentationEvents.Queue.Count == 0)
	// 			this.CallDeferred(MethodName.ProcessPresentationEvent, @event);
	// 		this._PresentationEvents.Queue.Add(@event);
	// 	}
	// }

	// private async void ProcessPresentationEvent(AsyncEvent @event)
	// {
	// 	TimeSpan timeout;
	// 	lock (this._PresentationEvents)
	// 	{
	// 		this._PresentationEvents.Queue.Remove(@event);
	// 		if (this._PresentationEvents.Ongoing.Contains(@event))
	// 			return;
	// 		this._PresentationEvents.Ongoing.Add(@event);
	// 		timeout = this._PresentationEvents.Timeout;
	// 	}
	// 	this.CallSafe(GodotObject.MethodName.EmitSignal, SignalName.PresentationEventStarted, @event);
	// 	try
	// 		{ await @event.Completed.WaitAsync(timeout); }
	// 	catch (TimeoutException)
	// 		{ GD.PushWarning($"{nameof(MessageBus)}: {nameof(AsyncEvent)} timed out after {timeout}. Event: {@event}."); }
	// 	this.CallSafe(GodotObject.MethodName.EmitSignal, SignalName.PresentationEventFinished, @event);
	// 	lock (this._PresentationEvents)
	// 	{
	// 		this._PresentationEvents.Ongoing.Remove(@event);
	// 		if (this._PresentationEvents.Ongoing.Count > 0)
	// 			return;
	// 		if (this._PresentationEvents.Queue.Count > 0)
	// 			this.CallDeferred(MethodName.ProcessPresentationEvent, this._PresentationEvents.Queue.First());
	// 		else
	// 			this.EmitSignalPresentationSequenceFinished();
	// 	}
	// }

	//==================================================================================================================
		#endregion
	//==================================================================================================================
}
