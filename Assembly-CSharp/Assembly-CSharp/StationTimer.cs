using System;
using UnityEngine;

// Token: 0x02000154 RID: 340
public class StationTimer
{
	// Token: 0x06000F44 RID: 3908 RVA: 0x00058100 File Offset: 0x00056300
	public StationTimer(Station station, float duration, float gracePeriod, float time)
	{
		this.sprite = new TimerSpriteBatched(station);
		this.duration = duration;
		this.gracePeriod = gracePeriod;
		this.defaultGracePeriod = gracePeriod;
		if (time < duration)
		{
			this.SetTime(time);
			this.sprite.ForceCompletion(this.Completion);
			return;
		}
		this.time = duration;
	}

	// Token: 0x06000F45 RID: 3909 RVA: 0x0005815A File Offset: 0x0005635A
	public void Release()
	{
		this.sprite.Release();
	}

	// Token: 0x17000447 RID: 1095
	// (get) Token: 0x06000F46 RID: 3910 RVA: 0x00058167 File Offset: 0x00056367
	// (set) Token: 0x06000F47 RID: 3911 RVA: 0x0005816F File Offset: 0x0005636F
	public float Time
	{
		get
		{
			return this.time;
		}
		set
		{
			this.SetTime(value);
			this.sprite.Completion = this.Completion;
		}
	}

	// Token: 0x06000F48 RID: 3912 RVA: 0x00058189 File Offset: 0x00056389
	public void ExtendTimer(float minTimeout)
	{
		this.gracePeriod = Mathf.Max(this.gracePeriod, 0f - (this.time - minTimeout));
	}

	// Token: 0x17000448 RID: 1096
	// (get) Token: 0x06000F49 RID: 3913 RVA: 0x000581AA File Offset: 0x000563AA
	public float Completion
	{
		get
		{
			return 1f - Mathf.Max(0f, this.time / this.duration);
		}
	}

	// Token: 0x17000449 RID: 1097
	// (get) Token: 0x06000F4A RID: 3914 RVA: 0x000581C9 File Offset: 0x000563C9
	public bool Expired
	{
		get
		{
			return this.time <= -this.gracePeriod;
		}
	}

	// Token: 0x06000F4B RID: 3915 RVA: 0x000581DD File Offset: 0x000563DD
	public void HandleThemeChanged()
	{
		this.sprite.HandleThemeChanged();
	}

	// Token: 0x06000F4C RID: 3916 RVA: 0x000581EC File Offset: 0x000563EC
	private void SetTime(float time)
	{
		float num = Mathf.Clamp(time, -this.gracePeriod, this.duration);
		if (this.time == num)
		{
			return;
		}
		if (num > this.time && num > 0f && this.gracePeriod != this.defaultGracePeriod)
		{
			this.gracePeriod = this.defaultGracePeriod;
		}
		this.time = num;
	}

	// Token: 0x0400081B RID: 2075
	private float duration;

	// Token: 0x0400081C RID: 2076
	private float gracePeriod;

	// Token: 0x0400081D RID: 2077
	private float defaultGracePeriod;

	// Token: 0x0400081E RID: 2078
	private float time;

	// Token: 0x0400081F RID: 2079
	private TimerSpriteBatched sprite;
}
