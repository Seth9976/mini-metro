using System;
using System.Collections.Generic;
using Metro;
using UI;

// Token: 0x02000304 RID: 772
public class AchievementDefinition
{
	// Token: 0x170007FE RID: 2046
	// (get) Token: 0x06002042 RID: 8258 RVA: 0x000D37A8 File Offset: 0x000D19A8
	// (set) Token: 0x06002043 RID: 8259 RVA: 0x000D37B0 File Offset: 0x000D19B0
	public AchievementType Type { get; private set; }

	// Token: 0x170007FF RID: 2047
	// (get) Token: 0x06002044 RID: 8260 RVA: 0x000D37B9 File Offset: 0x000D19B9
	// (set) Token: 0x06002045 RID: 8261 RVA: 0x000D37C1 File Offset: 0x000D19C1
	public string Id { get; private set; }

	// Token: 0x06002046 RID: 8262 RVA: 0x000D37CC File Offset: 0x000D19CC
	public string GetIdForPlatform(string platformId)
	{
		string text;
		if (this.platformIds.TryGetValue(platformId, out text))
		{
			return text;
		}
		return "";
	}

	// Token: 0x17000800 RID: 2048
	// (get) Token: 0x06002047 RID: 8263 RVA: 0x000D37F0 File Offset: 0x000D19F0
	// (set) Token: 0x06002048 RID: 8264 RVA: 0x000D37F8 File Offset: 0x000D19F8
	public string CityId { get; private set; }

	// Token: 0x17000801 RID: 2049
	// (get) Token: 0x06002049 RID: 8265 RVA: 0x000D3801 File Offset: 0x000D1A01
	// (set) Token: 0x0600204A RID: 8266 RVA: 0x000D3809 File Offset: 0x000D1A09
	public int Score { get; private set; }

	// Token: 0x17000802 RID: 2050
	// (get) Token: 0x0600204B RID: 8267 RVA: 0x000D3812 File Offset: 0x000D1A12
	// (set) Token: 0x0600204C RID: 8268 RVA: 0x000D381A File Offset: 0x000D1A1A
	public int Day { get; private set; }

	// Token: 0x17000803 RID: 2051
	// (get) Token: 0x0600204D RID: 8269 RVA: 0x000D3823 File Offset: 0x000D1A23
	// (set) Token: 0x0600204E RID: 8270 RVA: 0x000D382B File Offset: 0x000D1A2B
	public StringId RestrictionDescription { get; private set; }

	// Token: 0x17000804 RID: 2052
	// (get) Token: 0x0600204F RID: 8271 RVA: 0x000D3834 File Offset: 0x000D1A34
	// (set) Token: 0x06002050 RID: 8272 RVA: 0x000D383C File Offset: 0x000D1A3C
	public string IconId { get; private set; }

	// Token: 0x17000805 RID: 2053
	// (get) Token: 0x06002051 RID: 8273 RVA: 0x000D3845 File Offset: 0x000D1A45
	// (set) Token: 0x06002052 RID: 8274 RVA: 0x000D384D File Offset: 0x000D1A4D
	public int DifficultyPriority { get; private set; }

	// Token: 0x17000806 RID: 2054
	// (get) Token: 0x06002053 RID: 8275 RVA: 0x000D3858 File Offset: 0x000D1A58
	public StringId Description
	{
		get
		{
			StringId stringId;
			try
			{
				stringId = (StringId)Enum.Parse(typeof(StringId), "ACHIEVEMENT_DESCRIPTION_" + this.Id.ToUpper());
			}
			catch
			{
				stringId = StringId.NONE;
			}
			return stringId;
		}
	}

	// Token: 0x17000807 RID: 2055
	// (get) Token: 0x06002054 RID: 8276 RVA: 0x000D38A8 File Offset: 0x000D1AA8
	// (set) Token: 0x06002055 RID: 8277 RVA: 0x000D38B0 File Offset: 0x000D1AB0
	public bool IsUgc { get; private set; }

	// Token: 0x17000808 RID: 2056
	// (get) Token: 0x06002056 RID: 8278 RVA: 0x000D38B9 File Offset: 0x000D1AB9
	// (set) Token: 0x06002057 RID: 8279 RVA: 0x000D38C1 File Offset: 0x000D1AC1
	public LocalizedString CustomDescription { get; private set; }

