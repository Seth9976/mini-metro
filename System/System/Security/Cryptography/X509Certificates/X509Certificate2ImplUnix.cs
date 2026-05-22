using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Internal.Cryptography.Pal;
using Microsoft.Win32.SafeHandles;
using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x0200020A RID: 522
	internal abstract class X509Certificate2ImplUnix : X509Certificate2Impl
	{
		// Token: 0x06000C5F RID: 3167 RVA: 0x0003B3C1 File Offset: 0x000395C1
		private void EnsureCertData()
		{
			if (this.readCertData)
			{
				return;
			}
			base.ThrowIfContextInvalid();
			this.certData = new CertificateData(this.GetRawCertData());
			this.readCertData = true;
		}

		// Token: 0x06000C60 RID: 3168
		protected abstract byte[] GetRawCertData();

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000C61 RID: 3169 RVA: 0x0003B3EA File Offset: 0x000395EA
		public sealed override string KeyAlgorithm
		{
			get
			{
				this.EnsureCertData();
				return this.certData.PublicKeyAlgorithm.AlgorithmId;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x0003B402 File Offset: 0x00039602
		public sealed override byte[] KeyAlgorithmParameters
		{
			get
			{
				this.EnsureCertData();
				return this.certData.PublicKeyAlgorithm.Parameters;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000C63 RID: 3171 RVA: 0x0003B41A File Offset: 0x0003961A
		public sealed override byte[] PublicKeyValue
		{
			get
			{
				this.EnsureCertData();
				return this.certData.PublicKey;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x0003B42D File Offset: 0x0003962D
		public sealed override byte[] SerialNumber
		{
			get
			{
				this.EnsureCertData();
				return this.certData.SerialNumber;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x0003B440 File Offset: 0x00039640
		public sealed override string SignatureAlgorithm
		{
			get
			{
				this.EnsureCertData();
				return this.certData.SignatureAlgorithm.AlgorithmId;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x0003B458 File Offset: 0x00039658
		public sealed override int Version
		{
			get
			{
				this.EnsureCertData();
				return this.certData.Version + 1;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x0003B46D File Offset: 0x0003966D
		public sealed override X500DistinguishedName SubjectName
		{
			get
			{
				this.EnsureCertData();
				return this.certData.Subject;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x0003B480 File Offset: 0x00039680
		public sealed override X500DistinguishedName IssuerName
		{
			get
			{
				this.EnsureCertData();
				return this.certData.Issuer;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x0003B493 File Offset: 0x00039693
		public sealed override string Subject
		{
			get
			{
				return this.SubjectName.Name;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x0003B4A0 File Offset: 0x000396A0
		public sealed override string Issuer
		{
			get
			{
				return this.IssuerName.Name;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x0003B4AD File Offset: 0x000396AD
		public sealed override byte[] RawData
		{
			get
			{
				this.EnsureCertData();
				return this.certData.RawData;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x0003B4C0 File Offset: 0x000396C0
		public sealed override byte[] Thumbprint
		{
			get
			{
				this.EnsureCertData();
				byte[] array;
				using (SHA1 sha = SHA1.Create())
				{
					array = sha.ComputeHash(this.certData.RawData);
				}
				return array;
			}
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x0003B508 File Offset: 0x00039708
		public sealed override string GetNameInfo(X509NameType nameType, bool forIssuer)
		{
			this.EnsureCertData();
			return this.certData.GetNameInfo(nameType, forIssuer);
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x0003B51D File Offset: 0x0003971D
		public sealed override IEnumerable<X509Extension> Extensions
		{
			get
			{
				this.EnsureCertData();
				return this.certData.Extensions;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x0003B530 File Offset: 0x00039730
		public sealed override DateTime NotAfter
		{
			get
			{
				this.EnsureCertData();
				return this.certData.NotAfter.ToLocalTime();
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x0003B548 File Offset: 0x00039748
		public sealed override DateTime NotBefore
		{
			get
			{
				this.EnsureCertData();
				return this.certData.NotBefore.ToLocalTime();
			}
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0003B560 File Offset: 0x00039760
		public sealed override void AppendPrivateKeyInfo(StringBuilder sb)
		{
			if (!this.HasPrivateKey)
			{
				return;
			}
			sb.AppendLine();
			sb.AppendLine();
			sb.AppendLine("[Private Key]");
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x0003B588 File Offset: 0x00039788
		public sealed override byte[] Export(X509ContentType contentType, SafePasswordHandle password)
		{
			base.ThrowIfContextInvalid();
			switch (contentType)
			{
			case X509ContentType.Cert:
				return this.RawData;
			case X509ContentType.SerializedCert:
			case X509ContentType.SerializedStore:
				throw new PlatformNotSupportedException("X509ContentType.SerializedCert and X509ContentType.SerializedStore are not supported on Unix.");
			case X509ContentType.Pfx:
				return this.ExportPkcs12(password);
			case X509ContentType.Pkcs7:
				return this.ExportPkcs12(null);
			default:
				throw new CryptographicException("Invalid content type.");
			}
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x0003B5E8 File Offset: 0x000397E8
		private byte[] ExportPkcs12(SafePasswordHandle password)
		{
			if (password == null || password.IsInvalid)
			{
				return this.ExportPkcs12(null);
			}
			string text = password.Mono_DangerousGetString();
			return this.ExportPkcs12(text);
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x0003B618 File Offset: 0x00039818
		private byte[] ExportPkcs12(string password)
		{
			PKCS12 pkcs = new PKCS12();
			byte[] bytes;
			try
			{
				Hashtable hashtable = new Hashtable();
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = arrayList;
				byte[] array = new byte[4];
				array[0] = 1;
				arrayList2.Add(array);
				hashtable.Add("1.2.840.113549.1.9.21", arrayList);
				if (password != null)
				{
					pkcs.Password = password;
				}
				pkcs.AddCertificate(new X509Certificate(this.RawData), hashtable);
				if (this.IntermediateCertificates != null)
				{
					for (int i = 0; i < this.IntermediateCertificates.Count; i++)
					{
						pkcs.AddCertificate(new X509Certificate(this.IntermediateCertificates[i].RawData));
					}
				}
				AsymmetricAlgorithm privateKey = this.PrivateKey;
				if (privateKey != null)
				{
					pkcs.AddPkcs8ShroudedKeyBag(privateKey, hashtable);
				}
				bytes = pkcs.GetBytes();
			}
			finally
			{
				pkcs.Password = null;
			}
			return bytes;
		}

		// Token: 0x04000942 RID: 2370
		private bool readCertData;

		// Token: 0x04000943 RID: 2371
		private CertificateData certData;
	}
}
