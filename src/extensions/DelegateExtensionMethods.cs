using System;

namespace Raele.GodotUtils.Extensions;

public static class DelegateExtensionMethods
{
	extension(Action)
	{
		public static Action Noop => () => {};
	}
}
