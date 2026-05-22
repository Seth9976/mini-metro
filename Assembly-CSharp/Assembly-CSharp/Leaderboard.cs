using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Metro;
using UnityEngine;

// Token: 0x0200023E RID: 574
public class Leaderboard
{
	// Token: 0x170006C3 RID: 1731
	// (get) Token: 0x06001912 RID: 6418 RVA: 0x000A8D6C File Offset: 0x000A6F6C
	// (set) Token: 0x06001913 RID: 6419 RVA: 0x000A8D74 File Offset: 0x000A6F74
	public string Id { get; private set; }

	// Token: 0x170006C4 RID: 1732
	// (get) Token: 0x06001914 RID: 6420 RVA: 0x000A8D7D File Offset: 0x000A6F7D
	// (set) Token: 0x06001915 RID: 6421 RVA: 0x000A8D85 File Offset: 0x000A6F85
	public string Name { get; private set; }

	// Token: 0x170006C5 RID: 1733
	// (get) Token: 0x06001916 RID: 6422 RVA: 0x000A8D8E File Offset: 0x000A6F8E
	// (set) Token: 0x06001917 RID: 6423 RVA: 0x000A8D96 File Offset: 0x000A6F96
	public string CityId { get; private set; }

	// Token: 0x170006C6 RID: 1734
	// (get) Token: 0x06001918 RID: 6424 RVA: 0x000A8D9F File Offset: 0x000A6F9F
	// (set) Token: 0x06001919 RID: 6425 RVA: 0x000A8DA7 File Offset: 0x000A6FA7
	public string DailyChallengeId { get; private set; }

	// Token: 0x170006C7 RID: 1735
	// (get) Token: 0x0600191A RID: 6426 RVA: 0x000A8DB0 File Offset: 0x000A6FB0
	// (set) Token: 0x0600191B RID: 6427 RVA: 0x000A8DB8 File Offset: 0x000A6FB8
	public int DailyChallengeIntegerId { get; private set; }

	// Token: 0x170006C8 RID: 1736
	// (get) Token: 0x0600191C RID: 6428 RVA: 0x000A8DC1 File Offset: 0x000A6FC1
	// (set) Token: 0x0600191D RID: 6429 RVA: 0x000A8DC9 File Offset: 0x000A6FC9
	public GameMode Mode { get; private set; }

	// Token: 0x170006C9 RID: 1737
	// (get) Token: 0x0600191E RID: 6430 RVA: 0x000A8DD2 File Offset: 0x000A6FD2
	// (set) Token: 0x0600191F RID: 6431 RVA: 0x000A8DDA File Offset: 0x000A6FDA
	public string ServiceId { get; private set; }

	// Token: 0x170006CA RID: 1738
	// (get) Token: 0x06001920 RID: 6432 RVA: 0x000A8DE3 File Offset: 0x000A6FE3
	// (set) Token: 0x06001921 RID: 6433 RVA: 0x000A8DEB File Offset: 0x000A6FEB
	public int Count { get; set; }

	// Token: 0x170006CB RID: 1739
	// (get) Token: 0x06001922 RID: 6434 RVA: 0x000A8DF4 File Offset: 0x000A6FF4
	// (set) Token: 0x06001923 RID: 6435 RVA: 0x000A8DFC File Offset: 0x000A6FFC
	public ulong PlatformId { get; set; }

	// Token: 0x170006CC RID: 1740
	// (get) Token: 0x06001924 RID: 6436 RVA: 0x000A8E05 File Offset: 0x000A7005
	// (set) Token: 0x06001925 RID: 6437 RVA: 0x000A8E0D File Offset: 0x000A700D
	public LeaderboardState State { get; private set; }

	// Token: 0x170006CD RID: 1741
	// (get) Token: 0x06001926 RID: 6438 RVA: 0x000A8E16 File Offset: 0x000A7016
	// (set) Token: 0x06001927 RID: 6439 RVA: 0x000A8E1E File Offset: 0x000A701E
	public bool IsKnownToPlatform { get; set; }

	// Token: 0x170006CE RID: 1742
	// (get) Token: 0x06001928 RID: 6440 RVA: 0x000A8E27 File Offset: 0x000A7027
	public Histogram Histogram
	{
		get
		{
			return this._histogram;
		}
	}

