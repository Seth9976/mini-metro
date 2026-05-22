using System;

namespace System.Diagnostics
{
	// Token: 0x020001AA RID: 426
	internal static class TraceInternal
	{
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x000316E0 File Offset: 0x0002F8E0
		public static TraceListenerCollection Listeners
		{
			get
			{
				TraceInternal.InitializeSettings();
				if (TraceInternal.listeners == null)
				{
					object obj = TraceInternal.critSec;
					lock (obj)
					{
						if (TraceInternal.listeners == null)
						{
							SystemDiagnosticsSection systemDiagnosticsSection = DiagnosticsConfiguration.SystemDiagnosticsSection;
							if (systemDiagnosticsSection != null)
							{
								TraceInternal.listeners = systemDiagnosticsSection.Trace.Listeners.GetRuntimeObject();
							}
							else
							{
								TraceInternal.listeners = new TraceListenerCollection();
								TraceListener traceListener = new DefaultTraceListener();
								traceListener.IndentLevel = TraceInternal.indentLevel;
								traceListener.IndentSize = TraceInternal.indentSize;
								TraceInternal.listeners.Add(traceListener);
							}
						}
					}
				}
				return TraceInternal.listeners;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x00031794 File Offset: 0x0002F994
		public static int IndentLevel
		{
			get
			{
				return TraceInternal.indentLevel;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x0003179B File Offset: 0x0002F99B
		public static int IndentSize
		{
			get
			{
				TraceInternal.InitializeSettings();
				return TraceInternal.indentSize;
			}
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x000317AC File Offset: 0x0002F9AC
		private static void SetIndentSize(int value)
		{
			object obj = TraceInternal.critSec;
			lock (obj)
			{
				if (value < 0)
				{
					value = 0;
				}
				TraceInternal.indentSize = value;
				if (TraceInternal.listeners != null)
				{
					foreach (object obj2 in TraceInternal.Listeners)
					{
						((TraceListener)obj2).IndentSize = TraceInternal.indentSize;
					}
				}
			}
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00031848 File Offset: 0x0002FA48
		private static void InitializeSettings()
		{
			if (!TraceInternal.settingsInitialized || (TraceInternal.defaultInitialized && DiagnosticsConfiguration.IsInitialized()))
			{
				object obj = TraceInternal.critSec;
				lock (obj)
				{
					if (!TraceInternal.settingsInitialized || (TraceInternal.defaultInitialized && DiagnosticsConfiguration.IsInitialized()))
					{
						TraceInternal.defaultInitialized = DiagnosticsConfiguration.IsInitializing();
						TraceInternal.SetIndentSize(DiagnosticsConfiguration.IndentSize);
						TraceInternal.autoFlush = DiagnosticsConfiguration.AutoFlush;
						TraceInternal.useGlobalLock = DiagnosticsConfiguration.UseGlobalLock;
						TraceInternal.settingsInitialized = true;
					}
				}
			}
		}

		// Token: 0x04000759 RID: 1881
		private static volatile string appName = null;

		// Token: 0x0400075A RID: 1882
		private static volatile TraceListenerCollection listeners;

		// Token: 0x0400075B RID: 1883
		private static volatile bool autoFlush;

		// Token: 0x0400075C RID: 1884
		private static volatile bool useGlobalLock;

		// Token: 0x0400075D RID: 1885
		[ThreadStatic]
		private static int indentLevel;

		// Token: 0x0400075E RID: 1886
		private static volatile int indentSize;

		// Token: 0x0400075F RID: 1887
		private static volatile bool settingsInitialized;

		// Token: 0x04000760 RID: 1888
		private static volatile bool defaultInitialized;

		// Token: 0x04000761 RID: 1889
		internal static readonly object critSec = new object();
	}
}
