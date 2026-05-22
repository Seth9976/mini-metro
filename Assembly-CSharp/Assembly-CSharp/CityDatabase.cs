using System;
using System.Collections.Generic;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x020000FD RID: 253
public class CityDatabase
{
	// Token: 0x17000230 RID: 560
	public CityDefinition this[int key]
	{
		get
		{
			return this.playableCities[key];
		}
	}

	// Token: 0x17000231 RID: 561
	public CityDefinition this[string key]
	{
		get
		{
			for (int i = 0; i < this.cities.Count; i++)
			{
				if (this.cities[i].Id == key)
				{
					return this.cities[i];
				}
			}
			for (int j = 0; j < this.ugcCities.Count; j++)
			{
				if (this.ugcCities[j].Id == key)
				{
					return this.ugcCities[j];
				}
			}
			return null;
		}
	}

	// Token: 0x06000981 RID: 2433 RVA: 0x000390A2 File Offset: 0x000372A2
	public CityDefinition GetUgcCity(int key)
	{
		return this.ugcPlayableCities[key];
	}

	// Token: 0x06000982 RID: 2434 RVA: 0x000390B0 File Offset: 0x000372B0
	public CityDefinition GetUgcCity(string key)
	{
		for (int i = 0; i < this.ugcCities.Count; i++)
		{
			if (this.ugcCities[i].Id == key)
			{
				return this.ugcCities[i];
			}
		}
		return null;
	}

	// Token: 0x17000232 RID: 562
	// (get) Token: 0x06000983 RID: 2435 RVA: 0x000390FA File Offset: 0x000372FA
	public int Count
	{
		get
		{
			return this.playableCities.Count;
		}
	}

	// Token: 0x17000233 RID: 563
	// (get) Token: 0x06000984 RID: 2436 RVA: 0x00039107 File Offset: 0x00037307
	public int UgcCount
	{
		get
		{
			return this.ugcPlayableCities.Count;
		}
	}

