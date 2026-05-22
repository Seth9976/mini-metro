using System;
using Metro;
using UI;
using UnityEngine;

// Token: 0x02000108 RID: 264
public class Theme
{
	// Token: 0x170002A8 RID: 680
	// (get) Token: 0x06000A9B RID: 2715 RVA: 0x0003F007 File Offset: 0x0003D207
	public string Name
	{
		get
		{
			return this.name;
		}
	}

	// Token: 0x170002A9 RID: 681
	// (get) Token: 0x06000A9C RID: 2716 RVA: 0x0003F00F File Offset: 0x0003D20F
	public Locale Locale
	{
		get
		{
			return this.locale;
		}
	}

	// Token: 0x170002AA RID: 682
	// (get) Token: 0x06000A9D RID: 2717 RVA: 0x0003F017 File Offset: 0x0003D217
	public bool HasColorblindBackground
	{
		get
		{
			return this.colorblindBackgroundColor != null;
		}
	}

	// Token: 0x170002AB RID: 683
	// (get) Token: 0x06000A9E RID: 2718 RVA: 0x0003F022 File Offset: 0x0003D222
	public CircadianColor BackgroundColor
	{
		get
		{
			if (!Profile.Instance.IsColorblindModeOn || !this.HasColorblindBackground)
			{
				return this.backgroundColor;
			}
			return this.colorblindBackgroundColor;
		}
	}

	// Token: 0x170002AC RID: 684
	// (get) Token: 0x06000A9F RID: 2719 RVA: 0x0003F045 File Offset: 0x0003D245
	public bool HasOverrideUiGreyColor
	{
		get
		{
			return this.overrideUiGreyColor != null;
		}
	}

	// Token: 0x170002AD RID: 685
	// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x0003F050 File Offset: 0x0003D250
	public CircadianColor UiGreyColor
	{
		get
		{
			if (!this.HasOverrideUiGreyColor)
			{
				return global::UI.Constants.GREY;
			}
			return this.overrideUiGreyColor;
		}
	}

	// Token: 0x170002AE RID: 686
	// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x0003F068 File Offset: 0x0003D268
	public bool IsDark
	{
		get
		{
			Color32 color = this.BackgroundColor;
			return color.r < 128 && color.g < 128 && color.b < 128;
		}
	}

	// Token: 0x170002AF RID: 687
	// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x0003F0AA File Offset: 0x0003D2AA
	public bool HasColorblindWater
	{
		get
		{
			return this.colorblindWaterColor != null;
		}
	}

	// Token: 0x170002B0 RID: 688
	// (get) Token: 0x06000AA3 RID: 2723 RVA: 0x0003F0B5 File Offset: 0x0003D2B5
	public Theme.OutlinedColor WaterColor
	{
		get
		{
			if (!Profile.Instance.IsColorblindModeOn || !this.HasColorblindWater)
			{
				return this.waterColor;
			}
			return this.colorblindWaterColor;
		}
	}

	// Token: 0x170002B1 RID: 689
	// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x0003F0D8 File Offset: 0x0003D2D8
	public Theme.OutlinedColor StationColor
	{
		get
		{
			return this.stationColor;
		}
	}

	// Token: 0x170002B2 RID: 690
	// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x0003F0E0 File Offset: 0x0003D2E0
	public CircadianColor StationPreviewColor
	{
		get
		{
			return this.stationPreviewColor;
		}
	}

	// Token: 0x170002B3 RID: 691
	// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x0003F0E8 File Offset: 0x0003D2E8
	public Color32 SelectionColor
	{
		get
		{
			CircadianColor outlineColor = this.StationColor.OutlineColor;
			CircadianColor internalColor = this.StationColor.InternalColor;
			float luminance = Theme.GetLuminance(this.BackgroundColor);
			if (Mathf.Abs(Theme.GetLuminance(outlineColor) - luminance) > Mathf.Abs(Theme.GetLuminance(internalColor) - luminance))
			{
				return outlineColor;
			}
			return internalColor;
		}
	}

