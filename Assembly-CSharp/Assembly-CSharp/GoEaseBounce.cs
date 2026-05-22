using System;

// Token: 0x0200005D RID: 93
public static class GoEaseBounce
{
	// Token: 0x0600032E RID: 814 RVA: 0x0000F500 File Offset: 0x0000D700
	public static float EaseOut(float t, float b, float c, float d)
	{
		if ((double)(t /= d) < 0.36363636363636365)
		{
			return c * (7.5625f * t * t) + b;
		}
		if ((double)t < 0.7272727272727273)
		{
			return c * (7.5625f * (t -= 0.54545456f) * t + 0.75f) + b;
		}
		if ((double)t < 0.9090909090909091)
		{
			return c * (7.5625f * (t -= 0.8181818f) * t + 0.9375f) + b;
		}
		return c * (7.5625f * (t -= 0.95454544f) * t + 0.984375f) + b;
	}

	// Token: 0x0600032F RID: 815 RVA: 0x0000F59D File Offset: 0x0000D79D
	public static float EaseIn(float t, float b, float c, float d)
	{
		return c - GoEaseBounce.EaseOut(d - t, 0f, c, d) + b;
	}

	// Token: 0x06000330 RID: 816 RVA: 0x0000F5B4 File Offset: 0x0000D7B4
	public static float EaseInOut(float t, float b, float c, float d)
	{
		if (t < d / 2f)
		{
			return GoEaseBounce.EaseIn(t * 2f, 0f, c, d) * 0.5f + b;
		}
		return GoEaseBounce.EaseOut(t * 2f - d, 0f, c, d) * 0.5f + c * 0.5f + b;
	}
}
