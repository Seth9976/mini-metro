using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000101 RID: 257
public class CityPlanner
{
	// Token: 0x06000A5D RID: 2653 RVA: 0x0003DD80 File Offset: 0x0003BF80
	public CityPlanner(City city)
	{
		this.city = city;
		this.CreateCityAreas();
	}

	// Token: 0x06000A5E RID: 2654 RVA: 0x0003DDD8 File Offset: 0x0003BFD8
	public CityPlanner(City city, CityPlannerArchive archive)
		: this(city)
	{
		this.lastStationSpawnTime = archive.LastStationSpawnTime;
		for (int i = 0; i < archive.PeepSpawnBoostTimes.Count; i++)
		{
			this.peepSpawnBoostTimes.Add(archive.PeepSpawnBoostTimes[i]);
		}
	}

	// Token: 0x06000A5F RID: 2655 RVA: 0x0003DE25 File Offset: 0x0003C025
	public void Release()
	{
		this.city = null;
	}

	// Token: 0x06000A60 RID: 2656 RVA: 0x0003DE30 File Offset: 0x0003C030
	public void Reset()
	{
		for (int i = 0; i < this.cityAreas.Count; i++)
		{
			this.cityAreas[i].Reset();
		}
		this.stationSpawnScheduleIndex = 0;
		this.endOfCurrentSpawnSchedule = 0;
		this.stationSpawnSchedule.Clear();
		this.stationSpawnQueue.Clear();
		this.ResetSpecialStationSpawns();
		this.lastStationSpawnTime = 0f;
		this.peepSpawnBoostTimes.Clear();
		this.peepSpawnBoostCount = 0;
	}

	// Token: 0x06000A61 RID: 2657 RVA: 0x0003DEAC File Offset: 0x0003C0AC
	private void ResetSpecialStationSpawns()
	{
		this.specialStations.Clear();
		this.specialStations.AddRange(this.City.Definition.SpecialStationSpawns);
		this.specialStations.Shuffle(this.City.Game.Random);
	}

	// Token: 0x06000A62 RID: 2658 RVA: 0x0003DEFC File Offset: 0x0003C0FC
	public void RescheduleStationSpawns(Game game, int fromHour = -1)
	{
		int num = this.peepSpawnBoostTimes.Count - this.peepSpawnBoostCount;
		if (num > 0)
		{
			this.peepSpawnBoostTimes.RemoveRange(this.peepSpawnBoostCount, num);
		}
		this.ScheduleStationSpawns(game, fromHour);
	}

	// Token: 0x06000A63 RID: 2659 RVA: 0x0003DF3C File Offset: 0x0003C13C
	public void ScheduleStationSpawns(Game game, int fromHour = -1)
	{
		if (fromHour == -1)
		{
			this.ResetSpecialStationSpawns();
		}
		int num = Mathf.CeilToInt(game.City.Clock.Hour);
		int stationSpawnCooldown = this.city.Definition.StationSpawnCooldown;
		int num2 = stationSpawnCooldown;
		if (fromHour > num)
		{
			num = fromHour;
			num2 = fromHour;
		}
		int num3 = -1;
		this.stationSpawnScheduleIndex = 0;
		this.endOfCurrentSpawnSchedule = 0;
		this.AddNextStationSpawnSchedule(num);
		List<StationType> list = new List<StationType>();
		int i;
		for (i = 0; i < 1000; i++)
		{
			int num4 = 0;
			for (int j = 0; j < this.stationSpawnSchedule.Count; j++)
			{
				CityPlanner.StationSpawn stationSpawn = this.stationSpawnSchedule[j];
				int num5 = ((stationSpawn.Hour > num2) ? stationSpawn.Hour : num2);
				if (num3 > 0)
				{
					while (num5 - num3 > 6)
					{
						num3 += 6;
						this.peepSpawnBoostTimes.Add((float)num3 * 0.8333333f);
					}
				}
				if (list.Contains(stationSpawn.Type))
				{
					num3 = num5;
					num4++;
				}
				else if (this.CreateStation(num5, stationSpawn.Type, false, true, true, false) != null)
				{
					this.lastStationSpawnTime = (float)num5 * 0.8333333f;
					num2 = num5 + stationSpawnCooldown;
					num3 = -1;
				}
				else
				{
					if (num3 < 0 && num5 > 120)
					{
						num3 = num5;
					}
					if ((float)num5 * 0.8333333f >= game.ZoomEndTime)
					{
						list.Add(stationSpawn.Type);
						num4++;
					}
				}
			}
			if (num4 == this.stationSpawnSchedule.Count && this.stationSpawnSchedule.Count > 0)
			{
				break;
			}
			this.stationSpawnSchedule.Clear();
			this.AddNextStationSpawnSchedule(this.endOfCurrentSpawnSchedule);
		}
		global::Metro.Debug.Assert(i < 1000, "CityPlanner.AddNextStationSpawnSchedule failed to exit properly.", Array.Empty<object>());
		int num6 = 0;
		while (num6 < this.peepSpawnBoostTimes.Count && this.peepSpawnBoostTimes[num6] < this.lastStationSpawnTime)
		{
			num6++;
		}
		if (num6 < this.peepSpawnBoostTimes.Count)
		{
			this.peepSpawnBoostTimes.RemoveRange(num6, this.peepSpawnBoostTimes.Count - num6);
		}
		this.stationSpawnSchedule.Clear();
	}