	// Token: 0x170002B4 RID: 692
	// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x0003F151 File Offset: 0x0003D351
	public CircadianColor PeepColor
	{
		get
		{
			if (this.peepColor == null)
			{
				return this.StationColor.OutlineColor;
			}
			return this.peepColor;
		}
	}

	// Token: 0x170002B5 RID: 693
	// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x0003F16D File Offset: 0x0003D36D
	public CircadianColor SandboxGridColor
	{
		get
		{
			return this.sandboxGridColorOverride ?? global::UI.Constants.SANDBOX_MODE_GRID_COLOR;
		}
	}

	// Token: 0x170002B6 RID: 694
	// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x0003F17E File Offset: 0x0003D37E
	public int LineCount
	{
		get
		{
			return this.lineColors.Length;
		}
	}

	// Token: 0x170002B7 RID: 695
	// (get) Token: 0x06000AAA RID: 2730 RVA: 0x0003F188 File Offset: 0x0003D388
	// (set) Token: 0x06000AAB RID: 2731 RVA: 0x0003F190 File Offset: 0x0003D390
	public Theme.GridDefinition Grid { get; private set; }

	// Token: 0x06000AAC RID: 2732 RVA: 0x0003F19C File Offset: 0x0003D39C
	public Color32 GetLineColor(int lineIndex, bool ignoreColorBlindMode = false)
	{
		if (!ignoreColorBlindMode && Profile.Instance.IsColorblindModeOn && ThemeDatabase.Instance.ColorblindTheme != null && ThemeDatabase.Instance.ColorblindTheme != this && ThemeDatabase.Instance.ColorblindTheme.LineCount > lineIndex)
		{
			return ThemeDatabase.Instance.ColorblindTheme.GetLineColor(lineIndex, false);
		}
		return this.lineColors[lineIndex];
	}

	// Token: 0x06000AAD RID: 2733 RVA: 0x0003F202 File Offset: 0x0003D402
	public bool HasOverridePeepColor(int lineIndex)
	{
		return this.overridePeepColors[lineIndex] != null;
	}

	// Token: 0x06000AAE RID: 2734 RVA: 0x0003F20F File Offset: 0x0003D40F
	public Color32 GetOverridePeepColor(int lineIndex)
	{
		return this.overridePeepColors[lineIndex];
	}

	// Token: 0x06000AAF RID: 2735 RVA: 0x0003F220 File Offset: 0x0003D420
	public Color32 GetLineTextColor(int lineIndex)
	{
		HSLColor hslcolor = new HSLColor(this.GetLineColor(lineIndex, false));
		return (hslcolor.h > 45f && hslcolor.h < 75f) ? global::UI.Constants.BLACK : global::UI.Constants.WHITE;
	}

	// Token: 0x06000AB0 RID: 2736 RVA: 0x0003F271 File Offset: 0x0003D471
	public Color32 GetMothballedLineColor(int lineIndex)
	{
		return Color32.Lerp(this.GetLineColor(lineIndex, false), this.BackgroundColor, 0.5f);
	}

	// Token: 0x06000AB1 RID: 2737 RVA: 0x0003F290 File Offset: 0x0003D490
	public Color GetPeepColor(int lineIndex, bool mothballed = false)
	{
		HSLColor hslcolor;
		bool flag;
		if (mothballed)
		{
			hslcolor = new HSLColor(this.GetMothballedLineColor(lineIndex));
			flag = true;
		}
		else if (this.HasOverridePeepColor(lineIndex))
		{
			hslcolor = new HSLColor(this.GetOverridePeepColor(lineIndex));
			flag = false;
		}
		else
		{
			hslcolor = new HSLColor(this.GetLineColor(lineIndex, false));
			flag = true;
		}
		if (flag)
		{
			bool flag2 = hslcolor.h > 90f && hslcolor.h < 150f;
			hslcolor.h += 10f;
			if (hslcolor.l >= 0.7f)
			{
				hslcolor.l -= 0.2f;
			}
			else
			{
				hslcolor.l += (flag2 ? 0.12f : 0.3f);
			}
		}
		return hslcolor.ToRGBA();
	}

