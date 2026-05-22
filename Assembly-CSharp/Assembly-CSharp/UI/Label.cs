using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003BD RID: 957
	public class Label : FLabel, ILocalized
	{
		// Token: 0x0600274C RID: 10060 RVA: 0x000F0EB8 File Offset: 0x000EF0B8
		public Label(Theme theme, LocalizedString text, global::Font baseFont, CircadianColor color, TextJustification justify, float lineBreakWidth, int partitionId, int layer = 1, FNode transform = null)
			: base(baseFont.GetFFont(text.locale), "", new FTextParams(0f, 0f), text.locale.TextDirection, partitionId, layer, transform)
		{
			this.theme = theme;
			this.baseFont = baseFont;
			this.circadianColor = color;
			this.UpdateColor();
			this.lineBreakWidth = ((justify != TextJustification.DontBreak) ? lineBreakWidth : (-1f));
			this.textKey.id = StringId.NONE;
			this.SetText(text);
		}

		// Token: 0x0600274D RID: 10061 RVA: 0x000F0F48 File Offset: 0x000EF148
		public Label(Theme theme, StringKey textKey, global::Font baseFont, CircadianColor color, TextJustification justify, float lineBreakWidth, int partitionId, int layer = 1, FNode transform = null)
			: base(null, "", new FTextParams(0f, 0f), TextDirection.LEFT_TO_RIGHT, partitionId, layer, transform)
		{
			this.theme = theme;
			this.baseFont = baseFont;
			this.circadianColor = color;
			this.UpdateColor();
			this.lineBreakWidth = ((justify != TextJustification.DontBreak) ? lineBreakWidth : (-1f));
			this.textKey = textKey;
			this.SetText(this.LocalizedString);
			LocaleDatabase.Instance.AddLocalizedObject(this);
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x0600274E RID: 10062 RVA: 0x000F0FCB File Offset: 0x000EF1CB
		// (set) Token: 0x0600274F RID: 10063 RVA: 0x000F0FD3 File Offset: 0x000EF1D3
		public StringKey StringKey
		{
			get
			{
				return this.textKey;
			}
			set
			{
				this.textKey = value;
				this.SetText(this.LocalizedString);
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06002750 RID: 10064 RVA: 0x000F0FE8 File Offset: 0x000EF1E8
		// (set) Token: 0x06002751 RID: 10065 RVA: 0x000F0FF0 File Offset: 0x000EF1F0
		public global::Font Font
		{
			get
			{
				return this.baseFont;
			}
			set
			{
				if (this.baseFont == value)
				{
					return;
				}
				this.baseFont = value;
				if (this.textKey.id != StringId.NONE)
				{
					this.SetText(this.LocalizedString);
				}
			}
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06002752 RID: 10066 RVA: 0x000F101D File Offset: 0x000EF21D
		// (set) Token: 0x06002753 RID: 10067 RVA: 0x000F1025 File Offset: 0x000EF225
		public CircadianColor BackgroundColor
		{
			get
			{
				return this.backgroundColor;
			}
			set
			{
				this.backgroundColor = value;
				this.UpdateColor();
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06002754 RID: 10068 RVA: 0x000F1034 File Offset: 0x000EF234
		// (set) Token: 0x06002755 RID: 10069 RVA: 0x000F103C File Offset: 0x000EF23C
		public int Opacity
		{
			get
			{
				return this.opacity;
			}
			set
			{
				this.opacity = value;
				this.UpdateColor();
			}
		}

		// Token: 0x06002756 RID: 10070 RVA: 0x000F104B File Offset: 0x000EF24B
		public override void SetText(LocalizedString text)
		{
			base.font = this.baseFont.GetFFont(text.locale);
			this.SetText(this.LineBreak(text), text.locale.TextDirection);
		}

		// Token: 0x06002757 RID: 10071 RVA: 0x000F107C File Offset: 0x000EF27C
		public void HandleLocaleChanged(Locale newLocale)
		{
			if (this.textKey.id != StringId.NONE)
			{
				this.SetText(this.LocalizedString);
			}
		}

		// Token: 0x06002758 RID: 10072 RVA: 0x000F1098 File Offset: 0x000EF298
		public void HandleThemeChanged(Theme theme)
		{
			this.theme = theme;
			this.UpdateColor();
		}

		// Token: 0x06002759 RID: 10073 RVA: 0x000F10A8 File Offset: 0x000EF2A8
		public void UpdateColor()
		{
			Color32 color = this.circadianColor;
			if (this.theme != null)
			{
				color = (this.theme.IsDark ? this.circadianColor.NightColor : this.circadianColor.DayColor);
			}
			if (this.opacity >= 0 && this.backgroundColor != null)
			{
				Color32 color2 = (this.theme.IsDark ? this.backgroundColor.NightColor : this.backgroundColor.DayColor);
				color.r = (byte)(((int)color.r * this.opacity + (int)color2.r * (255 - this.opacity)) / 255);
				color.g = (byte)(((int)color.g * this.opacity + (int)color2.g * (255 - this.opacity)) / 255);
				color.b = (byte)(((int)color.b * this.opacity + (int)color2.b * (255 - this.opacity)) / 255);
			}
			this.color = color;
		}

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x0600275A RID: 10074 RVA: 0x000F11C0 File Offset: 0x000EF3C0
		private LocalizedString LocalizedString
		{
			get
			{
				return LocaleDatabase.Instance.CurrentLocale.GetString(this.textKey);
			}
		}

		// Token: 0x0600275B RID: 10075 RVA: 0x000F11D8 File Offset: 0x000EF3D8
		private string LineBreak(LocalizedString text)
		{
			if (this.lineBreakWidth < 0f)
			{
				return text.localString;
			}
			string text2 = "";
			foreach (string text3 in text.localString.Split('\n', StringSplitOptions.None))
			{
				string text4 = "";
				int j = 0;
				while (j < text3.Length)
				{
					string nextToken = text.locale.GetNextToken(text3, ref j);
					if (nextToken.Length > 0)
					{
						string text5 = text4 + nextToken;
						if (text4.Length > 0 && base.font.GetTextWidth(text5, this._textParams, text.locale.TextDirection) > this.lineBreakWidth)
						{
							if (text2.Length > 0)
							{
								text2 += "\n";
							}
							if (text4.Length > 0 && text4[text4.Length - 1] == ' ')
							{
								text4 = text4.TrimEnd(' ');
							}
							text2 += text4;
							text4 = nextToken;
						}
						else
						{
							text4 = text5;
						}
					}
					while (j < text3.Length && text3[j] == ' ')
					{
						text4 += " ";
						j++;
					}
				}
				if (text4.Length > 0 && text4[text4.Length - 1] == ' ')
				{
					text4 = text4.TrimEnd(' ');
				}
				if (text2.Length > 0)
				{
					text2 += "\n";
				}
				text2 += text4;
			}
			return text2;
		}

		// Token: 0x04001AE1 RID: 6881
		private Theme theme;

		// Token: 0x04001AE2 RID: 6882
		private global::Font baseFont;

		// Token: 0x04001AE3 RID: 6883
		private StringKey textKey;

		// Token: 0x04001AE4 RID: 6884
		private CircadianColor circadianColor;

		// Token: 0x04001AE5 RID: 6885
		private CircadianColor backgroundColor;

		// Token: 0x04001AE6 RID: 6886
		private int opacity = -1;

		// Token: 0x04001AE7 RID: 6887
		private float lineBreakWidth;
	}
}
