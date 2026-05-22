using System;
using UnityEngine;

// Token: 0x02000104 RID: 260
public class Clock
{
	// Token: 0x1700029D RID: 669
	// (get) Token: 0x06000A75 RID: 2677 RVA: 0x0003EA18 File Offset: 0x0003CC18
	// (set) Token: 0x06000A76 RID: 2678 RVA: 0x0003EA20 File Offset: 0x0003CC20
	public bool IsSchedulingAudioEvents { get; set; }

	// Token: 0x06000A77 RID: 2679 RVA: 0x0003EA2C File Offset: 0x0003CC2C
	public Clock(float startTime = 0f)
	{
		this.startTime = startTime;
		this.time = this.startTime;
		this.dayTypes = new DayType[]
		{
			DayType.MONDAY,
			DayType.TUESDAY,
			DayType.WEDNESDAY,
			DayType.THURSDAY,
			DayType.FRIDAY,
			DayType.SATURDAY,
			DayType.SUNDAY
		};
		this.Reset();
	}

	// Token: 0x06000A78 RID: 2680 RVA: 0x0003EA94 File Offset: 0x0003CC94
	public void Reset()
	{
		this.time = this.startTime;
		this.hasScheduledStartAudioEvent = false;
		this.lastHourScheduled = -1;
		this.weekOffset = 0;
		this.timeSkipped = 0f;
		this.pauseWeek = 0;
		this.pauseClosestWeek = 0;
	}

