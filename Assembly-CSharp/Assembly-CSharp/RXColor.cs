using System;
using UnityEngine;

// Token: 0x02000051 RID: 81
public class RXColor
{
	// Token: 0x060002B8 RID: 696 RVA: 0x0000E290 File Offset: 0x0000C490
	public static Color ColorFromRGBString(string rgbString)
	{
		return Color.red;
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x0000E297 File Offset: 0x0000C497
	public static Color ColorFromHSLString(string hslString)
	{
		return Color.green;
	}

	// Token: 0x060002BA RID: 698 RVA: 0x0000E29E File Offset: 0x0000C49E
	public static Color ColorFromHSL(RXColorHSL hsl)
	{
		return RXColor.ColorFromHSL(hsl.h, hsl.s, hsl.l);
	}

	// Token: 0x060002BB RID: 699 RVA: 0x0000E2B7 File Offset: 0x0000C4B7
	public static Color ColorFromHSL(float hue, float sat, float lum)
	{
		return RXColor.ColorFromHSL(hue, sat, lum, 1f);
	}

	// Token: 0x060002BC RID: 700 RVA: 0x0000E2C8 File Offset: 0x0000C4C8
	public static Color ColorFromHSL(float hue, float sat, float lum, float alpha)
	{
		hue = (100000f + hue) % 1f;
		float num = lum;
		float num2 = lum;
		float num3 = lum;
		float num4 = ((lum <= 0.5f) ? (lum * (1f + sat)) : (lum + sat - lum * sat));
		if (num4 > 0f)
		{
			float num5 = lum + lum - num4;
			float num6 = (num4 - num5) / num4;
			hue *= 6f;
			int num7 = (int)hue;
			float num8 = hue - (float)num7;
			float num9 = num4 * num6 * num8;
			float num10 = num5 + num9;
			float num11 = num4 - num9;
			switch (num7)
			{
			case 0:
				num = num4;
				num2 = num10;
				num3 = num5;
				break;
			case 1:
				num = num11;
				num2 = num4;
				num3 = num5;
				break;
			case 2:
				num = num5;
				num2 = num4;
				num3 = num10;
				break;
			case 3:
				num = num5;
				num2 = num11;
				num3 = num4;
				break;
			case 4:
				num = num10;
				num2 = num5;
				num3 = num4;
				break;
			case 5:
				num = num4;
				num2 = num5;
				num3 = num11;
				break;
			}
		}
		return new Color(num, num2, num3, alpha);
	}

	// Token: 0x060002BD RID: 701 RVA: 0x0000E3B0 File Offset: 0x0000C5B0
	public static RXColorHSL HSLFromColor(Color rgb)
	{
		RXColorHSL rxcolorHSL = new RXColorHSL();
		float r = rgb.r;
		float g = rgb.g;
		float b = rgb.b;
		float num = Mathf.Min(new float[] { r, g, b });
		float num2 = Mathf.Max(new float[] { r, g, b });
		float num3 = num2 - num;
		rxcolorHSL.l = (num2 + num) * 0.5f;
		if (Mathf.Abs(num3) <= 0.0001f)
		{
			rxcolorHSL.h = 0f;
			rxcolorHSL.s = 0f;
		}
		else
		{
			if (rxcolorHSL.l < 0.5f)
			{
				rxcolorHSL.s = num3 / (num2 + num);
			}
			else
			{
				rxcolorHSL.s = num3 / (2f - num2 - num);
			}
			float num4 = ((num2 - r) / 6f + num3 * 0.5f) / num3;
			float num5 = ((num2 - g) / 6f + num3 * 0.5f) / num3;
			float num6 = ((num2 - b) / 6f + num3 * 0.5f) / num3;
			if (Mathf.Approximately(r, num2))
			{
				rxcolorHSL.h = num6 - num5;
			}
			else if (Mathf.Approximately(g, num2))
			{
				rxcolorHSL.h = 0.33333334f + num4 - num6;
			}
			else if (Mathf.Approximately(b, num2))
			{
				rxcolorHSL.h = 0.6666667f + num5 - num4;
			}
			if (rxcolorHSL.h < 0f)
			{
				rxcolorHSL.h += 1f;
			}
			else if (rxcolorHSL.h > 1f)
			{
				rxcolorHSL.h -= 1f;
			}
		}
		return rxcolorHSL;
	}

	// Token: 0x060002BE RID: 702 RVA: 0x0000E554 File Offset: 0x0000C754
	public static Color GetColorFromHex(uint hex)
	{
		uint num = hex >> 16;
		uint num2 = hex - (num << 16);
		uint num3 = num2 >> 8;
		uint num4 = num2 - (num3 << 8);
		return new Color(num / 255f, num3 / 255f, num4 / 255f);
	}
}
