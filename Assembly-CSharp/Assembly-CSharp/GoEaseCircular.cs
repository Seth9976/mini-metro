using System;

// Token: 0x0200005E RID: 94
public static class GoEaseCircular
{
	// Token: 0x06000331 RID: 817 RVA: 0x0000F60C File Offset: 0x0000D80C
	public static float EaseIn(float t, float b, float c, float d)
	{
		return -c * ((float)Math.Sqrt((double)(1f - (t /= d) * t)) - 1f) + b;
	}

	// Token: 0x06000332 RID: 818 RVA: 0x0000F62E File Offset: 0x0000D82E
	public static float EaseOut(float t, float b, float c, float d)
	{
		return c * (float)Math.Sqrt((double)(1f - (t = t / d - 1f) * t)) + b;
	}

	// Token: 0x06000333 RID: 819 RVA: 0x0000F650 File Offset: 0x0000D850
	public static float EaseInOut(float t, float b, float c, float d)
	{
		if ((t /= d / 2f) < 1f)
		{
			return -c / 2f * ((float)Math.Sqrt((double)(1f - t * t)) - 1f) + b;
		}
		return c / 2f * ((float)Math.Sqrt((double)(1f - (t -= 2f) * t)) + 1f) + b;
	}
}