	// Token: 0x06000A64 RID: 2660 RVA: 0x0003E154 File Offset: 0x0003C354
	public void Update(TimeInterval time)
	{
		if (this.city.Clock.Time < this.lastStationSpawnTime)
		{
			if (this.peepSpawnBoostCount < this.peepSpawnBoostTimes.Count && this.city.Clock.Time >= this.peepSpawnBoostTimes[this.peepSpawnBoostCount])
			{
				this.peepSpawnBoostCount++;
				return;
			}
		}
		else
		{
			this.peepSpawnBoostCount = this.peepSpawnBoostTimes.Count;
		}
	}

	// Token: 0x06000A65 RID: 2661 RVA: 0x00004B87 File Offset: 0x00002D87
	public void FixedUpdate()
	{
	}

	// Token: 0x17000299 RID: 665
	// (get) Token: 0x06000A66 RID: 2662 RVA: 0x0003E1D0 File Offset: 0x0003C3D0
	public float PeepSpawnScale
	{
		get
		{
			float num = 1f;
			num += (float)this.peepSpawnBoostCount * this.City.Game.PassengerSpawnBoost;
			if (this.city.Clock.Time > this.lastStationSpawnTime && this.City.Game.DoesPeepSpawnScale)
			{
				num += (this.city.Clock.Time - this.lastStationSpawnTime) / 6f * this.City.Game.PassengerSpawnBoost;
			}
			if (Main.IsExpo && this.city.Clock.Week > 6)
			{
				num += this.City.Game.PassengerSpawnBoost;
			}
			return num;
		}
	}

	// Token: 0x06000A67 RID: 2663 RVA: 0x0003E288 File Offset: 0x0003C488
	public Station CreateStation(int spawnHour, StationType type = StationType.NONE, bool inCentre = false, bool triggerAlert = true, bool tween = true, bool useFallback = false)
	{
		int num = spawnHour / 24;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (type == StationType.NONE)
		{
			flag3 = true;
			type = this.stationSpawnQueue[0];
		}
		if (type == StationType.SPECIAL)
		{
			flag2 = true;
			type = this.specialStations[this.specialStations.Count - 1];
			if (this.city.Game.Random.Range(1f) < Constants.SPECIAL_STATION_REPLACEMENT_CHANCE && (type == StationType.WEDGE || type == StationType.STAR || type == StationType.CROSS))
			{
				flag = true;
			}
		}
		float num2 = (float)spawnHour * 0.8333333f;
		List<CityArea> list = new List<CityArea>();
		List<CityArea> list2 = new List<CityArea>();
		CityArea cityArea = null;
		float num3 = 0f;
		float num4 = 0f;
		foreach (CityArea cityArea2 in this.cityAreas)
		{
			bool flag4 = flag && cityArea2.GetReplaceableStations().Count > 0;
			bool flag5 = cityArea2.FilterPositions(this.city, inCentre, num2, useFallback) > 0;
			if (flag4 || flag5)
			{
				float num5 = cityArea2.StationSpawnWeight(type, num);
				if (useFallback)
				{
					num5 = Mathf.Max(1E-05f, num5);
				}
				if (useFallback || (num5 > 0f && cityArea2.CanSpawnStationOfType(type, num)))
				{
					if (flag4)
					{
						list.Add(cityArea2);
						num3 += num5;
					}
					if (flag5)
					{
						list2.Add(cityArea2);
						num4 += num5;
					}
				}
			}
			else if (cityArea2.HasFallbackPosition && !cityArea2.NeverSpawnStationsOfType(type, num) && (cityArea == null || cityArea.FallbackDistance < cityArea2.FallbackDistance))
			{
				cityArea = cityArea2;
			}
		}
		CityArea cityArea3 = null;
		if (num3 == 0f && num4 == 0f)
		{
			cityArea3 = cityArea;
		}
		else
		{
			flag = flag && list.Count > 0;
			List<CityArea> list3 = (flag ? list : list2);
			float num6 = (flag ? num3 : num4);
			float num7 = this.city.Game.Random.Range(num6);
			for (int i = 0; i < list3.Count; i++)
			{
				CityArea cityArea4 = list3[i];
				num7 -= cityArea4.StationSpawnWeight(type, num);
				if (num7 <= 0f)
				{
					cityArea3 = cityArea4;
					break;
				}
			}
			if (cityArea3 == null && list3.Count > 0)
			{
				cityArea3 = list3[list3.Count - 1];
			}
		}
		if (cityArea3 == null)
		{
			return null;
		}
		Station station;
		if (flag)
		{
			station = cityArea3.ReplaceStation(this.city, type, spawnHour, tween);
		}
		else
		{
			station = cityArea3.CreateStation(this.city, type, spawnHour, tween);
		}
		if (station == null)
		{
			return null;
		}
		if (triggerAlert && !flag && station.IsActive)
		{
			station.DoAlert(0f);
		}
		if (flag3)
		{
			this.stationSpawnQueue.RemoveAt(0);
		}
		if (flag2)
		{
			this.specialStations.Pop<StationType>();
		}
		return station;
	}

