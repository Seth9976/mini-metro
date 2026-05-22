using System;

// Token: 0x02000063 RID: 99
public static class GoEaseQuadratic
{
	// Token: 0x06000340 RID: 832 RVA: 0x0000FA50 File Offset: 0x0000DC50
	public static float EaseIn(float t, float b, float c, float d)
	{
		return c * (t /= d) * t + b;
	}

	// Token: 0x06000341 RID: 833 RVA: 0x0000FA5E File Offset: 0x0000DC5E
	public static float EaseOut(float t, float b, float c, float d)
	{
		return -c * (t /= d) * (t - 2f) + b;
	}

	// Token: 0x06000342 RID: 834 RVA: 0x0000FA74 File Offset: 0x0000DC74
	public static float EaseInOut(float t, float b, float c, float d)
	{
		if ((t /= d / 2f) < 1f)
		{
			return c / 2f * t * t + b;
		}
		return -c / 2f * ((t -= 1f) * (t - 2f) - 1f) + b;
	}
}
