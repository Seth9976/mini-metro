using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000270 RID: 624
	internal abstract class ScheduledItem
	{
		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x0003ED82 File Offset: 0x0003CF82
		// (set) Token: 0x06000FC2 RID: 4034 RVA: 0x0003ED8A File Offset: 0x0003CF8A
		public long startMs { get; set; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x0003ED93 File Offset: 0x0003CF93
		// (set) Token: 0x06000FC4 RID: 4036 RVA: 0x0003ED9B File Offset: 0x0003CF9B
		public long delayMs { get; set; }

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x0003EDA4 File Offset: 0x0003CFA4
		// (set) Token: 0x06000FC6 RID: 4038 RVA: 0x0003EDAC File Offset: 0x0003CFAC
		public long intervalMs { get; set; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x0003EDB5 File Offset: 0x0003CFB5
		public long endTimeMs { get; }

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0003EDBD File Offset: 0x0003CFBD
		public ScheduledItem()
		{
			this.ResetStartTime();
			this.timerUpdateStopCondition = ScheduledItem.OnceCondition;
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0003EDD9 File Offset: 0x0003CFD9
		protected void ResetStartTime()
		{
			this.startMs = Panel.TimeSinceStartupMs();
		}

		// Token: 0x06000FCA RID: 4042
		public abstract void PerformTimerUpdate(TimerState state);

		// Token: 0x06000FCB RID: 4043 RVA: 0x00002F4A File Offset: 0x0000114A
		internal virtual void OnItemUnscheduled()
		{
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0003EDE8 File Offset: 0x0003CFE8
		public virtual bool ShouldUnschedule()
		{
			bool flag = this.timerUpdateStopCondition != null;
			return flag && this.timerUpdateStopCondition();
		}

		// Token: 0x0400084C RID: 2124
		public Func<bool> timerUpdateStopCondition;

		// Token: 0x0400084D RID: 2125
		public static readonly Func<bool> OnceCondition = () => true;

		// Token: 0x0400084E RID: 2126
		public static readonly Func<bool> ForeverCondition = () => false;
	}
}
