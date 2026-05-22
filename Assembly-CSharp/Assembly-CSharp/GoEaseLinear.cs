using System;

// Token: 0x02000062 RID: 98
public static class GoEaseLinear
{
	// Token: 0x0600033F RID: 831 RVA: 0x0000FA47 File Offset: 0x0000DC47
	public static float EaseNone(float t, float b, float c, float d)
	{
		return c * t / d + b;
	}
}
