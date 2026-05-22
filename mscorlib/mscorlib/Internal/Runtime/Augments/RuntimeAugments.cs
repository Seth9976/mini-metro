using System;
using System.Runtime.ExceptionServices;

namespace Internal.Runtime.Augments
{
	// Token: 0x02000094 RID: 148
	internal class RuntimeAugments
	{
		// Token: 0x060002D0 RID: 720 RVA: 0x0001128F File Offset: 0x0000F48F
		public static void ReportUnhandledException(Exception exception)
		{
			ExceptionDispatchInfo.Capture(exception).Throw();
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0001129C File Offset: 0x0000F49C
		internal static ReflectionExecutionDomainCallbacks Callbacks
		{
			get
			{
				return RuntimeAugments.s_reflectionExecutionDomainCallbacks;
			}
		}

		// Token: 0x04000262 RID: 610
		private static ReflectionExecutionDomainCallbacks s_reflectionExecutionDomainCallbacks = new ReflectionExecutionDomainCallbacks();
	}
}
