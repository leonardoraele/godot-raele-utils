using System.Collections.Generic;
using Godot;
using Raele.GodotUtils.Extensions;

namespace Raele.GodotUtils.Tweenimation;

[Tool]
public partial class Tweenimator : Node
{
	//==================================================================================================================
	// STATICS & CONSTRUCTORS
	//==================================================================================================================

	// public static readonly string MyConstant = "";

	//==================================================================================================================
	// EXPORTS
	//==================================================================================================================

	[ExportToolButton("Play")] public Callable PlayButton => Callable.From(this.OnPlayButtonPressed);

	//==================================================================================================================
	// FIELDS
	//==================================================================================================================

	private HashSet<Tween> PlayingTweens = [];

	//==================================================================================================================
	// COMPUTED PROPERTIES
	//==================================================================================================================



	//==================================================================================================================
	// SIGNALS
	//==================================================================================================================

	[Signal] public delegate void StartedEventHandler(Tween tween);
	[Signal] public delegate void FinishedEventHandler();

	//==================================================================================================================
	// INTERNAL TYPES
	//==================================================================================================================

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

	private void OnPlayButtonPressed()
	{
		this.Play();
	}

	public void Play()
	{
		foreach (Node subject in this.GetSubjects())
		{
			Tween tween = this.CreateTween(subject);
			this.PlayingTweens.Add(tween);
			tween.Finished += () =>
			{
				this.PlayingTweens.Remove(tween);
				if (this.PlayingTweens.Count == 0)
					this.EmitSignalFinished();
			};
			tween.Play();
			this.EmitSignalStarted(tween);
		}
	}

	public void Stop()
	{
		this.PlayingTweens.ForEach(tween => tween.Kill());
		this.PlayingTweens.Clear();
	}

	public virtual Node[] GetSubjects()
	{
		Node? parent = this.GetParent();
		if (parent == null)
			return [];
		return parent is Tweenimator t
			? t.GetSubjects()
			: [parent];
	}

	public virtual Tween CreateTween(Node subject)
		=> subject.CreateTween();
}
