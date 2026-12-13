using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Raele.GodotUtils.Extensions;

public static class GodotCollectionExtensionMethods
{
	extension<[MustBeVariant] T>(IEnumerable<T> sequence)
	{
		public Godot.Collections.Array ToGodotArray() => [..sequence.Select(item => Variant.From(item))];
		public Godot.Collections.Array<T> ToGodotArrayT() => [..sequence];
	}

	extension<[MustBeVariant] TKey, [MustBeVariant] TValue>(IEnumerable<KeyValuePair<TKey, TValue>> self) where TKey : notnull
	{
		public Godot.Collections.Dictionary ToGodotDictionary()
			=> self.ToDictionary().ToGodotDictionary();

		public Godot.Collections.Dictionary<TKey, TValue> ToGodotDictionaryT()
			=> self.ToDictionary().ToGodotDictionaryT();
	}
}
