using System;
using System.IO;
using Metro;

// Token: 0x02000164 RID: 356
public class UpgradeDefinition : IComparable<UpgradeDefinition>
{
	// Token: 0x170004A5 RID: 1189
	// (get) Token: 0x06001040 RID: 4160 RVA: 0x0005D9FB File Offset: 0x0005BBFB
	// (set) Token: 0x06001041 RID: 4161 RVA: 0x0005DA03 File Offset: 0x0005BC03
	public AssetType Type { get; private set; }

	// Token: 0x170004A6 RID: 1190
	// (get) Token: 0x06001042 RID: 4162 RVA: 0x0005DA0C File Offset: 0x0005BC0C
	// (set) Token: 0x06001043 RID: 4163 RVA: 0x0005DA14 File Offset: 0x0005BC14
	public int Max { get; private set; }

	// Token: 0x170004A7 RID: 1191
	// (get) Token: 0x06001044 RID: 4164 RVA: 0x0005DA1D File Offset: 0x0005BC1D
	// (set) Token: 0x06001045 RID: 4165 RVA: 0x0005DA25 File Offset: 0x0005BC25
	public int Count { get; private set; }

	// Token: 0x170004A8 RID: 1192
	// (get) Token: 0x06001046 RID: 4166 RVA: 0x0005DA2E File Offset: 0x0005BC2E
	// (set) Token: 0x06001047 RID: 4167 RVA: 0x0005DA36 File Offset: 0x0005BC36
	public float Weight { get; private set; }

	// Token: 0x170004A9 RID: 1193
	// (get) Token: 0x06001048 RID: 4168 RVA: 0x0005DA3F File Offset: 0x0005BC3F
	// (set) Token: 0x06001049 RID: 4169 RVA: 0x0005DA47 File Offset: 0x0005BC47
	public int Week { get; private set; }

	// Token: 0x170004AA RID: 1194
	// (get) Token: 0x0600104A RID: 4170 RVA: 0x0005DA50 File Offset: 0x0005BC50
	// (set) Token: 0x0600104B RID: 4171 RVA: 0x0005DA58 File Offset: 0x0005BC58
	public int MaxWeek { get; private set; }

	// Token: 0x0600104C RID: 4172 RVA: 0x0005DA61 File Offset: 0x0005BC61
	public UpgradeDefinition(AssetType type, int count = 1, int max = 0, float weight = 1f, int week = 0)
	{
		this.Type = type;
		this.Count = count;
		this.Max = max;
		this.Weight = weight;
		this.Week = week;
		this.MaxWeek = 0;
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x0005DA98 File Offset: 0x0005BC98
	public int NumLeft(Game game)
	{
		if (this.Max == 0)
		{
			return -1;
		}
		if (this.Type == AssetType.Line && game.AssetDatabase.GetTotalAssets(AssetType.Line) >= game.City.Definition.LineCount)
		{
			return 0;
		}
		return this.Max - game.AssetDatabase.GetChosenAssets(this.Type);
	}

	// Token: 0x0600104E RID: 4174 RVA: 0x0005DAF0 File Offset: 0x0005BCF0
	public bool AnyLeft(Game game)
	{
		return this.NumLeft(game) != 0;
	}

	// Token: 0x0600104F RID: 4175 RVA: 0x0005DAFC File Offset: 0x0005BCFC
	public int CompareTo(UpgradeDefinition rhs)
	{
		int num = this.Type.CompareTo(rhs.Type);
		if (num == 0)
		{
			return this.Count - rhs.Count;
		}
		return num;
	}

	// Token: 0x06001050 RID: 4176 RVA: 0x0005DB3B File Offset: 0x0005BD3B
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write((int)this.Type);
		writer.Write(this.Max);
		writer.Write(this.Count);
		writer.Write(this.Weight);
		writer.Write(this.Week);
		return true;
	}

	// Token: 0x06001051 RID: 4177 RVA: 0x0005DB7C File Offset: 0x0005BD7C
	public static UpgradeDefinition FromStream(BinaryReader reader)
	{
		return new UpgradeDefinition((AssetType)reader.ReadInt32(), 1, 0, 1f, 0)
		{
			Max = reader.ReadInt32(),
			Count = reader.ReadInt32(),
			Weight = reader.ReadSingle(),
			Week = reader.ReadInt32()
		};
	}

