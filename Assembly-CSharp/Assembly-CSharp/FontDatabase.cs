using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000333 RID: 819
public class FontDatabase
{
	// Token: 0x170008B4 RID: 2228
	// (get) Token: 0x06002292 RID: 8850 RVA: 0x00003D18 File Offset: 0x00001F18
	public static bool UseBigFonts
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06002293 RID: 8851 RVA: 0x000DC838 File Offset: 0x000DAA38
	public FontDatabase()
	{
		FontDatabase.Helvetica110Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 110, true);
		FontDatabase.Helvetica100Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 100, true);
		FontDatabase.Helvetica90Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 90, true);
		FontDatabase.Helvetica85Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 85, true);
		FontDatabase.Helvetica72Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 72, true);
		FontDatabase.Helvetica65Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 65, true);
		FontDatabase.Helvetica60Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 60, true);
		FontDatabase.Helvetica55Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 55, true);
		FontDatabase.Helvetica45Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 45, true);
		FontDatabase.Helvetica40Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 40, true);
		FontDatabase.Helvetica38Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 38, true);
		FontDatabase.Helvetica30Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 30, true);
		FontDatabase.Helvetica24Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 24, true);
		FontDatabase.Helvetica22Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 22, true);
		FontDatabase.Helvetica18Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 18, true);
		FontDatabase.Helvetica15Bold = this.CreateFont(global::Font.Helvetica, global::Font.Style.Bold, 15, true);
		FontDatabase.Helvetica45 = this.CreateFont(global::Font.Helvetica, global::Font.Style.Regular, 45, true);
		FontDatabase.Helvetica38 = this.CreateFont(global::Font.Helvetica, global::Font.Style.Regular, 38, true);
		FontDatabase.Helvetica28 = this.CreateFont(global::Font.Helvetica, global::Font.Style.Regular, 28, true);
		FontDatabase.Helvetica24 = this.CreateFont(global::Font.Helvetica, global::Font.Style.Regular, 24, true);
		FontDatabase.Helvetica22 = this.CreateFont(global::Font.Helvetica, global::Font.Style.Regular, 22, true);
		FontDatabase.Helvetica19 = this.CreateFont(global::Font.Helvetica, global::Font.Style.Regular, 19, true);
		FontDatabase.Helvetica18 = this.CreateFont(global::Font.Helvetica, global::Font.Style.Regular, 18, true);
		FontDatabase.Helvetica15 = this.CreateFont(global::Font.Helvetica, global::Font.Style.Regular, 15, true);
		FontDatabase.Helvetica14 = this.CreateFont(global::Font.Helvetica, global::Font.Style.Regular, 14, true);
		FontDatabase.HelveticaNeue22Bold = this.CreateFont(global::Font.HelveticaNeue, global::Font.Style.Bold, 22, false);
		FontDatabase.HelveticaNeue18Bold = this.CreateFont(global::Font.HelveticaNeue, global::Font.Style.Bold, 18, false);
		FontDatabase.HelveticaNeue30 = this.CreateFont(global::Font.HelveticaNeue, global::Font.Style.Regular, 30, false);
		FontDatabase.HelveticaNeue24 = this.CreateFont(global::Font.HelveticaNeue, global::Font.Style.Regular, 24, false);
		FontDatabase.HelveticaNeue22 = this.CreateFont(global::Font.HelveticaNeue, global::Font.Style.Regular, 22, false);
		FontDatabase.HelveticaNeue18 = this.CreateFont(global::Font.HelveticaNeue, global::Font.Style.Regular, 18, false);
		if (!Main.IsDemo)
		{
			FontDatabase.Helvetica24D = this.CreateFont("Helvetica", "Fonts/HelveticaLTCom-Roman", global::Font.Style.Regular, 24);
		}
	}

	// Token: 0x06002294 RID: 8852 RVA: 0x000DCAEC File Offset: 0x000DACEC
	public void LoadFonts()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int j;
		if (this.loadedSuffix != null)
		{
			if (this.loadedSuffix == Futile.resourceSuffix)
			{
				return;
			}
			for (int i = 0; i < this.fonts.Count; i++)
			{
				this.fonts[i].Unload();
			}
			for (j = 0; j < this.atlases.Count; j++)
			{
				Futile.atlasManager.UnloadAtlas(this.atlases[j]);
			}
			this.atlases.Clear();
		}
		j = 0;
		for (;;)
		{
			string text = string.Format("Atlases/{0}/{1}/fonts-{2}", Main.Instance.PlatformGroup, Futile.resourceSuffix, j);
			global::Metro.Debug.Log("Loaded {0}", new object[] { text });
			if (!Futile.atlasManager.LoadAtlas(text, TextureFormat.Alpha8, false))
			{
				break;
			}
			this.atlases.Add(text);
			j++;
		}
		NativeExtensions.releaseRLEDecompressor();
		for (int k = 0; k < this.fonts.Count; k++)
		{
			this.fonts[k].Load();
		}
		this.loadedSuffix = string.Copy(Futile.resourceSuffix);
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		global::Metro.Debug.Log("FontDatabase: Loaded fonts for resource suffix '{0}' in {1}s.", new object[]
		{
			this.loadedSuffix,
			realtimeSinceStartup2 - realtimeSinceStartup
		});
	}

	// Token: 0x06002295 RID: 8853 RVA: 0x000DCC44 File Offset: 0x000DAE44
	private global::Font CreateFont(string font, global::Font.Style style, int size, bool hasMultipleCharsets)
	{
		global::Font font2 = new global::Font(font, style, size, hasMultipleCharsets);
		this.fonts.Add(font2);
		return font2;
	}

	// Token: 0x06002296 RID: 8854 RVA: 0x000DCC6C File Offset: 0x000DAE6C
	private global::Font CreateFont(string font, string resourceName, global::Font.Style style, int size)
	{
		global::Font font2 = new global::Font(font, resourceName, style, size);
		this.fonts.Add(font2);
		return font2;
	}

	// Token: 0x0400177D RID: 6013
	public static global::Font Helvetica110Bold;

	// Token: 0x0400177E RID: 6014
	public static global::Font Helvetica100Bold;

	// Token: 0x0400177F RID: 6015
	public static global::Font Helvetica90Bold;

	// Token: 0x04001780 RID: 6016
	public static global::Font Helvetica85Bold;

	// Token: 0x04001781 RID: 6017
	public static global::Font Helvetica72Bold;

	// Token: 0x04001782 RID: 6018
	public static global::Font Helvetica65Bold;

	// Token: 0x04001783 RID: 6019
	public static global::Font Helvetica60Bold;

	// Token: 0x04001784 RID: 6020
	public static global::Font Helvetica55Bold;

	// Token: 0x04001785 RID: 6021
	public static global::Font Helvetica45Bold;

	// Token: 0x04001786 RID: 6022
	public static global::Font Helvetica40Bold;

	// Token: 0x04001787 RID: 6023
	public static global::Font Helvetica38Bold;

	// Token: 0x04001788 RID: 6024
	public static global::Font Helvetica30Bold;

	// Token: 0x04001789 RID: 6025
	public static global::Font Helvetica24Bold;

	// Token: 0x0400178A RID: 6026
	public static global::Font Helvetica22Bold;

	// Token: 0x0400178B RID: 6027
	public static global::Font Helvetica18Bold;

	// Token: 0x0400178C RID: 6028
	public static global::Font Helvetica15Bold;

	// Token: 0x0400178D RID: 6029
	public static global::Font Helvetica45;

	// Token: 0x0400178E RID: 6030
	public static global::Font Helvetica38;

	// Token: 0x0400178F RID: 6031
	public static global::Font Helvetica28;

	// Token: 0x04001790 RID: 6032
	public static global::Font Helvetica24;

	// Token: 0x04001791 RID: 6033
	public static global::Font Helvetica22;

	// Token: 0x04001792 RID: 6034
	public static global::Font Helvetica19;

	// Token: 0x04001793 RID: 6035
	public static global::Font Helvetica18;

	// Token: 0x04001794 RID: 6036
	public static global::Font Helvetica15;

	// Token: 0x04001795 RID: 6037
	public static global::Font Helvetica14;

	// Token: 0x04001796 RID: 6038
	public static global::Font HelveticaNeue22Bold;

	// Token: 0x04001797 RID: 6039
	public static global::Font HelveticaNeue18Bold;

	// Token: 0x04001798 RID: 6040
	public static global::Font HelveticaNeue30;

	// Token: 0x04001799 RID: 6041
	public static global::Font HelveticaNeue24;

	// Token: 0x0400179A RID: 6042
	public static global::Font HelveticaNeue22;

	// Token: 0x0400179B RID: 6043
	public static global::Font HelveticaNeue18;

	// Token: 0x0400179C RID: 6044
	public static global::Font Helvetica24D;

	// Token: 0x0400179D RID: 6045
	private List<global::Font> fonts = new List<global::Font>();

	// Token: 0x0400179E RID: 6046
	private string loadedSuffix;

	// Token: 0x0400179F RID: 6047
	private List<string> atlases = new List<string>();
}
