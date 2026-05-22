using System;
using UnityEngine;

// Token: 0x02000324 RID: 804
public class AudioSync
{
	// Token: 0x17000886 RID: 2182
	// (get) Token: 0x060021F3 RID: 8691 RVA: 0x000D954C File Offset: 0x000D774C
	// (set) Token: 0x060021F4 RID: 8692 RVA: 0x000D9554 File Offset: 0x000D7754
	public AudioSyncState State { get; set; }

	// Token: 0x060021F5 RID: 8693 RVA: 0x000D955D File Offset: 0x000D775D
	public AudioSync()
	{
		this.Reset(AudioSyncState.StartClock);
	}

	// Token: 0x060021F6 RID: 8694 RVA: 0x000D956C File Offset: 0x000D776C
	public void Reset(AudioSyncState nextSyncState = AudioSyncState.StartClock)
	{
		this.State = AudioSyncState.WaitForFirstPulse;
		this.nextSyncState = nextSyncState;
		this.isSyncForced = false;
		this.lastPulseTime = -1.0;
		this.lastPulsePeriod = -1.0;
	}

	// Token: 0x060021F7 RID: 8695 RVA: 0x000D95A4 File Offset: 0x000D77A4
	public void SyncTime(float deltaTime, double nextPulseTime, Clock clock, TimeInterval time)
	{
		time.UnsyncedDelta = deltaTime;
		if (this.State == AudioSyncState.WaitForFirstPulse || this.State == AudioSyncState.StartClock)
		{
			if (nextPulseTime >= 0.0)
			{
				if (AudioSystem.Instance.DspTime >= nextPulseTime)
				{
					if (this.State == AudioSyncState.WaitForFirstPulse)
					{
						deltaTime = 0f;
						this.State = this.nextSyncState;
					}
					else
					{
						deltaTime = (float)(AudioSystem.Instance.DspTime - nextPulseTime);
						this.State = AudioSyncState.Synced;
						nextPulseTime = -1.0;
					}
				}
				else
				{
					deltaTime = 0f;
				}
			}
			else
			{
				deltaTime = 0f;
			}
		}
		if (this.State == AudioSyncState.ResumeClock && this.lastPulseTime >= 0.0)
		{
			float hour = clock.Hour;
			float num = hour - Mathf.Floor(hour);
			float num2 = (float)((AudioSystem.Instance.DspTime - this.lastPulseTime) / this.lastPulsePeriod);
			if (num > num2)
			{
				deltaTime = 0f;
				this.isSyncForced = true;
			}
			else
			{
				float num3 = (num2 - num) * (float)AudioSystem.Instance.PulsePeriod;
				if (this.isSyncForced || num3 <= deltaTime * 2f)
				{
					deltaTime = num3;
					time.IsPaused = false;
					this.State = AudioSyncState.Scale;
					this.isSyncForced = false;
				}
				else
				{
					deltaTime = 0f;
				}
			}
		}
		else if (this.State == AudioSyncState.Scale)
		{
			TimeScale activePulseTimeScale = AudioSystem.Instance.ActivePulseTimeScale;
			if (activePulseTimeScale != time.Scale)
			{
				deltaTime /= time.Scale.Scale;
				deltaTime *= activePulseTimeScale.Scale;
			}
			else
			{
				this.State = AudioSyncState.Synced;
			}
		}
		if (nextPulseTime != -1.0 && AudioSystem.Instance.DspTime >= nextPulseTime)
		{
			if (this.State == AudioSyncState.ResumeClock)
			{
				this.isSyncForced = true;
			}
			this.lastPulseTime = nextPulseTime;
			this.lastPulsePeriod = AudioSystem.Instance.PulsePeriod;
			nextPulseTime = -1.0;
		}
		time.Delta = deltaTime;
	}

	// Token: 0x17000887 RID: 2183
	// (get) Token: 0x060021F8 RID: 8696 RVA: 0x000D976C File Offset: 0x000D796C
	public bool IsSynced
	{
		get
		{
			return this.State == AudioSyncState.Synced;
		}
	}

	// Token: 0x040016F3 RID: 5875
	private AudioSyncState nextSyncState;

	// Token: 0x040016F4 RID: 5876
	private bool isSyncForced;

	// Token: 0x040016F5 RID: 5877
	private double lastPulseTime;

	// Token: 0x040016F6 RID: 5878
	private double lastPulsePeriod;
}
