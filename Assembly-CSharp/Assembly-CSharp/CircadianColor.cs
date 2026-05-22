using System;
using System.IO;
using UnityEngine;

// Token: 0x020000F7 RID: 247
public class CircadianColor
{
	// Token: 0x170001E1 RID: 481
	// (get) Token: 0x0600089E RID: 2206 RVA: 0x000334EE File Offset: 0x000316EE
	// (set) Token: 0x0600089F RID: 2207 RVA: 0x000334F6 File Offset: 0x000316F6
	public Color32 DayColor
	{
		get
		{
			return this.dayColor;
		}
		private set
		{
			this.dayColor = value;
		}
	}

	// Token: 0x170001E2 RID: 482
	// (get) Token: 0x060008A0 RID: 2208 RVA: 0x000334FF File Offset: 0x000316FF
	// (set) Token: 0x060008A1 RID: 2209 RVA: 0x00033507 File Offset: 0x00031707
	public Color32 NightColor
	{
		get
		{
			return this.nightColor;
		}
		private set
		{
			this.nightColor = value;
		}
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x00033510 File Offset: 0x00031710
	public Color32 GetColor(Theme theme)
	{
		if (!((theme == null) ? Profile.Instance.IsNightModeOn : theme.IsDark))
		{
			return this.dayColor;
		}
		return this.nightColor;
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x00033538 File Offset: 0x00031738
	public CircadianColor(Color32 dayColor, bool autoInvert = true)
	{
		this.dayColor = dayColor;
		if (autoInvert)
		{
			this.nightColor = new Color32(byte.MaxValue - dayColor.r, byte.MaxValue - dayColor.g, byte.MaxValue - dayColor.b, byte.MaxValue);
			return;
		}
		this.nightColor = dayColor;
	}

	// Token: 0x060008A4 RID: 2212 RVA: 0x00033594 File Offset: 0x00031794
	public CircadianColor(Color32 dayColor, Color32 nightColor)
	{
		this.dayColor = dayColor;
		this.nightColor = nightColor;
	}

	// Token: 0x060008A5 RID: 2213 RVA: 0x000335AA File Offset: 0x000317AA
	public void LerpInto(CircadianColor rhs, float t)
	{
		this.DayColor = Color32.Lerp(this.DayColor, rhs.DayColor, t);
		this.NightColor = Color32.Lerp(this.NightColor, rhs.NightColor, t);
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x000335DC File Offset: 0x000317DC
	public CircadianColor Clone()
	{
		return new CircadianColor(this.DayColor, this.NightColor);
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x000335EF File Offset: 0x000317EF
	public static CircadianColor LerpInto(CircadianColor result, CircadianColor lhs, CircadianColor rhs, float t)
	{
		result.DayColor = Color32.Lerp(lhs.DayColor, rhs.DayColor, t);
		result.NightColor = Color32.Lerp(lhs.NightColor, rhs.NightColor, t);
		return result;
	}

	// Token: 0x060008A8 RID: 2216 RVA: 0x00033622 File Offset: 0x00031822
	public static implicit operator Color32(CircadianColor color)
	{
		if (!Profile.Instance.IsNightModeOn)
		{
			return color.dayColor;
		}
		return color.nightColor;
	}

	// Token: 0x060008A9 RID: 2217 RVA: 0x00033640 File Offset: 0x00031840
	public static CircadianColor FromJSON(JSON.Dictionary jsonColor, bool autoInvert = true)
	{
		Color32 color = Color.white;
		Color32 color2 = (autoInvert ? Color.black : Color.white);
		if (jsonColor != null)
		{
			color = jsonColor.GetColor("day");
			if (jsonColor.ContainsKey("night"))
			{
				color2 = jsonColor.GetColor("night");
			}
			else if (autoInvert)
			{
				color2 = new Color((float)(byte.MaxValue - color.r), (float)(byte.MaxValue - color.g), (float)(byte.MaxValue - color.b));
			}
			else
			{
				color2 = color;
			}
		}
		return new CircadianColor(color, color2);
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x000336DC File Offset: 0x000318DC
	public static CircadianColor FromStream(BinaryReader reader)
	{
		Color32 color = Color.white;
		Color32 color2 = Color.black;
		color.r = reader.ReadByte();
		color.g = reader.ReadByte();
		color.b = reader.ReadByte();
		color2.r = reader.ReadByte();
		color2.g = reader.ReadByte();
		color2.b = reader.ReadByte();
		return new CircadianColor(color, color2);
	}

	// Token: 0x060008AB RID: 2219 RVA: 0x00033754 File Offset: 0x00031954
	public static void ToStream(BinaryWriter writer, CircadianColor color)
	{
		if (color != null)
		{
			writer.Write(color.dayColor.r);
			writer.Write(color.dayColor.g);
			writer.Write(color.dayColor.b);
			writer.Write(color.nightColor.r);
			writer.Write(color.nightColor.g);
			writer.Write(color.nightColor.b);
			return;
		}
		writer.Write(0);
		writer.Write(0);
		writer.Write(0);
		writer.Write(0);
		writer.Write(0);
		writer.Write(0);
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x000337F8 File Offset: 0x000319F8
	public override string ToString()
	{
		return string.Format("Day: [{0}, {1}, {2}] - Night: [{3}, {4}, {5}]", new object[]
		{
			this.dayColor.r,
			this.dayColor.g,
			this.dayColor.b,
			this.nightColor.r,
			this.nightColor.g,
			this.nightColor.b
		});
	}

	// Token: 0x0400051A RID: 1306
	private Color32 dayColor;

	// Token: 0x0400051B RID: 1307
	private Color32 nightColor;
}