	// Token: 0x06000AB2 RID: 2738 RVA: 0x0003F360 File Offset: 0x0003D560
	public static Theme FromJSON(object jsonDictionary)
	{
		if (jsonDictionary == null)
		{
			return null;
		}
		if (jsonDictionary is JSON.Dictionary)
		{
			JSON.Dictionary dictionary = jsonDictionary as JSON.Dictionary;
			Theme theme = new Theme();
			theme.locale = LocaleDatabase.Instance.GetLocale(dictionary.GetString("localeId"));
			theme.name = dictionary.GetString("name");
			theme.backgroundColor = CircadianColor.FromJSON(dictionary.GetDictionary("backgroundColor"), true);
			if (dictionary.ContainsKey("colorblindBackgroundColor"))
			{
				theme.colorblindBackgroundColor = CircadianColor.FromJSON(dictionary.GetDictionary("colorblindBackgroundColor"), true);
			}
			else
			{
				theme.colorblindBackgroundColor = null;
			}
			if (dictionary.ContainsKey("overrideUiGreyColor"))
			{
				theme.overrideUiGreyColor = CircadianColor.FromJSON(dictionary.GetDictionary("overrideUiGreyColor"), true);
			}
			else
			{
				theme.overrideUiGreyColor = null;
			}
			theme.waterColor = Theme.OutlinedColor.FromJSON(dictionary.GetDictionary("waterColor"));
			if (dictionary.ContainsKey("colorblindWaterColor"))
			{
				theme.colorblindWaterColor = Theme.OutlinedColor.FromJSON(dictionary.GetDictionary("colorblindWaterColor"));
			}
			else
			{
				theme.colorblindWaterColor = null;
			}
			theme.stationColor = Theme.OutlinedColor.FromJSON(dictionary.GetDictionary("stationColor"));
			if (dictionary.ContainsKey("peepColor"))
			{
				theme.peepColor = CircadianColor.FromJSON(dictionary.GetDictionary("peepColor"), true);
			}
			JSON.Array array = dictionary.GetArray("lineColors");
			theme.lineColors = new CircadianColor[array.Count];
			for (int i = 0; i < array.Count; i++)
			{
				theme.lineColors[i] = CircadianColor.FromJSON(array.GetDictionary(i), false);
			}
			JSON.Array array2 = dictionary.GetArray("overridePeepColors");
			theme.overridePeepColors = new CircadianColor[array.Count];
			if (array2 != null)
			{
				for (int j = 0; j < array2.Count; j++)
				{
					JSON.Dictionary dictionary2 = array2.GetDictionary(j);
					int @int = dictionary2.GetInt("lineIndex", 0);
					theme.overridePeepColors[@int] = CircadianColor.FromJSON(dictionary2.GetDictionary("color"), false);
				}
			}
			if (dictionary.ContainsKey("grid"))
			{
				theme.Grid = Theme.GridDefinition.FromJSON(dictionary.GetDictionary("grid"));
			}
			if (dictionary.ContainsKey("sandboxGrid"))
			{
				theme.sandboxGridColorOverride = CircadianColor.FromJSON(dictionary.GetDictionary("sandboxGrid"), true);
			}
			if (dictionary.ContainsKey("stationPreviewColor"))
			{
				theme.stationPreviewColor = CircadianColor.FromJSON(dictionary.GetDictionary("stationPreviewColor"), true);
			}
			else if (theme.backgroundColor != null && theme.stationColor != null)
			{
				float num = Theme.GetLuminance(theme.backgroundColor.DayColor);
				float num2 = Theme.GetLuminance(theme.stationColor.InternalColor.DayColor);
				float num3 = Theme.GetLuminance(theme.stationColor.OutlineColor.DayColor);
				Color32 color = ((Mathf.Abs(num - num2) > Mathf.Abs(num - num3)) ? theme.stationColor.InternalColor.DayColor : theme.stationColor.OutlineColor.DayColor);
				num = Theme.GetLuminance(theme.backgroundColor.NightColor);
				num2 = Theme.GetLuminance(theme.stationColor.InternalColor.NightColor);
				num3 = Theme.GetLuminance(theme.stationColor.OutlineColor.NightColor);
				Color32 color2 = ((Mathf.Abs(num - num2) > Mathf.Abs(num - num3)) ? theme.stationColor.InternalColor.NightColor : theme.stationColor.OutlineColor.NightColor);
				theme.stationPreviewColor = new CircadianColor(color, color2);
			}
			return theme;
		}
		return null;
	}

