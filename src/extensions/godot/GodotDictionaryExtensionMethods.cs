using System.Collections.Generic;
using Godot;

namespace Raele.GodotUtils.Extensions;

public static class GodotDictionaryExtensionMethods
{
	extension<[MustBeVariant] TKey, [MustBeVariant] TValue>(Dictionary<TKey, TValue> dictionary) where TKey : notnull
	{
		public Godot.Collections.Dictionary ToGodotDictionary()
		{
			Godot.Collections.Dictionary godotDict = new();
			foreach (KeyValuePair<TKey, TValue> pair in dictionary)
			{
				godotDict[Variant.From(pair.Key)] = Variant.From(pair.Value);
			}
			return godotDict;
		}
		public Godot.Collections.Dictionary<TKey, TValue> ToGodotDictionaryT()
		{
			Godot.Collections.Dictionary<TKey, TValue> godotDict = new();
			foreach (KeyValuePair<TKey, TValue> pair in dictionary)
			{
				godotDict[pair.Key] = pair.Value;
			}
			return godotDict;
		}
	}

	extension (Godot.Collections.Dictionary self)
	{
		public Godot.Collections.Dictionary MergeWith(params Godot.Collections.Dictionary[] others)
		{
			foreach (Godot.Collections.Dictionary other in others)
				self.Merge(other);
			return self;
		}
	}

	extension<[MustBeVariant] TKey, [MustBeVariant] TValue>(Godot.Collections.Dictionary<TKey, TValue> self) where TKey : notnull
	{
		public Godot.Collections.Dictionary<TKey, TValue> MergeWith(params Godot.Collections.Dictionary<TKey, TValue>[] others)
		{
			foreach (Godot.Collections.Dictionary<TKey, TValue> other in others)
				self.Merge(other);
			return self;
		}
	}
}
