using System;
using Metro;

// Token: 0x02000303 RID: 771
public class AchievementRestrictionDefinition
{
	// Token: 0x170007FA RID: 2042
	// (get) Token: 0x06002036 RID: 8246 RVA: 0x000D29B3 File Offset: 0x000D0BB3
	// (set) Token: 0x06002037 RID: 8247 RVA: 0x000D29BB File Offset: 0x000D0BBB
	public int Minimum { get; private set; }

	// Token: 0x170007FB RID: 2043
	// (get) Token: 0x06002038 RID: 8248 RVA: 0x000D29C4 File Offset: 0x000D0BC4
	// (set) Token: 0x06002039 RID: 8249 RVA: 0x000D29CC File Offset: 0x000D0BCC
	public int Maximum { get; private set; }

	// Token: 0x170007FC RID: 2044
	// (get) Token: 0x0600203A RID: 8250 RVA: 0x000D29D5 File Offset: 0x000D0BD5
	// (set) Token: 0x0600203B RID: 8251 RVA: 0x000D29DD File Offset: 0x000D0BDD
	public RestrictionType Type { get; private set; }

	// Token: 0x170007FD RID: 2045
	// (get) Token: 0x0600203C RID: 8252 RVA: 0x000D29E6 File Offset: 0x000D0BE6
	// (set) Token: 0x0600203D RID: 8253 RVA: 0x000D29EE File Offset: 0x000D0BEE
	public RestrictionScope Scope { get; private set; }

	// Token: 0x0600203E RID: 8254 RVA: 0x000D29F8 File Offset: 0x000D0BF8
	public bool IsMet(int gameMinimum, int gameMaximum)
	{
		bool flag = this.Minimum != -1 && gameMinimum < this.Minimum;
		bool flag2 = this.Maximum != -1 && gameMaximum > this.Maximum;
		return !flag && !flag2;
	}

