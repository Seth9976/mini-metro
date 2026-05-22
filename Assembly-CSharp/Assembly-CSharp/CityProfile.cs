using System;
using System.Collections.Generic;

// Token: 0x02000305 RID: 773
public class CityProfile
{
	// Token: 0x06002062 RID: 8290 RVA: 0x000D40B8 File Offset: 0x000D22B8
	public CityStatistics GetStatistics(GameMode mode)
	{
		if (this.statistics.ContainsKey(mode))
		{
			return this.statistics[mode];
		}
		CityStatistics cityStatistics = new CityStatistics();
		this.statistics[mode] = cityStatistics;
		return cityStatistics;
	}

	// Token: 0x06002063 RID: 8291 RVA: 0x000D40F4 File Offset: 0x000D22F4
	public void ResetStatistics()
	{
		foreach (CityStatistics cityStatistics in this.statistics.Values)
		{
			cityStatistics.ResetStatistics();
		}
	}

	// Token: 0x06002064 RID: 8292 RVA: 0x000D414C File Offset: 0x000D234C
	public void SetNewlyUnlocked(GameMode mode, bool unlocked)
	{
		if (unlocked)
		{
			if (!this.newlyUnlockedModes.Contains(mode))
			{
				this.newlyUnlockedModes.Add(mode);
				return;
			}
		}
		else
		{
			while (this.newlyUnlockedModes.Contains(mode))
			{
				this.newlyUnlockedModes.Remove(mode);
			}
		}
	}

	// Token: 0x06002065 RID: 8293 RVA: 0x000D4187 File Offset: 0x000D2387
	public bool IsNewlyUnlocked(GameMode mode)
	{
		return this.newlyUnlockedModes.Contains(mode);
	}

	// Token: 0x06002066 RID: 8294 RVA: 0x000D4198 File Offset: 0x000D2398
	public MergeResult Merge(CityProfile other)
	{
		MergeResult mergeResult = MergeResult.NoChanges;
		foreach (KeyValuePair<GameMode, CityStatistics> keyValuePair in other.statistics)
		{
			CityStatistics cityStatistics = this.GetStatistics(keyValuePair.Key);
			CityStatistics value = keyValuePair.Value;
			if (cityStatistics.Merge(value) == MergeResult.Changes)
			{
				mergeResult = MergeResult.Changes;
			}
		}
		for (int i = 0; i < other.newlyUnlockedModes.Count; i++)
		{
			if (!this.newlyUnlockedModes.Contains(other.newlyUnlockedModes[i]))
			{
				this.newlyUnlockedModes.Add(other.newlyUnlockedModes[i]);
				mergeResult = MergeResult.Changes;
			}
		}
		return mergeResult;
	}

	// Token: 0x06002067 RID: 8295 RVA: 0x000D4258 File Offset: 0x000D2458
	public object ToJSON()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (this.statistics.Count > 0)
		{
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			foreach (KeyValuePair<GameMode, CityStatistics> keyValuePair in this.statistics)
			{
				dictionary2[keyValuePair.Key.ToString()] = keyValuePair.Value.ToJSON();
			}
			dictionary["statistics"] = dictionary2;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < this.newlyUnlockedModes.Count; i++)
		{
			list.Add(this.newlyUnlockedModes[i].ToString());
		}
		dictionary["new"] = list;
		return dictionary;
	}

	// Token: 0x06002068 RID: 8296 RVA: 0x000D4344 File Offset: 0x000D2544
	public static CityProfile FromJSON(JSON.Dictionary jsonCityProfile)
	{
		CityProfile cityProfile = new CityProfile();
		JSON.Dictionary dictionary = jsonCityProfile.GetDictionary("statistics");
		if (dictionary != null)
		{
			foreach (GameMode gameMode in (GameMode[])Enum.GetValues(typeof(GameMode)))
			{
				JSON.Dictionary dictionary2 = dictionary.GetDictionary(gameMode.ToString());
				if (dictionary2 != null)
				{
					cityProfile.statistics[gameMode] = CityStatistics.FromJSON(dictionary2);
				}
			}
		}
		JSON.Array array2 = jsonCityProfile.GetArray("new");
		if (array2 != null)
		{
			for (int j = 0; j < array2.Count; j++)
			{
				cityProfile.newlyUnlockedModes.Add((GameMode)Enum.Parse(typeof(GameMode), array2.GetString(j)));
			}
		}
		return cityProfile;
	}

	// Token: 0x040015E0 RID: 5600
	private Dictionary<GameMode, CityStatistics> statistics = new Dictionary<GameMode, CityStatistics>();

	// Token: 0x040015E1 RID: 5601
	private List<GameMode> newlyUnlockedModes = new List<GameMode>();
}
