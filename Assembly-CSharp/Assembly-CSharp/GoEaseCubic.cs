using System;

// Token: 0x0200005F RID: 95
public static class GoEaseCubic
{
	// Token: 0x06000334 RID: 820 RVA: 0x0000F6BB File Offset: 0x0000D8BB
	public static float EaseIn(float t, float b, float c, float d)
	{
		return c * (t /= d) * t * t + b;
	}

	// Token: 0x06000335 RID: 821 RVA: 0x0000F6CB File Offset: 0x0000D8CB
	public static float EaseOut(float t, float b, float c, float d)
	{
		return c * ((t = t / d - 1f) * t * t + 1f) + b;
	}

	// Token: 0x06000336 RID: 822 RVA: 0x0000F6E8 File Offset: 0x0000D8E8
	public static float EaseInOut(float t, float b, float c, float d)
	{
		if ((t /= d / 2f) < 1f)
		{
			return c / 2f * t * t * t + b;
		}
		return c / 2f * ((t -= 2f) * t * t + 2f) + b;
	}
}