	// Token: 0x06000A68 RID: 2664 RVA: 0x0003E570 File Offset: 0x0003C770
	public void AddDMZ(Vector2 origin, StationType type = StationType.NONE)
	{
		for (int i = 0; i < this.cityAreas.Count; i++)
		{
			this.cityAreas[i].AddDMZ(origin, type);
		}
	}

	// Token: 0x06000A69 RID: 2665 RVA: 0x0003E5A8 File Offset: 0x0003C7A8
	public void RemoveDMZ(Vector2 origin)
	{
		for (int i = 0; i < this.cityAreas.Count; i++)
		{
			this.cityAreas[i].RemoveDMZ(origin);
		}
	}

	// Token: 0x06000A6A RID: 2666 RVA: 0x0003E5E0 File Offset: 0x0003C7E0
	public void ShowGrid()
	{
		for (int i = 0; i < this.cityAreas.Count; i++)
		{
			this.cityAreas[i].ShowGrid();
		}
	}

	// Token: 0x06000A6B RID: 2667 RVA: 0x0003E614 File Offset: 0x0003C814
	private void CreateCityAreas()
	{
		for (int i = 0; i < this.city.Definition.CityAreaCount; i++)
		{
			this.cityAreas.Add(new CityArea(this.city.Definition.GetCityArea(i), 180f * this.city.Definition.StationSeparationScale, -1));
		}
	}

