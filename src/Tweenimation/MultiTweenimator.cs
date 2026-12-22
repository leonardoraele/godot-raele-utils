using System;
using System.Linq;
using Godot;

namespace Raele.GodotUtils.Tweenimation;

[Tool][GlobalClass]
public partial class MultiTweenimator : Tweenimator
{
	//==================================================================================================================
	// STATICS & CONSTRUCTORS
	//==================================================================================================================

	// public static readonly string MyConstant = "";

	//==================================================================================================================
	// EXPORTS
	//==================================================================================================================

	[Export] public ModeEnum Mode
		{ get; set { field = value; this.NotifyPropertyListChanged(); } }
		= ModeEnum.Static;
	[Export] public Node[] Subjects = [];
	[Export] public Node? Parent;
	[Export] public Node? Placeholder;
	[Export] public string GroupName = "";

	//==================================================================================================================
	// FIELDS
	//==================================================================================================================



	//==================================================================================================================
	// COMPUTED PROPERTIES
	//==================================================================================================================



	//==================================================================================================================
	// SIGNALS
	//==================================================================================================================

	// [Signal] public delegate void EventHandler()

	//==================================================================================================================
	// INTERNAL TYPES
	//==================================================================================================================

	public enum ModeEnum {
		Static,
		DynamicChildren,
		DynamicPlaceholder,
		DynamicGroup,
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
			case nameof(this.Subjects):
				if (this.Mode != ModeEnum.Static)
					property["usage"] = (long) PropertyUsageFlags.None;
				break;
			case nameof(this.Parent):
				if (this.Mode != ModeEnum.DynamicChildren)
					property["usage"] = (long) PropertyUsageFlags.None;
				break;
			case nameof(this.Placeholder):
				if (this.Mode != ModeEnum.DynamicPlaceholder)
					property["usage"] = (long) PropertyUsageFlags.None;
				break;
			case nameof(this.GroupName):
				if (this.Mode != ModeEnum.DynamicGroup)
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

	public override Node[] GetSubjects()
	{
		switch (this.Mode)
		{
			case ModeEnum.Static:
				return this.Subjects;
			case ModeEnum.DynamicChildren:
				return this.Parent?.GetChildren().ToArray() ?? [];
			case ModeEnum.DynamicPlaceholder:
				// TODO
				throw new NotImplementedException();
			case ModeEnum.DynamicGroup:
				return this.GetTree().GetNodesInGroup(this.GroupName).ToArray();
		}
		return [];
	}
}
