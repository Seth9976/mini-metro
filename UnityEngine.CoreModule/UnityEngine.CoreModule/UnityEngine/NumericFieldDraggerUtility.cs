using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine
{
	// Token: 0x020000E6 RID: 230
	[MovedFrom("UnityEditor")]
	internal class NumericFieldDraggerUtility
	{
		// Token: 0x06000548 RID: 1352 RVA: 0x0000DB30 File Offset: 0x0000BD30
		internal static float Acceleration(bool shiftPressed, bool altPressed)
		{
			return (float)(shiftPressed ? 4 : 1) * (altPressed ? 0.25f : 1f);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0000DB5C File Offset: 0x0000BD5C
		internal static float NiceDelta(Vector2 deviceDelta, float acceleration)
		{
			deviceDelta.y = -deviceDelta.y;
			bool flag = Mathf.Abs(Mathf.Abs(deviceDelta.x) - Mathf.Abs(deviceDelta.y)) / Mathf.Max(Mathf.Abs(deviceDelta.x), Mathf.Abs(deviceDelta.y)) > 0.1f;
			if (flag)
			{
				bool flag2 = Mathf.Abs(deviceDelta.x) > Mathf.Abs(deviceDelta.y);
				if (flag2)
				{
					NumericFieldDraggerUtility.s_UseYSign = false;
				}
				else
				{
					NumericFieldDraggerUtility.s_UseYSign = true;
				}
			}
			bool flag3 = NumericFieldDraggerUtility.s_UseYSign;
			float num;
			if (flag3)
			{
				num = Mathf.Sign(deviceDelta.y) * deviceDelta.magnitude * acceleration;
			}
			else
			{
				num = Mathf.Sign(deviceDelta.x) * deviceDelta.magnitude * acceleration;
			}
			return num;
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0000DC24 File Offset: 0x0000BE24
		internal static double CalculateFloatDragSensitivity(double value)
		{
			bool flag = double.IsInfinity(value) || double.IsNaN(value);
			double num;
			if (flag)
			{
				num = 0.0;
			}
			else
			{
				num = Math.Max(1.0, Math.Pow(Math.Abs(value), 0.5)) * 0.029999999329447746;
			}
			return num;
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0000DC84 File Offset: 0x0000BE84
		internal static double CalculateFloatDragSensitivity(double value, double minValue, double maxValue)
		{
			bool flag = double.IsInfinity(value) || double.IsNaN(value);
			double num;
			if (flag)
			{
				num = 0.0;
			}
			else
			{
				double num2 = Math.Abs(maxValue - minValue);
				num = num2 / 100.0 * 0.029999999329447746;
			}
			return num;
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0000DCD8 File Offset: 0x0000BED8
		internal static long CalculateIntDragSensitivity(long value)
		{
			return (long)NumericFieldDraggerUtility.CalculateIntDragSensitivity((double)value);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0000DCF4 File Offset: 0x0000BEF4
		internal static ulong CalculateIntDragSensitivity(ulong value)
		{
			return (ulong)NumericFieldDraggerUtility.CalculateIntDragSensitivity(value);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0000DD10 File Offset: 0x0000BF10
		private static double CalculateIntDragSensitivity(double value)
		{
			return Math.Max(1.0, Math.Pow(Math.Abs(value), 0.5) * 0.029999999329447746);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0000DD50 File Offset: 0x0000BF50
		internal static long CalculateIntDragSensitivity(long value, long minValue, long maxValue)
		{
			long num = Math.Abs(maxValue - minValue);
			return Math.Max(1L, (long)(0.03f * (float)num / 100f));
		}

		// Token: 0x04000484 RID: 1156
		private static bool s_UseYSign;
	}
}
