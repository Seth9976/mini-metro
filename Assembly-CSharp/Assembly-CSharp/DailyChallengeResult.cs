using System;
using System.Collections.Generic;

// Token: 0x02000307 RID: 775
public class DailyChallengeResult
{
	// Token: 0x17000813 RID: 2067
	// (get) Token: 0x0600207E RID: 8318 RVA: 0x000D4728 File Offset: 0x000D2928
	// (set) Token: 0x0600207F RID: 8319 RVA: 0x000D4730 File Offset: 0x000D2930
	public int Score { get; set; }

	// Token: 0x17000814 RID: 2068
	// (get) Token: 0x06002080 RID: 8320 RVA: 0x000D4739 File Offset: 0x000D2939
	// (set) Token: 0x06002081 RID: 8321 RVA: 0x000D4741 File Offset: 0x000D2941
	public int DayCount { get; set; }

	// Token: 0x06002082 RID: 8322 RVA: 0x000D474A File Offset: 0x000D294A
	public DailyChallengeResult(int score, int dayCount)
	{
		this.Score = score;
		this.DayCount = dayCount;
	}

	// Token: 0x06002083 RID: 8323 RVA: 0x000D4760 File Offset: 0x000D2960
	public MergeResult Merge(DailyChallengeResult other)
	{
		if (this.Score < other.Score)
		{
			this.Score = other.Score;
			this.DayCount = other.DayCount;
			return MergeResult.Changes;
		}
		return MergeResult.NoChanges;
	}

	// Token: 0x06002084 RID: 8324 RVA: 0x000D478B File Offset: 0x000D298B
	public object ToJSON()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary["score"] = this.Score;
		dictionary["dayCount"] = this.DayCount;
		return dictionary;
	}

	// Token: 0x06002085 RID: 8325 RVA: 0x000D47B4 File Offset: 0x000D29B4
	public static DailyChallengeResult FromJSON(JSON.Dictionary jsonData)
	{
		return new DailyChallengeResult(jsonData.GetInt("score", 0), jsonData.GetInt("dayCount", -1));
	}
}
