using System;
using System.IO;
using Metro;

// Token: 0x02000153 RID: 339
public class StationSpawnDefinition
{
	// Token: 0x17000443 RID: 1091
	// (get) Token: 0x06000F38 RID: 3896 RVA: 0x00057E90 File Offset: 0x00056090
	// (set) Token: 0x06000F39 RID: 3897 RVA: 0x00057E98 File Offset: 0x00056098
	public StationType Type { get; set; }

	// Token: 0x17000444 RID: 1092
	// (get) Token: 0x06000F3A RID: 3898 RVA: 0x00057EA1 File Offset: 0x000560A1
	// (set) Token: 0x06000F3B RID: 3899 RVA: 0x00057EA9 File Offset: 0x000560A9
	public float Weight { get; set; }

	// Token: 0x17000445 RID: 1093
	// (get) Token: 0x06000F3C RID: 3900 RVA: 0x00057EB2 File Offset: 0x000560B2
	// (set) Token: 0x06000F3D RID: 3901 RVA: 0x00057EBA File Offset: 0x000560BA
	public int Maximum { get; set; }

	// Token: 0x17000446 RID: 1094
	// (get) Token: 0x06000F3E RID: 3902 RVA: 0x00057EC3 File Offset: 0x000560C3
	// (set) Token: 0x06000F3F RID: 3903 RVA: 0x00057ECB File Offset: 0x000560CB
	public int ActiveDay { get; set; }

	// Token: 0x06000F40 RID: 3904 RVA: 0x00057ED4 File Offset: 0x000560D4
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write((int)this.Type);
		writer.Write(this.Weight);
		writer.Write(this.Maximum);
		writer.Write(this.ActiveDay);
		return true;
	}

	// Token: 0x06000F41 RID: 3905 RVA: 0x00057F07 File Offset: 0x00056107
	public static StationSpawnDefinition FromStream(BinaryReader reader)
	{
		return new StationSpawnDefinition
		{
			Type = (StationType)reader.ReadInt32(),
			Weight = reader.ReadSingle(),
			Maximum = reader.ReadInt32(),
			ActiveDay = reader.ReadInt32()
		};
	}

	// Token: 0x06000F42 RID: 3906 RVA: 0x00057F40 File Offset: 0x00056140
	public static StationSpawnDefinition FromJSON(JSON.Dictionary dictionary)
	{
		StationSpawnDefinition stationSpawnDefinition = new StationSpawnDefinition();
		stationSpawnDefinition.Type = StationTypes.Parse(dictionary.GetString("type"));
		stationSpawnDefinition.Weight = dictionary.GetFloat("weight", 0f);
		if (dictionary.ContainsKey("maximum"))
		{
			stationSpawnDefinition.Maximum = dictionary.GetInt("maximum", 0);
		}
		else
		{
			stationSpawnDefinition.Maximum = -1;
		}
		if (dictionary.ContainsKey("activeDay"))
		{
			stationSpawnDefinition.ActiveDay = dictionary.GetInt("activeDay", 0);
		}
		else
		{
			stationSpawnDefinition.ActiveDay = -1;
		}
		return stationSpawnDefinition;
	}

	// Token: 0x06000F43 RID: 3907 RVA: 0x00057FD0 File Offset: 0x000561D0
	public static StationSpawnDefinition FromUGC(JSON.Dictionary dictionary)
	{
		StationSpawnDefinition stationSpawnDefinition = new StationSpawnDefinition();
		StationType stationType = StationTypes.Parse(dictionary.GetString("type"));
		if (stationType.Equals(StationType.NONE))
		{
			Debug.Log("StationSpawnDefinition.FromUGC: {0} is not a valid station type for a city area. Defaulted to Circle", new object[] { dictionary.GetString("type") });
			stationType = StationType.CIRCLE;
		}
		stationSpawnDefinition.Type = stationType;
		stationSpawnDefinition.Weight = dictionary.GetFloat("weight", 1f);
		if (stationSpawnDefinition.Weight <= 0f)
		{
			Debug.Log("StationSpawnDefinition.FromUGC: City area station spawn weight cannot be less than or equal to 0.");
			stationSpawnDefinition.Weight = 1f;
		}
		if (dictionary.ContainsKey("maximum"))
		{
			stationSpawnDefinition.Maximum = dictionary.GetInt("maximum", -1);
			if (stationSpawnDefinition.Maximum == 0 || stationSpawnDefinition.Maximum < -1)
			{
				Debug.Log("StationSpawnDefinition.FromUGC: City area station maximums must be greater than 0, or -1 for no maximum.");
				stationSpawnDefinition.Maximum = -1;
			}
		}
		else
		{
			stationSpawnDefinition.Maximum = -1;
		}
		if (dictionary.ContainsKey("activeDay"))
		{
			stationSpawnDefinition.ActiveDay = dictionary.GetInt("activeDay", -1);
			if (stationSpawnDefinition.ActiveDay == 0 || stationSpawnDefinition.ActiveDay < -1)
			{
				Debug.Log("StationSpawnDefinition.FromUGC: City area station active day must be greater than 0, or -1 for no minimum day to appear.");
				stationSpawnDefinition.ActiveDay = -1;
			}
		}
		else
		{
			stationSpawnDefinition.ActiveDay = -1;
		}
		return stationSpawnDefinition;
	}
}
