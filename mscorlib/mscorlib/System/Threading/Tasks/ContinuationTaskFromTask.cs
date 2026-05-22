using System;

namespace System.Threading.Tasks
{
	// Token: 0x020002AD RID: 685
	internal sealed class ContinuationTaskFromTask : Task
	{
		// Token: 0x0600188D RID: 6285 RVA: 0x0005D788 File Offset: 0x0005B988
		public ContinuationTaskFromTask(Task antecedent, Delegate action, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions)
			: base(action, state, Task.InternalCurrentIfAttached(creationOptions), default(CancellationToken), creationOptions, internalOptions, null)
		{
			this.m_antecedent = antecedent;
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x0005D7BC File Offset: 0x0005B9BC
		internal override void InnerInvoke()
		{
			Task antecedent = this.m_antecedent;
			this.m_antecedent = null;
			antecedent.NotifyDebuggerOfWaitCompletionIfNecessary();
			Action<Task> action = this.m_action as Action<Task>;
			if (action != null)
			{
				action(antecedent);
				return;
			}
			Action<Task, object> action2 = this.m_action as Action<Task, object>;
			if (action2 != null)
			{
				action2(antecedent, this.m_stateObject);
				return;
			}
		}

		// Token: 0x04000C38 RID: 3128
		private Task m_antecedent;
	}
}
