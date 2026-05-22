using System;

// Token: 0x02000242 RID: 578
public class LeaderboardEntry
{
	// Token: 0x170006D4 RID: 1748
	// (get) Token: 0x06001945 RID: 6469 RVA: 0x000A98DF File Offset: 0x000A7ADF
	// (set) Token: 0x06001946 RID: 6470 RVA: 0x000A98E7 File Offset: 0x000A7AE7
	public string Id { get; set; }

	// Token: 0x170006D5 RID: 1749
	// (get) Token: 0x06001947 RID: 6471 RVA: 0x000A98F0 File Offset: 0x000A7AF0
	// (set) Token: 0x06001948 RID: 6472 RVA: 0x000A98F8 File Offset: 0x000A7AF8
	public string Name { get; set; }

	// Token: 0x170006D6 RID: 1750
	// (get) Token: 0x06001949 RID: 6473 RVA: 0x000A9901 File Offset: 0x000A7B01
	// (set) Token: 0x0600194A RID: 6474 RVA: 0x000A9909 File Offset: 0x000A7B09
	public LeaderboardEntryType Type { get; set; }

	// Token: 0x170006D7 RID: 1751
	// (get) Token: 0x0600194B RID: 6475 RVA: 0x000A9912 File Offset: 0x000A7B12
	// (set) Token: 0x0600194C RID: 6476 RVA: 0x000A991A File Offset: 0x000A7B1A
	public int Score { get; set; }

	// Token: 0x170006D8 RID: 1752
	// (get) Token: 0x0600194D RID: 6477 RVA: 0x000A9923 File Offset: 0x000A7B23
	// (set) Token: 0x0600194E RID: 6478 RVA: 0x000A992B File Offset: 0x000A7B2B
	public long Rank { get; set; }

	// Token: 0x170006D9 RID: 1753
	// (get) Token: 0x0600194F RID: 6479 RVA: 0x000A9934 File Offset: 0x000A7B34
	public bool IsRanked
	{
		get
		{
			return this.Rank >= 0L;
		}
	}

	// Token: 0x170006DA RID: 1754
	// (get) Token: 0x06001950 RID: 6480 RVA: 0x000A9943 File Offset: 0x000A7B43
	// (set) Token: 0x06001951 RID: 6481 RVA: 0x000A994B File Offset: 0x000A7B4B
	public DateTime Date { get; set; }

	// Token: 0x170006DB RID: 1755
	// (get) Token: 0x06001952 RID: 6482 RVA: 0x000A9954 File Offset: 0x000A7B54
	// (set) Token: 0x06001953 RID: 6483 RVA: 0x000A995C File Offset: 0x000A7B5C
	public string DailyChallengeId { get; set; }

	// Token: 0x06001954 RID: 6484 RVA: 0x000A9965 File Offset: 0x000A7B65
	public LeaderboardEntry(string name, LeaderboardEntryType type, int score, long rank)
	{
		this.Name = name;
		this.Type = type;
		this.Score = score;
		this.Rank = rank;
	}

	// Token: 0x06001955 RID: 6485 RVA: 0x000A998C File Offset: 0x000A7B8C
	public override string ToString()
	{
		return string.Format("[LeaderboardEntry: Name={0}, Type={1}, Score={2}, Rank={3}, Date={4}, DailyChallengeId={5}]", new object[] { this.Name, this.Type, this.Score, this.Rank, this.Date, this.DailyChallengeId });
	}
}
