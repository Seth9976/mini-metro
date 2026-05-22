using System;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020003D5 RID: 981
	internal abstract class X509CertificateImpl : IDisposable
	{
		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x060021B1 RID: 8625
		public abstract bool IsValid { get; }

		// Token: 0x060021B2 RID: 8626 RVA: 0x00089E22 File Offset: 0x00088022
		protected void ThrowIfContextInvalid()
		{
			if (!this.IsValid)
			{
				throw X509Helper.GetInvalidContextException();
			}
		}

		// Token: 0x060021B3 RID: 8627
		public abstract X509CertificateImpl Clone();

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x060021B4 RID: 8628
		public abstract string Issuer { get; }

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x060021B5 RID: 8629
		public abstract string Subject { get; }

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x060021B6 RID: 8630
		public abstract byte[] RawData { get; }

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x060021B7 RID: 8631
		public abstract DateTime NotAfter { get; }

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x060021B8 RID: 8632
		public abstract DateTime NotBefore { get; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x060021B9 RID: 8633
		public abstract byte[] Thumbprint { get; }

		// Token: 0x060021BA RID: 8634 RVA: 0x00089E34 File Offset: 0x00088034
		public sealed override int GetHashCode()
		{
			if (!this.IsValid)
			{
				return 0;
			}
			byte[] thumbprint = this.Thumbprint;
			int num = 0;
			int num2 = 0;
			while (num2 < thumbprint.Length && num2 < 4)
			{
				num = (num << 8) | (int)thumbprint[num2];
				num2++;
			}
			return num;
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x060021BB RID: 8635
		public abstract string KeyAlgorithm { get; }

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x060021BC RID: 8636
		public abstract byte[] KeyAlgorithmParameters { get; }

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x060021BD RID: 8637
		public abstract byte[] PublicKeyValue { get; }

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x060021BE RID: 8638
		public abstract byte[] SerialNumber { get; }

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x060021BF RID: 8639
		public abstract bool HasPrivateKey { get; }

		// Token: 0x060021C0 RID: 8640
		public abstract RSA GetRSAPrivateKey();

		// Token: 0x060021C1 RID: 8641
		public abstract DSA GetDSAPrivateKey();

		// Token: 0x060021C2 RID: 8642
		public abstract byte[] Export(X509ContentType contentType, SafePasswordHandle password);

		// Token: 0x060021C3 RID: 8643
		public abstract X509CertificateImpl CopyWithPrivateKey(RSA privateKey);

		// Token: 0x060021C4 RID: 8644 RVA: 0x00089E70 File Offset: 0x00088070
		public sealed override bool Equals(object obj)
		{
			X509CertificateImpl x509CertificateImpl = obj as X509CertificateImpl;
			if (x509CertificateImpl == null)
			{
				return false;
			}
			if (!this.IsValid || !x509CertificateImpl.IsValid)
			{
				return false;
			}
			if (!this.Issuer.Equals(x509CertificateImpl.Issuer))
			{
				return false;
			}
			byte[] serialNumber = this.SerialNumber;
			byte[] serialNumber2 = x509CertificateImpl.SerialNumber;
			if (serialNumber.Length != serialNumber2.Length)
			{
				return false;
			}
			for (int i = 0; i < serialNumber.Length; i++)
			{
				if (serialNumber[i] != serialNumber2[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x00089EE1 File Offset: 0x000880E1
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x00002BF5 File Offset: 0x00000DF5
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x00089EF0 File Offset: 0x000880F0
		~X509CertificateImpl()
		{
			this.Dispose(false);
		}
	}
}
