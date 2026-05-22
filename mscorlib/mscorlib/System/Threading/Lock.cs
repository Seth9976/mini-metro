using System;

namespace System.Threading
{
	// Token: 0x02000234 RID: 564
	public class Lock
	{
		// Token: 0x0600146E RID: 5230 RVA: 0x000526FC File Offset: 0x000508FC
		public void Acquire()
		{
			Monitor.Enter(this._lock);
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x00052709 File Offset: 0x00050909
		public void Release()
		{
			Monitor.Exit(this._lock);
		}

		// Token: 0x04000A8F RID: 2703
		private object _lock = new object();
	}
}
