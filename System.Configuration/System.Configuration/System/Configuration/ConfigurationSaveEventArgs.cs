using System;
using System.Runtime.CompilerServices;

namespace System.Configuration
{
	// Token: 0x0200001F RID: 31
	internal class ConfigurationSaveEventArgs : EventArgs
	{
		// Token: 0x17000051 RID: 81
		// (set) Token: 0x06000107 RID: 263 RVA: 0x000058F1 File Offset: 0x00003AF1
		private string StreamPath
		{
			[CompilerGenerated]
			set
			{
				this.<StreamPath>k__BackingField = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (set) Token: 0x06000108 RID: 264 RVA: 0x000058FA File Offset: 0x00003AFA
		private bool Start
		{
			[CompilerGenerated]
			set
			{
				this.<Start>k__BackingField = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00005903 File Offset: 0x00003B03
		private object Context
		{
			[CompilerGenerated]
			set
			{
				this.<Context>k__BackingField = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (set) Token: 0x0600010A RID: 266 RVA: 0x0000590C File Offset: 0x00003B0C
		private bool Failed
		{
			[CompilerGenerated]
			set
			{
				this.<Failed>k__BackingField = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00005915 File Offset: 0x00003B15
		private Exception Exception
		{
			[CompilerGenerated]
			set
			{
				this.<Exception>k__BackingField = value;
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000591E File Offset: 0x00003B1E
		public ConfigurationSaveEventArgs(string streamPath, bool start, Exception ex, object context)
		{
			this.StreamPath = streamPath;
			this.Start = start;
			this.Failed = ex != null;
			this.Exception = ex;
			this.Context = context;
		}
	}
}
