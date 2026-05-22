using System;

namespace Mono
{
	// Token: 0x02000020 RID: 32
	internal class SystemDependencyProvider : ISystemDependencyProvider
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000056 RID: 86 RVA: 0x000027C5 File Offset: 0x000009C5
		public static SystemDependencyProvider Instance
		{
			get
			{
				SystemDependencyProvider.Initialize();
				return SystemDependencyProvider.instance;
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000027D4 File Offset: 0x000009D4
		internal static void Initialize()
		{
			object obj = SystemDependencyProvider.syncRoot;
			lock (obj)
			{
				if (SystemDependencyProvider.instance == null)
				{
					SystemDependencyProvider.instance = new SystemDependencyProvider();
				}
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002820 File Offset: 0x00000A20
		ISystemCertificateProvider ISystemDependencyProvider.CertificateProvider
		{
			get
			{
				return this.CertificateProvider;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002828 File Offset: 0x00000A28
		public SystemCertificateProvider CertificateProvider { get; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002830 File Offset: 0x00000A30
		public X509PalImpl X509Pal
		{
			get
			{
				return this.CertificateProvider.X509Pal;
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000283D File Offset: 0x00000A3D
		private SystemDependencyProvider()
		{
			this.CertificateProvider = new SystemCertificateProvider();
			DependencyInjector.Register(this);
		}

		// Token: 0x040000B0 RID: 176
		private static SystemDependencyProvider instance;

		// Token: 0x040000B1 RID: 177
		private static object syncRoot = new object();
	}
}
