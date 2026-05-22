using System;
using System.Diagnostics;

namespace System.Net
{
	// Token: 0x020004EA RID: 1258
	internal static class Logging
	{
		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x060020B3 RID: 8371 RVA: 0x0000297A File Offset: 0x00000B7A
		internal static bool On
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x00002882 File Offset: 0x00000A82
		internal static TraceSource Web
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x060020B5 RID: 8373 RVA: 0x00002882 File Offset: 0x00000A82
		internal static TraceSource HttpListener
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x060020B6 RID: 8374 RVA: 0x00002882 File Offset: 0x00000A82
		internal static TraceSource Sockets
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRACE")]
		internal static void Enter(TraceSource traceSource, object obj, string method, object paramObject)
		{
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRACE")]
		internal static void Enter(TraceSource traceSource, string msg)
		{
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRACE")]
		internal static void Enter(TraceSource traceSource, string msg, string parameters)
		{
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRACE")]
		internal static void Exception(TraceSource traceSource, object obj, string method, Exception e)
		{
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRACE")]
		internal static void Exit(TraceSource traceSource, object obj, string method, object retObject)
		{
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRACE")]
		internal static void Exit(TraceSource traceSource, string msg)
		{
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRACE")]
		internal static void Exit(TraceSource traceSource, string msg, string parameters)
		{
		}

		// Token: 0x060020BE RID: 8382 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRACE")]
		internal static void PrintInfo(TraceSource traceSource, object obj, string method, string msg)
		{
		}

		// Token: 0x060020BF RID: 8383 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRACE")]
		internal static void PrintInfo(TraceSource traceSource, object obj, string msg)
		{
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRACE")]
		internal static void PrintInfo(TraceSource traceSource, string msg)
		{
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRACE")]
		internal static void PrintWarning(TraceSource traceSource, object obj, string method, string msg)
		{
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRACE")]
		internal static void PrintWarning(TraceSource traceSource, string msg)
		{
		}

		// Token: 0x060020C3 RID: 8387 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRACE")]
		internal static void PrintError(TraceSource traceSource, string msg)
		{
		}
	}
}
