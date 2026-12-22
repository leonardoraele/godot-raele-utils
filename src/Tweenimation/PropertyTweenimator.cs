using System;
using System.Linq;
using Godot;
using Raele.GodotUtils.Adapters;
using Raele.GodotUtils.Extensions;

namespace Raele.GodotUtils.Tweenimation;

[Tool][GlobalClass]
public partial class PropertyTweenimator : Tweenimator
{
	//==================================================================================================================
	// STATICS & CONSTRUCTORS
	//==================================================================================================================

	// public static readonly string MyConstant = "";

	//==================================================================================================================
	// EXPORTS
	//==================================================================================================================

	[Export] public string Property
		{ get; set { field = value; this.NotifyPropertyListChanged(); } }
		= "";
	[Export] public InitialValueStrategyEnum InitialValueStrategy
		{ get; set { field = value; this.NotifyPropertyListChanged(); } }
		= InitialValueStrategyEnum.Current;
	[Export] public Variant InitialValue;
	[Export] public Variant FinalValue;
	[Export] public bool RelativeValue;
	[Export(PropertyHint.Range, "0,2,0.001,or_greater,suffix:s")] public float Duration = 1f;
	[Export] public Tween.TransitionType Transition = Tween.TransitionType.Linear;
	[Export] public Tween.EaseType Ease = Tween.EaseType.InOut;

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

	//======================================================================================================================
	// INTERNAL TYPES
	//======================================================================================================================

	public enum InitialValueStrategyEnum : byte {
		None,
		Current,
		Constant,
		// Adaptive,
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
		string prop = property["name"].AsString();
		switch (property["name"].AsString())
		{
			case nameof(this.Property):
				string[] properties = this.GetSubjects()
					.Select(subject => subject.GetPropertyListAdapted().ToHashSet())
					.Aggregate((acc, props) =>
					{
						acc.IntersectWith(props);
						return acc;
					})
					.Select(prop => prop.Name)
					.ToArray();
				Array.Sort(properties);
				property["hint"] = (long) PropertyHint.EnumSuggestion;
				property["hint_string"] = properties.JoinIntoString(",");
				break;
			case nameof(this.InitialValue):
			case nameof(this.FinalValue):
				if (
					property["name"].AsString() == nameof(this.InitialValue)
					&& this.InitialValueStrategy != InitialValueStrategyEnum.Constant
				)
				{
					property["usage"] = (long) PropertyUsageFlags.None;
					break;
				}
				Variant.Type type = this.GetSubjects()
					.SelectMany(subject => subject.GetPropertyList())
					.Where(prop => prop["name"].AsString() == this.Property)
					.Select(prop => prop["type"].AsVariantType())
					.FirstOrDefault(Variant.Type.Nil);
				if (!this.InitialValue.VariantType.IsConvertibleTo(type))
					this.InitialValue = type.DefaultValue;
				if (!this.FinalValue.VariantType.IsConvertibleTo(type))
					this.FinalValue = type.DefaultValue;
				property["type"] = (long) type;
				if (type == Variant.Type.Nil)
					property["usage"] = (long) PropertyUsageFlags.Default | (long) PropertyUsageFlags.NilIsVariant;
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

	public override Tween CreateTween(Node subject)
	{
		Tween tween = base.CreateTween(subject);
		PropertyTweener tweener = tween.TweenProperty(subject, this.Property, this.FinalValue, this.Duration)
			.SetTrans(this.Transition)
			.SetEase(this.Ease);
		if (this.RelativeValue)
			tweener.AsRelative();
		switch (this.InitialValueStrategy)
		{
			case InitialValueStrategyEnum.Current:
				tweener.FromCurrent();
				break;
			case InitialValueStrategyEnum.Constant:
				tweener.From(this.InitialValue);
				break;
		}
		return tween;
	}
}