	// Token: 0x1400000E RID: 14
	// (add) Token: 0x06001929 RID: 6441 RVA: 0x000A8E30 File Offset: 0x000A7030
	// (remove) Token: 0x0600192A RID: 6442 RVA: 0x000A8E68 File Offset: 0x000A7068
	public event Leaderboard.SignalDelegate SignalChange;

	// Token: 0x0600192B RID: 6443 RVA: 0x000A8E9D File Offset: 0x000A709D
	private Leaderboard()
	{
		this.State = LeaderboardState.NotReady;
		Platform.Instance.SignalConnectionChange += this.OnPlatformConnectionChange;
	}

	// Token: 0x0600192C RID: 6444 RVA: 0x000A8ED0 File Offset: 0x000A70D0
	public Leaderboard(string platformId, string dailyChallengeId)
		: this()
	{
		this.Id = platformId;
		this.DailyChallengeId = dailyChallengeId;
		this.Name = dailyChallengeId.Replace("daily_", "Daily Challenge ");
		if (dailyChallengeId.Length > 6)
		{
			string[] array = dailyChallengeId.Substring(6).Split('-', StringSplitOptions.None);
			int num;
			int num2;
			int num3;
			if (array.Length == 3 && int.TryParse(array[0], out num) && int.TryParse(array[1], out num2) && int.TryParse(array[2], out num3))
			{
				this.DailyChallengeIntegerId = num * 10000 + num2 * 100 + num3;
			}
		}
		if (this.DailyChallengeIntegerId == 0)
		{
			global::Metro.Debug.Log("Leaderboard: Unable to parse daily challenge id '{0}'.", new object[] { dailyChallengeId });
		}
		this.ServiceId = Platform.Instance.GetLeaderboardServiceId(this);
		this._histogram = new Histogram(this, this.DailyChallengeId);
	}

	// Token: 0x0600192D RID: 6445 RVA: 0x000A8FA0 File Offset: 0x000A71A0
	public Leaderboard(CityDefinition city, GameMode mode)
		: this()
	{
		this.CityId = city.Id;
		this.Id = city.GetLeaderboardId(mode);
		this.Name = city.GetLeaderboardName(mode);
		this.Mode = mode;
		this.ServiceId = Platform.Instance.GetLeaderboardServiceId(this);
		this._histogram = new Histogram(this, this.Name);
	}

	// Token: 0x170006CF RID: 1743
	// (get) Token: 0x0600192E RID: 6446 RVA: 0x000A9004 File Offset: 0x000A7204
	public LeaderboardFilter SupportedFilters
	{
		get
		{
			LeaderboardFilter leaderboardFilter = (LeaderboardFilter)0;
			if (Platform.Instance.HasHistogram)
			{
				leaderboardFilter |= LeaderboardFilter.Histogram;
			}
			if (!this.IsDailyChallenge && Platform.Instance.ShowPersistentLeaderboardsNatively)
			{
				leaderboardFilter |= LeaderboardFilter.Native;
			}
			else
			{
				if (Platform.Instance.HasSocialLeaderboard)
				{
					leaderboardFilter |= LeaderboardFilter.Friends;
				}
				if (this.IsDailyChallenge)
				{
					if (Platform.Instance.HasDailyLeaderboard)
					{
						leaderboardFilter |= LeaderboardFilter.Global;
						if (Platform.Instance.HasSurroundingDailyLeaderboard)
						{
							leaderboardFilter |= LeaderboardFilter.PlayerCentred;
						}
					}
				}
				else if (Platform.Instance.HasPersistentLeaderboard)
				{
					leaderboardFilter |= LeaderboardFilter.PlayerCentred;
				}
			}
			return leaderboardFilter;
		}
	}

	// Token: 0x170006D0 RID: 1744
	// (get) Token: 0x0600192F RID: 6447 RVA: 0x000A9089 File Offset: 0x000A7289
	public bool NeedsPopulating
	{
		get
		{
			return this.State == LeaderboardState.NotReady || this.State == LeaderboardState.OutOfDate || this.State == LeaderboardState.Error;
		}
	}

