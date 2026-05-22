using System;

// Token: 0x02000064 RID: 100
public static class GoEaseQuartic
{
	// Token: 0x06000343 RID: 835 RVA: 0x0000FAC5 File Offset: 0x0000DCC5
	public static float EaseIn(float t, float b, float c, float d)
	{
		return c * (t /= d) * t * t * t + b;
	}

	// Token: 0x06000344 RID: 836 RVA: 0x0000FAD7 File Offset: 0x0000DCD7
	public static float EaseOut(float t, float b, float c, float d)
	{
		return -c * ((t = t / d - 1f) * t * t * t - 1f) + b;
	}

	// Token: 0x06000345 RID: 837 RVA: 0x0000FAF8 File Offset: 0x0000DCF8
	public static float EaseInOut(float t, float b, float c, float d)
	{
		if ((t /= d / 2f) < 1f)
		{
			return c / 2f * t * t * t * t + b;
		}
		return -c / 2f * ((t -= 2f) * t * t * t - 2f) + b;
	}
}
