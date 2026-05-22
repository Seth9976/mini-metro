using System;

namespace Internal.Runtime.Augments
{
	// Token: 0x02000093 RID: 147
	internal abstract class TaskTraceCallbacks
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060002CB RID: 715
		public abstract bool Enabled { get; }

		// Token: 0x060002CC RID: 716
		public abstract void TaskWaitBegin_Asynchronous(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID);

		// Token: 0x060002CD RID: 717
		public abstract void TaskWaitBegin_Synchronous(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID);

		// Token: 0x060002CE RID: 718
		public abstract void TaskWaitEnd(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID);

		// Token: 0x060002CF RID: 719
		public abstract void TaskScheduled(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID, int CreatingTaskID, int TaskCreationOptions);
	}
}
