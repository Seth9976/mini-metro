using System;

// Token: 0x02000066 RID: 102
public static class GoEaseSinusoidal
{
	// Token: 0x06000349 RID: 841 RVA: 0x0000FBD6 File Offset: 0x0000DDD6
	public static float EaseIn(float t, float b, float c, float d)
	{
		return -c * (float)Math.Cos((double)(t / d) * 1.5707963267948966) + c + b;
	}

	// Token: 0x0600034A RID: 842 RVA: 0x0000FBF3 File Offset: 0x0000DDF3
	public static float EaseOut(float t, float b, float c, float d)
	{
		return c * (float)Math.Sin((double)(t / d) * 1.5707963267948966) + b;
	}

	// Token: 0x0600034B RID: 843 RVA: 0x0000FC0D File Offset: 0x0000DE0D
	public static float EaseInOut(float t, float b, float c, float d)
	{
		return -c / 2f * ((float)Math.Cos(3.141592653589793 * (double)t / (double)d) - 1f) + b;
	}
}
