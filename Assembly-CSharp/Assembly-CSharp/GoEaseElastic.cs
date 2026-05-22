using System;
using UnityEngine;

// Token: 0x02000060 RID: 96
public class GoEaseElastic
{
	// Token: 0x06000337 RID: 823 RVA: 0x0000F738 File Offset: 0x0000D938
	public static float EaseIn(float t, float b, float c, float d)
	{
		if (t == 0f)
		{
			return b;
		}
		if ((t /= d) == 1f)
		{
			return b + c;
		}
		float num = d * 0.3f;
		float num2 = num / 4f;
		return -(float)((double)c * Math.Pow(2.0, (double)(10f * (t -= 1f))) * Math.Sin((double)(t * d - num2) * 6.283185307179586 / (double)num)) + b;
	}

	// Token: 0x06000338 RID: 824 RVA: 0x0000F7B0 File Offset: 0x0000D9B0
	public static float EaseOut(float t, float b, float c, float d)
	{
		if (t == 0f)
		{
			return b;
		}
		if ((t /= d) == 1f)
		{
			return b + c;
		}
		float num = d * 0.3f;
		float num2 = num / 4f;
		return (float)((double)c * Math.Pow(2.0, (double)(-10f * t)) * Math.Sin((double)(t * d - num2) * 6.283185307179586 / (double)num) + (double)c + (double)b);
	}

	// Token: 0x06000339 RID: 825 RVA: 0x0000F824 File Offset: 0x0000DA24
	public static float EaseInOut(float t, float b, float c, float d)
	{
		if (t == 0f)
		{
			return b;
		}
		if ((t /= d / 2f) == 2f)
		{
			return b + c;
		}
		float num = d * 0.45000002f;
		float num2 = num / 4f;
		if (t < 1f)
		{
			return -0.5f * (float)((double)c * Math.Pow(2.0, (double)(10f * (t -= 1f))) * Math.Sin((double)(t * d - num2) * 6.283185307179586 / (double)num)) + b;
		}
		return (float)((double)c * Math.Pow(2.0, (double)(-10f * (t -= 1f))) * Math.Sin((double)(t * d - num2) * 6.283185307179586 / (double)num) * 0.5 + (double)c + (double)b);
	}

	// Token: 0x0600033A RID: 826 RVA: 0x0000F900 File Offset: 0x0000DB00
	public static float Punch(float t, float b, float c, float d)
	{
		if (t == 0f)
		{
			return 0f;
		}
		if ((t /= d) == 1f)
		{
			return 0f;
		}
		return c * Mathf.Pow(2f, -10f * t) * Mathf.Sin(t * 6.2831855f / 0.3f);
	}
}
