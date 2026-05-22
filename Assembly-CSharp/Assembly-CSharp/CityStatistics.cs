using System;
using System.Collections.Generic;

// Token: 0x02000306 RID: 774
public class CityStatistics
{
	// Token: 0x1700080C RID: 2060
	// (get) Token: 0x06002069 RID: 8297 RVA: 0x000D440C File Offset: 0x000D260C
	// (set) Token: 0x0600206A RID: 8298 RVA: 0x000D4414 File Offset: 0x000D2614
	public int MaxTrips { get; set; }

	// Token: 0x1700080D RID: 2061
	// (get) Token: 0x0600206B RID: 8299 RVA: 0x000D441D File Offset: 0x000D261D
	// (set) Token: 0x0600206C RID: 8300 RVA: 0x000D4425 File Offset: 0x000D2625
	public int MaxTripsDayCount { get; set; }

	// Token: 0x1700080E RID: 2062
	// (get) Token: 0x0600206D RID: 8301 RVA: 0x000D442E File Offset: 0x000D262E
	// (set) Token: 0x0600206E RID: 8302 RVA: 0x000D4436 File Offset: 0x000D2636
	public int MaxAverageTrips { get; set; }

	// Token: 0x1700080F RID: 2063
	// (get) Token: 0x0600206F RID: 8303 RVA: 0x000D443F File Offset: 0x000D263F
	// (set) Token: 0x06002070 RID: 8304 RVA: 0x000D4447 File Offset: 0x000D2647
	public int TotalTrips { get; set; }

	// Token: 0x17000810 RID: 2064
	// (get) Token: 0x06002071 RID: 8305 RVA: 0x000D4450 File Offset: 0x000D2650
	// (set) Token: 0x06002072 RID: 8306 RVA: 0x000D4458 File Offset: 0x000D2658
	public int MaxDuration { get; set; }

	// Token: 0x17000811 RID: 2065
	// (get) Token: 0x06002073 RID: 8307 RVA: 0x000D4461 File Offset: 0x000D2661
	// (set) Token: 0x06002074 RID: 8308 RVA: 0x000D4469 File Offset: 0x000D2669
	public int TotalDuration { get; set; }

	// Token: 0x17000812 RID: 2066
	// (get) Token: 0x06002075 RID: 8309 RVA: 0x000D4472 File Offset: 0x000D2672
	// (set) Token: 0x06002076 RID: 8310 RVA: 0x000D447A File Offset: 0x000D267A
	public int TotalPlayTime { get; set; }

	// Token: 0x06002078 RID: 8312 RVA: 0x000D4484 File Offset: 0x000D2684
	public MergeResult RecordGame(int numTrips, int peakAverageTrips, int duration, int playTime)
	{
		MergeResult mergeResult = ((numTrips > 0 || duration > 0 || playTime > 0) ? MergeResult.Changes : MergeResult.NoChanges);
		if (numTrips > this.MaxTrips)
		{
			this.MaxTrips = numTrips;
			this.MaxTripsDayCount = duration;
		}
		this.TotalTrips += numTrips;
		if (peakAverageTrips > this.MaxAverageTrips)
		{
			this.MaxAverageTrips = peakAverageTrips;
		}
		if (duration > this.MaxDuration)
		{
			this.MaxDuration = duration;
		}
		this.TotalDuration += duration;
		this.TotalPlayTime += playTime;
		return mergeResult;
	}

	// Token: 0x06002079 RID: 8313 RVA: 0x000D4504 File Offset: 0x000D2704
	public void ResetStatistics()
	{
		this.MaxTrips = 0;
		this.MaxTripsDayCount = 0;
		this.MaxAverageTrips = 0;
		this.TotalTrips = 0;
		this.MaxDuration = 0;
		this.TotalDuration = 0;
		this.TotalPlayTime = 0;
	}

	// Token: 0x0600207A RID: 8314 RVA: 0x000D4538 File Offset: 0x000D2738
	public MergeResult Merge(CityStatistics other)
	{
		MergeResult mergeResult = MergeResult.NoChanges;
		this.MaxTrips = this.MergeMax(this.MaxTrips, other.MaxTrips, ref mergeResult);
		this.MaxTripsDayCount = this.MergeMax(this.MaxTripsDayCount, other.MaxTripsDayCount, ref mergeResult);
		this.MaxAverageTrips = this.MergeMax(this.MaxAverageTrips, other.MaxAverageTrips, ref mergeResult);
		this.TotalTrips = this.MergeMax(this.TotalTrips, other.TotalTrips, ref mergeResult);
		this.MaxDuration = this.MergeMax(this.MaxDuration, other.MaxDuration, ref mergeResult);
		this.TotalDuration = this.MergeMax(this.TotalDuration, other.TotalDuration, ref mergeResult);
		this.TotalPlayTime = this.MergeMax(this.TotalPlayTime, other.TotalPlayTime, ref mergeResult);
		return mergeResult;
	}

	// Token: 0x0600207B RID: 8315 RVA: 0x000D4600 File Offset: 0x000D2800
	public object ToJSON()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary["maxScore"] = this.MaxTrips;
		dictionary["maxScoreDayCount"] = this.MaxTripsDayCount;
		dictionary["maxAverageScore"] = this.MaxAverageTrips;
		dictionary["totalScore"] = this.TotalTrips;
		dictionary["maxDuration"] = this.MaxDuration;
		dictionary["totalDuration"] = this.TotalDuration;
		dictionary["totalPlayTime"] = this.TotalPlayTime;
		return dictionary;
	}

	// Token: 0x0600207C RID: 8316 RVA: 0x000D4689 File Offset: 0x000D2889
	private int MergeMax(int ourValue, int theirValue, ref MergeResult mergeResult)
	{
		if (theirValue > ourValue)
		{
			mergeResult = MergeResult.Changes;
			return theirValue;
		}
		return ourValue;
	}

	// Token: 0x0600207D RID: 8317 RVA: 0x000D4698 File Offset: 0x000D2898
	public static CityStatistics FromJSON(JSON.Dictionary jsonData)
	{
		return new CityStatistics
		{
			MaxTrips = jsonData.GetInt("maxScore", 0),
			MaxTripsDayCount = jsonData.GetInt("maxScoreDayCount", 0),
			MaxAverageTrips = jsonData.GetInt("maxAverageScore", 0),
			TotalTrips = jsonData.GetInt("totalScore", 0),
			MaxDuration = jsonData.GetInt("maxDuration", 0),
			TotalDuration = jsonData.GetInt("totalDuration", 0),
			TotalPlayTime = jsonData.GetInt("totalPlayTime", 0)
		};
	}
}
