using System;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

namespace Mono.Net.Security
{
	// Token: 0x02000083 RID: 131
	internal abstract class MonoSslAuthenticationOptions
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001C2 RID: 450
		public abstract bool ServerMode { get; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001C3 RID: 451
		public abstract bool AllowRenegotiation { get; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001C4 RID: 452
		// (set) Token: 0x060001C5 RID: 453
		public abstract SslProtocols EnabledSslProtocols { get; set; }

		// Token: 0x17000053 RID: 83
		// (set) Token: 0x060001C6 RID: 454
		public abstract EncryptionPolicy EncryptionPolicy { set; }

		// Token: 0x17000054 RID: 84
		// (set) Token: 0x060001C7 RID: 455
		public abstract X509RevocationMode CertificateRevocationCheckMode { set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001C8 RID: 456
		// (set) Token: 0x060001C9 RID: 457
		public abstract string TargetHost { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001CA RID: 458
		// (set) Token: 0x060001CB RID: 459
		public abstract X509Certificate ServerCertificate { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001CC RID: 460
		// (set) Token: 0x060001CD RID: 461
		public abstract X509CertificateCollection ClientCertificates { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001CE RID: 462
		// (set) Token: 0x060001CF RID: 463
		public abstract bool ClientCertificateRequired { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x000076B0 File Offset: 0x000058B0
		internal ServerCertSelectionCallback ServerCertSelectionDelegate { get; }
	}
}