	// Token: 0x06001052 RID: 4178 RVA: 0x0005DBCC File Offset: 0x0005BDCC
	public static UpgradeDefinition FromJSON(JSON.Dictionary dictionary)
	{
		return new UpgradeDefinition((AssetType)Enum.Parse(typeof(AssetType), dictionary.GetString("type")), 1, 0, 1f, 0)
		{
			Max = (dictionary.ContainsKey("max") ? dictionary.GetInt("max", 0) : 0),
			Count = (dictionary.ContainsKey("count") ? dictionary.GetInt("count", 0) : 1),
			Weight = (dictionary.ContainsKey("weight") ? dictionary.GetFloat("weight", 0f) : 1f),
			Week = (dictionary.ContainsKey("week") ? dictionary.GetInt("week", 0) : 0),
			MaxWeek = (dictionary.ContainsKey("maxWeek") ? dictionary.GetInt("maxWeek", 0) : 0)
		};
	}

	// Token: 0x06001053 RID: 4179 RVA: 0x0005DCB8 File Offset: 0x0005BEB8
	public static UpgradeDefinition FromUGC(JSON.Dictionary dictionary)
	{
		string @string = dictionary.GetString("type");
		if (@string == null)
		{
			Debug.Log("UpgradeDefinition.FromUGC: An upgrade is missing a type!");
			return null;
		}
		UpgradeDefinition upgradeDefinition;
		try
		{
			AssetType assetType = (AssetType)Enum.Parse(typeof(AssetType), @string);
			if (assetType == AssetType.Bridge || assetType == AssetType.Ferry || assetType == AssetType.None || assetType == AssetType.Count)
			{
				Debug.Log("CityDefinition.FromUGC: {0} is not a valid type of allowed asset. Valid types are \"Line\", \"Locomotive\", \"Shinkansen\", \"Tram\", \"Carriage\", \"Interchange\", and \"Crossing\".", new object[] { @string });
				upgradeDefinition = null;
			}
			else
			{
				UpgradeDefinition upgradeDefinition2 = new UpgradeDefinition(assetType, 1, 0, 1f, 0);
				upgradeDefinition2.Max = (dictionary.ContainsKey("max") ? dictionary.GetInt("max", 0) : 0);
				upgradeDefinition2.Count = (dictionary.ContainsKey("count") ? dictionary.GetInt("count", 0) : 1);
				if (upgradeDefinition2.Count <= 0)
				{
					upgradeDefinition2.Count = 1;
					Debug.Log("UpgradeDefinition.FromUGC: Warning - Upgrade unlock count cannot be less than or equal to 0.");
				}
				upgradeDefinition2.Weight = (dictionary.ContainsKey("weight") ? dictionary.GetFloat("weight", 0f) : 1f);
				if (upgradeDefinition2.Weight <= 0f)
				{
					upgradeDefinition2.Weight = 1f;
					Debug.Log("UpgradeDefinition.FromUGC: Warning - Upgrade unlock weight cannot be less than or equal to 0.");
				}
				upgradeDefinition2.Week = (dictionary.ContainsKey("week") ? dictionary.GetInt("week", 0) : 0);
				if (upgradeDefinition2.Week < 0)
				{
					upgradeDefinition2.Week = 0;
					Debug.Log("UpgradeDefinition.FromUGC: Warning - Upgrade unlock week cannot be less than 0.");
				}
				upgradeDefinition2.MaxWeek = (dictionary.ContainsKey("maxWeek") ? dictionary.GetInt("maxWeek", 0) : 0);
				if (upgradeDefinition2.MaxWeek < 0)
				{
					upgradeDefinition2.MaxWeek = 0;
					Debug.Log("UpgradeDefinition.FromUGC: Warning - Upgrade unlock maxWeek cannot be less than 0.");
				}
				upgradeDefinition = upgradeDefinition2;
			}
		}
		catch (ArgumentException)
		{
			Debug.Log("UpgradeDefinition.FromUGC: {0} is not a valid type.", new object[] { @string });
			upgradeDefinition = null;
		}
		return upgradeDefinition;
	}
}
