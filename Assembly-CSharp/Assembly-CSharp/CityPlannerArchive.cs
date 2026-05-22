using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x020000A9 RID: 169
public class CityPlannerArchive
{
	// Token: 0x060004F6 RID: 1270 RVA: 0x00015250 File Offset: 0x00013450
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.LastStationSpawnTime);
		writer.Write(this.PeepSpawnBoostTimes.Count);
		for (int i = 0; i < this.PeepSpawnBoostTimes.Count; i++)
		{
			writer.Write(this.PeepSpawnBoostTimes[i]);
		}
		return true;
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x000152A4 File Offset: 0x000134A4
	public static CityPlannerArchive FromStream(BinaryReader reader)
	{
		CityPlannerArchive cityPlannerArchive = new CityPlannerArchive();
		cityPlannerArchive.LastStationSpawnTime = reader.ReadSingle();
		cityPlannerArchive.PeepSpawnBoostTimes = new List<float>();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			cityPlannerArchive.PeepSpawnBoostTimes.Add(reader.ReadSingle());
		}
		return cityPlannerArchive;
	}

	// Token: 0x040002C5 RID: 709
	public float LastStationSpawnTime;

	// Token: 0x040002C6 RID: 710
	public List<float> PeepSpawnBoostTimes;
}
