using System.Linq;
using Godot;
using Raele.GodotUtils.Adapters;
using Raele.GodotUtils.Extensions;

namespace Raele.GodotUtils.Tweenimation;

[Tool][GlobalClass]
public partial class Tweenimation : Node, ITweenimator
{
	//==================================================================================================================
	// STATICS & CONSTRUCTORS
	//==================================================================================================================

	// public static readonly string MyConstant = "";

	//==================================================================================================================
	// EXPORTS
	//==================================================================================================================

	[ExportToolButton("Play")] public Callable PlayButton => Callable.From(this.TestPlay);

	[Export] public OrderEnum Order = OrderEnum.Sequential;
	[Export] public TriggerEnum Trigger
		{ get; set { field = value; this.NotifyPropertyListChanged(); } }
		= TriggerEnum.Manual;
	[Export] public Node? TriggerSignalOwner
		{ get; set { field = value; this.NotifyPropertyListChanged(); } }
	[Export] public string TriggerSignalName
		{ get; set { field = value; this.NotifyPropertyListChanged(); } }
		= "";
	[ExportToolButton("Connect")] public Callable ConnectSignalButton => Callable.From(this.OnConnectSignalButtonPressed);
	[ExportToolButton("Disconnect")] public Callable DisconnectSignalButton => Callable.From(this.OnDisconnectSignalButtonPressed);

	[ExportGroup("Options")]
	[Export] public int Loops = 1;
	[Export(PropertyHint.Range, "0,8,0.05")] public float SpeedScale = 1.0f;
	[Export] public bool IgnoreTimeScale = false;
	[Export] public Tween.TweenPauseMode TweenPauseMode = Tween.TweenPauseMode.Bound;
	[Export] public Tween.TweenProcessMode TweenProcessMode = Tween.TweenProcessMode.Idle;

	//==================================================================================================================
	// FIELDS
	//==================================================================================================================

	private Tween? Tween;

	//==================================================================================================================
	// COMPUTED PROPERTIES
	//==================================================================================================================

	public Signal? TriggerSignal => this.TriggerSignalOwner?.GetSignal(this.TriggerSignalName);

	//==================================================================================================================
	// SIGNALS
	//==================================================================================================================

	[Signal] public delegate void StartedEventHandler(Tween tween);
	[Signal] public delegate void FinishedEventHandler();

	//==================================================================================================================
	// INTERNAL TYPES
	//==================================================================================================================

	public enum OrderEnum : byte {
		Sequential,
		Parallel,
	}

	public enum TriggerEnum : byte {
		Manual,
		WhenReady,
		// WhenShown,
		// WhenHidden,
		// WhenMouseEntered,
		// WhenMouseExited,
		// WhenFocusEntered,
		// WhenFocusExited,
		WhenSignalEmitted,
	}

	//==================================================================================================================
	// VIRTUALS & OVERRIDES
	//==================================================================================================================

	// public override string[] _GetConfigurationWarnings()
	// 	=> (base._GetConfigurationWarnings() ?? [])
	// 		.ToArray();

	public override void _ValidateProperty(Godot.Collections.Dictionary property)
	{
		base._ValidateProperty(property);
		switch (property["name"].AsString())
		{
			case nameof(this.TriggerSignalOwner):
				if (this.Trigger != TriggerEnum.WhenSignalEmitted)
					property["usage"] = (long) PropertyUsageFlags.None;
				break;
			case nameof(this.TriggerSignalName):
				if (this.Trigger != TriggerEnum.WhenSignalEmitted)
				{
					property["usage"] = (long) PropertyUsageFlags.None;
					break;
				}
				if (this.TriggerSignalOwner == null)
					break;
				string[] signals = this.TriggerSignalOwner.GetSignalList()
					.Select(signal => signal["name"].AsString())
					.ToArray();
				property["type"] = (long) Variant.Type.String;
				property["hint"] = (long) PropertyHint.EnumSuggestion;
				property["hint_string"] = signals.Join(",");
				break;
			case nameof(this.ConnectSignalButton):
			case nameof(this.DisconnectSignalButton):
				if (this.TriggerSignalOwner == null || string.IsNullOrEmpty(this.TriggerSignalName))
				{
					property["usage"] = (long) PropertyUsageFlags.None;
					break;
				}
				bool isConnected = this.TriggerSignalOwner.GetSignalConnectionList(this.TriggerSignalName)
					.Select(ConnectedSignal.FromDictionary)
					.Any(connection =>
						connection.Callable.Target == this && connection.Callable.Method == MethodName.Play
					);
				if (property["name"].AsString() == nameof(this.ConnectSignalButton) && isConnected)
					property["usage"] = (long) PropertyUsageFlags.None;
				else if (property["name"].AsString() == nameof(this.DisconnectSignalButton) && !isConnected)
					property["usage"] = (long) PropertyUsageFlags.None;
				break;
		}
	}

	// public override Godot.Collections.Array<Godot.Collections.Dictionary> _GetPropertyList()
	// 	=> (base._GetPropertyList() ?? [])
	// 		.ToGodotArrayT();

	// public override void _EnterTree()
	// {
	// 	base._EnterTree();
	// 	if (Engine.IsEditorHint())
	// 		return;
	// }

	// public override void _ExitTree()
	// {
	// 	base._ExitTree();
	// 	if (Engine.IsEditorHint())
	// 		return;
	// }

	public override void _Ready()
	{
		base._Ready();
		if (Engine.IsEditorHint())
			return;
		this.Play();
	}

	// public override void _Process(double delta)
	// {
	// 	base._Process(delta);
	// 	if (Engine.IsEditorHint())
	// 	{
	// 		this.SetProcess(false);
	// 		return;
	// 	}
	// }

	// public override void _PhysicsProcess(double delta)
	// {
	// 	base._PhysicsProcess(delta);
	// 	if (Engine.IsEditorHint())
	// 	{
	// 		this.SetPhysicsProcess(false);
	// 		return;
	// 	}
	// }

	//==================================================================================================================
	// METHODS
	//==================================================================================================================

	public void TestPlay()
	{
		this.Play();
	}

	public void Play()
	{
		this.Tween?.Kill();
		this.Tween = this.CreateTween();
		this.InitializeTween(this.Tween);
		this.Tween.SetLoops(this.Loops);
		this.Tween.SetParallel(this.Order == OrderEnum.Parallel);
		this.Tween.SetSpeedScale(this.SpeedScale);
		this.Tween.SetIgnoreTimeScale(this.IgnoreTimeScale);
		this.Tween.SetPauseMode(this.TweenPauseMode);
		this.Tween.SetProcessMode(this.TweenProcessMode);
		this.Tween.Play();
		this.Tween.Finished += () =>
		{
			this.Tween?.Kill();
			this.Tween = null;
			this.EmitSignalFinished();
		};
		this.EmitSignalStarted(this.Tween);
	}

	public void AddTweener(Tween tween)
	{
		Tween subtween = this.CreateTween();
		this.InitializeTween(subtween);
		tween.TweenSubtween(subtween);
	}

	private void InitializeTween(Tween tween)
	{
		this.GetChildren().OfType<ITweenimator>().ForEach(child => child.AddTweener(tween));
	}

	private void OnConnectSignalButtonPressed()
	{
		this.TriggerSignal?.Connect(new Callable(this, MethodName.Play), ConnectFlags.Persist);
		this.NotifyPropertyListChanged();
	}

	private void OnDisconnectSignalButtonPressed()
	{
		this.TriggerSignal?.Disconnect(new Callable(this, MethodName.Play));
		this.NotifyPropertyListChanged();
	}
}