	// Token: 0x06001930 RID: 6448 RVA: 0x000A90A8 File Offset: 0x000A72A8
	public bool UploadScore(int score, int dayCount, Leaderboard.ScoreType scoreType, bool force = false)
	{
		if (this.State == LeaderboardState.Ready)
		{
			this.State = LeaderboardState.OutOfDate;
		}
		bool flag = false;
		if (scoreType != Leaderboard.ScoreType.Interim)
		{
			if (scoreType - Leaderboard.ScoreType.GameOver <= 1)
			{
				flag = true;
			}
		}
		else
		{
			flag = !Platform.Instance.HasGameCenterChallenges;
		}
		return flag && Platform.Instance.UploadScore(this, score, dayCount, force);
	}

	// Token: 0x06001931 RID: 6449 RVA: 0x000A90F8 File Offset: 0x000A72F8
	public bool DownloadScores(bool lowPriority = false)
	{
		if (!this.NeedsPopulating)
		{
			return true;
		}
		if (Platform.Instance.LeaderboardState == PlatformLeaderboardState.Available)
		{
			bool flag = Platform.Instance.DownloadScores(this, lowPriority);
			this.State = LeaderboardState.Loading;
			return flag;
		}
		this.State = LeaderboardState.Waiting;
		this.isWaitingRequestLowPriority = lowPriority;
		return false;
	}

	// Token: 0x170006D1 RID: 1745
	// (get) Token: 0x06001932 RID: 6450 RVA: 0x000A9134 File Offset: 0x000A7334
	public bool IsDownloading
	{
		get
		{
			return Platform.Instance.IsLeaderboardDownloading(this);
		}
	}

	// Token: 0x06001933 RID: 6451 RVA: 0x000A9144 File Offset: 0x000A7344
	public void AddEntry(LeaderboardEntry entry)
	{
		global::Metro.Debug.Assert(entry.Rank != 0L);
		global::Metro.Debug.Log("Leaderboard: Adding entry {0} to leaderboard {1}.", new object[] { entry, this });
		if (entry.Type == LeaderboardEntryType.LOCAL)
		{
			bool flag = entry.Rank >= 0L;
			int i = 0;
			while (i < this.entries.Count)
			{
				LeaderboardEntry leaderboardEntry = this.entries[i];
				if (leaderboardEntry.Type == LeaderboardEntryType.LOCAL)
				{
					if (leaderboardEntry.Rank >= 0L == flag)
					{
						global::Metro.Debug.Log("Leaderboard: Replacing existing local entry {0}.", new object[] { leaderboardEntry });
						this.entries.RemoveAt(i);
						break;
					}
					if (flag)
					{
						global::Metro.Debug.Log("Leaderboard: Replacing existing unranked local entry {0}.", new object[] { leaderboardEntry });
						this.entries.RemoveAt(i);
						break;
					}
					global::Metro.Debug.Log("Leaderboard: Ignoring new unranked local entry, because the ranked local entry {0} already exists.", new object[] { leaderboardEntry });
					return;
				}
				else
				{
					i++;
				}
			}
		}
		if (entry.Id != null)
		{
			foreach (LeaderboardEntry leaderboardEntry2 in this.entries)
			{
				if (entry.Id == leaderboardEntry2.Id)
				{
					global::Metro.Debug.Log("Leaderboard: Ignoring as duplicate entry {0} found.", new object[] { leaderboardEntry2 });
					return;
				}
			}
		}
		int j;
		for (j = 0; j < this.entries.Count; j++)
		{
			LeaderboardEntry leaderboardEntry3 = this.entries[j];
			if (leaderboardEntry3.Score < entry.Score)
			{
				break;
			}
			if (leaderboardEntry3.Score == entry.Score)
			{
				if (leaderboardEntry3.IsRanked && entry.IsRanked)
				{
					if (leaderboardEntry3.Rank > entry.Rank)
					{
						break;
					}
				}
				else if (!leaderboardEntry3.IsRanked && entry.IsRanked)
				{
					break;
				}
			}
		}
		this.entries.Insert(j, entry);
	}

