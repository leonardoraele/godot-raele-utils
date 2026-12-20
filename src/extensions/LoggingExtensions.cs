using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;

namespace Raele.GodotUtils.Extensions;

public static class LoggingExtensions
{
	extension(object self)
	{
		// public void DebugLog(string message)
		// 	=> Callable.From(() => GD.PrintRich([
		// 		$"[bgcolor={GetNextColorCode()}]",
		// 		message,
		// 		$"[color=dim_gray]",
		// 		$"\n └ {GetFrameString()} {GetTimeString()} @ {GetIdentityString(self)}"
		// 		// $"\n\t[hint={detailsObj.ToString().ToJsonString()}]{message}[/hint]"
		// 	])).CallDeferred();

		// public void DebugLog(string message, Variant arg, [CallerArgumentExpression(nameof(arg))] string argName = "")
		// 	=> Callable.From(() => GD.PrintRich([
		// 		$"[bgcolor={GetNextColorCode()}]",
		// 		message,
		// 		$"[color=dim_gray]",
		// 		$"\n ├ \"{argName}\" = {arg}",
		// 		$"\n └ {GetFrameString()} {GetTimeString()} @ {GetIdentityString(self)}"
		// 		// $"\n\t[hint={detailsObj.ToString().ToJsonString()}]{message}[/hint]"
		// 	])).CallDeferred();

		public void DebugLog(
			string message,
			Variant arg1 = default,
			Variant arg2 = default,
			Variant arg3 = default,
			Variant arg4 = default,
			Variant arg5 = default,
			Variant arg6 = default,
			Variant arg7 = default,
			Variant arg8 = default,
			[CallerArgumentExpression(nameof(arg1))] string? arg1Name = null,
			[CallerArgumentExpression(nameof(arg2))] string? arg2Name = null,
			[CallerArgumentExpression(nameof(arg3))] string? arg3Name = null,
			[CallerArgumentExpression(nameof(arg4))] string? arg4Name = null,
			[CallerArgumentExpression(nameof(arg5))] string? arg5Name = null,
			[CallerArgumentExpression(nameof(arg6))] string? arg6Name = null,
			[CallerArgumentExpression(nameof(arg7))] string? arg7Name = null,
			[CallerArgumentExpression(nameof(arg8))] string? arg8Name = null
		)
			=> Callable.From(() => GD.PrintRich([
				$"[bgcolor={GetNextColorCode()}]",
				message,
				$"[color=dim_gray]",
				arg1Name == null ? "" : $"\n ├ \"{arg1Name}\" = {arg1}",
				arg2Name == null ? "" : $"\n ├ \"{arg2Name}\" = {arg2}",
				arg3Name == null ? "" : $"\n ├ \"{arg3Name}\" = {arg3}",
				arg4Name == null ? "" : $"\n ├ \"{arg4Name}\" = {arg4}",
				arg5Name == null ? "" : $"\n ├ \"{arg5Name}\" = {arg5}",
				arg6Name == null ? "" : $"\n ├ \"{arg6Name}\" = {arg6}",
				arg7Name == null ? "" : $"\n ├ \"{arg7Name}\" = {arg7}",
				arg8Name == null ? "" : $"\n ├ \"{arg8Name}\" = {arg8}",
				$"\n └ {GetFrameString()} {GetTimeString()} @ {self.GetType().Name}: {GetIdentityString(self)}"
				// $"\n\t[hint={detailsObj.ToString().ToJsonString()}]{message}[/hint]"
			])).CallDeferred();

		// public void DebugLog(string message, params object[] details)
		// 	=> Callable.From(() => GD.PrintRich([
		// 		$"[bgcolor={GetNextColorCode()}]",
		// 		message,
		// 		$"[color=dim_gray]",
		// 		..details.Select(@object => $"\n ├ {@object}"),
		// 		$"\n └ {GetFrameString()} {GetTimeString()} @ {GetIdentityString(self)}"
		// 		// $"\n\t[hint={detailsObj.ToString().ToJsonString()}]{message}[/hint]"
		// 	])).CallDeferred();
	}

	private static readonly Color[] COLORS = Enumerable.Range(0, 8).Select(i => Color.FromHsv(i / 8f, 1f, .2f)).ToArray();
	private static int colorIndex = 0;
	private static string GetNextColorCode() => COLORS[colorIndex = (colorIndex + 3) % COLORS.Length].ToHtml();

	// private static IEnumerable<string> ToChunks(string message, int size = 80)
	// 	// => message.Chunk(80).Select(chars => new string(chars)) // -TODO Bechmark performance of this vs current implementation
	// 	=> Enumerable.Range(0, message.Length / size + 1)
	// 		.Select(i => message.Substring(i * size, Math.Min(size, message.Length - i * size)));

	private static string GetFrameString()
		=> $"#{Engine.GetPhysicsFrames():N0}";
	private static string GetTimeString()
		=> DateTime.Now.ToString("HH:mm:ss.fff");
	private static string GetIdentityString(object @object)
		=> @object is Node node ? $"\"{node.GetPath()}\""
			: @object is Resource res ? $"\"{(!res.ResourceName.IsWhiteSpace() ? res.ResourceName : Path.GetFileName(res.ResourcePath))}\" {{{res.GetRid()}}}"
			: $"{@object}";
}
