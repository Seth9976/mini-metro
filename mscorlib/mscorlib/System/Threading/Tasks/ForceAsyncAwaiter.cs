using System;
using System.Runtime.CompilerServices;

namespace System.Threading.Tasks
{
	// Token: 0x02000292 RID: 658
	internal readonly struct ForceAsyncAwaiter : ICriticalNotifyCompletion
	{
		// Token: 0x060017A6 RID: 6054 RVA: 0x0005A865 File Offset: 0x00058A65
		internal ForceAsyncAwaiter(Task task)
		{
			this._task = task;
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x0005A86E File Offset: 0x00058A6E
		public ForceAsyncAwaiter GetAwaiter()
		{
			return this;
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x060017A8 RID: 6056 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool IsCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x0005A878 File Offset: 0x00058A78
		public void GetResult()
		{
			this._task.GetAwaiter().GetResult();
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x0005A898 File Offset: 0x00058A98
		public void UnsafeOnCompleted(Action action)
		{
			this._task.ConfigureAwait(false).GetAwaiter().UnsafeOnCompleted(action);
		}

		// Token: 0x04000BB8 RID: 3000
		private readonly Task _task;
	}
}
