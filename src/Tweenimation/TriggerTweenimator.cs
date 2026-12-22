using System.Linq;
using Godot;
using Raele.GodotUtils.Extensions;

namespace Raele.GodotUtils.Tweenimation;

[Tool][GlobalClass]
public partial class TriggerTweenimator : CompositeTweenimator
{
	//==================================================================================================================
	// STATICS & CONSTRUCTORS
	//==================================================================================================================

	// public static readonly string MyConstant = "";

	//==================================================================================================================
	// EXPORTS
	//==================================================================================================================

	[Export] public Node? SignalEmitter
		{ get; set { field = value; this.NotifyPropertyListChanged(); } }
	[Export] public string SignalToListen
		{ get; set { field = value; this.NotifyPropertyListChanged(); } }
		= "";

	//==================================================================================================================
	// FIELDS
	//==================================================================================================================

	//==================================================================================================================
	// COMPUTED PROPERTIES
	//==================================================================================================================

	public Signal? Signal => this.SignalEmitter?.GetSignalList()
			.Select(signal => signal["name"].AsString())
			.Any(signalName => signalName == this.SignalToListen)
			== true
		? new Signal(this.SignalEmitter, this.SignalToListen)
		: null;

	//==================================================================================================================
	// SIGNALS
	//==================================================================================================================

	//==================================================================================================================
	// INTERNAL TYPES
	//==================================================================================================================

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
			case nameof(this.SignalToListen):
				if (this.SignalEmitter == null)
					break;
				string[] signals = this.SignalEmitter.GetSignalList()
					.Select(signal => signal["name"].AsString())
					.ToArray();
				property["type"] = (long) Variant.Type.String;
				property["hint"] = (long) PropertyHint.EnumSuggestion;
				property["hint_string"] = signals.Join(",");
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
		Error? error = this.SignalEmitter?.Connect(this.SignalToListen, Callable.From(this.Play));
		if (error != Error.Ok)
			this.LogWarn("Failed to connect signal.", this.SignalEmitter, this.SignalToListen, error);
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

}
