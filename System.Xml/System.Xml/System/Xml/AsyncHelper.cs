using System;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000007 RID: 7
	internal static class AsyncHelper
	{
		// Token: 0x04000007 RID: 7
		public static readonly Task DoneTask = Task.FromResult<bool>(true);

		// Token: 0x04000008 RID: 8
		public static readonly Task<bool> DoneTaskTrue = Task.FromResult<bool>(true);

		// Token: 0x04000009 RID: 9
		public static readonly Task<bool> DoneTaskFalse = Task.FromResult<bool>(false);

		// Token: 0x0400000A RID: 10
		public static readonly Task<int> DoneTaskZero = Task.FromResult<int>(0);
	}
}
