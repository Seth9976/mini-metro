using System;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

namespace System.Net.Security
{
	// Token: 0x02000600 RID: 1536
	public class SslServerAuthenticationOptions
	{
		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x060028D9 RID: 10457 RVA: 0x000A198B File Offset: 0x0009FB8B
		public bool AllowRenegotiation
		{
			get
			{
				return this._allowRenegotiation;
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x060028DA RID: 10458 RVA: 0x000A1993 File Offset: 0x0009FB93
		// (set) Token: 0x060028DB RID: 10459 RVA: 0x000A199B File Offset: 0x0009FB9B
		public bool ClientCertificateRequired { get; set; }

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x060028DC RID: 10460 RVA: 0x000A19A4 File Offset: 0x0009FBA4
		// (set) Token: 0x060028DD RID: 10461 RVA: 0x000A19AC File Offset: 0x0009FBAC
		public X509Certificate ServerCertificate { get; set; }

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x060028DE RID: 10462 RVA: 0x000A19B5 File Offset: 0x0009FBB5
		// (set) Token: 0x060028DF RID: 10463 RVA: 0x000A19BD File Offset: 0x0009FBBD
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

		// Token: 0x1700090D RID: 2317
		// (set) Token: 0x060028E0 RID: 10464 RVA: 0x000A19C6 File Offset: 0x0009FBC6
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

		// Token: 0x1700090E RID: 2318
		// (set) Token: 0x060028E1 RID: 10465 RVA: 0x000A19F4 File Offset: 0x0009FBF4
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

		// Token: 0x04001AFF RID: 6911
		private X509RevocationMode _checkCertificateRevocation;

		// Token: 0x04001B00 RID: 6912
		private SslProtocols _enabledSslProtocols;

		// Token: 0x04001B01 RID: 6913
		private EncryptionPolicy _encryptionPolicy;

		// Token: 0x04001B02 RID: 6914
		private bool _allowRenegotiation = true;
	}
}
