using System;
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

		public void LogError(
			string message,
			object? arg1 = default,
			object? arg2 = default,
			object? arg3 = default,
			object? arg4 = default,
			object? arg5 = default,
			object? arg6 = default,
			object? arg7 = default,
			object? arg8 = default,
			[CallerArgumentExpression(nameof(arg1))] string? arg1Name = null,
			[CallerArgumentExpression(nameof(arg2))] string? arg2Name = null,
			[CallerArgumentExpression(nameof(arg3))] string? arg3Name = null,
			[CallerArgumentExpression(nameof(arg4))] string? arg4Name = null,
			[CallerArgumentExpression(nameof(arg5))] string? arg5Name = null,
			[CallerArgumentExpression(nameof(arg6))] string? arg6Name = null,
			[CallerArgumentExpression(nameof(arg7))] string? arg7Name = null,
			[CallerArgumentExpression(nameof(arg8))] string? arg8Name = null,
			[CallerMemberName] string? memberName = null
		)
			=> GD.PushError([
				$"{self.GetType().Name}.{memberName}: {message}",
				arg1Name == null ? "" : $"\n ├ {{ {arg1Name} }} = {GetIdentityString(arg1)}",
				arg2Name == null ? "" : $"\n ├ {{ {arg2Name} }} = {GetIdentityString(arg2)}",
				arg3Name == null ? "" : $"\n ├ {{ {arg3Name} }} = {GetIdentityString(arg3)}",
				arg4Name == null ? "" : $"\n ├ {{ {arg4Name} }} = {GetIdentityString(arg4)}",
				arg5Name == null ? "" : $"\n ├ {{ {arg5Name} }} = {GetIdentityString(arg5)}",
				arg6Name == null ? "" : $"\n ├ {{ {arg6Name} }} = {GetIdentityString(arg6)}",
				arg7Name == null ? "" : $"\n ├ {{ {arg7Name} }} = {GetIdentityString(arg7)}",
				arg8Name == null ? "" : $"\n ├ {{ {arg8Name} }} = {GetIdentityString(arg8)}",
				$"\n └ {GetFrameString()} {GetTimeString()} @ {GetIdentityString(self)}",
				System.Environment.StackTrace,
				"\n"
			]);

		public void LogWarn(
			string message,
			object? arg1 = default,
			object? arg2 = default,
			object? arg3 = default,
			object? arg4 = default,
			object? arg5 = default,
			object? arg6 = default,
			object? arg7 = default,
			object? arg8 = default,
			[CallerArgumentExpression(nameof(arg1))] string? arg1Name = null,
			[CallerArgumentExpression(nameof(arg2))] string? arg2Name = null,
			[CallerArgumentExpression(nameof(arg3))] string? arg3Name = null,
			[CallerArgumentExpression(nameof(arg4))] string? arg4Name = null,
			[CallerArgumentExpression(nameof(arg5))] string? arg5Name = null,
			[CallerArgumentExpression(nameof(arg6))] string? arg6Name = null,
			[CallerArgumentExpression(nameof(arg7))] string? arg7Name = null,
			[CallerArgumentExpression(nameof(arg8))] string? arg8Name = null,
			[CallerMemberName] string? memberName = null
		)
			=> GD.PushWarning([
				$"{self.GetType().Name}.{memberName}: {message}",
				arg1Name == null ? "" : $"\n ├ {{ {arg1Name} }} = {GetIdentityString(arg1)}",
				arg2Name == null ? "" : $"\n ├ {{ {arg2Name} }} = {GetIdentityString(arg2)}",
				arg3Name == null ? "" : $"\n ├ {{ {arg3Name} }} = {GetIdentityString(arg3)}",
				arg4Name == null ? "" : $"\n ├ {{ {arg4Name} }} = {GetIdentityString(arg4)}",
				arg5Name == null ? "" : $"\n ├ {{ {arg5Name} }} = {GetIdentityString(arg5)}",
				arg6Name == null ? "" : $"\n ├ {{ {arg6Name} }} = {GetIdentityString(arg6)}",
				arg7Name == null ? "" : $"\n ├ {{ {arg7Name} }} = {GetIdentityString(arg7)}",
				arg8Name == null ? "" : $"\n ├ {{ {arg8Name} }} = {GetIdentityString(arg8)}",
				$"\n └ {GetFrameString()} {GetTimeString()} @ {GetIdentityString(self)}",
				"\n"
			]);

		public void LogDebug(
			string message,
			object? arg1 = default,
			object? arg2 = default,
			object? arg3 = default,
			object? arg4 = default,
			object? arg5 = default,
			object? arg6 = default,
			object? arg7 = default,
			object? arg8 = default,
			[CallerArgumentExpression(nameof(arg1))] string? arg1Name = null,
			[CallerArgumentExpression(nameof(arg2))] string? arg2Name = null,
			[CallerArgumentExpression(nameof(arg3))] string? arg3Name = null,
			[CallerArgumentExpression(nameof(arg4))] string? arg4Name = null,
			[CallerArgumentExpression(nameof(arg5))] string? arg5Name = null,
			[CallerArgumentExpression(nameof(arg6))] string? arg6Name = null,
			[CallerArgumentExpression(nameof(arg7))] string? arg7Name = null,
			[CallerArgumentExpression(nameof(arg8))] string? arg8Name = null,
			[CallerMemberName] string? memberName = null
		)
