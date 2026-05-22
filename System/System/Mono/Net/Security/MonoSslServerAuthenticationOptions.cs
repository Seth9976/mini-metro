using System;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

namespace Mono.Net.Security
{
	// Token: 0x02000085 RID: 133
	internal sealed class MonoSslServerAuthenticationOptions : MonoSslAuthenticationOptions
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x0000774D File Offset: 0x0000594D
		public SslServerAuthenticationOptions Options { get; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00003C98 File Offset: 0x00001E98
		public override bool ServerMode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00007755 File Offset: 0x00005955
		public MonoSslServerAuthenticationOptions()
		{
			this.Options = new SslServerAuthenticationOptions();
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x00007768 File Offset: 0x00005968
		public override bool AllowRenegotiation
		{
			get
			{
				return this.Options.AllowRenegotiation;
			}
		}

		// Token: 0x17000067 RID: 103
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x00007775 File Offset: 0x00005975
		public override X509RevocationMode CertificateRevocationCheckMode
		{
			set
			{
				this.Options.CertificateRevocationCheckMode = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x00007783 File Offset: 0x00005983
		public override EncryptionPolicy EncryptionPolicy
		{
			set
			{
				this.Options.EncryptionPolicy = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00007791 File Offset: 0x00005991
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x0000779E File Offset: 0x0000599E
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

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001EA RID: 490 RVA: 0x000077AC File Offset: 0x000059AC
		// (set) Token: 0x060001EB RID: 491 RVA: 0x000077B9 File Offset: 0x000059B9
		public override bool ClientCertificateRequired
		{
			get
			{
				return this.Options.ClientCertificateRequired;
			}
			set
			{
				this.Options.ClientCertificateRequired = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001EC RID: 492 RVA: 0x000031FE File Offset: 0x000013FE
		// (set) Token: 0x060001ED RID: 493 RVA: 0x000031FE File Offset: 0x000013FE
		public override string TargetHost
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

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001EE RID: 494 RVA: 0x000077C7 File Offset: 0x000059C7
		// (set) Token: 0x060001EF RID: 495 RVA: 0x000077D4 File Offset: 0x000059D4
		public override X509Certificate ServerCertificate
		{
			get
			{
				return this.Options.ServerCertificate;
			}
			set
			{
				this.Options.ServerCertificate = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x000031FE File Offset: 0x000013FE
		// (set) Token: 0x060001F1 RID: 497 RVA: 0x000031FE File Offset: 0x000013FE
		public override X509CertificateCollection ClientCertificates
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