	// Token: 0x06001934 RID: 6452 RVA: 0x000A932C File Offset: 0x000A752C
	public void AddLocalScore(int localScore)
	{
		int i = 0;
		while (i < this.entries.Count)
		{
			if (this.entries[i].Type == LeaderboardEntryType.LOCAL)
			{
				if (this.entries[i].Score >= localScore)
				{
					return;
				}
				this.entries.RemoveAt(i);
				for (int j = i; j < this.entries.Count; j++)
				{
					LeaderboardEntry leaderboardEntry = this.entries[j];
					if (leaderboardEntry.Rank > 0L)
					{
						leaderboardEntry.Rank -= 1L;
					}
					this.entries[j] = leaderboardEntry;
				}
				break;
			}
			else
			{
				i++;
			}
		}
		bool flag = false;
		int num = 0;
		long num2 = 1L;
		for (int k = 0; k < this.entries.Count; k++)
		{
			if (this.entries[k].Score < localScore)
			{
				flag = true;
				num = k;
				num2 = this.entries[k].Rank;
				break;
			}
		}
		if (!flag)
		{
			num = this.entries.Count;
			num2 = -1L;
		}
		for (int l = num; l < this.entries.Count; l++)
		{
			LeaderboardEntry leaderboardEntry2 = this.entries[l];
			if (leaderboardEntry2.Rank > 0L)
			{
				leaderboardEntry2.Rank += 1L;
			}
			this.entries[l] = leaderboardEntry2;
		}
		LeaderboardEntry leaderboardEntry3 = new LeaderboardEntry(LocaleDatabase.Instance.CurrentLocale.GetString(StringId.YOU).localString, LeaderboardEntryType.LOCAL, localScore, num2);
		this.entries.Insert(num, leaderboardEntry3);
	}

	// Token: 0x06001935 RID: 6453 RVA: 0x000A94D0 File Offset: 0x000A76D0
	[NotNull]
	[ItemNotNull]
	public List<LeaderboardEntry> GetFilteredEntries(LeaderboardFilter filter)
	{
		List<LeaderboardEntry> list = new List<LeaderboardEntry>();
		if (filter != LeaderboardFilter.PlayerCentred)
		{
			if (filter != LeaderboardFilter.Friends)
			{
				if (filter == LeaderboardFilter.Global)
				{
					for (int i = 0; i < 11; i++)
					{
						if (i >= this.entries.Count || this.entries[i].Rank != (long)(i + 1))
						{
							break;
						}
						list.Add(this.entries[i]);
					}
				}
			}
			else
			{
				foreach (LeaderboardEntry leaderboardEntry in this.entries)
				{
					if (leaderboardEntry.Type == LeaderboardEntryType.FRIEND || leaderboardEntry.Type == LeaderboardEntryType.LOCAL)
					{
						list.Add(leaderboardEntry);
					}
					if (list.Count >= 11)
					{
						break;
					}
				}
			}
		}
		else
		{
			int num = 0;
			while (num < this.entries.Count && this.entries[num].Type != LeaderboardEntryType.LOCAL)
			{
				num++;
			}
			if (num < this.entries.Count)
			{
				long rank = this.entries[num].Rank;
				int num2 = 0;
				while (num2 < 10 && num - (num2 + 1) >= 0 && this.entries[num - (num2 + 1)].Rank == rank - (long)(num2 + 1))
				{
					num2++;
				}
				int num3 = 0;
				while (num3 < 10 && num + (num3 + 1) < this.entries.Count && this.entries[num + (num3 + 1)].Rank == rank + (long)(num3 + 1))
				{
					num3++;
				}
				int num4;
				int num5;
				if (num2 + num3 <= 10)
				{
					num4 = -num2;
					num5 = num2 + num3 + 1;
				}
				else
				{
					num5 = 11;
					int num6 = Mathf.Min(5, num2);
					if (num6 + num3 >= 10)
					{
						num4 = -num6;
					}
					else
					{
						num4 = num3 - 10;
					}
				}
				for (int j = 0; j < num5; j++)
				{
					list.Add(this.entries[num + num4 + j]);
				}
			}
		}
		return list;
	}

	// Token: 0x06001936 RID: 6454 RVA: 0x000A96E0 File Offset: 0x000A78E0
	public LeaderboardEntry GetEntry(int index)
	{
		return this.entries[index];
	}