	// Token: 0x06000AB3 RID: 2739 RVA: 0x0003F6E4 File Offset: 0x0003D8E4
	public static Theme FromUGC(object jsonDictionary, string ugcId)
	{
		Theme theme;
		try
		{
			if (jsonDictionary == null)
			{
				theme = null;
			}
			else if (jsonDictionary is JSON.Dictionary)
			{
				JSON.Dictionary dictionary = jsonDictionary as JSON.Dictionary;
				Theme theme2 = new Theme();
				theme2.locale = LocaleDatabase.Instance.GetLocale("en_US");
				theme2.name = dictionary.GetString("name");
				theme2.backgroundColor = CircadianColor.FromJSON(dictionary.GetDictionary("backgroundColor"), true);
				if (dictionary.ContainsKey("colorblindBackgroundColor"))
				{
					theme2.colorblindBackgroundColor = CircadianColor.FromJSON(dictionary.GetDictionary("colorblindBackgroundColor"), true);
				}
				else
				{
					theme2.colorblindBackgroundColor = null;
				}
				if (dictionary.ContainsKey("overrideUiGreyColor"))
				{
					theme2.overrideUiGreyColor = CircadianColor.FromJSON(dictionary.GetDictionary("overrideUiGreyColor"), true);
				}
				else
				{
					theme2.overrideUiGreyColor = null;
				}
				theme2.waterColor = Theme.OutlinedColor.FromJSON(dictionary.GetDictionary("waterColor"));
				if (dictionary.ContainsKey("colorblindWaterColor"))
				{
					theme2.colorblindWaterColor = Theme.OutlinedColor.FromJSON(dictionary.GetDictionary("colorblindWaterColor"));
				}
				else
				{
					theme2.colorblindWaterColor = null;
				}
				if (theme2.waterColor == null)
				{
					global::Metro.Debug.Log("Theme.FromUGC: Failed to load \"waterColor\" dictionary in theme {0}. Make sure you've defined an \"internal\" and \"external\" colour.", new object[] { theme2.Name });
					theme = null;
				}
				else
				{
					theme2.stationColor = Theme.OutlinedColor.FromJSON(dictionary.GetDictionary("stationColor"));
					if (dictionary.ContainsKey("peepColor"))
					{
						theme2.peepColor = CircadianColor.FromJSON(dictionary.GetDictionary("peepColor"), true);
					}
					if (theme2.stationColor == null)
					{
						global::Metro.Debug.Log("Theme.FromUGC: Failed to load \"stationColor\" dictionary in theme {0}. Make sure you've defined an \"internal\" and \"external\" colour.", new object[] { theme2.Name });
						theme = null;
					}
					else
					{
						JSON.Array array = dictionary.GetArray("lineColors");
						if (array == null)
						{
							global::Metro.Debug.Log("Theme.FromUGC: Failed to load \"lineColors\" array in theme {0}. Make sure you've defined each line colour with a dictionary in this array.", new object[] { theme2.Name });
							theme = null;
						}
						else
						{
							theme2.lineColors = new CircadianColor[array.Count];
							for (int i = 0; i < array.Count; i++)
							{
								theme2.lineColors[i] = CircadianColor.FromJSON(array.GetDictionary(i), false);
							}
							theme2.overridePeepColors = new CircadianColor[array.Count];
							if (dictionary.ContainsKey("overridePeepColors"))
							{
								JSON.Array array2 = dictionary.GetArray("overridePeepColors");
								for (int j = 0; j < array2.Count; j++)
								{
									JSON.Dictionary dictionary2 = array2.GetDictionary(j);
									int @int = dictionary2.GetInt("lineIndex", 0);
									theme2.overridePeepColors[@int] = CircadianColor.FromJSON(dictionary2.GetDictionary("color"), false);
								}
							}
							if (dictionary.ContainsKey("stationPreviewColor"))
							{
								theme2.stationPreviewColor = CircadianColor.FromJSON(dictionary.GetDictionary("stationPreviewColor"), true);
							}
							else if (theme2.backgroundColor != null && theme2.stationColor != null)
							{
								float num = Theme.GetLuminance(theme2.backgroundColor.DayColor);
								float num2 = Theme.GetLuminance(theme2.stationColor.InternalColor.DayColor);
								float num3 = Theme.GetLuminance(theme2.stationColor.OutlineColor.DayColor);
								Color32 color = ((Mathf.Abs(num - num2) > Mathf.Abs(num - num3)) ? theme2.stationColor.InternalColor.DayColor : theme2.stationColor.OutlineColor.DayColor);
								num = Theme.GetLuminance(theme2.backgroundColor.NightColor);
								num2 = Theme.GetLuminance(theme2.stationColor.InternalColor.NightColor);
								num3 = Theme.GetLuminance(theme2.stationColor.OutlineColor.NightColor);
								Color32 color2 = ((Mathf.Abs(num - num2) > Mathf.Abs(num - num3)) ? theme2.stationColor.InternalColor.NightColor : theme2.stationColor.OutlineColor.NightColor);
								theme2.stationPreviewColor = new CircadianColor(color, color2);
							}
							theme2.name = string.Format("{0}-{1}", ugcId, theme2.name);
							theme = theme2;
						}
					}
				}
			}
			else
			{
				theme = null;
			}
		}
		catch (Exception ex)
		{
			global::Metro.Debug.Log("Theme.FromUGC: Encountered an unexpected error loading UGC theme:");
			global::Metro.Debug.Log(ex.Message);
			global::Metro.Debug.Log(ex.StackTrace);
			theme = null;
		}
		return theme;
	}

