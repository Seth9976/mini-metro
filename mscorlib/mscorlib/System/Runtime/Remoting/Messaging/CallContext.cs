using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Provides a set of properties that are carried with the execution code path. This class cannot be inherited.</summary>
	// Token: 0x02000479 RID: 1145
	[ComVisible(true)]
	[Serializable]
	public sealed class CallContext
	{
		// Token: 0x06002554 RID: 9556 RVA: 0x00003C4D File Offset: 0x00001E4D
		private CallContext()
		{
		}

		// Token: 0x06002555 RID: 9557 RVA: 0x0000823E File Offset: 0x0000643E
		internal static object SetCurrentCallContext(LogicalCallContext ctx)
		{
			return null;
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x000962D8 File Offset: 0x000944D8
		internal static LogicalCallContext SetLogicalCallContext(LogicalCallContext callCtx)
		{
			ExecutionContext mutableExecutionContext = Thread.CurrentThread.GetMutableExecutionContext();
			LogicalCallContext logicalCallContext = mutableExecutionContext.LogicalCallContext;
			mutableExecutionContext.LogicalCallContext = callCtx;
			return logicalCallContext;
		}
	}
}
