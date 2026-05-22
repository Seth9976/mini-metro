using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200026E RID: 622
	public struct TimerState : IEquatable<TimerState>
	{
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x0003EC71 File Offset: 0x0003CE71
		// (set) Token: 0x06000FB7 RID: 4023 RVA: 0x0003EC79 File Offset: 0x0003CE79
		public long start { readonly get; set; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x0003EC82 File Offset: 0x0003CE82
		// (set) Token: 0x06000FB9 RID: 4025 RVA: 0x0003EC8A File Offset: 0x0003CE8A
		public long now { readonly get; set; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x0003EC94 File Offset: 0x0003CE94
		public long deltaTime
		{
			get
			{
				return this.now - this.start;
			}
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x0003ECB4 File Offset: 0x0003CEB4
		public override bool Equals(object obj)
		{
			return obj is TimerState && this.Equals((TimerState)obj);
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x0003ECE0 File Offset: 0x0003CEE0
		public bool Equals(TimerState other)
		{
			return this.start == other.start && this.now == other.now && this.deltaTime == other.deltaTime;
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x0003ED24 File Offset: 0x0003CF24
		public override int GetHashCode()
		{
			int num = 540054806;
			num = num * -1521134295 + this.start.GetHashCode();
			num = num * -1521134295 + this.now.GetHashCode();
			return num * -1521134295 + this.deltaTime.GetHashCode();
		}
	}
}
