using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000152 RID: 338
public class StationSchedule
{
	// Token: 0x06000F34 RID: 3892 RVA: 0x00057C22 File Offset: 0x00055E22
	public StationSchedule(List<PeepSpawnType> peepSpawnTypes)
	{
		this.peepSpawnTypes = peepSpawnTypes;
	}

	// Token: 0x06000F35 RID: 3893 RVA: 0x00057C34 File Offset: 0x00055E34
	public List<PeepSpawn> CreateSpawns(City city, float scale = 1f)
	{
		Clock clock = city.Clock;
		List<PeepSpawn> list = new List<PeepSpawn>();
		if (clock.Day < 7 && scale > 1f)
		{
			float num = Mathf.Sin((float)clock.Day / 7f);
			scale = scale * num + (1f - num);
		}
		scale *= Constants.PEEP_SPAWN_SCALE;
		float num2 = clock.Tension(Constants.PEEP_SPAWN_TENSION_SCALE);
		foreach (PeepSpawnType peepSpawnType in this.peepSpawnTypes)
		{
			if ((peepSpawnType.Day & clock.DayType) != (DayType)0)
			{
				float num3 = peepSpawnType.NumSpawns * num2 * scale;
				int num4 = (int)num3;
				float num5 = num3 % 1f;
				if (((city.Game == null) ? global::UnityEngine.Random.Range(0f, 1f) : city.Game.Random.Range(1f)) < num5)
				{
					num4++;
				}
				if ((float)peepSpawnType.Hour > clock.Hour)
				{
					for (int i = 0; i < num4; i++)
					{
						int num6 = clock.Day;
						int j = peepSpawnType.Hour + i * 2;
						while (j >= 24)
						{
							j -= 24;
							num6++;
						}
						if (j == 0 && num6 == 0)
						{
							j++;
						}
						list.Add(new PeepSpawn(city, peepSpawnType.Type, num6 * 24 + j));
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06000F36 RID: 3894 RVA: 0x00057DB4 File Offset: 0x00055FB4
	public StationType WeightedRandomPeepType(City city)
	{
		float num = 0f;
		foreach (PeepSpawnType peepSpawnType in this.peepSpawnTypes)
		{
			if (city.AnyStationsOfType(peepSpawnType.Type))
			{
				num += peepSpawnType.NumSpawns;
			}
		}
		float num2 = RXRandom.Float(num);
		foreach (PeepSpawnType peepSpawnType2 in this.peepSpawnTypes)
		{
			if (city.AnyStationsOfType(peepSpawnType2.Type))
			{
				num2 -= peepSpawnType2.NumSpawns;
				if (num2 <= 0f)
				{
					return peepSpawnType2.Type;
				}
			}
		}
		return StationType.NONE;
	}

	// Token: 0x04000816 RID: 2070
	private List<PeepSpawnType> peepSpawnTypes;
}
