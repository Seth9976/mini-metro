using System;

namespace System.Timers
{
	/// <summary>Provides data for the <see cref="E:System.Timers.Timer.Elapsed" /> event.</summary>
	// Token: 0x02000125 RID: 293
	public class ElapsedEventArgs : EventArgs
	{
		// Token: 0x060005A0 RID: 1440 RVA: 0x0001D03C File Offset: 0x0001B23C
		internal ElapsedEventArgs(DateTime time)
		{
			this.time = time;
		}

		// Token: 0x0400052E RID: 1326
		private DateTime time;
	}
}