	// Token: 0x0600203F RID: 8255 RVA: 0x000D2A38 File Offset: 0x000D0C38
	public static AchievementRestrictionDefinition FromJSON(JSON.Dictionary jsonDictionary)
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
		AchievementRestrictionDefinition achievementRestrictionDefinition = new AchievementRestrictionDefinition();
		achievementRestrictionDefinition.Type = (RestrictionType)Enum.Parse(typeof(RestrictionType), @string);
		string string2 = jsonDictionary.GetString("scope");
		achievementRestrictionDefinition.Scope = ((string2 == null) ? RestrictionScope.Global : ((RestrictionScope)Enum.Parse(typeof(RestrictionScope), string2)));
		achievementRestrictionDefinition.Minimum = (jsonDictionary.ContainsKey("min") ? jsonDictionary.GetInt("min", 0) : (-1));
		achievementRestrictionDefinition.Maximum = (jsonDictionary.ContainsKey("max") ? jsonDictionary.GetInt("max", 0) : (-1));
		return achievementRestrictionDefinition;
	}

	// Token: 0x06002040 RID: 8256 RVA: 0x000D2AEC File Offset: 0x000D0CEC
	public static AchievementRestrictionDefinition FromUGC(JSON.Dictionary jsonDictionary, string cityId)
	{
		if (jsonDictionary == null)
		{
			return null;
		}
		AchievementRestrictionDefinition achievementRestrictionDefinition = new AchievementRestrictionDefinition();
		string @string = jsonDictionary.GetString("type");
		if (@string == null)
		{
			Debug.LogWarning("AchievementDefinition.FromUGC: Could not find restriction type. Valid types are \"Carriage\", \"Crossing\", \"Hub\", \"Line\", \"Locomotive\", \"Loop\", and \"Station\".", Array.Empty<object>());
			return null;
		}
		if (!Enum.IsDefined(typeof(RestrictionType), @string) || @string.ToUpper().Equals("COUNT"))
		{
			Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: {0} is not a valid restriction type. Valid types are \"Carriage\", \"Crossing\", \"Hub\", \"Line\", \"Locomotive\", \"Loop\", and \"Station\".", new object[] { @string });
			return null;
		}
		achievementRestrictionDefinition.Type = (RestrictionType)Enum.Parse(typeof(RestrictionType), @string);
		string string2 = jsonDictionary.GetString("scope");
		if (string2 == null)
		{
			Debug.LogWarning("AchievementDefinition.FromUGC: Could not find restriction scope. Defaulted to Global. Valid types are \"Global\", \"Line\", \"Square\", and \"Crossing\".", Array.Empty<object>());
			achievementRestrictionDefinition.Scope = RestrictionScope.Global;
		}
		else
		{
			if (!Enum.IsDefined(typeof(RestrictionScope), string2) || string2.ToUpper().Equals("COUNT") || string2.ToUpper().Equals("TRAIN"))
			{
				Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: {0} is not a valid restriction scope. Valid types are \"Global\", \"Line\", \"Square\", and \"Crossing\".", new object[] { string2 });
				return null;
			}
			achievementRestrictionDefinition.Scope = (RestrictionScope)Enum.Parse(typeof(RestrictionScope), string2);
		}
		achievementRestrictionDefinition.Minimum = (jsonDictionary.ContainsKey("min") ? jsonDictionary.GetInt("min", 0) : (-1));
		if (achievementRestrictionDefinition.Minimum < 0 && achievementRestrictionDefinition.Minimum != -1)
		{
			achievementRestrictionDefinition.Minimum = -1;
			Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Minimums must be greater than or equal to 0, or -1 to set no minimum. Defaulting to -1.", Array.Empty<object>());
		}
		achievementRestrictionDefinition.Maximum = (jsonDictionary.ContainsKey("max") ? jsonDictionary.GetInt("max", 0) : (-1));
		if (achievementRestrictionDefinition.Maximum < 0 && achievementRestrictionDefinition.Maximum != -1)
		{
			achievementRestrictionDefinition.Maximum = -1;
			Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Maximums must be greater than or equal to 0, or -1 to set no minimum. Defaulting to -1.", Array.Empty<object>());
		}
		if (achievementRestrictionDefinition.Minimum == -1 && achievementRestrictionDefinition.Maximum == -1)
		{
			Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load, Minimum and Maximum are both -1 or missing. Either a Minimum or a Maximum value must be set.", Array.Empty<object>());
			return null;
		}
		if (achievementRestrictionDefinition.Minimum > achievementRestrictionDefinition.Maximum && achievementRestrictionDefinition.Maximum != -1)
		{
			Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load, Minimum {0} cannot be higher than Maximum {1}.", new object[] { achievementRestrictionDefinition.Minimum, achievementRestrictionDefinition.Maximum });
			return null;
		}
		if (achievementRestrictionDefinition.Type != RestrictionType.Line && (achievementRestrictionDefinition.Scope == RestrictionScope.Square || achievementRestrictionDefinition.Scope == RestrictionScope.Crossing))
		{
			Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction Scope \"Square\" and \"Crossing\" must appear with a restriction Type \"Line\".", Array.Empty<object>());
			return null;
		}
		CityDefinition ugcCity = CityDatabase.Instance.GetUgcCity(cityId);
		if (achievementRestrictionDefinition.Type == RestrictionType.Line)
		{
			if (achievementRestrictionDefinition.Scope == RestrictionScope.Line)
			{
				Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction Type \"Line\" cannot appear with Scope \"Line\".", Array.Empty<object>());
				return null;
			}
			if (ugcCity != null)
			{
				int num = ugcCity.InitialUpgradeCount(AssetType.Line);
				if (achievementRestrictionDefinition.Minimum != -1 && num < achievementRestrictionDefinition.Minimum)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: City {0} has fewer initial lines ({1}) than restriction minimum ({2}).", new object[] { cityId, num, achievementRestrictionDefinition.Minimum });
				}
			}
			if (achievementRestrictionDefinition.Scope == RestrictionScope.Global && ugcCity != null && achievementRestrictionDefinition.Maximum != -1)
			{
				int permanentLineCount = ugcCity.PermanentLineCount;
				if (permanentLineCount > achievementRestrictionDefinition.Maximum)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load, city {0} has more permanent lines ({1}) than this restriction allows maximum lines ({2}).", new object[] { cityId, permanentLineCount, achievementRestrictionDefinition.Maximum });
					return null;
				}
				if (permanentLineCount == achievementRestrictionDefinition.Maximum)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: City {0} has as many permanent lines ({1}) than this restriction allows maximum lines ({2}).The player will not be able to place new lines with this achievement.", new object[] { cityId, permanentLineCount, achievementRestrictionDefinition.Maximum });
				}
			}
			if (achievementRestrictionDefinition.Scope == RestrictionScope.Square)
			{
				if (achievementRestrictionDefinition.Maximum != -1 && ugcCity != null && ugcCity.PermanentLineCount > 0 && ugcCity.PermanentLineDefinitions != null)
				{
					int num2 = 0;
					for (int i = 0; i < ugcCity.PermanentLineDefinitions.Count; i++)
					{
						if (ugcCity.PermanentLineDefinitions[i] != null)
						{
							LineDefinition lineDefinition = ugcCity.PermanentLineDefinitions[i];
							for (int j = 0; j < lineDefinition.Links.Count; j++)
							{
								LinkStopDefinition linkStopDefinition = lineDefinition.Links[j];
								StationDefinition stationByTag = ugcCity.GetStationByTag(linkStopDefinition.Tag);
								if (stationByTag != null && stationByTag.Type != StationType.SQUARE)
								{
									num2++;
									break;
								}
							}
						}
					}
					if (num2 > achievementRestrictionDefinition.Maximum)
					{
						Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load. There are more permanent lines with Square stations connected ({0}) than allowed maximum ({1}).", new object[] { num2, achievementRestrictionDefinition.Maximum });
						return null;
					}
				}
				if (achievementRestrictionDefinition.Minimum != -1 && ugcCity != null && ugcCity.StationTypeCount(StationType.SQUARE) < 1)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: City has no initial Square stations to fulfill this restriction.Consider adding an initial Square type station so that at least {0} lines can connect to squares.", new object[] { achievementRestrictionDefinition.Minimum });
				}
			}
			if (achievementRestrictionDefinition.Scope == RestrictionScope.Crossing && ugcCity != null && !ugcCity.FromSteam && ugcCity.PermanentLineCount > 0)
			{
				if (achievementRestrictionDefinition.Minimum != -1)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: There are permanent lines in this city. Make sure to check that each line does not use fewer crossings than restriction minimum per line ({0}).", new object[] { achievementRestrictionDefinition.Minimum });
				}
				if (achievementRestrictionDefinition.Maximum != -1)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: There are permanent lines in this city. Make sure to check that each line does not use more crossings than restriction maximum per line ({0}).", new object[] { achievementRestrictionDefinition.Maximum });
				}
			}
		}
		if (achievementRestrictionDefinition.Type == RestrictionType.Locomotive)
		{
			int num3 = ugcCity.InitialUpgradeCount(AssetType.Locomotive) + ugcCity.InitialUpgradeCount(AssetType.Tram) + ugcCity.InitialUpgradeCount(AssetType.Shinkansen);
			if (achievementRestrictionDefinition.Scope == RestrictionScope.Global)
			{
				if (ugcCity != null && achievementRestrictionDefinition.Maximum != -1)
				{
					if (num3 > achievementRestrictionDefinition.Maximum)
					{
						Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load, city {0} has more initial trains ({1}) than this restriction allows maximum trains ({2}).", new object[] { cityId, num3, achievementRestrictionDefinition.Maximum });
						return null;
					}
					if (num3 == achievementRestrictionDefinition.Maximum)
					{
						Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: City {0} has as many initial trains ({1}) than this restriction allows maximum trains ({2}).The player will not be able to place new trains with this achievement.", new object[] { cityId, num3, achievementRestrictionDefinition.Maximum });
					}
				}
				if (achievementRestrictionDefinition.Minimum != -1 && num3 < achievementRestrictionDefinition.Minimum)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: City {0} has fewer initial train upgrades ({1}) than restriction minimum ({2}).", new object[] { cityId, num3, achievementRestrictionDefinition.Minimum });
				}
			}
			if (achievementRestrictionDefinition.Scope == RestrictionScope.Line && ugcCity != null)
			{
				if (num3 < achievementRestrictionDefinition.Minimum)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load. City {0} has fewer initial train upgrades ({1}) than restriction minimum ({2}).", new object[] { cityId, num3, achievementRestrictionDefinition.Minimum });
					return null;
				}
				if (ugcCity.PermanentLineCount > 0 && ugcCity.PermanentLineAssets != null)
				{
					for (int k = 0; k < ugcCity.PermanentLineAssets.Count; k++)
					{
						if (ugcCity.PermanentLineAssets[k] != null && !ugcCity.CanEditTrains[k])
						{
							int num4 = 0;
							for (int l = 0; l < ugcCity.PermanentLineAssets[k].Count; l++)
							{
								AssetType assetType = ugcCity.PermanentLineAssets[k][l];
								if (assetType == AssetType.Locomotive || assetType == AssetType.Tram || assetType == AssetType.Shinkansen)
								{
									num4++;
								}
							}
							if (achievementRestrictionDefinition.Maximum != -1 && num4 > achievementRestrictionDefinition.Maximum)
							{
								Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load. Permanent line with index {0} has more initial trains than allowed maximum ({1}).", new object[] { num4, achievementRestrictionDefinition.Maximum });
								return null;
							}
							if (achievementRestrictionDefinition.Minimum != -1 && num4 < achievementRestrictionDefinition.Minimum)
							{
								Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load. Permanent line with index {0} has fewer initial trains than allowed minimum ({1}).", new object[] { num4, achievementRestrictionDefinition.Minimum });
								return null;
							}
						}
					}
				}
			}
		}
		if (achievementRestrictionDefinition.Type == RestrictionType.Carriage)
		{
			int num5 = ugcCity.InitialUpgradeCount(AssetType.Carriage);
			if (achievementRestrictionDefinition.Scope == RestrictionScope.Global)
			{
				if (ugcCity != null && achievementRestrictionDefinition.Maximum != -1)
				{
					if (num5 > achievementRestrictionDefinition.Maximum)
					{
						Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load, city {0} has more initial carriages ({1}) than this restriction allows maximum carriages ({2}).", new object[] { cityId, num5, achievementRestrictionDefinition.Maximum });
						return null;
					}
					if (num5 == achievementRestrictionDefinition.Maximum)
					{
						Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: City {0} has as many initial carriages ({1}) than this restriction allows maximum carriages ({2}).The player will not be able to place new carriages with this achievement.", new object[] { cityId, num5, achievementRestrictionDefinition.Maximum });
					}
				}
				if (achievementRestrictionDefinition.Minimum != -1 && num5 < achievementRestrictionDefinition.Minimum)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: City {0} has fewer initial carriage upgrades ({1}) than restriction minimum ({2}).", new object[] { cityId, num5, achievementRestrictionDefinition.Minimum });
				}
			}
			if (achievementRestrictionDefinition.Scope == RestrictionScope.Line && ugcCity != null)
			{
				if (achievementRestrictionDefinition.Minimum != -1 && num5 < achievementRestrictionDefinition.Minimum)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load. City {0} has fewer initial train upgrades ({1}) than restriction minimum ({2}).", new object[] { cityId, num5, achievementRestrictionDefinition.Minimum });
					return null;
				}
				if (ugcCity.PermanentLineCount > 0 && ugcCity.PermanentLineAssets != null)
				{
					for (int m = 0; m < ugcCity.PermanentLineAssets.Count; m++)
					{
						if (ugcCity.PermanentLineAssets[m] != null && !ugcCity.CanEditTrains[m])
						{
							int num6 = 0;
							for (int n = 0; n < ugcCity.PermanentLineAssets[m].Count; n++)
							{
								if (ugcCity.PermanentLineAssets[m][n] == AssetType.Carriage)
								{
									num6++;
								}
							}
							if (achievementRestrictionDefinition.Maximum != -1 && num6 > achievementRestrictionDefinition.Maximum)
							{
								Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load. Permanent line with index {0} has more initial carriages than allowed maximum ({1}).", new object[] { num6, achievementRestrictionDefinition.Maximum });
								return null;
							}
							if (achievementRestrictionDefinition.Minimum != -1 && num6 < achievementRestrictionDefinition.Minimum)
							{
								Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load. Permanent line with index {0} has fewer initial carriages than allowed minimum ({1}).", new object[] { num6, achievementRestrictionDefinition.Minimum });
								return null;
							}
						}
					}
				}
			}
		}
		if (achievementRestrictionDefinition.Type == RestrictionType.Crossing)
		{
			if (achievementRestrictionDefinition.Scope == RestrictionScope.Global)
			{
				if (ugcCity != null && !ugcCity.FromSteam && achievementRestrictionDefinition.Maximum != -1 && ugcCity.PermanentLineCount > 0)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: There are permanent lines in this city. Make sure to check that they do not use more total crossings than restriction maximum ({0}).", new object[] { achievementRestrictionDefinition.Maximum });
				}
				if (achievementRestrictionDefinition.Minimum != -1)
				{
					int num7 = ugcCity.InitialUpgradeCount(AssetType.Crossing);
					if (num7 < achievementRestrictionDefinition.Minimum)
					{
						Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: City {0} has fewer initial crossing upgrades ({1}) than restriction minimum ({2}).", new object[] { cityId, num7, achievementRestrictionDefinition.Minimum });
					}
				}
			}
			if (achievementRestrictionDefinition.Scope == RestrictionScope.Line && ugcCity != null && !ugcCity.FromSteam && achievementRestrictionDefinition.Maximum != -1 && ugcCity.PermanentLineCount > 0)
			{
				Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: There are permanent lines in this city. Make sure to check that each line does not use more crossings than restriction maximum per line ({0}).", new object[] { achievementRestrictionDefinition.Maximum });
			}
		}
		if (achievementRestrictionDefinition.Type == RestrictionType.Loop)
		{
			if (achievementRestrictionDefinition.Scope == RestrictionScope.Global && achievementRestrictionDefinition.Minimum != -1)
			{
				Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: Requiring a Minimum number of Global loops may cause issues.", Array.Empty<object>());
				if (ugcCity != null && ugcCity.InitialUpgradeCount(AssetType.Line) < achievementRestrictionDefinition.Minimum)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: Player starts with fewer lines ({0}) than required number of loops ({1}).", new object[]
					{
						ugcCity.InitialUpgradeCount(AssetType.Line),
						achievementRestrictionDefinition.Minimum
					});
				}
			}
			if (achievementRestrictionDefinition.Scope == RestrictionScope.Line)
			{
				if (achievementRestrictionDefinition.Minimum != -1 && achievementRestrictionDefinition.Maximum != -1)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load. Type \"Loop\" per Scope \"Line\" restrictions cannot have both aMinimum and Maximum set. Please set Minimum to 1, to require all lines to to be loops, orMaximum to 0, to require that the player use no loops.", Array.Empty<object>());
					return null;
				}
				if (achievementRestrictionDefinition.Minimum != -1 && achievementRestrictionDefinition.Minimum != 1)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load. Type \"Loop\" per Scope \"Line\" restrictions may only have a Minimum value of 1.Please set Minimum to 1, to require all lines to to be loops, or Maximum to 0, to require that the player use no loops.", Array.Empty<object>());
					return null;
				}
				if (achievementRestrictionDefinition.Maximum != -1 && achievementRestrictionDefinition.Maximum != 0)
				{
					Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load. Type \"Loop\" per Scope \"Line\" restrictions may only have a Maximum value of 0.Please set Minimum to 1, to require all lines to to be loops, or Maximum to 0, to require that the player use no loops.", Array.Empty<object>());
					return null;
				}
			}
		}
		if (achievementRestrictionDefinition.Type == RestrictionType.Hub)
		{
			if (achievementRestrictionDefinition.Scope != RestrictionScope.Global)
			{
				Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Type \"Hub\" restrictions may only have \"Global\" scope, for a minimum or maximum number of stations connect to all lines", Array.Empty<object>());
				return null;
			}
			if (ugcCity != null && !ugcCity.FromSteam && ugcCity.PermanentLineCount > 1)
			{
				Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Warning: If there are multiple permanent lines in this city, make sure that they do not cause this restriction to fail. Hubs are defined as stations where all existing lines connect to, and permanent linesare counted in this calculation.", Array.Empty<object>());
			}
		}
		if (achievementRestrictionDefinition.Type == RestrictionType.Station)
		{
			if (achievementRestrictionDefinition.Scope != RestrictionScope.Line)
			{
				Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction type \"Station\" must appear with a restriction scope \"Line\".", Array.Empty<object>());
				return null;
			}
			if (ugcCity != null && ugcCity.PermanentLineCount > 0 && ugcCity.PermanentLineDefinitions != null)
			{
				for (int num8 = 0; num8 < ugcCity.PermanentLineDefinitions.Count; num8++)
				{
					if (ugcCity.PermanentLineDefinitions[num8] != null && !ugcCity.CanEditLines[num8])
					{
						LineDefinition lineDefinition2 = ugcCity.PermanentLineDefinitions[num8];
						int num9 = lineDefinition2.Links.Count;
						if (lineDefinition2.IsLoop && num9 > 0)
						{
							num9--;
						}
						if (achievementRestrictionDefinition.Maximum != -1 && num9 > achievementRestrictionDefinition.Maximum)
						{
							Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load. Permanent lines with index {0} has more stations ({1}) than allowed maximum ({2}).", new object[] { num8, num9, achievementRestrictionDefinition.Maximum });
							return null;
						}
						if (achievementRestrictionDefinition.Minimum != -1 && num9 < achievementRestrictionDefinition.Minimum)
						{
							Debug.LogWarning("AchievementRestrictionDefinition.FromUGC: Restriction failed to load. Permanent lines with index {0} has fewer stations ({1}) than allowed maximum ({2}).", new object[] { num8, num9, achievementRestrictionDefinition.Minimum });
							return null;
						}
					}
				}
			}
		}
		return achievementRestrictionDefinition;
	}
}
