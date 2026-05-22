using System;
using System.Collections;
using System.Collections.Generic;
using Metro;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000231 RID: 561
public class Histogram
{
	// Token: 0x170006AC RID: 1708
	// (get) Token: 0x060018A2 RID: 6306 RVA: 0x000A7C16 File Offset: 0x000A5E16
	public HistogramState State
	{
		get
		{
			return this._state;
		}
	}

	// Token: 0x170006AD RID: 1709
	// (get) Token: 0x060018A3 RID: 6307 RVA: 0x000A7C1E File Offset: 0x000A5E1E
	public HistogramError Error
	{
		get
		{
			return this._error;
		}
	}

	// Token: 0x170006AE RID: 1710
	// (get) Token: 0x060018A4 RID: 6308 RVA: 0x000A7C26 File Offset: 0x000A5E26
	public List<int> Buckets
	{
		get
		{
			return this._buckets;
		}
	}

	// Token: 0x170006AF RID: 1711
	// (get) Token: 0x060018A5 RID: 6309 RVA: 0x000A7C2E File Offset: 0x000A5E2E
	public int BucketSize
	{
		get
		{
			return this._bucketSize;
		}
	}

	// Token: 0x170006B0 RID: 1712
	// (get) Token: 0x060018A6 RID: 6310 RVA: 0x000A7C36 File Offset: 0x000A5E36
	// (set) Token: 0x060018A7 RID: 6311 RVA: 0x000A7C3E File Offset: 0x000A5E3E
	public string ServiceId { get; private set; }

	// Token: 0x170006B1 RID: 1713
	// (get) Token: 0x060018A8 RID: 6312 RVA: 0x000A7C47 File Offset: 0x000A5E47
	// (set) Token: 0x060018A9 RID: 6313 RVA: 0x000A7C4F File Offset: 0x000A5E4F
	public int LeaderboardEntryCount { get; private set; }

	// Token: 0x170006B2 RID: 1714
	// (get) Token: 0x060018AA RID: 6314 RVA: 0x000A7C58 File Offset: 0x000A5E58
	private bool HasDataExpired
	{
		get
		{
			return DateTimeOffset.UtcNow.ToUnixTimeSeconds() > this._expiry;
		}
	}

	// Token: 0x1400000D RID: 13
	// (add) Token: 0x060018AB RID: 6315 RVA: 0x000A7C7C File Offset: 0x000A5E7C
	// (remove) Token: 0x060018AC RID: 6316 RVA: 0x000A7CB4 File Offset: 0x000A5EB4
	public event Action StateChanged;

	// Token: 0x060018AD RID: 6317 RVA: 0x000A7CE9 File Offset: 0x000A5EE9
	public Histogram(Leaderboard leaderboard, string leaderboardId)
	{
		this._parentLeaderboard = leaderboard;
		this._leaderboardId = Histogram.FormatLeaderboardID(leaderboardId);
	}

	// Token: 0x060018AE RID: 6318 RVA: 0x000A7D1C File Offset: 0x000A5F1C
	public void RequestData()
	{
		if (this.State == HistogramState.Ready && !this.HasDataExpired)
		{
			return;
		}
		if (this.State == HistogramState.Loading)
		{
			return;
		}
		this.SetState(HistogramState.Loading, HistogramError.None);
		if (Histogram._coroutineHost == null)
		{
			Histogram._coroutineHost = new GameObject().AddComponent<Histogram.CoroutineHost>();
		}
		Histogram._coroutineHost.StartCoroutine(this.DownloadHistogram());
	}

	// Token: 0x060018AF RID: 6319 RVA: 0x000A7D7A File Offset: 0x000A5F7A
	private IEnumerator DownloadHistogram()
	{
		string text = string.Concat(new string[]
		{
			"https://api.dinopoloclub.com/1/minimetro/leaderboards/",
			Platform.Instance.HistogramPlatformId,
			"/",
			this._leaderboardId,
			"/"
		});
		UnityWebRequest www = UnityWebRequest.Get(text);
		yield return www.SendWebRequest();
		this.OnRequestReceived(www);
		yield break;
	}

