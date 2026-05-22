using System;
using System.Collections.Generic;
using System.IO;
using Metro;

// Token: 0x020002FD RID: 765
public class AchievementDatabase
{
	// Token: 0x170007F6 RID: 2038
	public AchievementDefinition this[int key]
	{
		get
		{
			return this.achievements[key];
		}
	}

	// Token: 0x170007F7 RID: 2039
	public AchievementDefinition this[string key]
	{
		get
		{
			for (int i = 0; i < this.achievements.Count; i++)
			{
				if (this.achievements[i].Id == key)
				{
					return this.achievements[i];
				}
			}
			return null;
		}
	}

	// Token: 0x170007F8 RID: 2040
	// (get) Token: 0x0600202E RID: 8238 RVA: 0x000D2762 File Offset: 0x000D0962
	public int Count
	{
		get
		{
			return this.achievements.Count;
		}
	}

	// Token: 0x0600202F RID: 8239 RVA: 0x000D2770 File Offset: 0x000D0970
	public bool Load()
	{
		foreach (string text in new List<string> { "Achievements/achievements" })
		{
			Debug.Log("AchievementDatabase: Loading achievements {0}.", new object[] { text });
			JSON.Dictionary dictionary = JSON.Load(text) as JSON.Dictionary;
			if (dictionary == null)
			{
				Debug.LogWarning("AchievementDatabase: Failed to parse JSON.", Array.Empty<object>());
			}
			else
			{
				JSON.Array array = dictionary.GetArray("achievements");
				if (array != null)
				{
					for (int i = 0; i < array.Count; i++)
					{
						AchievementDefinition achievementDefinition = AchievementDefinition.FromJSON(array.GetDictionary(i));
						if (achievementDefinition == null)
						{
							Debug.LogWarning("AchievementDatabase: Failed to load achievement {0}.", new object[] { i });
						}
						else
						{
							this.achievements.Add(achievementDefinition);
						}
					}
				}
			}
		}
		return true;
	}

	// Token: 0x06002030 RID: 8240 RVA: 0x0000F230 File Offset: 0x0000D430
	public bool CheckPlatformIsSupported(string platformId)
	{
		return true;
	}

	// Token: 0x06002031 RID: 8241 RVA: 0x000D2864 File Offset: 0x000D0A64
	public bool LoadUgc(List<string> ugcPaths)
	{
		for (int i = 0; i < ugcPaths.Count; i++)
		{
			string text = ugcPaths[i];
			string text2 = string.Format("{0}/{1}", text, "achievements.json");
			string fileName = Path.GetFileName(text);
			if (File.Exists(text2))
			{
				JSON.Dictionary dictionary = JSON.LoadFromString(File.ReadAllText(text2)) as JSON.Dictionary;
				if (dictionary == null)
				{
					Debug.Log("AchievementDatabase: Failed to parse UGC achievements JSON in {0}.", new object[] { fileName });
				}
				else
				{
					JSON.Array array = dictionary.GetArray("achievements");
					if (array != null)
					{
						for (int j = 0; j < array.Count; j++)
						{
							AchievementDefinition achievementDefinition = AchievementDefinition.FromUGC(array.GetDictionary(j), fileName, j);
							if (achievementDefinition == null)
							{
								Debug.LogWarning("AchievementDatabase: Failed to load achievement {0}.", new object[] { j });
							}
							else
							{
								this.achievements.Add(achievementDefinition);
							}
						}
					}
				}
			}
		}
		return true;
	}

	// Token: 0x06002032 RID: 8242 RVA: 0x000D2948 File Offset: 0x000D0B48
	private AchievementDatabase()
	{
	}

	// Token: 0x06002033 RID: 8243 RVA: 0x000D295C File Offset: 0x000D0B5C
	public bool ContainsAchievement(string achievementName)
	{
		for (int i = 0; i < this.achievements.Count; i++)
		{
			if (this.achievements[i].Id == achievementName)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x170007F9 RID: 2041
	// (get) Token: 0x06002034 RID: 8244 RVA: 0x000D299B File Offset: 0x000D0B9B
	public static AchievementDatabase Instance
	{
		get
		{
			if (AchievementDatabase.instance == null)
			{
				AchievementDatabase.instance = new AchievementDatabase();
			}
			return AchievementDatabase.instance;
		}
	}

	// Token: 0x040015B1 RID: 5553
	private List<AchievementDefinition> achievements = new List<AchievementDefinition>();

	// Token: 0x040015B2 RID: 5554
	private static AchievementDatabase instance;
}