	// Token: 0x17000809 RID: 2057
	// (get) Token: 0x06002058 RID: 8280 RVA: 0x000D38CA File Offset: 0x000D1ACA
	// (set) Token: 0x06002059 RID: 8281 RVA: 0x000D38D2 File Offset: 0x000D1AD2
	public bool HasLoggedFailure { get; set; }

	// Token: 0x1700080A RID: 2058
	// (get) Token: 0x0600205A RID: 8282 RVA: 0x000D38DB File Offset: 0x000D1ADB
	public int RestrictionCount
	{
		get
		{
			return this.restrictions.Count;
		}
	}

	// Token: 0x1700080B RID: 2059
	// (get) Token: 0x0600205B RID: 8283 RVA: 0x000D38E8 File Offset: 0x000D1AE8
	public bool HasRestrictions
	{
		get
		{
			return this.RestrictionCount > 0;
		}
	}

	// Token: 0x0600205C RID: 8284 RVA: 0x000D38F3 File Offset: 0x000D1AF3
	public AchievementRestrictionDefinition GetRestriction(int index)
	{
		return this.restrictions[index];
	}

	// Token: 0x0600205D RID: 8285 RVA: 0x000D3904 File Offset: 0x000D1B04
	public List<CityDefinition> GetDependentCities(GameMode mode)
	{
		List<CityDefinition> list = new List<CityDefinition>();
		for (int i = 0; i < CityDatabase.Instance.Count; i++)
		{
			CityDefinition cityDefinition = CityDatabase.Instance[i];
			if (cityDefinition.IsDependentOnAchievement(mode, this.Id))
			{
				list.Add(cityDefinition);
			}
		}
		return list;
	}

	// Token: 0x0600205E RID: 8286 RVA: 0x000D3950 File Offset: 0x000D1B50
	public static AchievementDefinition FromJSON(JSON.Dictionary jsonDictionary)
	{
		if (jsonDictionary == null)
		{
			return null;
		}
		string @string = jsonDictionary.GetString("type");
		if (@string == null)
		{
			return null;
		}
		AchievementDefinition achievementDefinition = new AchievementDefinition();
		achievementDefinition.IsUgc = false;
		achievementDefinition.Type = (AchievementType)Enum.Parse(typeof(AchievementType), @string);
		if (jsonDictionary.ContainsKey("id"))
		{
			achievementDefinition.Id = jsonDictionary.GetString("id");
		}
		if (jsonDictionary.ContainsKey("platformIds"))
		{
			JSON.Dictionary dictionary = jsonDictionary.GetDictionary("platformIds");
			if (dictionary != null)
			{
				foreach (string text in dictionary.Keys)
				{
					string string2 = dictionary.GetString(text);
					if (!string.IsNullOrEmpty(string2))
					{
						achievementDefinition.platformIds[text] = string2;
					}
				}
			}
		}
		if (jsonDictionary.ContainsKey("city"))
		{
			achievementDefinition.CityId = jsonDictionary.GetString("city");
		}
		if (jsonDictionary.ContainsKey("icon"))
		{
			achievementDefinition.IconId = jsonDictionary.GetString("icon").ToUpper();
		}
		if (jsonDictionary.ContainsKey("difficultyPriority"))
		{
			achievementDefinition.DifficultyPriority = jsonDictionary.GetInt("difficultyPriority", 0);
		}
		if (achievementDefinition.Type == AchievementType.Score)
		{
			if (jsonDictionary.ContainsKey("score"))
			{
				achievementDefinition.Score = jsonDictionary.GetInt("score", 0);
			}
			else
			{
				Debug.Log("WARNING: Failed to find score in achievement {0}.", new object[] { achievementDefinition.Id });
			}
		}
		else if (achievementDefinition.Type == AchievementType.Day)
		{
			if (jsonDictionary.ContainsKey("day"))
			{
				achievementDefinition.Day = jsonDictionary.GetInt("day", 0);
			}
			else
			{
				Debug.Log("WARNING: Failed to find day in achievement {0}.", new object[] { achievementDefinition.Id });
			}
		}
		JSON.Array array = jsonDictionary.GetArray("restrictions");
		if (array != null)
		{
			for (int i = 0; i < array.Count; i++)
			{
				AchievementRestrictionDefinition achievementRestrictionDefinition = AchievementRestrictionDefinition.FromJSON(array.GetDictionary(i));
				if (achievementRestrictionDefinition == null)
				{
					Debug.Log("WARNING: Failed to restriction {0} in achievement {1}.", new object[] { i, achievementDefinition.Id });
				}
				else
				{
					achievementDefinition.restrictions.Add(achievementRestrictionDefinition);
				}
			}
		}
		achievementDefinition.RestrictionDescription = (jsonDictionary.ContainsKey("restrictionDescription") ? ((StringId)Enum.Parse(typeof(StringId), jsonDictionary.GetString("restrictionDescription"))) : StringId.NONE);
		return achievementDefinition;
	}

