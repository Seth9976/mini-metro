using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020001A7 RID: 423
public class GameStatistics
{
	// Token: 0x06001347 RID: 4935 RVA: 0x00071CFC File Offset: 0x0006FEFC
	public GameStatistics()
	{
		this.statisticDefinitions.Add(new StatisticDefinition(true, StringId.STATISTIC_DAILY_TRIPS, StringId.STATISTIC_TRIP, 0, 0, AggregationType.AVERAGE, Unit.OTHER));
		this.statisticDefinitions.Add(new StatisticDefinition(true, StringId.STATISTIC_TOTAL_TRIPS, StringId.STATISTIC_TRIP, 0, 0, AggregationType.AVERAGE, Unit.OTHER));
		this.statisticDefinitions.Add(new StatisticDefinition(true, StringId.STATISTIC_IMPATIENT_PASSENGERS, StringId.STATISTIC_PASSENGER, 0, 0, AggregationType.MAXIMUM, Unit.OTHER));
		this.statisticDefinitions.Add(new StatisticDefinition(true, StringId.STATISTIC_POPULATION, StringId.STATISTIC_PEOPLE, 0, 0, AggregationType.AVERAGE, Unit.OTHER));
		this.statisticDefinitions.Add(new StatisticDefinition(true, StringId.STATISTIC_STATIONS, StringId.STATISTIC_STATION, 0, 0, AggregationType.AVERAGE, Unit.OTHER));
		this.statisticDefinitions.Add(new StatisticDefinition(true, StringId.STATISTIC_TRACK_LENGTH, StringId.STATISTIC_DISTANCE, 2, 0, AggregationType.AVERAGE, Unit.OTHER));
		this.statisticDefinitions.Add(new StatisticDefinition(true, StringId.STATISTIC_AVERAGE_TRIP_DISTANCE, StringId.STATISTIC_DISTANCE, 2, 0, AggregationType.AVERAGE, Unit.OTHER));
		this.statisticDefinitions.Add(new StatisticDefinition(true, StringId.STATISTIC_AVERAGE_WAITING_TIME, StringId.MINUTES, 2, 0, AggregationType.AVERAGE, Unit.TIME));
		this.statisticDefinitions.Add(new StatisticDefinition(true, StringId.STATISTIC_AVERAGE_NUM_TRANSFERS, StringId.STATISTIC_TRANSFER, 2, 0, AggregationType.AVERAGE, Unit.OTHER));
		this.statisticDefinitions.Add(new StatisticDefinition(true, StringId.STATISTIC_TOTAL_CAPACITY, StringId.STATISTIC_SEAT, 0, 0, AggregationType.MAXIMUM, Unit.OTHER));
		this.statisticDefinitions.Add(new StatisticDefinition(true, StringId.STATISTIC_USED_CAPACITY, StringId.STATISTIC_SEAT, 0, 0, AggregationType.AVERAGE, Unit.OTHER));
		this.statisticDefinitions[9].ShareAxisWithStatistic(Statistic.USED_CAPACITY);
		this.statisticDefinitions[10].ShareAxisWithStatistic(Statistic.TOTAL_CAPACITY);
	}

	// Token: 0x06001348 RID: 4936 RVA: 0x00071EAC File Offset: 0x000700AC
	public void Reset()
	{
		this.start = 0;
		this.length = 0;
	}

	// Token: 0x06001349 RID: 4937 RVA: 0x00071EBC File Offset: 0x000700BC
	public void FromArchive(StatisticsArchive archive)
	{
		Array.Copy(archive.Statistics, this.statistics, Mathf.Min(archive.Statistics.Length, this.statistics.Length));
		this.start = archive.Start;
		this.length = archive.Length;
	}

	// Token: 0x0600134A RID: 4938 RVA: 0x00071EFC File Offset: 0x000700FC
	public StatisticsArchive CreateArchive()
	{
		return new StatisticsArchive
		{
			Start = this.start,
			Length = this.length,
			Statistics = (float[])this.statistics.Clone()
		};
	}

