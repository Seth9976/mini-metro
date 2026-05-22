using System;

// Token: 0x02000326 RID: 806
public class TimeInterval
{
	// Token: 0x17000889 RID: 2185
	// (get) Token: 0x060021FD RID: 8701 RVA: 0x000D982F File Offset: 0x000D7A2F
	// (set) Token: 0x060021FE RID: 8702 RVA: 0x000D9837 File Offset: 0x000D7A37
	public float UnsyncedDelta
	{
		get
		{
			return this.unsyncedDeltaTime;
		}
		set
		{
			this.unsyncedDeltaTime = value;
		}
	}

	// Token: 0x1700088A RID: 2186
	// (get) Token: 0x060021FF RID: 8703 RVA: 0x000D9840 File Offset: 0x000D7A40
	// (set) Token: 0x06002200 RID: 8704 RVA: 0x000D9848 File Offset: 0x000D7A48
	public float Delta
	{
		get
		{
			return this.deltaTime;
		}
		set
		{
			this.deltaTime = value;
		}
	}

	// Token: 0x1700088B RID: 2187
	// (get) Token: 0x06002201 RID: 8705 RVA: 0x000D9851 File Offset: 0x000D7A51
	public float ScaledDelta
	{
		get
		{
			if (this.IsPaused)
			{
				return 0f;
			}
			return this.UnpausedScaledDelta;
		}
	}

	// Token: 0x1700088C RID: 2188
	// (get) Token: 0x06002202 RID: 8706 RVA: 0x000D9867 File Offset: 0x000D7A67
	public float UnpausedScaledDelta
	{
		get
		{
			return this.scale.ScaleTime(this.deltaTime);
		}
	}

	// Token: 0x1700088D RID: 2189
	// (get) Token: 0x06002203 RID: 8707 RVA: 0x000D987A File Offset: 0x000D7A7A
	// (set) Token: 0x06002204 RID: 8708 RVA: 0x000D9882 File Offset: 0x000D7A82
	public TimeScale Scale
	{
		get
		{
			return this.scale;
		}
		set
		{
			this.scale = value;
		}
	}

	// Token: 0x1700088E RID: 2190
	// (get) Token: 0x06002205 RID: 8709 RVA: 0x000D988B File Offset: 0x000D7A8B
	// (set) Token: 0x06002206 RID: 8710 RVA: 0x000D9893 File Offset: 0x000D7A93
	public bool IsPaused
	{
		get
		{
			return this.isPaused;
		}
		set
		{
			this.isPaused = value;
		}
	}

	// Token: 0x040016F8 RID: 5880
	private float unsyncedDeltaTime;

	// Token: 0x040016F9 RID: 5881
	private float deltaTime;

	// Token: 0x040016FA RID: 5882
	private TimeScale scale = TimeScale.Single;

	// Token: 0x040016FB RID: 5883
	private bool isPaused;
}
