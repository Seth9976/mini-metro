using System;

// Token: 0x02000065 RID: 101
public static class GoEaseQuintic
{
	// Token: 0x06000346 RID: 838 RVA: 0x0000FB4B File Offset: 0x0000DD4B
	public static float EaseIn(float t, float b, float c, float d)
	{
		return c * (t /= d) * t * t * t * t + b;
	}

	// Token: 0x06000347 RID: 839 RVA: 0x0000FB5F File Offset: 0x0000DD5F
	public static float EaseOut(float t, float b, float c, float d)
	{
		return c * ((t = t / d - 1f) * t * t * t * t + 1f) + b;
	}

	// Token: 0x06000348 RID: 840 RVA: 0x0000FB80 File Offset: 0x0000DD80
	public static float EaseInOut(float t, float b, float c, float d)
	{
		if ((t /= d / 2f) < 1f)
		{
			return c / 2f * t * t * t * t * t + b;
		}
		return c / 2f * ((t -= 2f) * t * t * t * t + 2f) + b;
	}
}
