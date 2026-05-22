using System;

namespace System.Diagnostics
{
	// Token: 0x020001D8 RID: 472
	internal class TraceImplSettings
	{
		// Token: 0x06000B41 RID: 2881 RVA: 0x00036699 File Offset: 0x00034899
		public TraceImplSettings()
		{
			this.Listeners.Add(new DefaultTraceListener
			{
				IndentSize = this.IndentSize
			});
		}

		// Token: 0x04000843 RID: 2115
		public bool AutoFlush;

		// Token: 0x04000844 RID: 2116
		public int IndentSize = 4;

		// Token: 0x04000845 RID: 2117
		public TraceListenerCollection Listeners = new TraceListenerCollection();
	}
}