	// Token: 0x06000AB4 RID: 2740 RVA: 0x0003FAFC File Offset: 0x0003DCFC
	private static float GetLuminance(Color32 color)
	{
		return 0.2126f * (float)color.r + 0.7152f * (float)color.g + 0.0722f * (float)color.b;
	}

	// Token: 0x0400060A RID: 1546
	private string name;

	// Token: 0x0400060B RID: 1547
	private Locale locale;

	// Token: 0x0400060C RID: 1548
	private CircadianColor backgroundColor;

	// Token: 0x0400060D RID: 1549
	private CircadianColor colorblindBackgroundColor;

	// Token: 0x0400060E RID: 1550
	private CircadianColor overrideUiGreyColor;

	// Token: 0x0400060F RID: 1551
	private Theme.OutlinedColor waterColor;

	// Token: 0x04000610 RID: 1552
	private Theme.OutlinedColor colorblindWaterColor;

	// Token: 0x04000611 RID: 1553
	private Theme.OutlinedColor stationColor;

	// Token: 0x04000612 RID: 1554
	private CircadianColor stationPreviewColor;

	// Token: 0x04000613 RID: 1555
	private CircadianColor peepColor;

	// Token: 0x04000614 RID: 1556
	private float stationOutlineWidth;

	// Token: 0x04000615 RID: 1557
	private CircadianColor[] lineColors;

	// Token: 0x04000616 RID: 1558
	private CircadianColor[] overridePeepColors;

	// Token: 0x04000617 RID: 1559
	private CircadianColor sandboxGridColorOverride;

