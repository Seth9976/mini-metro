using System;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

namespace Mono.Net.Security
{
	// Token: 0x02000084 RID: 132
	internal sealed class MonoSslClientAuthenticationOptions : MonoSslAuthenticationOptions
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x000076B8 File Offset: 0x000058B8
		public SslClientAuthenticationOptions Options { get; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000297A File Offset: 0x00000B7A
		public override bool ServerMode
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x000076C0 File Offset: 0x000058C0
		public MonoSslClientAuthenticationOptions()
		{
			this.Options = new SslClientAuthenticationOptions();
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x000076D3 File Offset: 0x000058D3
		public override bool AllowRenegotiation
		{
			get
			{
				return this.Options.AllowRenegotiation;
			}
		}

		// Token: 0x1700005D RID: 93
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x000076E0 File Offset: 0x000058E0
		public override X509RevocationMode CertificateRevocationCheckMode
		{
			set
			{
				this.Options.CertificateRevocationCheckMode = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x000076EE File Offset: 0x000058EE
		public override EncryptionPolicy EncryptionPolicy
		{
			set
			{
				this.Options.EncryptionPolicy = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x000076FC File Offset: 0x000058FC
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00007709 File Offset: 0x00005909
		public override SslProtocols EnabledSslProtocols
		{
			get
			{
				return this.Options.EnabledSslProtocols;
			}
			set
			{
				this.Options.EnabledSslProtocols = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00007717 File Offset: 0x00005917
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00007724 File Offset: 0x00005924
		public override string TargetHost
		{
			get
			{
				return this.Options.TargetHost;
			}
			set
			{
				this.Options.TargetHost = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001DC RID: 476 RVA: 0x000031FE File Offset: 0x000013FE
		// (set) Token: 0x060001DD RID: 477 RVA: 0x000031FE File Offset: 0x000013FE
		public override bool ClientCertificateRequired
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00007732 File Offset: 0x00005932
		// (set) Token: 0x060001DF RID: 479 RVA: 0x0000773F File Offset: 0x0000593F
		public override X509CertificateCollection ClientCertificates
		{
			get
			{
				return this.Options.ClientCertificates;
			}
			set
			{
				this.Options.ClientCertificates = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x000031FE File Offset: 0x000013FE
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x000031FE File Offset: 0x000013FE
		public override X509Certificate ServerCertificate
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}
	}
}
