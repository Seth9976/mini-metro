using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting
{
	// Token: 0x0200041B RID: 1051
	[Serializable]
	internal class EnvoyInfo : IEnvoyInfo
	{
		// Token: 0x0600234D RID: 9037 RVA: 0x0008EF7D File Offset: 0x0008D17D
		public EnvoyInfo(IMessageSink sinks)
		{
			this.envoySinks = sinks;
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x0600234E RID: 9038 RVA: 0x0008EF8C File Offset: 0x0008D18C
		public IMessageSink EnvoySinks
		{
			get
			{
				return this.envoySinks;
			}
		}

		// Token: 0x040011D6 RID: 4566
		private IMessageSink envoySinks;
	}
}
