using System.Collections.Generic;
using System.Linq;
using Godot;
using Raele.GodotUtils.Extensions;

namespace Raele.GodotUtils.Adapters;

public record PropertyInfo
{
	//==================================================================================================================
	// STATICS
	//==================================================================================================================

	public static Godot.Collections.Dictionary ToGodotDictionary(PropertyInfo subject)
		=> subject.Dictionary.Duplicate();
	public static PropertyInfo FromGodotDictionary(Godot.Collections.Dictionary dict)
		=> new(dict);

	public static void Set(
		Godot.Collections.Dictionary dict,
		string? name = null,
		string? className = null,
		Variant.Type? type = null,
		PropertyHint? hint = null,
		string? hintString = null,
		PropertyUsageFlags? usage = null,
		Variant? defaultValue = null
	)
	{
		if (name != null)           dict["name"] = name;
		if (className != null)      dict["class_name"] = className;
		if (type != null)           dict["type"] = (long) type.Value;
		if (hint != null)           dict["hint"] = (long) hint.Value;
		if (hintString != null)     dict["hint_string"] = hintString;
		if (usage != null)          dict["usage"] = (long) usage.Value;
		if (defaultValue != null)   dict["default_value"] = defaultValue.Value;
	}

	public PropertyInfo()
		=> this.Dictionary = new();
	public PropertyInfo(Godot.Collections.Dictionary dict)
		=> this.Dictionary = dict.Duplicate();
	public PropertyInfo(PropertyInfo other)
		=> this.Dictionary = other.Dictionary.Duplicate();

	//==================================================================================================================
	// FIELDS
	//==================================================================================================================

	public Godot.Collections.Dictionary Dictionary;

	//==================================================================================================================
	// COMPUTED PROPERTIES
	//==================================================================================================================

	public string Name
	{
		get => Dictionary["name"].AsString();
		init => Dictionary["name"] = value;
	}
	public string ClassName
	{
		get => Dictionary.GetValueOrDefault("class_name", "").AsString();
		init => Dictionary["class_name"] = value;
	}
	public Variant.Type Type
	{
		get => Dictionary.GetValueOrDefault("type", (long) Variant.Type.Nil).AsVariantType();
		init => Dictionary["type"] = (long) value;
	}
	public PropertyHint Hint
	{
		get => Dictionary.GetValueOrDefault("hint", (long) PropertyHint.None).AsPropertyHint();
		init => Dictionary["hint"] = (long) value;
	}
	public string HintString
	{
		get => Dictionary.GetValueOrDefault("hint_string", "").AsString();
		init => Dictionary["hint_string"] = value;
	}
	public PropertyUsageFlags Usage
	{
		get => Dictionary.GetValueOrDefault("usage", (long) PropertyUsageFlags.Default).AsPropertyUsageFlags();
		init => Dictionary["usage"] = (long) value;
	}
	public Variant DefaultValue
	{
		get => Dictionary.GetValueOrDefault("default_value", Variant.NULL);
		init => Dictionary["default_value"] = value;
	}

	public bool HasName => this.Dictionary.ContainsKey("name");
	public bool HasClassName => this.Dictionary.ContainsKey("class_name");
	public bool HasType => this.Dictionary.ContainsKey("type");
	public bool HasHint => this.Dictionary.ContainsKey("hint");
	public bool HasHintString => this.Dictionary.ContainsKey("hint_string");
	public bool HasUsage => this.Dictionary.ContainsKey("usage");
	public bool HasDefaultValue => this.Dictionary.ContainsKey("default_value");

	//==================================================================================================================
	// METHODS
	//==================================================================================================================
}

public static class PropertyInfoExtensionMethods
{
	extension (GodotObject self)
	{
		public PropertyInfo[] GetPropertyListAdapted() => self.GetPropertyList()
			.Select(PropertyInfo.FromGodotDictionary)
			.ToArray();
	}
}
