using System;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

namespace System.Net.Security
{
	// Token: 0x020005FF RID: 1535
	public class SslClientAuthenticationOptions
	{
		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x060028CF RID: 10447 RVA: 0x000A18E5 File Offset: 0x0009FAE5
		public bool AllowRenegotiation
		{
			get
			{
				return this._allowRenegotiation;
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x060028D0 RID: 10448 RVA: 0x000A18ED File Offset: 0x0009FAED
		// (set) Token: 0x060028D1 RID: 10449 RVA: 0x000A18F5 File Offset: 0x0009FAF5
		public string TargetHost { get; set; }

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x060028D2 RID: 10450 RVA: 0x000A18FE File Offset: 0x0009FAFE
		// (set) Token: 0x060028D3 RID: 10451 RVA: 0x000A1906 File Offset: 0x0009FB06
		public X509CertificateCollection ClientCertificates { get; set; }

		// Token: 0x17000906 RID: 2310
		// (set) Token: 0x060028D4 RID: 10452 RVA: 0x000A190F File Offset: 0x0009FB0F
		public X509RevocationMode CertificateRevocationCheckMode
		{
			set
			{
				if (value != X509RevocationMode.NoCheck && value != X509RevocationMode.Offline && value != X509RevocationMode.Online)
				{
					throw new ArgumentException(SR.Format("The specified value is not valid in the '{0}' enumeration.", "X509RevocationMode"), "value");
				}
				this._checkCertificateRevocation = value;
			}
		}

		// Token: 0x17000907 RID: 2311
		// (set) Token: 0x060028D5 RID: 10453 RVA: 0x000A193D File Offset: 0x0009FB3D
		public EncryptionPolicy EncryptionPolicy
		{
			set
			{
				if (value != EncryptionPolicy.RequireEncryption && value != EncryptionPolicy.AllowNoEncryption && value != EncryptionPolicy.NoEncryption)
				{
					throw new ArgumentException(SR.Format("The specified value is not valid in the '{0}' enumeration.", "EncryptionPolicy"), "value");
				}
				this._encryptionPolicy = value;
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x060028D6 RID: 10454 RVA: 0x000A196B File Offset: 0x0009FB6B
		// (set) Token: 0x060028D7 RID: 10455 RVA: 0x000A1973 File Offset: 0x0009FB73
		public SslProtocols EnabledSslProtocols
		{
			get
			{
				return this._enabledSslProtocols;
			}
			set
			{
				this._enabledSslProtocols = value;
			}
		}

		// Token: 0x04001AF9 RID: 6905
		private EncryptionPolicy _encryptionPolicy;

		// Token: 0x04001AFA RID: 6906
		private X509RevocationMode _checkCertificateRevocation;

		// Token: 0x04001AFB RID: 6907
		private SslProtocols _enabledSslProtocols;

		// Token: 0x04001AFC RID: 6908
		private bool _allowRenegotiation = true;
	}
}
