using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001AA RID: 426
public class ScoreController
{
	// Token: 0x17000590 RID: 1424
	// (get) Token: 0x0600136B RID: 4971 RVA: 0x00073C50 File Offset: 0x00071E50
	// (set) Token: 0x0600136C RID: 4972 RVA: 0x00073C58 File Offset: 0x00071E58
	public int Score { get; private set; }

	// Token: 0x17000591 RID: 1425
	// (get) Token: 0x0600136D RID: 4973 RVA: 0x00073C61 File Offset: 0x00071E61
	// (set) Token: 0x0600136E RID: 4974 RVA: 0x00073C69 File Offset: 0x00071E69
	public int PeakRollingScore { get; private set; }

	// Token: 0x0600136F RID: 4975 RVA: 0x00073C72 File Offset: 0x00071E72
	public ScoreController(Clock clock, GameArchive archive = null)
	{
		this.clock = clock;
		if (archive != null)
		{
			this.InitialiseFromArchive(archive);
		}
	}

	// Token: 0x06001370 RID: 4976 RVA: 0x00073CA1 File Offset: 0x00071EA1
	public void Reset()
	{
		this.Score = 0;
		this.PeakRollingScore = 0;
		this.timedScores.Clear();
	}

	// Token: 0x06001371 RID: 4977 RVA: 0x00073CBC File Offset: 0x00071EBC
	public void InitialiseFromArchive(GameArchive archive)
	{
		this.Score = archive.Score;
		this.PeakRollingScore = archive.PeakRollingScore;
		this.timedScores = new List<float>(archive.TimedScores);
	}

	// Token: 0x06001372 RID: 4978 RVA: 0x00073CE7 File Offset: 0x00071EE7
	public void SaveToArchive(GameArchive archive)
	{
		archive.Score = this.Score;
		archive.PeakRollingScore = this.PeakRollingScore;
		archive.TimedScores = new List<float>(this.timedScores);
	}

	// Token: 0x06001373 RID: 4979 RVA: 0x00073D14 File Offset: 0x00071F14
	public void Update()
	{
		this.rollingScore = -1f;
		float num = this.clock.Time - (float)Constants.ZEN_NUM_DAYS_INCLUDE_IN_ROLLING_AVERAGE * this.clock.DayLength;
		while (this.timedScores.Count > 0 && this.timedScores[0] < num)
		{
			this.timedScores.RemoveAt(0);
		}
		this.PeakRollingScore = Mathf.Max(this.PeakRollingScore, this.DiscreteRollingScore);
	}

	// Token: 0x06001374 RID: 4980 RVA: 0x00073D90 File Offset: 0x00071F90
	public void IncreaseScore()
	{
		this.Score++;
		try
		{
			this.timedScores.Add(this.clock.Time);
			this.rollingScore = -1f;
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x17000592 RID: 1426
	// (get) Token: 0x06001375 RID: 4981 RVA: 0x00073DE4 File Offset: 0x00071FE4
	public float RollingScore
	{
		get
		{
			float num = (float)this.timedScores.Count;
			if (this.clock.Day <= 0)
			{
				return num;
			}
			if (this.rollingScore >= 0f)
			{
				return this.rollingScore;
			}
			float num2 = 0f;
			float num3 = Mathf.Min(this.clock.Time / this.clock.DayLength, (float)Constants.ZEN_NUM_DAYS_INCLUDE_IN_ROLLING_AVERAGE);
			float time = this.clock.Time;
			float num4 = this.clock.Time - num3 * this.clock.DayLength;
			float num5 = this.clock.Time - this.clock.DayLength;
			int num6 = 0;
			int num7 = 0;
			for (int i = this.timedScores.Count - 1; i >= 0; i--)
			{
				num2 += (this.timedScores[i] - num4) / (time - num4) * 2f;
				if (num5 < this.timedScores[i])
				{
					num7++;
				}
				else
				{
					num6 = Mathf.Max(num6, num7);
					while (num5 >= this.timedScores[i])
					{
						num5 -= this.clock.DayLength;
					}
					num7 = 1;
				}
			}
			num6 = Mathf.Max(num6, num7);
			this.rollingScore = Mathf.Min((float)num6, num2 / num3);
			return this.rollingScore;
		}
	}

	// Token: 0x17000593 RID: 1427
	// (get) Token: 0x06001376 RID: 4982 RVA: 0x00073F3A File Offset: 0x0007213A
	public int DiscreteRollingScore
	{
		get
		{
			return Mathf.CeilToInt(this.RollingScore);
		}
	}

	// Token: 0x04000B71 RID: 2929
	private float rollingScore = -1f;

	// Token: 0x04000B72 RID: 2930
	private List<float> timedScores = new List<float>();

	// Token: 0x04000B73 RID: 2931
	private Clock clock;
}