#if DEBUG
			=> GD.PrintRich([
				// $" {GetNextEmoji()} ",
				$"[bgcolor={GetNextColorCode()}]",
				$"{self.GetType().Name}.{memberName}: {message}",
				"[bgcolor=transparent]",
				$"[color=dim_gray]",
				arg1Name == null ? "" : $"\n ├ {{ {arg1Name} }}: {arg1?.GetType().Name ?? "<null>"} = {GetIdentityString(arg1)}",
				arg2Name == null ? "" : $"\n ├ {{ {arg2Name} }}: {arg2?.GetType().Name ?? "<null>"} = {GetIdentityString(arg2)}",
				arg3Name == null ? "" : $"\n ├ {{ {arg3Name} }}: {arg3?.GetType().Name ?? "<null>"} = {GetIdentityString(arg3)}",
				arg4Name == null ? "" : $"\n ├ {{ {arg4Name} }}: {arg4?.GetType().Name ?? "<null>"} = {GetIdentityString(arg4)}",
				arg5Name == null ? "" : $"\n ├ {{ {arg5Name} }}: {arg5?.GetType().Name ?? "<null>"} = {GetIdentityString(arg5)}",
				arg6Name == null ? "" : $"\n ├ {{ {arg6Name} }}: {arg6?.GetType().Name ?? "<null>"} = {GetIdentityString(arg6)}",
				arg7Name == null ? "" : $"\n ├ {{ {arg7Name} }}: {arg7?.GetType().Name ?? "<null>"} = {GetIdentityString(arg7)}",
				arg8Name == null ? "" : $"\n ├ {{ {arg8Name} }}: {arg8?.GetType().Name ?? "<null>"} = {GetIdentityString(arg8)}",
				$"\n ├ {{ this }}: {self.GetType().Name} = {GetIdentityString(self)}",
				$"\n └ {GetFrameString()} {GetTimeString()}",
				"\n"
			]);
#else
		{}
