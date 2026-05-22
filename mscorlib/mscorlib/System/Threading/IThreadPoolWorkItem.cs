using System;

namespace System.Threading
{
	// Token: 0x02000253 RID: 595
	internal interface IThreadPoolWorkItem
	{
		// Token: 0x060015F3 RID: 5619
		void ExecuteWorkItem();

		// Token: 0x060015F4 RID: 5620
		void MarkAborted(ThreadAbortException tae);
	}
}
