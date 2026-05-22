using System;
using UnityEngine;

// Token: 0x02000234 RID: 564
public struct HSLColor
{
	// Token: 0x060018BD RID: 6333 RVA: 0x000A822B File Offset: 0x000A642B
	public HSLColor(float h, float s, float l, float a)
	{
		this.h = h;
		this.s = s;
		this.l = l;
		this.a = a;
	}

	// Token: 0x060018BE RID: 6334 RVA: 0x000A824A File Offset: 0x000A644A
	public HSLColor(float h, float s, float l)
	{
		this.h = h;
		this.s = s;
		this.l = l;
		this.a = 1f;
	}

	// Token: 0x060018BF RID: 6335 RVA: 0x000A826C File Offset: 0x000A646C
	public HSLColor(Color c)
	{
		HSLColor hslcolor = HSLColor.FromRGBA(c);
		this.h = hslcolor.h;
		this.s = hslcolor.s;
		this.l = hslcolor.l;
		this.a = hslcolor.a;
	}

	// Token: 0x060018C0 RID: 6336 RVA: 0x000A82B0 File Offset: 0x000A64B0
	public static HSLColor FromRGBA(Color c)
	{
		float num = c.a;
		float num2 = Mathf.Min(Mathf.Min(c.r, c.g), c.b);
		float num3 = Mathf.Max(Mathf.Max(c.r, c.g), c.b);
		float num4 = (num2 + num3) / 2f;
		float num5;
		float num6;
		if (num2 == num3)
		{
			num5 = 0f;
			num6 = 0f;
		}
		else
		{
			float num7 = num3 - num2;
			num5 = ((num4 <= 0.5f) ? (num7 / (num3 + num2)) : (num7 / (2f - (num3 + num2))));
			num6 = 0f;
			if (c.r == num3)
			{
				num6 = (c.g - c.b) / num7;
			}
			else if (c.g == num3)
			{
				num6 = 2f + (c.b - c.r) / num7;
			}
			else if (c.b == num3)
			{
				num6 = 4f + (c.r - c.g) / num7;
			}
			num6 = Mathf.Repeat(num6 * 60f, 360f);
		}
		return new HSLColor(num6, num5, num4, num);
	}

	// Token: 0x060018C1 RID: 6337 RVA: 0x000A83D0 File Offset: 0x000A65D0
	public Color ToRGBA()
	{
		float num = this.a;
		float num2 = ((this.l <= 0.5f) ? (this.l * (1f + this.s)) : (this.l + this.s - this.l * this.s));
		float num3 = 2f * this.l - num2;
		float num6;
		float num5;
		float num4;
		if (this.s == 0f)
		{
			num4 = (num5 = (num6 = this.l));
		}
		else
		{
			num5 = HSLColor.Value(num3, num2, this.h + 120f);
			num4 = HSLColor.Value(num3, num2, this.h);
			num6 = HSLColor.Value(num3, num2, this.h - 120f);
		}
		return new Color(num5, num4, num6, num);
	}

	// Token: 0x060018C2 RID: 6338 RVA: 0x000A8494 File Offset: 0x000A6694
	private static float Value(float n1, float n2, float hue)
	{
		hue = Mathf.Repeat(hue, 360f);
		if (hue < 60f)
		{
			return n1 + (n2 - n1) * hue / 60f;
		}
		if (hue < 180f)
		{
			return n2;
		}
		if (hue < 240f)
		{
			return n1 + (n2 - n1) * (240f - hue) / 60f;
		}
		return n1;
	}

	// Token: 0x060018C3 RID: 6339 RVA: 0x000A84EB File Offset: 0x000A66EB
	public static implicit operator HSLColor(Color src)
	{
		return HSLColor.FromRGBA(src);
	}

	// Token: 0x060018C4 RID: 6340 RVA: 0x000A84F3 File Offset: 0x000A66F3
	public static implicit operator Color(HSLColor src)
	{
		return src.ToRGBA();
	}

	// Token: 0x04000ED4 RID: 3796
	public float h;

	// Token: 0x04000ED5 RID: 3797
	public float s;

	// Token: 0x04000ED6 RID: 3798
	public float l;

	// Token: 0x04000ED7 RID: 3799
	public float a;
}
