using System;

namespace System.Diagnostics
{
	// Token: 0x020001D9 RID: 473
	internal class TraceSourceInfo
	{
		// Token: 0x06000B42 RID: 2882 RVA: 0x000366D0 File Offset: 0x000348D0
		internal TraceSourceInfo(string name, SourceLevels levels, TraceImplSettings settings)
		{
			this.name = name;
			this.levels = levels;
			this.listeners = new TraceListenerCollection();
			this.listeners.Add(new DefaultTraceListener
			{
				IndentSize = settings.IndentSize
			});
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x0003670E File Offset: 0x0003490E
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x00036716 File Offset: 0x00034916
		public TraceListenerCollection Listeners
		{
			get
			{
				return this.listeners;
			}
		}

		// Token: 0x04000846 RID: 2118
		private string name;

		// Token: 0x04000847 RID: 2119
		private SourceLevels levels;

		// Token: 0x04000848 RID: 2120
		private TraceListenerCollection listeners;
	}
}
