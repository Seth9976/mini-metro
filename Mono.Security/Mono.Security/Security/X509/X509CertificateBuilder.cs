using System;
using System.Security.Cryptography;

namespace Mono.Security.X509
{
	// Token: 0x0200001E RID: 30
	public class X509CertificateBuilder : X509Builder
	{
		// Token: 0x06000113 RID: 275 RVA: 0x00009A07 File Offset: 0x00007C07
		public X509CertificateBuilder()
			: this(3)
		{
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00009A10 File Offset: 0x00007C10
		public X509CertificateBuilder(byte version)
		{
			if (version > 3)
			{
				throw new ArgumentException("Invalid certificate version");
			}
			this.version = version;
			this.extensions = new X509ExtensionCollection();
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00009A39 File Offset: 0x00007C39
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00009A41 File Offset: 0x00007C41
		public byte Version
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00009A4A File Offset: 0x00007C4A
		// (set) Token: 0x06000118 RID: 280 RVA: 0x00009A52 File Offset: 0x00007C52
		public byte[] SerialNumber
		{
			get
			{
				return this.sn;
			}
			set
			{
				this.sn = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00009A5B File Offset: 0x00007C5B
		// (set) Token: 0x0600011A RID: 282 RVA: 0x00009A63 File Offset: 0x00007C63
		public string IssuerName
		{
			get
			{
				return this.issuer;
			}
			set
			{
				this.issuer = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00009A6C File Offset: 0x00007C6C
		// (set) Token: 0x0600011C RID: 284 RVA: 0x00009A74 File Offset: 0x00007C74
		public DateTime NotBefore
		{
			get
			{
				return this.notBefore;
			}
			set
			{
				this.notBefore = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00009A7D File Offset: 0x00007C7D
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00009A85 File Offset: 0x00007C85
		public DateTime NotAfter
		{
			get
			{
				return this.notAfter;
			}
			set
			{
				this.notAfter = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00009A8E File Offset: 0x00007C8E
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00009A96 File Offset: 0x00007C96
		public string SubjectName
		{
			get
			{
				return this.subject;
			}
			set
			{
				this.subject = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00009A9F File Offset: 0x00007C9F
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00009AA7 File Offset: 0x00007CA7
		public AsymmetricAlgorithm SubjectPublicKey
		{
			get
			{
				return this.aa;
			}
			set
			{
				this.aa = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00009AB0 File Offset: 0x00007CB0
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00009AB8 File Offset: 0x00007CB8
		public byte[] IssuerUniqueId
		{
			get
			{
				return this.issuerUniqueID;
			}
			set
			{
				this.issuerUniqueID = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00009AC1 File Offset: 0x00007CC1
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00009AC9 File Offset: 0x00007CC9
		public byte[] SubjectUniqueId
		{
			get
			{
				return this.subjectUniqueID;
			}
			set
			{
				this.subjectUniqueID = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00009AD2 File Offset: 0x00007CD2
		public X509ExtensionCollection Extensions
		{
			get
			{
				return this.extensions;
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00009ADC File Offset: 0x00007CDC
		private ASN1 SubjectPublicKeyInfo()
		{
			ASN1 asn = new ASN1(48);
			if (this.aa is RSA)
			{
				asn.Add(PKCS7.AlgorithmIdentifier("1.2.840.113549.1.1.1"));
				RSAParameters rsaparameters = (this.aa as RSA).ExportParameters(false);
				ASN1 asn2 = new ASN1(48);
				asn2.Add(ASN1Convert.FromUnsignedBigInteger(rsaparameters.Modulus));
				asn2.Add(ASN1Convert.FromUnsignedBigInteger(rsaparameters.Exponent));
				asn.Add(new ASN1(this.UniqueIdentifier(asn2.GetBytes())));
			}
			else
			{
				if (!(this.aa is DSA))
				{
					throw new NotSupportedException("Unknown Asymmetric Algorithm " + this.aa.ToString());
				}
				DSAParameters dsaparameters = (this.aa as DSA).ExportParameters(false);
				ASN1 asn3 = new ASN1(48);
				asn3.Add(ASN1Convert.FromUnsignedBigInteger(dsaparameters.P));
				asn3.Add(ASN1Convert.FromUnsignedBigInteger(dsaparameters.Q));
				asn3.Add(ASN1Convert.FromUnsignedBigInteger(dsaparameters.G));
				asn.Add(PKCS7.AlgorithmIdentifier("1.2.840.10040.4.1", asn3));
				asn.Add(new ASN1(3)).Add(ASN1Convert.FromUnsignedBigInteger(dsaparameters.Y));
			}
			return asn;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00009C1C File Offset: 0x00007E1C
		private byte[] UniqueIdentifier(byte[] id)
		{
			ASN1 asn = new ASN1(3);
			byte[] array = new byte[id.Length + 1];
			Buffer.BlockCopy(id, 0, array, 1, id.Length);
			asn.Value = array;
			return asn.GetBytes();
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00009C54 File Offset: 0x00007E54
		protected override ASN1 ToBeSigned(string oid)
		{
			ASN1 asn = new ASN1(48);
			if (this.version > 1)
			{
				byte[] array = new byte[] { this.version - 1 };
				asn.Add(new ASN1(160)).Add(new ASN1(2, array));
			}
			asn.Add(new ASN1(2, this.sn));
			asn.Add(PKCS7.AlgorithmIdentifier(oid));
			asn.Add(X501.FromString(this.issuer));
			ASN1 asn2 = asn.Add(new ASN1(48));
			asn2.Add(ASN1Convert.FromDateTime(this.notBefore));
			asn2.Add(ASN1Convert.FromDateTime(this.notAfter));
			asn.Add(X501.FromString(this.subject));
			asn.Add(this.SubjectPublicKeyInfo());
			if (this.version > 1)
			{
				if (this.issuerUniqueID != null)
				{
					asn.Add(new ASN1(161, this.UniqueIdentifier(this.issuerUniqueID)));
				}
				if (this.subjectUniqueID != null)
				{
					asn.Add(new ASN1(161, this.UniqueIdentifier(this.subjectUniqueID)));
				}
				if (this.version > 2 && this.extensions.Count > 0)
				{
					asn.Add(new ASN1(163, this.extensions.GetBytes()));
				}
			}
			return asn;
		}

		// Token: 0x04000094 RID: 148
		private byte version;

		// Token: 0x04000095 RID: 149
		private byte[] sn;

		// Token: 0x04000096 RID: 150
		private string issuer;

		// Token: 0x04000097 RID: 151
		private DateTime notBefore;

		// Token: 0x04000098 RID: 152
		private DateTime notAfter;

		// Token: 0x04000099 RID: 153
		private string subject;

		// Token: 0x0400009A RID: 154
		private AsymmetricAlgorithm aa;

		// Token: 0x0400009B RID: 155
		private byte[] issuerUniqueID;

		// Token: 0x0400009C RID: 156
		private byte[] subjectUniqueID;

		// Token: 0x0400009D RID: 157
		private X509ExtensionCollection extensions;
	}
}
