using System;

namespace System.Threading
{
	// Token: 0x0200024E RID: 590
	internal class ThreadHelper
	{
		// Token: 0x06001554 RID: 5460 RVA: 0x00055519 File Offset: 0x00053719
		internal ThreadHelper(Delegate start)
		{
			this._start = start;
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x00055528 File Offset: 0x00053728
		internal void SetExecutionContextHelper(ExecutionContext ec)
		{
			this._executionContext = ec;
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x00055534 File Offset: 0x00053734
		private static void ThreadStart_Context(object state)
		{
			ThreadHelper threadHelper = (ThreadHelper)state;
			if (threadHelper._start is ThreadStart)
			{
				((ThreadStart)threadHelper._start)();
				return;
			}
			((ParameterizedThreadStart)threadHelper._start)(threadHelper._startArg);
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x0005557C File Offset: 0x0005377C
		internal void ThreadStart(object obj)
		{
			this._startArg = obj;
			if (this._executionContext != null)
			{
				ExecutionContext.Run(this._executionContext, ThreadHelper._ccb, this);
				return;
			}
			((ParameterizedThreadStart)this._start)(obj);
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x000555B0 File Offset: 0x000537B0
		internal void ThreadStart()
		{
			if (this._executionContext != null)
			{
				ExecutionContext.Run(this._executionContext, ThreadHelper._ccb, this);
				return;
			}
			((ThreadStart)this._start)();
		}

		// Token: 0x04000AE8 RID: 2792
		private Delegate _start;

		// Token: 0x04000AE9 RID: 2793
		private object _startArg;

		// Token: 0x04000AEA RID: 2794
		private ExecutionContext _executionContext;

		// Token: 0x04000AEB RID: 2795
		internal static ContextCallback _ccb = new ContextCallback(ThreadHelper.ThreadStart_Context);
	}
}