	// Token: 0x170006D2 RID: 1746
	// (get) Token: 0x06001937 RID: 6455 RVA: 0x000A96EE File Offset: 0x000A78EE
	public int EntryCount
	{
		get
		{
			return this.entries.Count;
		}
	}

	// Token: 0x06001938 RID: 6456 RVA: 0x000A96FC File Offset: 0x000A78FC
	public LeaderboardEntry GetLocalEntry()
	{
		for (int i = 0; i < this.entries.Count; i++)
		{
			if (this.entries[i].Type == LeaderboardEntryType.LOCAL)
			{
				return this.entries[i];
			}
		}
		return null;
	}

	// Token: 0x06001939 RID: 6457 RVA: 0x000A9744 File Offset: 0x000A7944
	public bool HasScoreFromPlayerId(string playerId)
	{
		using (List<LeaderboardEntry>.Enumerator enumerator = this.entries.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Id == playerId)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600193A RID: 6458 RVA: 0x000A97A4 File Offset: 0x000A79A4
	public void Clear()
	{
		this.entries.Clear();
	}

	// Token: 0x0600193B RID: 6459 RVA: 0x000A97B4 File Offset: 0x000A79B4
	public void ClearLocalScore()
	{
		for (int i = 0; i < this.entries.Count; i++)
		{
			if (this.entries[i].Type == LeaderboardEntryType.LOCAL)
			{
				this.entries.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x0600193C RID: 6460 RVA: 0x000A97F8 File Offset: 0x000A79F8
	public bool HasLocalScore()
	{
		return this.GetLocalEntry() != null;
	}

	// Token: 0x170006D3 RID: 1747
	// (get) Token: 0x0600193D RID: 6461 RVA: 0x000A9803 File Offset: 0x000A7A03
	public bool IsDailyChallenge
	{
		get
		{
			return this.DailyChallengeId != null;
		}
	}

	// Token: 0x0600193E RID: 6462 RVA: 0x000A9810 File Offset: 0x000A7A10
	public void OnPlatformConnectionChange(Platform platform)
	{
		bool flag = false;
		if (platform.LeaderboardState == PlatformLeaderboardState.Available)
		{
			if (this.State == LeaderboardState.Waiting || this.State == LeaderboardState.Error || this.State == LeaderboardState.OutOfDate)
			{
				this.State = LeaderboardState.NotReady;
				this.DownloadScores(this.isWaitingRequestLowPriority);
				flag = true;
			}
		}
		else
		{
			if (this.State != LeaderboardState.NotReady && this.State != LeaderboardState.Waiting)
			{
				this.State = LeaderboardState.Waiting;
			}
			flag = true;
		}
		if (flag && this.SignalChange != null)
		{
			this.SignalChange(this);
		}
	}

	// Token: 0x0600193F RID: 6463 RVA: 0x000A988C File Offset: 0x000A7A8C
	public void OnLoad(bool success)
	{
		if (success)
		{
			this.State = LeaderboardState.Ready;
		}
		else
		{
			this.State = LeaderboardState.Error;
			this.Count = -1;
		}
		if (this.SignalChange != null)
		{
			this.SignalChange(this);
		}
	}

	// Token: 0x06001940 RID: 6464 RVA: 0x000A98BC File Offset: 0x000A7ABC
	public override string ToString()
	{
		return string.Format("[Leaderboard: Id={0}, DailyChallengeId={1}, State = {2}]", this.Id, this.DailyChallengeId, this.State);
	}

	// Token: 0x04000F04 RID: 3844
	private Histogram _histogram;

	// Token: 0x04000F05 RID: 3845
	private List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

	// Token: 0x04000F06 RID: 3846
	private bool isWaitingRequestLowPriority;

	// Token: 0x0200023F RID: 575
	// (Invoke) Token: 0x06001942 RID: 6466
	public delegate void SignalDelegate(Leaderboard leaderboard);

	// Token: 0x02000240 RID: 576
	public enum ScoreType
	{
		// Token: 0x04000F09 RID: 3849
		Interim,
		// Token: 0x04000F0A RID: 3850
		GameOver,
		// Token: 0x04000F0B RID: 3851
		DailyChallenge
	}
}
