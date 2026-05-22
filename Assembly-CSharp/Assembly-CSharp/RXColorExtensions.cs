using System;
using UnityEngine;

// Token: 0x02000049 RID: 73
public static class RXColorExtensions
{
	// Token: 0x0600028B RID: 651 RVA: 0x0000D7FF File Offset: 0x0000B9FF
	public static Color CloneWithNewAlpha(this Color color, float alpha)
	{
		return new Color(color.r, color.g, color.b, alpha);
	}

	// Token: 0x0600028C RID: 652 RVA: 0x0000D819 File Offset: 0x0000BA19
	public static Color32 CloneWithNewAlpha(this Color32 color, int alpha)
	{
		return new Color((float)color.r, (float)color.g, (float)color.b, (float)alpha);
	}

	// Token: 0x0600028D RID: 653 RVA: 0x0000D83C File Offset: 0x0000BA3C
	public static Color CloneWithMultipliedAlpha(this Color color, float alpha)
	{
		return new Color(color.r, color.g, color.b, color.a * alpha);
	}

	// Token: 0x0600028E RID: 654 RVA: 0x0000D85D File Offset: 0x0000BA5D
	public static Color32 CloneWithMultipliedAlpha(this Color32 color, int alpha)
	{
		return new Color32(color.r, color.g, color.b, (byte)((int)color.a * alpha / 255));
	}

	// Token: 0x0600028F RID: 655 RVA: 0x0000D885 File Offset: 0x0000BA85
	public static void ApplyMultipliedAlpha(this Color color, ref Color targetColor, float alpha)
	{
		targetColor.r = color.r;
		targetColor.g = color.g;
		targetColor.b = color.b;
		targetColor.a = color.a * alpha;
	}

	// Token: 0x06000290 RID: 656 RVA: 0x0000D8B9 File Offset: 0x0000BAB9
	public static void ApplyMultipliedAlpha(this Color32 color, ref Color32 targetColor, int alpha)
	{
		targetColor.r = color.r;
		targetColor.g = color.g;
		targetColor.b = color.b;
		targetColor.a = (byte)((int)color.a * alpha / 255);
	}
}
