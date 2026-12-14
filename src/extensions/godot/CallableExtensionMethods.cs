using System;
using System.Threading.Tasks;
using Godot;

namespace Raele.GodotUtils.Extensions;

public static class CallableExtensionMethods
{
	extension(Callable)
	{
		public static Callable NOOP => Callable.From(() => { });

		public static Callable FromAsync(Func<Task> action) => Callable.From(() => action().ToGodotTask());
	}
	extension(Delegate self)
	{
		public Callable ToCallable()
		{
			if (self.Target is GodotObject target)
				return new Callable(target, self.Method.Name);
			else if (self.Target != null)
				throw new InvalidOperationException($"Failed to convert delegate {self.GetType().Name} to Godot.Callable. Cause: Mandatory requirement not met. Requirement: Delegate target must be a GodotObject. Actual: {self.Target.GetType().FullName}");
			else switch (self.Method.GetParameters().Length)
			{
				case 0:
					return Callable.From(() => self.DynamicInvoke());
				case 1:
					return Callable.From((Variant arg) => self.DynamicInvoke(arg));
				case 2:
					return Callable.From((Variant arg1, Variant arg2) => self.DynamicInvoke(arg1, arg2));
				case 3:
					return Callable.From((Variant arg1, Variant arg2, Variant arg3) => self.DynamicInvoke(arg1, arg2, arg3));
				case 4:
					return Callable.From((Variant arg1, Variant arg2, Variant arg3, Variant arg4) => self.DynamicInvoke(arg1, arg2, arg3, arg4));
				case 5:
					return Callable.From((Variant arg1, Variant arg2, Variant arg3, Variant arg4, Variant arg5) => self.DynamicInvoke(arg1, arg2, arg3, arg4, arg5));
				case 6:
					return Callable.From((Variant arg1, Variant arg2, Variant arg3, Variant arg4, Variant arg5, Variant arg6) => self.DynamicInvoke(arg1, arg2, arg3, arg4, arg5, arg6));
				case 7:
					return Callable.From((Variant arg1, Variant arg2, Variant arg3, Variant arg4, Variant arg5, Variant arg6, Variant arg7) => self.DynamicInvoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7));
				case 8:
					return Callable.From((Variant arg1, Variant arg2, Variant arg3, Variant arg4, Variant arg5, Variant arg6, Variant arg7, Variant arg8) => self.DynamicInvoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8));
				case 9:
					return Callable.From((Variant arg1, Variant arg2, Variant arg3, Variant arg4, Variant arg5, Variant arg6, Variant arg7, Variant arg8, Variant arg9) => self.DynamicInvoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9));
				default:
					throw new InvalidOperationException($"Failed to convert delegate {self.GetType().Name} to Godot.Callable. Cause: Unsupported number of parameters. Supported: 0-9. Actual: {self.Method.GetParameters().Length}");
			}
		}
	}
}
