using System;
using UnityEngine;

// Token: 0x02000052 RID: 82
public class RXMath
{
	// Token: 0x060002C0 RID: 704 RVA: 0x0000E595 File Offset: 0x0000C795
	public static int Wrap(int input, int range)
	{
		return (input + range * 1000000) % range;
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x0000E5A2 File Offset: 0x0000C7A2
	public static float Wrap(float input, float range)
	{
		return (input + range * 1000000f) % range;
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x0000E5B0 File Offset: 0x0000C7B0
	public static float GetDegreeDelta(float startAngle, float endAngle)
	{
		float num = (endAngle - startAngle) % 360f;
		if (num != num % 180f)
		{
			num = ((num < 0f) ? (num + 360f) : (num - 360f));
		}
		return num;
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x0000E5EC File Offset: 0x0000C7EC
	public static float GetRadianDelta(float startAngle, float endAngle)
	{
		float num = (endAngle - startAngle) % 6.2831855f;
		if (num != num % 3.1415927f)
		{
			num = ((num < 0f) ? (num + 6.2831855f) : (num - 6.2831855f));
		}
		return num;
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x0000E628 File Offset: 0x0000C828
	public static float PingPong(float input, float range)
	{
		float num = (input + range * 1000000f) % range / range;
		if (num < 0.5f)
		{
			return num * 2f;
		}
		return 1f - (num - 0.5f) * 2f;
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x0000E668 File Offset: 0x0000C868
	public static bool Approximately(Vector2 lhs, Vector2 rhs)
	{
		return Mathf.Approximately((lhs - rhs).sqrMagnitude, 0f);
	}

	// Token: 0x0400018F RID: 399
	public const float RTOD = 57.295776f;

	// Token: 0x04000190 RID: 400
	public const float DTOR = 0.017453292f;

	// Token: 0x04000191 RID: 401
	public const float DOUBLE_PI = 6.2831855f;

	// Token: 0x04000192 RID: 402
	public const float HALF_PI = 1.5707964f;

	// Token: 0x04000193 RID: 403
	public const float PI = 3.1415927f;

	// Token: 0x04000194 RID: 404
	public const float INVERSE_PI = 0.31830987f;

	// Token: 0x04000195 RID: 405
	public const float INVERSE_DOUBLE_PI = 0.15915494f;
}
