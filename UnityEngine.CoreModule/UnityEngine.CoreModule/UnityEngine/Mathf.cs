using System;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngineInternal;

namespace UnityEngine
{
	// Token: 0x020000DD RID: 221
	[NativeHeader("Runtime/Math/PerlinNoise.h")]
	[NativeHeader("Runtime/Utilities/BitUtility.h")]
	[Il2CppEagerStaticClassConstruction]
	[NativeHeader("Runtime/Math/FloatConversion.h")]
	[NativeHeader("Runtime/Math/ColorSpaceConversion.h")]
	public struct Mathf
	{
		// Token: 0x060004B5 RID: 1205
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool IsPowerOfTwo(int value);

		// Token: 0x060004B6 RID: 1206
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern int NextPowerOfTwo(int value);

		// Token: 0x060004B7 RID: 1207
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern float GammaToLinearSpace(float value);

		// Token: 0x060004B8 RID: 1208 RVA: 0x0000BF08 File Offset: 0x0000A108
		[FreeFunction(IsThreadSafe = true)]
		public static Color CorrelatedColorTemperatureToRGB(float kelvin)
		{
			Color color;
			Mathf.CorrelatedColorTemperatureToRGB_Injected(kelvin, out color);
			return color;
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0000BF20 File Offset: 0x0000A120
		public static float Sin(float f)
		{
			return (float)Math.Sin((double)f);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0000BF3C File Offset: 0x0000A13C
		public static float Cos(float f)
		{
			return (float)Math.Cos((double)f);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0000BF58 File Offset: 0x0000A158
		public static float Tan(float f)
		{
			return (float)Math.Tan((double)f);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0000BF74 File Offset: 0x0000A174
		public static float Acos(float f)
		{
			return (float)Math.Acos((double)f);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0000BF90 File Offset: 0x0000A190
		public static float Atan(float f)
		{
			return (float)Math.Atan((double)f);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0000BFAC File Offset: 0x0000A1AC
		public static float Atan2(float y, float x)
		{
			return (float)Math.Atan2((double)y, (double)x);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0000BFC8 File Offset: 0x0000A1C8
		public static float Sqrt(float f)
		{
			return (float)Math.Sqrt((double)f);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0000BFE4 File Offset: 0x0000A1E4
		public static float Abs(float f)
		{
			return Math.Abs(f);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0000BFFC File Offset: 0x0000A1FC
		public static int Abs(int value)
		{
			return Math.Abs(value);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0000C014 File Offset: 0x0000A214
		public static float Min(float a, float b)
		{
			return (a < b) ? a : b;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0000C030 File Offset: 0x0000A230
		public static float Min(params float[] values)
		{
			int num = values.Length;
			bool flag = num == 0;
			float num2;
			if (flag)
			{
				num2 = 0f;
			}
			else
			{
				float num3 = values[0];
				for (int i = 1; i < num; i++)
				{
					bool flag2 = values[i] < num3;
					if (flag2)
					{
						num3 = values[i];
					}
				}
				num2 = num3;
			}
			return num2;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0000C088 File Offset: 0x0000A288
		public static int Min(int a, int b)
		{
			return (a < b) ? a : b;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0000C0A4 File Offset: 0x0000A2A4
		public static int Min(params int[] values)
		{
			int num = values.Length;
			bool flag = num == 0;
			int num2;
			if (flag)
			{
				num2 = 0;
			}
			else
			{
				int num3 = values[0];
				for (int i = 1; i < num; i++)
				{
					bool flag2 = values[i] < num3;
					if (flag2)
					{
						num3 = values[i];
					}
				}
				num2 = num3;
			}
			return num2;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0000C0F8 File Offset: 0x0000A2F8
		public static float Max(float a, float b)
		{
			return (a > b) ? a : b;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0000C114 File Offset: 0x0000A314
		public static float Max(params float[] values)
		{
			int num = values.Length;
			bool flag = num == 0;
			float num2;
			if (flag)
			{
				num2 = 0f;
			}
			else
			{
				float num3 = values[0];
				for (int i = 1; i < num; i++)
				{
					bool flag2 = values[i] > num3;
					if (flag2)
					{
						num3 = values[i];
					}
				}
				num2 = num3;
			}
			return num2;
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0000C16C File Offset: 0x0000A36C
		public static int Max(int a, int b)
		{
			return (a > b) ? a : b;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0000C188 File Offset: 0x0000A388
		public static float Pow(float f, float p)
		{
			return (float)Math.Pow((double)f, (double)p);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0000C1A4 File Offset: 0x0000A3A4
		public static float Exp(float power)
		{
			return (float)Math.Exp((double)power);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0000C1C0 File Offset: 0x0000A3C0
		public static float Log(float f, float p)
		{
			return (float)Math.Log((double)f, (double)p);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0000C1DC File Offset: 0x0000A3DC
		public static float Log(float f)
		{
			return (float)Math.Log((double)f);
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0000C1F8 File Offset: 0x0000A3F8
		public static float Log10(float f)
		{
			return (float)Math.Log10((double)f);
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0000C214 File Offset: 0x0000A414
		public static float Ceil(float f)
		{
			return (float)Math.Ceiling((double)f);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0000C230 File Offset: 0x0000A430
		public static float Floor(float f)
		{
			return (float)Math.Floor((double)f);
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0000C24C File Offset: 0x0000A44C
		public static float Round(float f)
		{
			return (float)Math.Round((double)f);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0000C268 File Offset: 0x0000A468
		public static int CeilToInt(float f)
		{
			return (int)Math.Ceiling((double)f);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0000C284 File Offset: 0x0000A484
		public static int FloorToInt(float f)
		{
			return (int)Math.Floor((double)f);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0000C2A0 File Offset: 0x0000A4A0
		public static int RoundToInt(float f)
		{
			return (int)Math.Round((double)f);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0000C2BC File Offset: 0x0000A4BC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Sign(float f)
		{
			return (f >= 0f) ? 1f : (-1f);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0000C2E4 File Offset: 0x0000A4E4
		public static float Clamp(float value, float min, float max)
		{
			bool flag = value < min;
			if (flag)
			{
				value = min;
			}
			else
			{
				bool flag2 = value > max;
				if (flag2)
				{
					value = max;
				}
			}
			return value;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0000C310 File Offset: 0x0000A510
		public static int Clamp(int value, int min, int max)
		{
			bool flag = value < min;
			if (flag)
			{
				value = min;
			}
			else
			{
				bool flag2 = value > max;
				if (flag2)
				{
					value = max;
				}
			}
			return value;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0000C33C File Offset: 0x0000A53C
		public static float Clamp01(float value)
		{
			bool flag = value < 0f;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = value > 1f;
				if (flag2)
				{
					num = 1f;
				}
				else
				{
					num = value;
				}
			}
			return num;
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0000C378 File Offset: 0x0000A578
		public static float Lerp(float a, float b, float t)
		{
			return a + (b - a) * Mathf.Clamp01(t);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0000C398 File Offset: 0x0000A598
		public static float LerpUnclamped(float a, float b, float t)
		{
			return a + (b - a) * t;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0000C3B4 File Offset: 0x0000A5B4
		public static bool Approximately(float a, float b)
		{
			return Mathf.Abs(b - a) < Mathf.Max(1E-06f * Mathf.Max(Mathf.Abs(a), Mathf.Abs(b)), Mathf.Epsilon * 8f);
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0000C3F8 File Offset: 0x0000A5F8
		public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime, [DefaultValue("Mathf.Infinity")] float maxSpeed, [DefaultValue("Time.deltaTime")] float deltaTime)
		{
			smoothTime = Mathf.Max(0.0001f, smoothTime);
			float num = 2f / smoothTime;
			float num2 = num * deltaTime;
			float num3 = 1f / (1f + num2 + 0.48f * num2 * num2 + 0.235f * num2 * num2 * num2);
			float num4 = current - target;
			float num5 = target;
			float num6 = maxSpeed * smoothTime;
			num4 = Mathf.Clamp(num4, -num6, num6);
			target = current - num4;
			float num7 = (currentVelocity + num * num4) * deltaTime;
			currentVelocity = (currentVelocity - num * num7) * num3;
			float num8 = target + (num4 + num7) * num3;
			bool flag = num5 - current > 0f == num8 > num5;
			if (flag)
			{
				num8 = num5;
				currentVelocity = (num8 - num5) / deltaTime;
			}
			return num8;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0000C4B4 File Offset: 0x0000A6B4
		public static float Repeat(float t, float length)
		{
			return Mathf.Clamp(t - Mathf.Floor(t / length) * length, 0f, length);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0000C4E0 File Offset: 0x0000A6E0
		public static float InverseLerp(float a, float b, float value)
		{
			bool flag = a != b;
			float num;
			if (flag)
			{
				num = Mathf.Clamp01((value - a) / (b - a));
			}
			else
			{
				num = 0f;
			}
			return num;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0000C514 File Offset: 0x0000A714
		public static float DeltaAngle(float current, float target)
		{
			float num = Mathf.Repeat(target - current, 360f);
			bool flag = num > 180f;
			if (flag)
			{
				num -= 360f;
			}
			return num;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0000C54C File Offset: 0x0000A74C
		internal static float ClampToFloat(double value)
		{
			bool flag = double.IsPositiveInfinity(value);
			float num;
			if (flag)
			{
				num = float.PositiveInfinity;
			}
			else
			{
				bool flag2 = double.IsNegativeInfinity(value);
				if (flag2)
				{
					num = float.NegativeInfinity;
				}
				else
				{
					bool flag3 = value < -3.4028234663852886E+38;
					if (flag3)
					{
						num = float.MinValue;
					}
					else
					{
						bool flag4 = value > 3.4028234663852886E+38;
						if (flag4)
						{
							num = float.MaxValue;
						}
						else
						{
							num = (float)value;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0000C5B8 File Offset: 0x0000A7B8
		internal static int ClampToInt(long value)
		{
			bool flag = value < -2147483648L;
			int num;
			if (flag)
			{
				num = int.MinValue;
			}
			else
			{
				bool flag2 = value > 2147483647L;
				if (flag2)
				{
					num = int.MaxValue;
				}
				else
				{
					num = (int)value;
				}
			}
			return num;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0000C5F8 File Offset: 0x0000A7F8
		internal static uint ClampToUInt(long value)
		{
			bool flag = value < 0L;
			uint num;
			if (flag)
			{
				num = 0U;
			}
			else
			{
				bool flag2 = value > (long)((ulong)(-1));
				if (flag2)
				{
					num = uint.MaxValue;
				}
				else
				{
					num = (uint)value;
				}
			}
			return num;
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0000C628 File Offset: 0x0000A828
		internal static int GetNumberOfDecimalsForMinimumDifference(double minDifference)
		{
			return (int)Math.Max(0.0, -Math.Floor(Math.Log10(Math.Abs(minDifference))));
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0000C65C File Offset: 0x0000A85C
		internal static double RoundBasedOnMinimumDifference(double valueToRound, double minDifference)
		{
			bool flag = minDifference == 0.0;
			double num;
			if (flag)
			{
				num = Mathf.DiscardLeastSignificantDecimal(valueToRound);
			}
			else
			{
				num = Math.Round(valueToRound, Mathf.GetNumberOfDecimalsForMinimumDifference(minDifference), MidpointRounding.AwayFromZero);
			}
			return num;
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0000C694 File Offset: 0x0000A894
		internal static double DiscardLeastSignificantDecimal(double v)
		{
			int num = Math.Max(0, (int)(5.0 - Math.Log10(Math.Abs(v))));
			double num2;
			try
			{
				num2 = Math.Round(v, num);
			}
			catch (ArgumentOutOfRangeException)
			{
				num2 = 0.0;
			}
			return num2;
		}

		// Token: 0x060004E6 RID: 1254
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void CorrelatedColorTemperatureToRGB_Injected(float kelvin, out Color ret);

		// Token: 0x0400044E RID: 1102
		public static readonly float Epsilon = (MathfInternal.IsFlushToZeroEnabled ? MathfInternal.FloatMinNormal : MathfInternal.FloatMinDenormal);
	}
}
