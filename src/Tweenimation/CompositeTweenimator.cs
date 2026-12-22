using System.Linq;
using Godot;
using Raele.GodotUtils.Extensions;

namespace Raele.GodotUtils.Tweenimation;

[Tool][GlobalClass]
public partial class CompositeTweenimator : Tweenimator
{
	//==================================================================================================================
	// STATICS & CONSTRUCTORS
	//==================================================================================================================

	// public static readonly string MyConstant = "";

	//==================================================================================================================
	// EXPORTS
	//==================================================================================================================

	[Export] public ExecutionModeEnum ExecutionMode = ExecutionModeEnum.Sequential;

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

	//==================================================================================================================
	// SIGNALS
	//==================================================================================================================

	//==================================================================================================================
	// INTERNAL TYPES
	//==================================================================================================================

	public enum ExecutionModeEnum : byte {
		Sequential,
		Parallel,
	}

	//==================================================================================================================
	// VIRTUALS & OVERRIDES
	//==================================================================================================================

	// public override string[] _GetConfigurationWarnings()
	// 	=> (base._GetConfigurationWarnings() ?? [])
	// 		.ToArray();

	// public override void _ValidateProperty(Godot.Collections.Dictionary property)
	// {
	// 	base._ValidateProperty(property);
	// 	switch (property["name"].AsString())
	// 	{
	// 		case nameof(this.PropName):
	// 			break;
	// 	}
	// }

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

	// public override void _Ready()
	// {
	// 	base._Ready();
	// 	if (Engine.IsEditorHint())
	// 		return;
	// }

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

	public override Tween CreateTween(Node subject)
	{
		Tween tween = base.CreateTween(subject);
		tween.SetLoops(this.Loops);
		tween.SetParallel(this.ExecutionMode == ExecutionModeEnum.Parallel);
		tween.SetSpeedScale(this.SpeedScale);
		tween.SetIgnoreTimeScale(this.IgnoreTimeScale);
		tween.SetPauseMode(this.TweenPauseMode);
		tween.SetProcessMode(this.TweenProcessMode);
		this.GetChildren()
			.OfType<Tweenimator>()
			.Select(child => child.CreateTween(subject))
			.ForEach(subtween => tween.TweenSubtween(subtween));
		return tween;
	}
}
