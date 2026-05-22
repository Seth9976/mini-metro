using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000291 RID: 657
	internal static class TaskAwaiters
	{
		// Token: 0x060017A5 RID: 6053 RVA: 0x0005A85D File Offset: 0x00058A5D
		public static ForceAsyncAwaiter ForceAsync(this Task task)
		{
			return new ForceAsyncAwaiter(task);
		}
	}
}