#endif

		// public void Assert(
		// 	[DoesNotReturnIf(false)] bool condition,
		// 	[CallerArgumentExpression(nameof(condition))] string? conditionExpression = null
		// )
		// {
		// 	System.Diagnostics.Debug.Assert(
		// 		condition,
		// 		$"\"{conditionExpression}\""
		// 		+ $"At: {GetIdentityString(self)} ({self.GetType().FullName})"
		// 		+ $"@ {GetFrameString()} {GetTimeString()}"
		// 	);
		// }

		// public void Assert(
		// 	object? condition,
		// 	[CallerArgumentExpression(nameof(condition))] string? conditionExpression = null
		// )
		// {
		// 	if (!OS.IsDebugBuild())
		// 	{
		// 		System.Diagnostics.Debug.Assert(condition != null);
		// 		return; // TODO Send analytics report
		// 	}
		// 	switch (condition)
		// 	{
		// 		case bool b when !b:
		// 		case byte @byte when @byte == 0:
		// 		case sbyte sb when sb == 0:
		// 		case short s when s == 0:
		// 		case int i when i == 0:
		// 		case long l when l == 0:
		// 		case ulong ul when ul == 0:
		// 		case float f when Math.Abs(f) < float.Epsilon:
		// 		case double d when Math.Abs(d) < double.Epsilon:
		// 		case decimal dec when dec == 0:
		// 		case char c when c == '\0':
		// 		case string str when string.IsNullOrEmpty(str):
		// 		case null:
		// 			GD.PushError(
		// 				$"Assertion failed: \"{conditionExpression}\"",
		// 				$"At: {GetIdentityString(self)} ({self.GetType().FullName})",
		// 				$"@ {GetFrameString()} {GetTimeString()}"
		// 			);
		// 			throw new Exception($"Assertion failed: \"{conditionExpression}\"");
		// 	}
		// }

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

	// private static readonly string[] EMOJI = new[]
	// {
	// 	"😀", "🥶", "💩", "😈", "💀", "🤡", "👹", "👻", "👾", "🤖", "❤️", "💥",
	// 	"🐵", "🐶", "🐺", "🦊", "🐱", "🦁", "🐯", "🦄", "🐴", "🐗", "🫎", "🐮", "🐷", "🐭", "🐹", "🐰", "🐻", "🐻‍❄️", "🐨", "🐼", "🐔", "🐸", "🐲", "🐞", "🦠", "🌹", "🌼", "🌳", "🌴", "🌵", "🍁", "🍄",
	// 	"🍇", "🍈", "🍉", "🍊", "🍋", "🍌", "🍍", "🥭", "🍎", "🍏",
	// 	"🍐", "🍑", "🍒", "🍓", "🥝", "🥥", "🥑", "🍅", "🥔", "🥕", "🌽", "🌶️", "🫑", "🥒", "🥬", "🥦", "🧄", "🧅",
	// 	"🍕", "🌭", "🥪", "🍔", "🍟", "🥗", "🍿", "🍩", "🍪", "🍫", "🍬", "🍭", "🍵", "🥤", "🍶", "🍺", "🍻", "🥂", "🍷", "🥃", "🍸", "🍹", "🧃", "🧉", "🧊",
	// };
	// private static int emojiIndex = 0;
	// private static string GetNextEmoji() => EMOJI[emojiIndex = (emojiIndex + 1) % EMOJI.Length];

	private const int COLOR_COUNT = 23;
	private const int COLOR_STEP = 3;
	private static readonly Color[] COLORS = Enumerable.Range(0, COLOR_COUNT)
		.Select(i => Color.FromHsv(i * COLOR_STEP / (float) COLOR_COUNT, 1f, .2f))
		.ToArray();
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
	private static string GetIdentityString(object? @object)
		=> @object == null ? "null"
			: @object.GetType().IsPrimitive ? $"{@object}"
			: @object is string str ? $"\"{str}\""
			: @object is Array sysarray ? $"<{@object.GetType().GenericTypeArguments.Select(type => type.Name).JoinIntoString(", ")}>[{string.Join(", ", sysarray)}]"
			: @object is Godot.Collections.Array gdarray ? $"<{nameof(Variant)}>[{string.Join(", ", gdarray)}]"
			: @object is Node node ? $"[hint=\"{node.GetPath()}\"]{node}[/hint]"
			: @object is Resource res ? $"[hint=\"{res.ResourcePath}\"]{(!res.ResourceName.IsWhiteSpace() ? $"\"{res.ResourceName}\"" : res)}[/hint]"
			: @object is Variant variant ? $"<{variant.VariantType}>({variant})"
			: $"{@object}";
}
