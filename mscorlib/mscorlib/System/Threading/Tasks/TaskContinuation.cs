using System;

namespace System.Threading.Tasks
{
	// Token: 0x020002B0 RID: 688
	internal abstract class TaskContinuation
	{
		// Token: 0x06001893 RID: 6291
		internal abstract void Run(Task completedTask, bool bCanInlineContinuationTask);

		// Token: 0x06001894 RID: 6292 RVA: 0x0005D938 File Offset: 0x0005BB38
		protected static void InlineIfPossibleOrElseQueue(Task task, bool needsProtection)
		{
			if (needsProtection)
			{
				if (!task.MarkStarted())
				{
					return;
				}
			}
			else
			{
				task.m_stateFlags |= 65536;
			}
			try
			{
				if (!task.m_taskScheduler.TryRunInline(task, false))
				{
					task.m_taskScheduler.QueueTask(task);
				}
			}
			catch (Exception ex)
			{
				TaskSchedulerException ex2 = new TaskSchedulerException(ex);
				task.AddException(ex2);
				task.Finish(false);
			}
		}
	}
}
