using System;
using System.Collections.Generic;

// Token: 0x020001DF RID: 479
public class SpawnController
{
	// Token: 0x06001642 RID: 5698 RVA: 0x0008717A File Offset: 0x0008537A
	public SpawnController(Game game)
	{
		this.game = game;
	}

	// Token: 0x06001643 RID: 5699 RVA: 0x00004B87 File Offset: 0x00002D87
	public void Update(TimeInterval time)
	{
	}

	// Token: 0x06001644 RID: 5700 RVA: 0x0008718C File Offset: 0x0008538C
	public void HandleStationOverflow(Station station)
	{
		int num = 0;
		List<Station> list = new List<Station>();
		City city = this.game.City;
		int stationCount = city.StationCount;
		float num2 = 0f;
		for (int i = 0; i < stationCount; i++)
		{
			Station station2 = city.GetStation(i);
			if (station2.PeepCapacity > 0)
			{
				float num3 = (float)station2.PeepCount / (float)station2.PeepCapacity;
				num2 += num3;
				if (num3 > 1f)
				{
					num++;
				}
				if (station2.PeepCapacity > 0 && !station2.HasHadBreachTriggered && station2.PeepCount <= station2.PeepCapacity && station2.PeepCount >= station2.PeepCapacity - 1)
				{
					int num4 = 0;
					while (num4 < list.Count && num3 >= (float)list[num4].PeepCount / (float)list[num4].PeepCapacity)
					{
						num4++;
					}
					list.Insert(num4, station2);
				}
			}
		}
		int num5 = (int)(num2 / (float)stationCount / Constants.CAPACITY_PER_STATION_BREACH) - num;
		if (num5 > 0)
		{
			List<Line> lines = station.Lines;
			int num6 = 0;
			while (num6 < list.Count && num5 > 0)
			{
				List<Line> lines2 = list[num6].Lines;
				bool flag = lines2.Count == 0;
				foreach (Line line in lines2)
				{
					bool flag2 = true;
					using (List<Line>.Enumerator enumerator2 = lines.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (enumerator2.Current.Index == line.Index)
							{
								flag2 = false;
								break;
							}
						}
					}
					if (flag2)
					{
						lines.Add(line);
						list[num6].TriggerBreach(line);
						flag = true;
						break;
					}
				}
				if (flag)
				{
					list.RemoveAt(num6);
					num5--;
				}
				else
				{
					num6++;
				}
			}
			int num7 = 0;
			while (num7 < list.Count && num5 > 0)
			{
				list[num7].TriggerBreach(null);
				num5--;
				num7++;
			}
		}
	}

	// Token: 0x04000D44 RID: 3396
	private Game game;
}
