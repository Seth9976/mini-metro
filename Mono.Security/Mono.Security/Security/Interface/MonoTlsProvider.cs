using System;
using System.Security.Authentication;

namespace Mono.Security.Interface
{
	// Token: 0x02000055 RID: 85
	public abstract class MonoTlsProvider
	{
		// Token: 0x06000225 RID: 549 RVA: 0x0000293D File Offset: 0x00000B3D
		internal MonoTlsProvider()
		{
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000226 RID: 550
		public abstract Guid ID { get; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000227 RID: 551
		public abstract string Name { get; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000228 RID: 552
		public abstract bool SupportsSslStream { get; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000229 RID: 553
		public abstract bool SupportsConnectionInfo { get; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600022A RID: 554
		public abstract bool SupportsMonoExtensions { get; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600022B RID: 555
		public abstract SslProtocols SupportedProtocols { get; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600022C RID: 556
		internal abstract bool SupportsCleanShutdown { get; }
	}
}
