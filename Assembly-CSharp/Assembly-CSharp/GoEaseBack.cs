using System;

// Token: 0x0200005C RID: 92
public static class GoEaseBack
{
	// Token: 0x0600032B RID: 811 RVA: 0x0000F444 File Offset: 0x0000D644
	public static float EaseIn(float t, float b, float c, float d)
	{
		return c * (t /= d) * t * (2.70158f * t - 1.70158f) + b;
	}

	// Token: 0x0600032C RID: 812 RVA: 0x0000F460 File Offset: 0x0000D660
	public static float EaseOut(float t, float b, float c, float d)
	{
		return c * ((t = t / d - 1f) * t * (2.70158f * t + 1.70158f) + 1f) + b;
	}

	// Token: 0x0600032D RID: 813 RVA: 0x0000F488 File Offset: 0x0000D688
	public static float EaseInOut(float t, float b, float c, float d)
	{
		float num = 1.70158f;
		if ((t /= d / 2f) < 1f)
		{
			return c / 2f * (t * t * (((num *= 1.525f) + 1f) * t - num)) + b;
		}
		return c / 2f * ((t -= 2f) * t * (((num *= 1.525f) + 1f) * t + num) + 2f) + b;
	}
}
