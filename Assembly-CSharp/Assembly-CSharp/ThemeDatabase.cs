using System;
using System.Collections.Generic;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x0200015A RID: 346
public class ThemeDatabase
{
	// Token: 0x17000456 RID: 1110
	public Theme this[string key]
	{
		get
		{
			if (this.themes.ContainsKey(key))
			{
				return this.themes[key];
			}
			return null;
		}
	}

	// Token: 0x17000457 RID: 1111
	// (get) Token: 0x06000F7B RID: 3963 RVA: 0x0005912B File Offset: 0x0005732B
	public Theme MenuTheme
	{
		get
		{
			return this.menuTheme;
		}
	}

	// Token: 0x17000458 RID: 1112
	// (get) Token: 0x06000F7C RID: 3964 RVA: 0x00059133 File Offset: 0x00057333
	public Theme ColorblindTheme
	{
		get
		{
			return this.colorblindTheme;
		}
	}

	// Token: 0x06000F7D RID: 3965 RVA: 0x0005913C File Offset: 0x0005733C
	public bool Load()
	{
		foreach (string text in new List<string>
		{
			"Themes/addisababa", "Themes/boston", "Themes/bvg", "Themes/clipper", "Themes/collserola", "Themes/danube", "Themes/ezlink", "Themes/giza", "Themes/han", "Themes/hop",
			"Themes/huangpu", "Themes/kansai", "Themes/lagoon", "Themes/link", "Themes/lisbon", "Themes/luz", "Themes/malaren", "Themes/mapocho", "Themes/menu", "Themes/metro",
			"Themes/metro1937", "Themes/metrosu", "Themes/michigan", "Themes/myki", "Themes/nanjing", "Themes/neva", "Themes/octopus", "Themes/opus", "Themes/potomac", "Themes/subway",
			"Themes/subway1972", "Themes/tashkent", "Themes/thane", "Themes/tokyo", "Themes/tube", "Themes/tube1960", "Themes/yangtze", "Themes/zhujiang", "Themes/tutorial", "Themes/faq",
			"Themes/canberra", "Themes/warsaw"
		})
		{
			object obj = JSON.Load(text);
			if (obj == null)
			{
				global::Metro.Debug.Log("ThemeDatabase: Failed to load JSON for theme '{0}'.", new object[] { text });
			}
			else
			{
				Theme theme = Theme.FromJSON(obj);
				if (theme != null)
				{
					this.themes.Add(theme.Name, theme);
				}
			}
		}
		this.menuTheme = this["Menu"];
		this.colorblindTheme = Theme.FromJSON(JSON.Load("Themes/colorblind"));
		return true;
	}

	// Token: 0x06000F7E RID: 3966 RVA: 0x000593B8 File Offset: 0x000575B8
	public bool LoadUgc(List<string> ugcPaths)
	{
		for (int i = 0; i < ugcPaths.Count; i++)
		{
			string text = ugcPaths[i];
			string text2 = string.Format("{0}/{1}", text, "theme.json");
			string fileName = Path.GetFileName(text);
			if (File.Exists(text2))
			{
				Theme theme = Theme.FromUGC(JSON.LoadFromString(File.ReadAllText(text2)), fileName);
				if (theme == null)
				{
					global::Metro.Debug.Log("ThemeDatabase: Failed to parse UGC theme in {0}.", new object[] { fileName });
				}
				else if (!this.themes.TryAdd(theme.Name, theme))
				{
					global::UnityEngine.Debug.LogErrorFormat("ThemeDatabase: Duplicate theme name '{0}' in {1}.", new object[] { theme.Name, text2 });
				}
			}
		}
		return true;
	}

	// Token: 0x06000F7F RID: 3967 RVA: 0x00059466 File Offset: 0x00057666
	private ThemeDatabase()
	{
	}

	// Token: 0x17000459 RID: 1113
	// (get) Token: 0x06000F80 RID: 3968 RVA: 0x00059479 File Offset: 0x00057679
	public static ThemeDatabase Instance
	{
		get
		{
			if (ThemeDatabase.instance == null)
			{
				ThemeDatabase.instance = new ThemeDatabase();
			}
			return ThemeDatabase.instance;
		}
	}

	// Token: 0x04000856 RID: 2134
	private Dictionary<string, Theme> themes = new Dictionary<string, Theme>();

	// Token: 0x04000857 RID: 2135
	private Theme menuTheme;

	// Token: 0x04000858 RID: 2136
	private Theme colorblindTheme;

	// Token: 0x04000859 RID: 2137
	private static ThemeDatabase instance;
}
