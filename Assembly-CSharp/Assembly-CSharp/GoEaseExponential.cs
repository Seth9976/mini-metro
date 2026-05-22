using System;

// Token: 0x02000061 RID: 97
public static class GoEaseExponential
{
	// Token: 0x0600033C RID: 828 RVA: 0x0000F954 File Offset: 0x0000DB54
	public static float EaseIn(float t, float b, float c, float d)
	{
		if (t != 0f)
		{
			return c * (float)Math.Pow(2.0, (double)(10f * (t / d - 1f))) + b;
		}
		return b;
	}

	// Token: 0x0600033D RID: 829 RVA: 0x0000F983 File Offset: 0x0000DB83
	public static float EaseOut(float t, float b, float c, float d)
	{
		if (t != d)
		{
			return c * (float)(-(float)Math.Pow(2.0, (double)(-10f * t / d)) + 1.0) + b;
		}
		return b + c;
	}

	// Token: 0x0600033E RID: 830 RVA: 0x0000F9B8 File Offset: 0x0000DBB8
	public static float EaseInOut(float t, float b, float c, float d)
	{
		if (t == 0f)
		{
			return b;
		}
		if (t == d)
		{
			return b + c;
		}
		if ((t /= d / 2f) < 1f)
		{
			return c / 2f * (float)Math.Pow(2.0, (double)(10f * (t - 1f))) + b;
		}
		return c / 2f * (float)(-(float)Math.Pow(2.0, (double)(-10f * (t -= 1f))) + 2.0) + b;
	}
}
