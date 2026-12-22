using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Raele.GodotUtils.Extensions;

public static class LinkedListExtensionMethods
{
	extension<T>(LinkedList<T> self)
	{
		public T? PopFirstOrDefault(T? defaultValue = default)
		{
			if (self.Count == 0)
				return defaultValue;
			return self.PopFirst();
		}

		public T PopFirst()
		{
			T value = self.First();
			self.RemoveFirst();
			return value;
		}

		public bool TryPopFirst([MaybeNullWhen(false)] out T value)
		{
			if (self.Count == 0)
			{
				value = default;
				return false;
			}
			value = self.PopFirst();
			return true;
		}

		public T? PopLastOrDefault(T? defaultValue = default)
		{
			if (self.Count == 0)
				return defaultValue;
			return self.PopLast();
		}

		public T PopLast()
		{
			T value = self.Last();
			self.RemoveLast();
			return value;
		}

		public bool TryPopLast([MaybeNullWhen(false)] out T value)
		{
			if (self.Count == 0)
			{
				value = default;
				return false;
			}
			value = self.PopLast();
			return true;
		}
	}
}
