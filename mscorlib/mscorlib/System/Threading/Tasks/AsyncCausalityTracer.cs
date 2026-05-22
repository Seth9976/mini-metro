using System;
using System.Runtime.CompilerServices;

namespace System.Threading.Tasks
{
	// Token: 0x020002C3 RID: 707
	[FriendAccessAllowed]
	internal static class AsyncCausalityTracer
	{
		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060018E6 RID: 6374 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		[FriendAccessAllowed]
		internal static bool LoggingOn
		{
			[FriendAccessAllowed]
			get
			{
				return false;
			}
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x00002BF5 File Offset: 0x00000DF5
		[FriendAccessAllowed]
		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static void TraceOperationCreation(CausalityTraceLevel traceLevel, int taskId, string operationName, ulong relatedContext)
		{
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x00002BF5 File Offset: 0x00000DF5
		[FriendAccessAllowed]
		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static void TraceOperationCompletion(CausalityTraceLevel traceLevel, int taskId, AsyncCausalityStatus status)
		{
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x00002BF5 File Offset: 0x00000DF5
		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static void TraceSynchronousWorkStart(CausalityTraceLevel traceLevel, int taskId, CausalitySynchronousWork work)
		{
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x00002BF5 File Offset: 0x00000DF5
		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static void TraceSynchronousWorkCompletion(CausalityTraceLevel traceLevel, CausalitySynchronousWork work)
		{
		}
	}
}
