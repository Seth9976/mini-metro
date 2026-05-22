using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Win32.SafeHandles;
using Mono.Security.Authenticode;
using Mono.Security.Cryptography;

namespace Mono.Btls
{
	// Token: 0x020000E4 RID: 228
	internal class X509CertificateImplBtls : X509Certificate2ImplUnix
	{
		// Token: 0x0600041B RID: 1051 RVA: 0x0000D9FF File Offset: 0x0000BBFF
		internal X509CertificateImplBtls(MonoBtlsX509 x509)
		{
			this.x509 = x509.Copy();
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0000DA14 File Offset: 0x0000BC14
		private X509CertificateImplBtls(X509CertificateImplBtls other)
		{
			this.x509 = ((other.x509 != null) ? other.x509.Copy() : null);
			this.nativePrivateKey = ((other.nativePrivateKey != null) ? other.nativePrivateKey.Copy() : null);
			if (other.intermediateCerts != null)
			{
				this.intermediateCerts = other.intermediateCerts.Clone();
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0000DA78 File Offset: 0x0000BC78
		internal X509CertificateImplBtls(byte[] data, MonoBtlsX509Format format)
		{
			this.x509 = MonoBtlsX509.LoadFromData(data, format);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0000DA90 File Offset: 0x0000BC90
		internal X509CertificateImplBtls(byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags)
		{
			if (password == null || password.IsInvalid)
			{
				try
				{
					this.Import(data);
					return;
				}
				catch (Exception ex)
				{
					try
					{
						this.ImportPkcs12(data, null);
					}
					catch
					{
						try
						{
							this.ImportAuthenticode(data);
						}
						catch
						{
							throw new CryptographicException(global::Locale.GetText("Unable to decode certificate."), ex);
						}
					}
					return;
				}
			}
			try
			{
				this.ImportPkcs12(data, password);
			}
			catch (Exception ex2)
			{
				try
				{
					this.Import(data);
				}
				catch
				{
					try
					{
						this.ImportAuthenticode(data);
					}
					catch
					{
						throw new CryptographicException(global::Locale.GetText("Unable to decode certificate."), ex2);
					}
				}
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x0000DB64 File Offset: 0x0000BD64
		public override bool IsValid
		{
			get
			{
				return this.x509 != null && this.x509.IsValid;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x0000DB7B File Offset: 0x0000BD7B
		internal MonoBtlsX509 X509
		{
			get
			{
				base.ThrowIfContextInvalid();
				return this.x509;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x0000DB89 File Offset: 0x0000BD89
		internal MonoBtlsKey NativePrivateKey
		{
			get
			{
				base.ThrowIfContextInvalid();
				return this.nativePrivateKey;
			}
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000DB97 File Offset: 0x0000BD97
		public override X509CertificateImpl Clone()
		{
			base.ThrowIfContextInvalid();
			return new X509CertificateImplBtls(this);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000DBA5 File Offset: 0x0000BDA5
		protected override byte[] GetRawCertData()
		{
			base.ThrowIfContextInvalid();
			return this.X509.GetRawData(MonoBtlsX509Format.DER);
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x0000DBB9 File Offset: 0x0000BDB9
		internal override X509CertificateImplCollection IntermediateCertificates
		{
			get
			{
				return this.intermediateCerts;
			}
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0000DBC1 File Offset: 0x0000BDC1
		protected override void Dispose(bool disposing)
		{
			if (this.x509 != null)
			{
				this.x509.Dispose();
				this.x509 = null;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x0000DBDD File Offset: 0x0000BDDD
		public override bool HasPrivateKey
		{
			get
			{
				return this.nativePrivateKey != null;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x0000DBE8 File Offset: 0x0000BDE8
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x0000DC08 File Offset: 0x0000BE08
		public override AsymmetricAlgorithm PrivateKey
		{
			get
			{
				if (this.nativePrivateKey == null)
				{
					return null;
				}
				return PKCS8.PrivateKeyInfo.DecodeRSA(this.nativePrivateKey.GetBytes(true));
			}
			set
			{
				if (this.nativePrivateKey != null)
				{
					this.nativePrivateKey.Dispose();
				}
				try
				{
					if (value != null)
					{
						this.nativePrivateKey = MonoBtlsKey.CreateFromRSAPrivateKey((RSA)value);
					}
				}
				catch
				{
					this.nativePrivateKey = null;
				}
			}
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000DBE8 File Offset: 0x0000BDE8
		public override RSA GetRSAPrivateKey()
		{
			if (this.nativePrivateKey == null)
			{
				return null;
			}
			return PKCS8.PrivateKeyInfo.DecodeRSA(this.nativePrivateKey.GetBytes(true));
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000DC5C File Offset: 0x0000BE5C
		public override DSA GetDSAPrivateKey()
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000DC63 File Offset: 0x0000BE63
		private void Import(byte[] data)
		{
			if (data != null)
			{
				if (data.Length != 0 && data[0] != 48)
				{
					this.x509 = MonoBtlsX509.LoadFromData(data, MonoBtlsX509Format.PEM);
					return;
				}
				this.x509 = MonoBtlsX509.LoadFromData(data, MonoBtlsX509Format.DER);
			}
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000DC90 File Offset: 0x0000BE90
		private void ImportPkcs12(byte[] data, SafePasswordHandle password)
		{
			using (MonoBtlsPkcs12 monoBtlsPkcs = new MonoBtlsPkcs12())
			{
				if (password == null || password.IsInvalid)
				{
					try
					{
						monoBtlsPkcs.Import(data, null);
						goto IL_0046;
					}
					catch
					{
						using (SafePasswordHandle safePasswordHandle = new SafePasswordHandle(string.Empty))
						{
							monoBtlsPkcs.Import(data, safePasswordHandle);
						}
						goto IL_0046;
					}
				}
				monoBtlsPkcs.Import(data, password);
				IL_0046:
				this.x509 = monoBtlsPkcs.GetCertificate(0);
				if (monoBtlsPkcs.HasPrivateKey)
				{
					this.nativePrivateKey = monoBtlsPkcs.GetPrivateKey();
				}
				if (monoBtlsPkcs.Count > 1)
				{
					this.intermediateCerts = new X509CertificateImplCollection();
					for (int i = 0; i < monoBtlsPkcs.Count; i++)
					{
						using (MonoBtlsX509 certificate = monoBtlsPkcs.GetCertificate(i))
						{
							if (MonoBtlsX509.Compare(certificate, this.x509) != 0)
							{
								X509CertificateImplBtls x509CertificateImplBtls = new X509CertificateImplBtls(certificate);
								this.intermediateCerts.Add(x509CertificateImplBtls, true);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000DDA4 File Offset: 0x0000BFA4
		private void ImportAuthenticode(byte[] data)
		{
			if (data != null)
			{
				AuthenticodeDeformatter authenticodeDeformatter = new AuthenticodeDeformatter(data);
				this.Import(authenticodeDeformatter.SigningCertificate.RawData);
			}
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0000DDCC File Offset: 0x0000BFCC
		public override bool Verify(X509Certificate2 thisCertificate)
		{
			bool flag;
			using (MonoBtlsX509Chain monoBtlsX509Chain = new MonoBtlsX509Chain())
			{
				monoBtlsX509Chain.AddCertificate(this.x509.Copy());
				if (this.intermediateCerts != null)
				{
					for (int i = 0; i < this.intermediateCerts.Count; i++)
					{
						X509CertificateImplBtls x509CertificateImplBtls = (X509CertificateImplBtls)this.intermediateCerts[i];
						monoBtlsX509Chain.AddCertificate(x509CertificateImplBtls.x509.Copy());
					}
				}
				flag = MonoBtlsProvider.ValidateCertificate(monoBtlsX509Chain, null);
			}
			return flag;
		}

		// Token: 0x040003A3 RID: 931
		private MonoBtlsX509 x509;

		// Token: 0x040003A4 RID: 932
		private MonoBtlsKey nativePrivateKey;

		// Token: 0x040003A5 RID: 933
		private X509CertificateImplCollection intermediateCerts;
	}
}
