using System;
using UnityEngine;

// Token: 0x02000165 RID: 357
public static class Color32Extensions
{
	// Token: 0x06001054 RID: 4180 RVA: 0x0005DE90 File Offset: 0x0005C090
	public static Color32 GetGrayscale(this Color32 color)
	{
		byte b = color.r * 54;
		int num = (int)(color.g * 182);
		int num2 = (int)(color.b * 18);
		byte b2 = (byte)((b >> 8) + (num >> 8) + (num2 >> 8));
		return new Color32(b2, b2, b2, color.a);
	}
}
