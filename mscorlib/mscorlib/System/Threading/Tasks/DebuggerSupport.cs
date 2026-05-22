using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Internal.Runtime.Augments;

namespace System.Threading.Tasks
{
	// Token: 0x02000295 RID: 661
	internal static class DebuggerSupport
	{
		// Token: 0x1700027B RID: 635
		// (get) Token: 0x060017B9 RID: 6073 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public static bool LoggingOn
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public static void TraceOperationCreation(CausalityTraceLevel traceLevel, Task task, string operationName, ulong relatedContext)
		{
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public static void TraceOperationCompletion(CausalityTraceLevel traceLevel, Task task, AsyncStatus status)
		{
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public static void TraceOperationRelation(CausalityTraceLevel traceLevel, Task task, CausalityRelation relation)
		{
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public static void TraceSynchronousWorkStart(CausalityTraceLevel traceLevel, Task task, CausalitySynchronousWork work)
		{
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public static void TraceSynchronousWorkCompletion(CausalityTraceLevel traceLevel, CausalitySynchronousWork work)
		{
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x0005A9CF File Offset: 0x00058BCF
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddToActiveTasks(Task task)
		{
			if (Task.s_asyncDebuggingEnabled)
			{
				DebuggerSupport.AddToActiveTasksNonInlined(task);
			}
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x0005A9E0 File Offset: 0x00058BE0
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void AddToActiveTasksNonInlined(Task task)
		{
			int id = task.Id;
			object obj = DebuggerSupport.s_activeTasksLock;
			lock (obj)
			{
				DebuggerSupport.s_activeTasks[id] = task;
			}
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x0005AA2C File Offset: 0x00058C2C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RemoveFromActiveTasks(Task task)
		{
			if (Task.s_asyncDebuggingEnabled)
			{
				DebuggerSupport.RemoveFromActiveTasksNonInlined(task);
			}
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x0005AA3C File Offset: 0x00058C3C
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void RemoveFromActiveTasksNonInlined(Task task)
		{
			int id = task.Id;
			object obj = DebuggerSupport.s_activeTasksLock;
			lock (obj)
			{
				DebuggerSupport.s_activeTasks.Remove(id);
			}
		}

		// Token: 0x04000BBF RID: 3007
		private static readonly LowLevelDictionary<int, Task> s_activeTasks = new LowLevelDictionary<int, Task>();

		// Token: 0x04000BC0 RID: 3008
		private static readonly object s_activeTasksLock = new object();
	}
}