	// Token: 0x060018B0 RID: 6320 RVA: 0x000A7D8C File Offset: 0x000A5F8C
	private void OnRequestReceived(UnityWebRequest www)
	{
		if (www.result == UnityWebRequest.Result.ConnectionError)
		{
			this.SetState(HistogramState.Error, HistogramError.ConnectionError);
			global::Metro.Debug.LogWarning("Failed to connect to histogram data server - URL: " + www.url + ", Error: " + www.error, Array.Empty<object>());
			return;
		}
		if (www.result != UnityWebRequest.Result.Success)
		{
			this.SetState(HistogramState.Error, HistogramError.RequestError);
			global::Metro.Debug.LogWarning("Failed to get histogram data - URL: " + www.url + ", Error: " + www.error, Array.Empty<object>());
			return;
		}
		JSON.Dictionary dictionary = JSON.ToDictionary(JSON.LoadFromString(www.downloadHandler.text));
		JSON.Dictionary dictionary2 = (JSON.Dictionary)((dictionary != null) ? dictionary["histogram"] : null);
		if (dictionary2 == null)
		{
			this.SetState(HistogramState.Error, HistogramError.DataError);
			global::Metro.Debug.LogWarning("Retrieved histogram data has no histogram object - URL: " + www.url, Array.Empty<object>());
			return;
		}
		this.ServiceId = dictionary.GetString("platform");
		this.LeaderboardEntryCount = dictionary.GetInt("entry_count", -1);
		if (this.LeaderboardEntryCount > 0 && Platform.Instance.UseHistogramEntryCount && this.ServiceId == this._parentLeaderboard.ServiceId)
		{
			this._parentLeaderboard.Count = this.LeaderboardEntryCount;
		}
		if (!dictionary2.GetBool("can_be_graphed"))
		{
			this.SetState(HistogramState.Error, HistogramError.CannotBeGraphed);
			global::Metro.Debug.Log("Retrieved histogram data that cannot be graphed - URL: " + www.url);
			return;
		}
		JSON.Array array = dictionary2.GetArray("buckets");
		if (array == null || array.Count <= 0)
		{
			this.SetState(HistogramState.Error, HistogramError.DataError);
			global::Metro.Debug.LogWarning("Retrieved no histogram bucket data - URL: " + www.url, Array.Empty<object>());
			return;
		}
		int @int = dictionary2.GetInt("bucket_size", 0);
		if (@int <= 0)
		{
			this.SetState(HistogramState.Error, HistogramError.DataError);
			global::Metro.Debug.LogWarning("Retrieved no histogram bucket size data - URL: " + www.url, Array.Empty<object>());
			return;
		}
		List<int> list = new List<int>(array.Count);
		for (int i = 0; i < array.Count; i++)
		{
			list.Add(array.GetInt(i));
		}
		this.GenerateBuckets(list);
		this._bucketSize = @int;
		this._expiry = (DateTimeOffset.UtcNow + TimeSpan.FromMinutes(15.0)).ToUnixTimeSeconds();
		this.SetState(HistogramState.Ready, HistogramError.None);
	}

	// Token: 0x060018B1 RID: 6321 RVA: 0x000A7FC4 File Offset: 0x000A61C4
	private void GenerateBuckets(List<int> rawBuckets)
	{
		this._buckets.Clear();
		this._buckets.Capacity = rawBuckets.Count;
		int num = 0;
		int count = rawBuckets.Count;
		for (int i = 0; i < count; i++)
		{
			int num2 = rawBuckets[i];
			this._buckets.Add(num2);
			num = Mathf.Max(num, num2);
		}
		int num3 = Mathf.CeilToInt((float)num * this._minBucketSizeRelativeToMax);
		int num4 = 0;
		while (num4 < this._buckets.Count && this._buckets[this._buckets.Count - 1 - num4] < num3)
		{
			num4++;
		}
		if (num4 > 0)
		{
			this._buckets.RemoveRange(this._buckets.Count - 1 - num4, num4);
		}
	}

	// Token: 0x060018B2 RID: 6322 RVA: 0x000A8087 File Offset: 0x000A6287
	public void CheckDataExpiry()
	{
		if (this.State == HistogramState.Ready && this.HasDataExpired)
		{
			this.RequestData();
		}
	}

	// Token: 0x060018B3 RID: 6323 RVA: 0x000A80A0 File Offset: 0x000A62A0
	public override string ToString()
	{
		return string.Format(string.Format("[Histogram: LeaderboardId={0}, State={1}, Error={2}]", this._leaderboardId, this.State, this.Error), Array.Empty<object>());
	}

	// Token: 0x060018B4 RID: 6324 RVA: 0x000A80D4 File Offset: 0x000A62D4
	private static string FormatLeaderboardID(string leaderboardID)
	{
		return UnityWebRequest.EscapeURL(leaderboardID.ToLowerInvariant().Replace(' ', '_').Replace(".", string.Empty)
			.Replace(",", string.Empty)
			.Replace("(", string.Empty)
			.Replace(")", string.Empty)).Replace('%', '-');
	}

	// Token: 0x060018B5 RID: 6325 RVA: 0x000A813A File Offset: 0x000A633A
	private void SetState(HistogramState state, HistogramError error = HistogramError.None)
	{
		global::Metro.Debug.Assert(state != HistogramState.Error || error > HistogramError.None, "Histogram.State is Error, but Histogram.Error is None", Array.Empty<object>());
		this._state = state;
		this._error = error;
		Action stateChanged = this.StateChanged;
		if (stateChanged == null)
		{
			return;
		}
		stateChanged();
	}

	// Token: 0x04000EC5 RID: 3781
	private Leaderboard _parentLeaderboard;

	// Token: 0x04000EC6 RID: 3782
	private HistogramState _state;

	// Token: 0x04000EC7 RID: 3783
	private HistogramError _error;

	// Token: 0x04000EC8 RID: 3784
	private List<int> _buckets = new List<int>();

	// Token: 0x04000EC9 RID: 3785
	private int _bucketSize;

	// Token: 0x04000ECA RID: 3786
	private string _leaderboardId;

	// Token: 0x04000ECB RID: 3787
	private long _expiry;

	// Token: 0x04000ECC RID: 3788
	private float _minBucketSizeRelativeToMax = 0.008f;

	// Token: 0x04000ECD RID: 3789
	private const int ExpiryDurationInMinutes = 15;

	// Token: 0x04000ECF RID: 3791
	private static Histogram.CoroutineHost _coroutineHost;

	// Token: 0x02000232 RID: 562
	public class CoroutineHost : MonoBehaviour
	{
	}
}