	// Token: 0x02000109 RID: 265
	public class GridDefinition
	{
		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x0003FB27 File Offset: 0x0003DD27
		// (set) Token: 0x06000AB6 RID: 2742 RVA: 0x0003FB2F File Offset: 0x0003DD2F
		public CircadianColor Color { get; private set; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x0003FB38 File Offset: 0x0003DD38
		// (set) Token: 0x06000AB8 RID: 2744 RVA: 0x0003FB40 File Offset: 0x0003DD40
		public int Alpha { get; private set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x0003FB49 File Offset: 0x0003DD49
		// (set) Token: 0x06000ABA RID: 2746 RVA: 0x0003FB51 File Offset: 0x0003DD51
		public float Thickness { get; private set; }

		// Token: 0x06000ABB RID: 2747 RVA: 0x0003FB5A File Offset: 0x0003DD5A
		public GridDefinition(CircadianColor color, int alpha, float thickness)
		{
			this.Color = color;
			this.Alpha = alpha;
			this.Thickness = thickness;
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x0003FB78 File Offset: 0x0003DD78
		public static Theme.GridDefinition FromJSON(JSON.Dictionary jsonGrid)
		{
			if (jsonGrid != null)
			{
				CircadianColor circadianColor = CircadianColor.FromJSON(jsonGrid.GetDictionary("color"), true);
				int @int = jsonGrid.GetInt("alpha", 40);
				float @float = jsonGrid.GetFloat("thickness", 2f);
				return new Theme.GridDefinition(circadianColor, @int, @float);
			}
			return null;
		}

		// Token: 0x0400061C RID: 1564
		private const int defaultAlpha = 40;

		// Token: 0x0400061D RID: 1565
		private const float defaultThickness = 2f;
	}

	// Token: 0x0200010A RID: 266
	public class OutlinedColor
	{
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x0003FBD4 File Offset: 0x0003DDD4
		public CircadianColor InternalColor
		{
			get
			{
				return this.internalColor;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x0003FBDC File Offset: 0x0003DDDC
		public CircadianColor OutlineColor
		{
			get
			{
				return this.outlineColor;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x0003FBE4 File Offset: 0x0003DDE4
		public float OutlineWidth
		{
			get
			{
				return this.outlineWidth;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x0003FBEC File Offset: 0x0003DDEC
		public float PreviewOutlineWidth
		{
			get
			{
				if (this.previewOutlineWidth > -1f)
				{
					return this.previewOutlineWidth;
				}
				return this.outlineWidth;
			}
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0003FC08 File Offset: 0x0003DE08
		public static Theme.OutlinedColor FromJSON(object jsonDictionary)
		{
			if (jsonDictionary is JSON.Dictionary)
			{
				JSON.Dictionary dictionary = jsonDictionary as JSON.Dictionary;
				Theme.OutlinedColor outlinedColor = new Theme.OutlinedColor();
				outlinedColor.internalColor = CircadianColor.FromJSON(dictionary.GetDictionary("internal"), true);
				if (dictionary.ContainsKey("outline"))
				{
					outlinedColor.outlineColor = CircadianColor.FromJSON(dictionary.GetDictionary("outline"), true);
				}
				if (dictionary.ContainsKey("outlineWidth"))
				{
					outlinedColor.outlineWidth = dictionary.GetFloat("outlineWidth", 0f);
				}
				if (dictionary.ContainsKey("previewOutlineWidth"))
				{
					outlinedColor.previewOutlineWidth = dictionary.GetFloat("previewOutlineWidth", 0f);
				}
				return outlinedColor;
			}
			return null;
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0003FCB1 File Offset: 0x0003DEB1
		public override string ToString()
		{
			return string.Format("Internal: {0} - Outline: {1}", (this.InternalColor == null) ? "" : this.InternalColor.ToString(), (this.OutlineColor == null) ? "" : this.OutlineColor.ToString());
		}

		// Token: 0x0400061E RID: 1566
		private CircadianColor internalColor;

		// Token: 0x0400061F RID: 1567
		private CircadianColor outlineColor;

		// Token: 0x04000620 RID: 1568
		private float outlineWidth;

		// Token: 0x04000621 RID: 1569
		private float previewOutlineWidth = -1f;
	}
}
