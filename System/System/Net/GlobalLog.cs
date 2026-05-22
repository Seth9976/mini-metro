using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.ConstrainedExecution;

namespace System.Net
{
	// Token: 0x020004B4 RID: 1204
	internal static class GlobalLog
	{
		// Token: 0x06001F09 RID: 7945 RVA: 0x0007C265 File Offset: 0x0007A465
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		private static BaseLoggingObject LoggingInitialize()
		{
			return new BaseLoggingObject();
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06001F0A RID: 7946 RVA: 0x0000297A File Offset: 0x00000B7A
		internal static ThreadKinds CurrentThreadKind
		{
			get
			{
				return ThreadKinds.Unknown;
			}
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x0000306C File Offset: 0x0000126C
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		[Conditional("DEBUG")]
		internal static void SetThreadSource(ThreadKinds source)
		{
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("DEBUG")]
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		internal static void ThreadContract(ThreadKinds kind, string errorMsg)
		{
		}

		// Token: 0x06001F0D RID: 7949 RVA: 0x0007C26C File Offset: 0x0007A46C
		[Conditional("DEBUG")]
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		internal static void ThreadContract(ThreadKinds kind, ThreadKinds allowedSources, string errorMsg)
		{
			if ((kind & ThreadKinds.SourceMask) != ThreadKinds.Unknown || (allowedSources & ThreadKinds.SourceMask) != allowedSources)
			{
				throw new InternalException();
			}
			ThreadKinds currentThreadKind = GlobalLog.CurrentThreadKind;
		}

		// Token: 0x06001F0E RID: 7950 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void AddToArray(string msg)
		{
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void Ignore(object msg)
		{
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		public static void Print(string msg)
		{
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void PrintHex(string msg, object value)
		{
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void Enter(string func)
		{
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void Enter(string func, string parms)
		{
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x0007C290 File Offset: 0x0007A490
		[Conditional("_FORCE_ASSERTS")]
		[Conditional("DEBUG")]
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		public static void Assert(bool condition, string messageFormat, params object[] data)
		{
			if (!condition)
			{
				string text = string.Format(CultureInfo.InvariantCulture, messageFormat, data);
				int num = text.IndexOf('|');
				if (num != -1)
				{
					int length = text.Length;
				}
			}
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("DEBUG")]
		[Conditional("_FORCE_ASSERTS")]
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		public static void Assert(string message)
		{
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x0007C2C4 File Offset: 0x0007A4C4
		[Conditional("DEBUG")]
		[ReliabilityContract(Consistency.MayCorruptAppDomain, Cer.None)]
		[Conditional("_FORCE_ASSERTS")]
		public static void Assert(string message, string detailMessage)
		{
			try
			{
				GlobalLog.Logobject.DumpArray(false);
			}
			finally
			{
				Debugger.Break();
			}
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void LeaveException(string func, Exception exception)
		{
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void Leave(string func)
		{
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void Leave(string func, string result)
		{
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void Leave(string func, int returnval)
		{
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void Leave(string func, bool returnval)
		{
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void DumpArray()
		{
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void Dump(byte[] buffer)
		{
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void Dump(byte[] buffer, int length)
		{
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void Dump(byte[] buffer, int offset, int length)
		{
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("TRAVE")]
		public static void Dump(IntPtr buffer, int offset, int length)
		{
		}

		// Token: 0x040013E2 RID: 5090
		private static BaseLoggingObject Logobject = GlobalLog.LoggingInitialize();
	}
}
