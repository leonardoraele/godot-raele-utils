using System;
using Godot;

namespace Raele.GodotUtils.Extensions;

public static class CallableExtensionMethods
{
	extension(Callable)
	{
		public static Callable NOOP => Callable.From(() => {});

		public static Callable From(Delegate @delegate)
		{
			if (@delegate.Target is GodotObject target)
				return new Callable(target, @delegate.Method.Name);
			else switch (@delegate.Method.GetParameters().Length)
			{
				case 0:
					return Callable.From(() => @delegate.DynamicInvoke());
				case 1:
					return Callable.From((Variant arg) => @delegate.DynamicInvoke(arg));
				case 2:
					return Callable.From((Variant arg1, Variant arg2) => @delegate.DynamicInvoke(arg1, arg2));
				case 3:
					return Callable.From((Variant arg1, Variant arg2, Variant arg3) => @delegate.DynamicInvoke(arg1, arg2, arg3));
				case 4:
					return Callable.From((Variant arg1, Variant arg2, Variant arg3, Variant arg4) => @delegate.DynamicInvoke(arg1, arg2, arg3, arg4));
				case 5:
					return Callable.From((Variant arg1, Variant arg2, Variant arg3, Variant arg4, Variant arg5) => @delegate.DynamicInvoke(arg1, arg2, arg3, arg4, arg5));
				case 6:
					return Callable.From((Variant arg1, Variant arg2, Variant arg3, Variant arg4, Variant arg5, Variant arg6) => @delegate.DynamicInvoke(arg1, arg2, arg3, arg4, arg5, arg6));
				case 7:
					return Callable.From((Variant arg1, Variant arg2, Variant arg3, Variant arg4, Variant arg5, Variant arg6, Variant arg7) => @delegate.DynamicInvoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7));
				case 8:
					return Callable.From((Variant arg1, Variant arg2, Variant arg3, Variant arg4, Variant arg5, Variant arg6, Variant arg7, Variant arg8) => @delegate.DynamicInvoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8));
				case 9:
					return Callable.From((Variant arg1, Variant arg2, Variant arg3, Variant arg4, Variant arg5, Variant arg6, Variant arg7, Variant arg8, Variant arg9) => @delegate.DynamicInvoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9));
				default:
					throw new InvalidOperationException($"Failed to convert delegate {@delegate.GetType().Name} to Godot.Callable. Cause: Unsupported number of parameters. Supported: 0-9. Actual: {@delegate.Method.GetParameters().Length}");
			}
		}
	}
}
