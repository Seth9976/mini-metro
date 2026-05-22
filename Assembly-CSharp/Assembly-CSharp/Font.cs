using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x02000331 RID: 817
public class Font
{
	// Token: 0x0600228A RID: 8842 RVA: 0x000DC4CC File Offset: 0x000DA6CC
	public int GetSize()
	{
		return this.size;
	}

	// Token: 0x0600228B RID: 8843 RVA: 0x000DC4D4 File Offset: 0x000DA6D4
	public Font(string font, global::Font.Style style, int size, bool hasMultipleCharsets)
	{
		this.name = string.Format("{0}-{1}-{2}", font, size, (style == global::Font.Style.Regular) ? "regular" : "bold");
		this.isDynamic = false;
		this.size = size;
		this.style = style;
		this.hasMultipleCharsets = hasMultipleCharsets;
	}

	// Token: 0x0600228C RID: 8844 RVA: 0x000DC52C File Offset: 0x000DA72C
	public Font(string font, string resourceName, global::Font.Style style, int size)
	{
		this.name = string.Format("{0}-dynamic-{1}-{2}", font, size, (style == global::Font.Style.Regular) ? "regular" : "bold");
		this.resourceName = resourceName;
		this.isDynamic = true;
		this.size = size;
		this.style = style;
		this.hasMultipleCharsets = false;
	}

	// Token: 0x0600228D RID: 8845 RVA: 0x000DC58C File Offset: 0x000DA78C
	public bool Load()
	{
		float letterSpacing = FontKerning.GetLetterSpacing(this.size);
		if (this.isDynamic)
		{
			Futile.atlasManager.LoadDynamicFont(this.name, this.resourceName, this.size, (this.style == global::Font.Style.Bold) ? FontStyle.Bold : FontStyle.Normal, new FTextParams(0f, letterSpacing));
		}
		else if (this.hasMultipleCharsets)
		{
			List<string> charsets = LocaleDatabase.Instance.Charsets;
			for (int i = 0; i < charsets.Count; i++)
			{
				string text = charsets[i];
				string text2 = this.GetName(text);
				if (Futile.atlasManager.LoadFont(text2, this.size, text2, string.Format("Atlases/{0}/{1}/{2}", Main.Instance.PlatformGroup, Futile.resourceSuffix, text2), new FTextParams(0f, letterSpacing)))
				{
					float num = 1f;
					if (this.size < 30)
					{
						if (text == "th")
						{
							num = 1.38f;
						}
						else if (text == "sc" || text == "tc" || text == "kr" || text == "jp")
						{
							num = 1.2f;
						}
						else
						{
							num = 1.05f;
						}
					}
					if (num != 1f)
					{
						FFont fontWithName = Futile.atlasManager.GetFontWithName(text2);
						if (fontWithName != null)
						{
							fontWithName.LineHeightScale = num;
						}
					}
				}
			}
		}
		else
		{
			string text3 = this.GetName(global::Font.DefaultCharset);
			if (!Futile.atlasManager.LoadFont(text3, this.size, text3, string.Format("Atlases/{0}/{1}/{2}", Main.Instance.PlatformGroup, Futile.resourceSuffix, text3), new FTextParams(0f, letterSpacing)))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600228E RID: 8846 RVA: 0x000DC740 File Offset: 0x000DA940
	public void Unload()
	{
		if (this.isDynamic)
		{
			Futile.atlasManager.UnloadFont(this.name);
			return;
		}
		if (this.hasMultipleCharsets)
		{
			List<string> charsets = LocaleDatabase.Instance.Charsets;
			for (int i = 0; i < charsets.Count; i++)
			{
				Futile.atlasManager.UnloadFont(this.GetName(charsets[i]));
			}
			return;
		}
		Futile.atlasManager.UnloadFont(this.GetName(global::Font.DefaultCharset));
	}

	// Token: 0x0600228F RID: 8847 RVA: 0x000DC7B8 File Offset: 0x000DA9B8
	public FFont GetFFont(Locale locale)
	{
		string text = this.name;
		if (!this.isDynamic)
		{
			if (this.hasMultipleCharsets)
			{
				text = this.GetName(locale.Charset);
			}
			else
			{
				text = this.GetName(global::Font.DefaultCharset);
			}
		}
		return Futile.atlasManager.GetFontWithName(text);
	}

	// Token: 0x06002290 RID: 8848 RVA: 0x000DC802 File Offset: 0x000DAA02
	private string GetName(string charset)
	{
		return string.Format("{0}-{1}", this.name, charset);
	}

	// Token: 0x04001771 RID: 6001
	public static string Helvetica = "helvetica";

	// Token: 0x04001772 RID: 6002
	public static string HelveticaNeue = "helvetica-neue";

	// Token: 0x04001773 RID: 6003
	public static string DefaultCharset = "latin";

	// Token: 0x04001774 RID: 6004
	private string name;

	// Token: 0x04001775 RID: 6005
	private string resourceName;

	// Token: 0x04001776 RID: 6006
	private bool isDynamic;

	// Token: 0x04001777 RID: 6007
	private int size;

	// Token: 0x04001778 RID: 6008
	private global::Font.Style style;

	// Token: 0x04001779 RID: 6009
	private bool hasMultipleCharsets;

	// Token: 0x02000332 RID: 818
	public enum Style
	{
		// Token: 0x0400177B RID: 6011
		Regular,
		// Token: 0x0400177C RID: 6012
		Bold
	}
}
