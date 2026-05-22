using System;

namespace System.Threading.Tasks
{
	// Token: 0x020002A3 RID: 675
	internal sealed class CompletionActionInvoker : IThreadPoolWorkItem
	{
		// Token: 0x0600187A RID: 6266 RVA: 0x0005D465 File Offset: 0x0005B665
		internal CompletionActionInvoker(ITaskCompletionAction action, Task completingTask)
		{
			this.m_action = action;
			this.m_completingTask = completingTask;
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x0005D47B File Offset: 0x0005B67B
		void IThreadPoolWorkItem.ExecuteWorkItem()
		{
			this.m_action.Invoke(this.m_completingTask);
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void MarkAborted(ThreadAbortException e)
		{
		}

		// Token: 0x04000C10 RID: 3088
		private readonly ITaskCompletionAction m_action;

		// Token: 0x04000C11 RID: 3089
		private readonly Task m_completingTask;
	}
}