	// Token: 0x06000985 RID: 2437 RVA: 0x00039114 File Offset: 0x00037314
	public bool Load(bool loadCache = true)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		List<string> list = new List<string>();
		list.Add("london");
		if (!Main.IsDemo)
		{
			if (Main.Instance == null)
			{
				list.Add("menu-phone");
				list.Add("menu-desktop");
			}
			else if (Main.IsMobile)
			{
				list.Add("menu-phone");
			}
			else
			{
				list.Add("menu-desktop");
			}
			list.Add("tutorial");
			list.Add("addisababa");
			list.Add("auckland");
			list.Add("barcelona");
			list.Add("berlin");
			list.Add("boston");
			list.Add("budapest");
			list.Add("cairo");
			list.Add("chicago");
			list.Add("chongqing");
			list.Add("guangzhou");
			list.Add("hongkong");
			list.Add("istanbul");
			list.Add("lagos");
			list.Add("lisbon");
			list.Add("melbourne");
			list.Add("montreal");
			list.Add("mumbai");
			list.Add("nanjing");
			list.Add("nyc");
			list.Add("nyc1972");
			list.Add("osaka");
			list.Add("paris");
			list.Add("paris1937");
			list.Add("sanfrancisco");
			list.Add("santiago");
			list.Add("seoul");
			list.Add("shanghai");
			list.Add("singapore");
			list.Add("stockholm");
			list.Add("stpetersburg");
			list.Add("saopaulo");
			list.Add("tashkent");
			list.Add("tokyo");
			list.Add("warsaw");
			list.Add("washingtondc");
			list.Add("london1960");
			list.Add("canberra");
			list.Add("faq");
		}
		foreach (string text in list)
		{
			CityDefinition cityDefinition = CityDefinition.Load(text, false);
			if (cityDefinition == null)
			{
				global::Metro.Debug.LogWarning("CityDatabase: Failed to load {0}.", new object[] { text });
			}
			else
			{
				this.cities.Add(cityDefinition);
				if (cityDefinition.Order >= 0)
				{
					int num = 0;
					while (num < this.playableCities.Count && this.playableCities[num].Order < cityDefinition.Order)
					{
						num++;
					}
					this.playableCities.Insert(num, cityDefinition);
				}
			}
		}
		for (int i = 0; i < this.cities.Count; i++)
		{
			CityDefinition cityDefinition2 = this.cities[i];
			string baseCityId = cityDefinition2.BaseCityId;
			if (baseCityId != null)
			{
				CityDefinition cityDefinition3 = this[baseCityId];
				if (cityDefinition3 == null)
				{
					global::Metro.Debug.LogWarning("CityDatabase: Unable to find base city {0} for alternate city {1}.", new object[] { baseCityId, cityDefinition2.Id });
				}
				else
				{
					cityDefinition3.AlternateCity = cityDefinition2;
				}
			}
		}
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		global::Metro.Debug.Log("CityDatabase: Loaded cities in {0}s.", new object[] { realtimeSinceStartup2 - realtimeSinceStartup });
		return true;
	}

	// Token: 0x06000986 RID: 2438 RVA: 0x00039484 File Offset: 0x00037684
	private string GenerateLeaderboardHash(string ugcPath)
	{
		string text = string.Format("{0}/{1}", ugcPath, "city.json");
		string text2 = string.Format("{0}/{1}", ugcPath, "trains.json");
		byte[] array = new byte[16];
		int num = 0;
		using (StreamReader streamReader = new StreamReader(text))
		{
			while (!streamReader.EndOfStream)
			{
				array[num] += (byte)streamReader.Read();
				num = (num + 1) % 16;
			}
		}
		if (File.Exists(text2))
		{
			using (StreamReader streamReader2 = new StreamReader(text2))
			{
				while (!streamReader2.EndOfStream)
				{
					array[num] += (byte)streamReader2.Read();
					num = (num + 1) % 16;
				}
			}
		}
		return Convert.ToBase64String(array);
	}

	// Token: 0x06000987 RID: 2439 RVA: 0x00039550 File Offset: 0x00037750
	public bool LoadUgc(List<string> ugcPaths)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		for (int i = 0; i < ugcPaths.Count; i++)
		{
			string text = ugcPaths[i];
			string text2 = string.Format("{0}/{1}", text, "city.json");
			string fileName = Path.GetFileName(text);
			bool flag = !Path.GetFileName(Path.GetDirectoryName(text)).Equals("mod");
			if (File.Exists(text2) && (!flag || Platform.Instance.SubscribedToUgc(fileName)))
			{
				CityDefinition cityDefinition = CityDefinition.FromUGC(JSON.LoadFromString(File.ReadAllText(text2)) as JSON.Dictionary, fileName, flag, text, this.GenerateLeaderboardHash(text));
				if (cityDefinition == null)
				{
					global::Metro.Debug.Log("CityDatabase: Failed to parse UGC city.json file in {0}.", new object[] { fileName });
					LocalizedString @string = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.UGC_INIT_FAILED, new Dictionary<StringParameterId, string> { 
					{
						StringParameterId.CITY,
						fileName
					} }));
					NotificationSystem.Instance.AddNotification(@string, NotificationSystem.Position.TOP_CENTRE, null);
				}
				else
				{
					this.ugcCities.Insert(this.ugcCities.Count, cityDefinition);
					this.ugcPlayableCities.Insert(this.ugcPlayableCities.Count, cityDefinition);
				}
			}
			else
			{
				global::Metro.Debug.Log("CityDatabase: Couldn't find a city.json file in {0}.", new object[] { fileName });
			}
		}
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		global::Metro.Debug.Log("CityDatabase: Loaded mod cities in {0}s.", new object[] { realtimeSinceStartup2 - realtimeSinceStartup });
		return true;
	}

	// Token: 0x06000988 RID: 2440 RVA: 0x000396B7 File Offset: 0x000378B7
	public bool HasUgc()
	{
		return this.ugcCities.Count > 0 && this.ugcPlayableCities.Count > 0;
	}

	// Token: 0x06000989 RID: 2441 RVA: 0x000396D8 File Offset: 0x000378D8
	public void DownloadLeaderboardScores()
	{
		for (int i = 0; i < this.playableCities.Count; i++)
		{
			this.playableCities[i].DownloadLeaderboardScores();
		}
	}

	// Token: 0x0600098A RID: 2442 RVA: 0x0003970C File Offset: 0x0003790C
	private CityDatabase()
	{
	}

	// Token: 0x17000234 RID: 564
	// (get) Token: 0x0600098B RID: 2443 RVA: 0x00039740 File Offset: 0x00037940
	public static CityDatabase Instance
	{
		get
		{
			if (CityDatabase.instance == null)
			{
				CityDatabase.instance = new CityDatabase();
			}
			return CityDatabase.instance;
		}
	}

	// Token: 0x04000570 RID: 1392
	private List<CityDefinition> cities = new List<CityDefinition>();

	// Token: 0x04000571 RID: 1393
	private List<CityDefinition> playableCities = new List<CityDefinition>();

	// Token: 0x04000572 RID: 1394
	private List<CityDefinition> ugcCities = new List<CityDefinition>();

	// Token: 0x04000573 RID: 1395
	private List<CityDefinition> ugcPlayableCities = new List<CityDefinition>();

	// Token: 0x04000574 RID: 1396
	private static CityDatabase instance;
}