	// Token: 0x0600134B RID: 4939 RVA: 0x00071F31 File Offset: 0x00070131
	public float GetStatistic(Statistic statistic, int day)
	{
		return this.statistics[this.GetIndex(statistic, day)];
	}

	// Token: 0x0600134C RID: 4940 RVA: 0x00071F42 File Offset: 0x00070142
	public void SetStatistic(Statistic statistic, float value)
	{
		this.statistics[this.GetIndex(statistic, this.length)] = value;
	}

	// Token: 0x0600134D RID: 4941 RVA: 0x00071F5C File Offset: 0x0007015C
	public List<Statistic> GetStatisticsSharingAxis(Statistic statistic)
	{
		List<Statistic> list = new List<Statistic>();
		for (int i = 0; i < 11; i++)
		{
			if (i == (int)statistic || this.statisticDefinitions[i].DoesShareAxisWithStatistic(statistic))
			{
				list.Add((Statistic)i);
			}
		}
		return list;
	}

	// Token: 0x0600134E RID: 4942 RVA: 0x00071F9C File Offset: 0x0007019C
	public int GetNumDays()
	{
		return this.length;
	}

	// Token: 0x0600134F RID: 4943 RVA: 0x00071FA4 File Offset: 0x000701A4
	public void NextDay()
	{
		if (this.length >= GameStatistics.MAX_HISTORY_LENGTH)
		{
			this.start = (this.start + 1) % GameStatistics.MAX_HISTORY_LENGTH;
			return;
		}
		this.length++;
	}

	// Token: 0x06001350 RID: 4944 RVA: 0x00071FD8 File Offset: 0x000701D8
	public void Dump()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
		int num = 0;
		string text2;
		do
		{
			string text = string.Format("minimetro-statistics{0}.csv", (num == 0) ? "" : ("-" + num.ToString()));
			text2 = Path.Combine(folderPath, text);
			num++;
		}
		while (File.Exists(text2));
		using (FileStream fileStream = File.Open(text2, FileMode.Create))
		{
			using (StreamWriter streamWriter = new StreamWriter(fileStream))
			{
				string text3 = "";
				for (int i = 0; i < 11; i++)
				{
					string text4 = text3;
					Statistic statistic = (Statistic)i;
					text3 = text4 + statistic.ToString();
					if (i != 10)
					{
						text3 += ",";
					}
				}
				streamWriter.Write(text3 + "\n");
				for (int j = 0; j <= this.length; j++)
				{
					string text5 = "";
					int num2 = (this.start + j) % GameStatistics.MAX_HISTORY_LENGTH * 11;
					for (int k = 0; k < 11; k++)
					{
						text5 += this.statistics[num2 + k].ToString();
						if (k != 10)
						{
							text5 += ",";
						}
					}
					streamWriter.Write(text5 + "\n");
				}
			}
		}
	}

	// Token: 0x06001351 RID: 4945 RVA: 0x00072154 File Offset: 0x00070354
	public StatisticDefinition GetStatisticDefinition(Statistic statistic)
	{
		return this.statisticDefinitions[(int)statistic];
	}

	// Token: 0x06001352 RID: 4946 RVA: 0x00072162 File Offset: 0x00070362
	private int GetIndex(Statistic statistic, int day)
	{
		return (int)((this.start + day) % GameStatistics.MAX_HISTORY_LENGTH * 11 + statistic);
	}

	// Token: 0x04000B55 RID: 2901
	private static int MAX_HISTORY_LENGTH = 365;

	// Token: 0x04000B56 RID: 2902
	private List<StatisticDefinition> statisticDefinitions = new List<StatisticDefinition>(11);

	// Token: 0x04000B57 RID: 2903
	private float[] statistics = new float[GameStatistics.MAX_HISTORY_LENGTH * 11];

	// Token: 0x04000B58 RID: 2904
	private int start;

	// Token: 0x04000B59 RID: 2905
	private int length;
}