	// Token: 0x0600205F RID: 8287 RVA: 0x000D3BC0 File Offset: 0x000D1DC0
	public static AchievementDefinition FromUGC(JSON.Dictionary jsonDictionary, string ugcId, int count)
	{
		if (jsonDictionary == null)
		{
			return null;
		}
		string @string = jsonDictionary.GetString("type");
		if (@string == null)
		{
			Debug.LogWarning("AchievementDefinition.FromUGC: Could not find achievement type. Valid types are \"Score\" and \"Day\".", Array.Empty<object>());
			return null;
		}
		if (!Enum.IsDefined(typeof(AchievementType), @string) || @string.ToUpper().Equals("CUSTOM"))
		{
			Debug.LogWarning("AchievementDefinition.FromUGC: {0} is not a valid achievement type. Valid types are \"Score\" and \"Day\".", new object[] { @string });
			return null;
		}
		AchievementDefinition achievementDefinition = new AchievementDefinition();
		achievementDefinition.IsUgc = true;
		achievementDefinition.Type = (AchievementType)Enum.Parse(typeof(AchievementType), @string);
		if (jsonDictionary.GetString("id") == null)
		{
			Debug.LogWarning("AchievementDefinition.FromUGC: Could not find achievement id value.", Array.Empty<object>());
			return null;
		}
		achievementDefinition.Id = string.Format("{0}-{1}", ugcId, jsonDictionary.GetString("id"));
		string string2 = jsonDictionary.GetString("city");
		if (string2 == null)
		{
			Debug.LogWarning("AchievementDefinition.FromUGC: Could not find \"city\" id value.", Array.Empty<object>());
			return null;
		}
		achievementDefinition.CityId = string.Format("{0}-{1}", ugcId, string2);
		if (!CityDatabase.Instance.HasUgc() || CityDatabase.Instance.GetUgcCity(achievementDefinition.CityId) == null)
		{
			Debug.LogWarning("AchievementDefinition.FromUGC: Failed to find city with id {0}.", new object[] { achievementDefinition.CityId });
			return null;
		}
		achievementDefinition.IconId = jsonDictionary.GetString("icon");
		if (achievementDefinition.IconId == null)
		{
			Debug.LogWarning("AchievementDefinition.FromUGC: Could not find icon type. Using default. Valid types include \"ACHIEVEMENT\" and \"PASSENGER\".", Array.Empty<object>());
			achievementDefinition.IconId = "ACHIEVEMENT";
		}
		achievementDefinition.IconId = achievementDefinition.IconId.ToUpper();
		string text = achievementDefinition.IconId.Substring(0, 1) + achievementDefinition.IconId.Substring(1).ToLower();
		if (!Enum.IsDefined(typeof(Icon.Type), achievementDefinition.IconId) && !Enum.IsDefined(typeof(AssetType), text))
		{
			Debug.LogWarning("AchievementDefinition.FromUGC: {0} is not a valid achievement icon type. Valid types include \"ACHIEVEMENT\" and \"PASSENGER\".", new object[] { achievementDefinition.IconId });
			achievementDefinition.IconId = "ACHIEVEMENT";
		}
		if (achievementDefinition.IconId.Equals("NONE") || achievementDefinition.IconId.Equals("FERRY") || achievementDefinition.IconId.Equals("COUNT"))
		{
			Debug.LogWarning("AchievementDefinition.FromUGC: {0} is not a valid achievement icon type. Valid types include \"ACHIEVEMENT\" and \"PASSENGER\".", new object[] { achievementDefinition.IconId });
			achievementDefinition.IconId = "ACHIEVEMENT";
		}
		achievementDefinition.DifficultyPriority = jsonDictionary.GetInt("difficultyPriority", count);
		if (achievementDefinition.Type == AchievementType.Score)
		{
			if (!jsonDictionary.ContainsKey("score"))
			{
				Debug.Log("AchievementDefinition.FromUGC: Failed to find \"score\" in achievement {0}.", new object[] { achievementDefinition.Id });
				return null;
			}
			achievementDefinition.Score = jsonDictionary.GetInt("score", 100);
			if (achievementDefinition.Score <= 0)
			{
				Debug.Log("AchievementDefinition.FromUGC: Achievement {0} completion score must be greater than 0.", new object[] { achievementDefinition.Id });
				achievementDefinition.Score = 1;
			}
		}
		else if (achievementDefinition.Type == AchievementType.Day)
		{
			if (jsonDictionary.ContainsKey("day"))
			{
				achievementDefinition.Day = jsonDictionary.GetInt("day", 35);
			}
			else
			{
				if (!jsonDictionary.ContainsKey("score"))
				{
					Debug.Log("AchievementDefinition.FromUGC: Failed to find \"day\" in achievement {0}.", new object[] { achievementDefinition.Id });
					return null;
				}
				achievementDefinition.Day = jsonDictionary.GetInt("score", 35);
			}
			if (achievementDefinition.Day <= 0)
			{
				Debug.Log("AchievementDefinition.FromUGC: Achievement {0} completion day must be greater than 0.", new object[] { achievementDefinition.Id });
				achievementDefinition.Day = 1;
			}
		}
		string string3 = jsonDictionary.GetString("customDescription");
		if (string3 != null)
		{
			achievementDefinition.CustomDescription = new LocalizedString(LocaleDatabase.Instance.CurrentLocale, string3);
		}
		else if (achievementDefinition.Type == AchievementType.Score)
		{
			achievementDefinition.CustomDescription = new LocalizedString(LocaleDatabase.Instance.CurrentLocale, "Score " + achievementDefinition.Score.ToString() + " points.");
		}
		else
		{
			if (achievementDefinition.Type != AchievementType.Day)
			{
				return null;
			}
			achievementDefinition.CustomDescription = new LocalizedString(LocaleDatabase.Instance.CurrentLocale, "Reach day " + achievementDefinition.Day.ToString() + ".");
		}
		JSON.Array array = jsonDictionary.GetArray("restrictions");
		if (array != null)
		{
			for (int i = 0; i < array.Count; i++)
			{
				JSON.Dictionary dictionary = array.GetDictionary(i);
				if (dictionary == null)
				{
					Debug.Log("AchievementDefinition.FromUGC: Failed to parse dictionary for restriction {0} in achievement {1}.", new object[] { i, achievementDefinition.Id });
				}
				else
				{
					AchievementRestrictionDefinition achievementRestrictionDefinition = AchievementRestrictionDefinition.FromUGC(dictionary, achievementDefinition.CityId);
					if (achievementRestrictionDefinition == null)
					{
						Debug.Log("AchievementDefinition.FromUGC: Failed to load restriction {0} in achievement {1}.", new object[] { i, achievementDefinition.Id });
					}
					else
					{
						achievementDefinition.restrictions.Add(achievementRestrictionDefinition);
					}
				}
			}
		}
		achievementDefinition.RestrictionDescription = StringId.NONE;
		return achievementDefinition;
	}

	// Token: 0x040015D3 RID: 5587
	private readonly Dictionary<string, string> platformIds = new Dictionary<string, string>();

	// Token: 0x040015DF RID: 5599
	private List<AchievementRestrictionDefinition> restrictions = new List<AchievementRestrictionDefinition>();
}