	// Token: 0x06000A79 RID: 2681 RVA: 0x0003EAD0 File Offset: 0x0003CCD0
	public void ScheduleAudioEvents(float latency)
	{
		if (!this.IsSchedulingAudioEvents)
		{
			return;
		}
		int num = Mathf.FloorToInt(this.GetHour(latency));
		if (num != this.lastHourScheduled)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.ClockEveryHour, this, 0.5f, 1f, null, -1f));
			if (!this.hasScheduledStartAudioEvent)
			{
				this.hasScheduledStartAudioEvent = true;
				AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.ClockStart, this, 0.5f, 1f, null, -1f));
			}
			this.lastHourScheduled = num;
		}
	}

	// Token: 0x06000A7A RID: 2682 RVA: 0x0003EB72 File Offset: 0x0003CD72
	public void Update(TimeInterval time)
	{
		this.time += time.ScaledDelta;
	}

	// Token: 0x1700029E RID: 670
	// (get) Token: 0x06000A7B RID: 2683 RVA: 0x0003EB87 File Offset: 0x0003CD87
	public float DayLength
	{
		get
		{
			return 20f;
		}
	}

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x06000A7C RID: 2684 RVA: 0x0003EB8E File Offset: 0x0003CD8E
	public float Hour
	{
		get
		{
			return this.GetHour(0f);
		}
	}

	// Token: 0x06000A7D RID: 2685 RVA: 0x0003EB9B File Offset: 0x0003CD9B
	public float GetHour(float offset = 0f)
	{
		return (this.time + offset) % this.DayLength / this.DayLength * 24f;
	}

	// Token: 0x06000A7E RID: 2686 RVA: 0x0003EBB9 File Offset: 0x0003CDB9
	public float GetAbsoluteHour(float offset = 0f)
	{
		return (this.time + offset) / this.DayLength * 24f;
	}

	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x06000A7F RID: 2687 RVA: 0x0003EBD0 File Offset: 0x0003CDD0
	public int Day
	{
		get
		{
			return this.GetDayFromTime(this.time);
		}
	}

	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x06000A80 RID: 2688 RVA: 0x0003EBDE File Offset: 0x0003CDDE
	public int DayOfTheWeek
	{
		get
		{
			return this.Day % 7;
		}
	}

	// Token: 0x170002A2 RID: 674
	// (get) Token: 0x06000A81 RID: 2689 RVA: 0x0003EBE8 File Offset: 0x0003CDE8
	public int Week
	{
		get
		{
			if (this.IsPaused)
			{
				return this.pauseWeek;
			}
			return this.GetWeekFromTime(this.Time);
		}
	}

	// Token: 0x170002A3 RID: 675
	// (get) Token: 0x06000A82 RID: 2690 RVA: 0x0003EC05 File Offset: 0x0003CE05
	public int ClosestWeek
	{
		get
		{
			if (this.IsPaused)
			{
				return this.pauseClosestWeek;
			}
			return this.GetClosestWeekFromTime(this.Time);
		}
	}

	// Token: 0x170002A4 RID: 676
	// (get) Token: 0x06000A83 RID: 2691 RVA: 0x0003EC22 File Offset: 0x0003CE22
	public DayType DayType
	{
		get
		{
			return this.dayTypes[this.DayOfTheWeek];
		}
	}

	// Token: 0x170002A5 RID: 677
	// (get) Token: 0x06000A84 RID: 2692 RVA: 0x0003EC31 File Offset: 0x0003CE31
	// (set) Token: 0x06000A85 RID: 2693 RVA: 0x0003EC39 File Offset: 0x0003CE39
	public float Time
	{
		get
		{
			return this.time;
		}
		set
		{
			this.time = value;
		}
	}

	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x06000A86 RID: 2694 RVA: 0x0003EC42 File Offset: 0x0003CE42
	public float ZoomTime
	{
		get
		{
			return this.time - this.timeSkipped;
		}
	}

	// Token: 0x06000A87 RID: 2695 RVA: 0x0003EC51 File Offset: 0x0003CE51
	public int GetDayFromTime(float time)
	{
		return Mathf.FloorToInt(time / this.DayLength);
	}

	// Token: 0x06000A88 RID: 2696 RVA: 0x0003EC60 File Offset: 0x0003CE60
	public int GetClosestDayFromTime(float time)
	{
		return Mathf.RoundToInt(time / this.DayLength);
	}

	// Token: 0x06000A89 RID: 2697 RVA: 0x0003EC6F File Offset: 0x0003CE6F
	public int GetWeekFromTime(float time)
	{
		return this.GetDayFromTime(time) / 7 - this.weekOffset;
	}

	// Token: 0x06000A8A RID: 2698 RVA: 0x0003EC81 File Offset: 0x0003CE81
	public int GetClosestWeekFromTime(float time)
	{
		return this.GetClosestDayFromTime(time) / 7 - this.weekOffset;
	}

	// Token: 0x06000A8B RID: 2699 RVA: 0x0003EC94 File Offset: 0x0003CE94
	public void SkipToEndOfWeek()
	{
		int num = 5 - this.DayOfTheWeek;
		if (this.Hour < 18f)
		{
			num++;
		}
		num = (num + 7) % 7;
		float num2 = (float)num * this.DayLength;
		this.timeSkipped += num2;
		this.time += num2;
		this.weekOffset = this.Day / 7;
	}

	// Token: 0x06000A8C RID: 2700 RVA: 0x0003ECF8 File Offset: 0x0003CEF8
	public void DebugGoBackwardsTwoDays()
	{
		float num = 2f * this.DayLength;
		this.timeSkipped -= num;
		this.time -= num;
		this.weekOffset = this.Day / 7;
	}

	// Token: 0x06000A8D RID: 2701 RVA: 0x0003ED3C File Offset: 0x0003CF3C
	public float Tension(float scale = 1f)
	{
		float num = (float)Mathf.Min(this.Week, this.TENSION_MAX_WEEK) * this.TENSION_PER_WEEK;
		if ((this.DayType & DayType.WEEKDAY) != (DayType)0)
		{
			num += (float)this.DayOfTheWeek * this.TENSION_PER_WEEKDAY;
		}
		return 1f + num * scale;
	}

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x06000A8E RID: 2702 RVA: 0x0003ED88 File Offset: 0x0003CF88
	// (set) Token: 0x06000A8F RID: 2703 RVA: 0x0003ED90 File Offset: 0x0003CF90
	public bool IsPaused
	{
		get
		{
			return this.isPaused;
		}
		set
		{
			if (this.isPaused == value)
			{
				return;
			}
			this.pauseWeek = this.Week;
			this.pauseClosestWeek = this.ClosestWeek;
			this.isPaused = value;
		}
	}

	// Token: 0x040005EC RID: 1516
	private float startTime;

	// Token: 0x040005ED RID: 1517
	private float time;

	// Token: 0x040005EE RID: 1518
	private float timeSkipped;

	// Token: 0x040005EF RID: 1519
	private DayType[] dayTypes;

	// Token: 0x040005F0 RID: 1520
	private bool isPaused;

	// Token: 0x040005F1 RID: 1521
	private int pauseWeek;

	// Token: 0x040005F2 RID: 1522
	private int pauseClosestWeek;

	// Token: 0x040005F3 RID: 1523
	private int weekOffset;

	// Token: 0x040005F5 RID: 1525
	private bool hasScheduledStartAudioEvent;

	// Token: 0x040005F6 RID: 1526
	private int lastHourScheduled = -1;

	// Token: 0x040005F7 RID: 1527
	private float TENSION_PER_WEEK = 0.2f;

	// Token: 0x040005F8 RID: 1528
	private float TENSION_PER_WEEKDAY = 0.06f;

	// Token: 0x040005F9 RID: 1529
	private int TENSION_MAX_WEEK = 24;
}
