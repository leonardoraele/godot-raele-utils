using System;

namespace Raele.GodotUtils.Extensions;

public static class MathExtensionMethods
{
	extension (Math)
	{
		public static sbyte FloorB(double value) => (sbyte) Math.Floor(value);
		public static sbyte FloorB(decimal value) => (sbyte) Math.Floor(value);
		public static short FloorS(double value) => (short) Math.Floor(value);
		public static short FloorS(decimal value) => (short) Math.Floor(value);
		public static int FloorI(double value) => (int) Math.Floor(value);
		public static int FloorI(decimal value) => (int) Math.Floor(value);
		public static long FloorL(double value) => (long) Math.Floor(value);
		public static long FloorL(decimal value) => (long) Math.Floor(value);

		public static sbyte CeilingB(double value) => (sbyte) Math.Ceiling(value);
		public static sbyte CeilingB(decimal value) => (sbyte) Math.Ceiling(value);
		public static short CeilingS(double value) => (short) Math.Ceiling(value);
		public static short CeilingS(decimal value) => (short) Math.Ceiling(value);
		public static int CeilingI(double value) => (int) Math.Ceiling(value);
		public static int CeilingI(decimal value) => (int) Math.Ceiling(value);
		public static long CeilingL(double value) => (long) Math.Ceiling(value);
		public static long CeilingL(decimal value) => (long) Math.Ceiling(value);

		public static sbyte RoundB(double value, MidpointRounding mode = default) => (sbyte) Math.Round(value, mode);
		public static sbyte RoundB(decimal value, MidpointRounding mode = default) => (sbyte) Math.Round(value, mode);
		public static short RoundS(double value, MidpointRounding mode = default) => (short) Math.Round(value, mode);
		public static short RoundS(decimal value, MidpointRounding mode = default) => (short) Math.Round(value, mode);
		public static int RoundI(double value, MidpointRounding mode = default) => (int) Math.Round(value, mode);
		public static int RoundI(decimal value, MidpointRounding mode = default) => (int) Math.Round(value, mode);
		public static long RoundL(double value, MidpointRounding mode = default) => (long) Math.Round(value, mode);
		public static long RoundL(decimal value, MidpointRounding mode = default) => (long) Math.Round(value, mode);
	}

	extension (MathF)
	{
		public static sbyte FloorB(float value) => (sbyte) MathF.Floor(value);
		public static short FloorS(float value) => (short) MathF.Floor(value);
		public static int FloorI(float value) => (int) MathF.Floor(value);
		public static long FloorL(float value) => (long) MathF.Floor(value);

		public static sbyte CeilingB(float value) => (sbyte) MathF.Ceiling(value);
		public static short CeilingS(float value) => (short) MathF.Ceiling(value);
		public static int CeilingI(float value) => (int) MathF.Ceiling(value);
		public static long CeilingL(float value) => (long) MathF.Ceiling(value);

		public static sbyte RoundB(float value, MidpointRounding mode = default) => (sbyte) MathF.Round(value, mode);
		public static short RoundS(float value, MidpointRounding mode = default) => (short) MathF.Round(value, mode);
		public static int RoundI(float value, MidpointRounding mode = default) => (int) MathF.Round(value, mode);
		public static long RoundL(float value, MidpointRounding mode = default) => (long) MathF.Round(value, mode);
	}
}
