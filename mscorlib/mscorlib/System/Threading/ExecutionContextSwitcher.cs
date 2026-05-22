using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.ExceptionServices;

namespace System.Threading
{
	// Token: 0x02000243 RID: 579
	internal struct ExecutionContextSwitcher
	{
		// Token: 0x060014DD RID: 5341 RVA: 0x000544D8 File Offset: 0x000526D8
		[HandleProcessCorruptedStateExceptions]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		internal bool UndoNoThrow()
		{
			try
			{
				this.Undo();
			}
			catch
			{
				return false;
			}
			return true;
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x00054508 File Offset: 0x00052708
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		internal void Undo()
		{
			if (this.thread == null)
			{
				return;
			}
			Thread thread = this.thread;
			ExecutionContext.Reader executionContextReader = thread.GetExecutionContextReader();
			thread.SetExecutionContext(this.outerEC, this.outerECBelongsToScope);
			this.thread = null;
			ExecutionContext.OnAsyncLocalContextChanged(executionContextReader.DangerousGetRawExecutionContext(), this.outerEC.DangerousGetRawExecutionContext());
		}

		// Token: 0x04000AC5 RID: 2757
		internal ExecutionContext.Reader outerEC;

		// Token: 0x04000AC6 RID: 2758
		internal bool outerECBelongsToScope;

		// Token: 0x04000AC7 RID: 2759
		internal object hecsw;

		// Token: 0x04000AC8 RID: 2760
		internal Thread thread;
	}
}