	// Token: 0x06000A6C RID: 2668 RVA: 0x0003E674 File Offset: 0x0003C874
	private void AddNextStationSpawnSchedule(int scheduleStart)
	{
		if (this.city.Definition.StationSpawnSchedules.Count > 0)
		{
			ScheduleDefinition scheduleDefinition = this.city.Definition.StationSpawnSchedules[this.stationSpawnScheduleIndex];
			List<StationType> list = new List<StationType>(scheduleDefinition.Types);
			if (this.stationSpawnScheduleIndex == 0)
			{
				List<StationType> listOfAllStationTypes = this.city.GetListOfAllStationTypes(true);
				if (listOfAllStationTypes.Count > this.city.Definition.StationCount)
				{
					for (int i = 0; i < this.City.Definition.StationCount; i++)
					{
						listOfAllStationTypes.Remove(this.City.Definition.GetStation(i).Type);
					}
					bool flag = false;
					while (!flag)
					{
						int j = 0;
						while (j < list.Count)
						{
							if (listOfAllStationTypes.Remove(list[j]))
							{
								list.RemoveAt(j);
							}
							else
							{
								j++;
								flag = true;
							}
						}
						if (!flag)
						{
							this.stationSpawnScheduleIndex = Math.Min(this.stationSpawnScheduleIndex + 1, this.city.Definition.StationSpawnSchedules.Count - 1);
							scheduleDefinition = this.city.Definition.StationSpawnSchedules[this.stationSpawnScheduleIndex];
							list = new List<StationType>(scheduleDefinition.Types);
							if (listOfAllStationTypes.Count == 0)
							{
								flag = true;
							}
						}
					}
				}
			}
			if (list.Count > 0)
			{
				for (int k = list.FindAll(new Predicate<StationType>(CityPlanner.FindSpecialStation)).Count; k > this.specialStations.Count; k--)
				{
					list.RemoveAt(list.FindLastIndex(new Predicate<StationType>(CityPlanner.FindSpecialStation)));
				}
			}
			if (list.Count > 0)
			{
				list.Shuffle(this.city.Game.Random);
				List<int> list2 = new List<int>();
				List<int> list3 = new List<int>();
				int num = scheduleDefinition.NumDays * 24;
				if (list.Count != scheduleDefinition.Types.Count)
				{
					num = (int)((float)num * ((float)list.Count / (float)scheduleDefinition.Types.Count));
				}
				int num2 = num / scheduleDefinition.Types.Count;
				num = num2 * scheduleDefinition.Types.Count;
				int num3 = scheduleStart + num;
				int num4 = scheduleStart + num2 / 2;
				for (int l = 0; l < list.Count; l++)
				{
					list2.Add(num4);
					num4 += num2;
					list3.Add(this.city.Game.Random.Range(scheduleStart, scheduleStart + num));
				}
				list3.Sort();
				for (int m = 0; m < list.Count; m++)
				{
					int num5 = Mathf.RoundToInt((float)list2[m] * (1f - scheduleDefinition.Randomness) + (float)list3[m] * scheduleDefinition.Randomness);
					this.stationSpawnSchedule.Add(new CityPlanner.StationSpawn(num5, list[m]));
				}
				this.endOfCurrentSpawnSchedule = num3;
			}
			else
			{
				this.endOfCurrentSpawnSchedule = scheduleStart + scheduleDefinition.NumDays * 24;
			}
		}
		this.stationSpawnScheduleIndex = Math.Min(this.stationSpawnScheduleIndex + 1, this.city.Definition.StationSpawnSchedules.Count - 1);
	}

	// Token: 0x1700029A RID: 666
	// (get) Token: 0x06000A6D RID: 2669 RVA: 0x0003E9AA File Offset: 0x0003CBAA
	public City City
	{
		get
		{
			return this.city;
		}
	}

	// Token: 0x06000A6E RID: 2670 RVA: 0x0003E9B2 File Offset: 0x0003CBB2
	public CityPlannerArchive CreateArchive()
	{
		return new CityPlannerArchive
		{
			LastStationSpawnTime = this.lastStationSpawnTime,
			PeepSpawnBoostTimes = new List<float>(this.peepSpawnBoostTimes)
		};
	}

	// Token: 0x06000A6F RID: 2671 RVA: 0x0003E9D6 File Offset: 0x0003CBD6
	private static bool FindSpecialStation(StationType type)
	{
		return type == StationType.SPECIAL;
	}

	// Token: 0x040005D3 RID: 1491
	private const int PEEP_SPAWN_BOOST_COOLDOWN = 6;

	// Token: 0x040005D4 RID: 1492
	private List<CityArea> cityAreas = new List<CityArea>();

	// Token: 0x040005D5 RID: 1493
	private int stationSpawnScheduleIndex;

	// Token: 0x040005D6 RID: 1494
	private int endOfCurrentSpawnSchedule;

	// Token: 0x040005D7 RID: 1495
	private List<CityPlanner.StationSpawn> stationSpawnSchedule = new List<CityPlanner.StationSpawn>();

	// Token: 0x040005D8 RID: 1496
	private List<StationType> stationSpawnQueue = new List<StationType>();

	// Token: 0x040005D9 RID: 1497
	private List<StationType> specialStations = new List<StationType>();

	// Token: 0x040005DA RID: 1498
	private float lastStationSpawnTime;

	// Token: 0x040005DB RID: 1499
	private List<float> peepSpawnBoostTimes = new List<float>();

	// Token: 0x040005DC RID: 1500
	private int peepSpawnBoostCount;

	// Token: 0x040005DD RID: 1501
	private City city;

	// Token: 0x02000102 RID: 258
	private class StationSpawn
	{
		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x0003E9E0 File Offset: 0x0003CBE0
		// (set) Token: 0x06000A71 RID: 2673 RVA: 0x0003E9E8 File Offset: 0x0003CBE8
		public int Hour { get; set; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x0003E9F1 File Offset: 0x0003CBF1
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x0003E9F9 File Offset: 0x0003CBF9
		public StationType Type { get; set; }

		// Token: 0x06000A74 RID: 2676 RVA: 0x0003EA02 File Offset: 0x0003CC02
		public StationSpawn(int hour, StationType type)
		{
			this.Hour = hour;
			this.Type = type;
		}
	}
}
