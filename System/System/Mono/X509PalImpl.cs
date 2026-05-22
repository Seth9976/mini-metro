using System;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.Win32.SafeHandles;
using Mono.Security;
using Mono.Security.Authenticode;

namespace Mono
{
	// Token: 0x02000023 RID: 35
	internal abstract class X509PalImpl
	{
		// Token: 0x06000062 RID: 98
		public abstract X509CertificateImpl Import(byte[] data);

		// Token: 0x06000063 RID: 99
		public abstract X509Certificate2Impl Import(byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags);

		// Token: 0x06000064 RID: 100
		public abstract X509Certificate2Impl Import(X509Certificate cert);

		// Token: 0x06000065 RID: 101 RVA: 0x00002890 File Offset: 0x00000A90
		private static byte[] PEM(string type, byte[] data)
		{
			string @string = Encoding.ASCII.GetString(data);
			string text = string.Format("-----BEGIN {0}-----", type);
			string text2 = string.Format("-----END {0}-----", type);
			int num = @string.IndexOf(text) + text.Length;
			int num2 = @string.IndexOf(text2, num);
			return Convert.FromBase64String(@string.Substring(num, num2 - num));
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000028E8 File Offset: 0x00000AE8
		protected static byte[] ConvertData(byte[] data)
		{
			if (data == null || data.Length == 0)
			{
				return data;
			}
			if (data[0] != 48)
			{
				try
				{
					return X509PalImpl.PEM("CERTIFICATE", data);
				}
				catch
				{
				}
				return data;
			}
			return data;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000292C File Offset: 0x00000B2C
		internal X509Certificate2Impl ImportFallback(byte[] data)
		{
			data = X509PalImpl.ConvertData(data);
			X509Certificate2Impl x509Certificate2Impl;
			using (SafePasswordHandle safePasswordHandle = new SafePasswordHandle(null))
			{
				x509Certificate2Impl = new X509Certificate2ImplMono(data, safePasswordHandle, X509KeyStorageFlags.DefaultKeySet);
			}
			return x509Certificate2Impl;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002970 File Offset: 0x00000B70
		internal X509Certificate2Impl ImportFallback(byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags)
		{
			return new X509Certificate2ImplMono(data, password, keyStorageFlags);
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000069 RID: 105 RVA: 0x0000297A File Offset: 0x00000B7A
		public bool SupportsLegacyBasicConstraintsExtension
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002980 File Offset: 0x00000B80
		public X509ContentType GetCertContentType(byte[] rawData)
		{
			if (rawData == null || rawData.Length == 0)
			{
				throw new ArgumentException("rawData");
			}
			if (rawData[0] == 48)
			{
				try
				{
					Mono.Security.ASN1 asn = new Mono.Security.ASN1(rawData);
					if (asn.Count == 3 && asn[0].Tag == 48 && asn[1].Tag == 48 && asn[2].Tag == 3)
					{
						return X509ContentType.Cert;
					}
					if (asn.Count == 3 && asn[0].Tag == 2 && asn[1].Tag == 48 && asn[2].Tag == 48)
					{
						return X509ContentType.Pfx;
					}
					if (asn.Count > 0 && asn[0].Tag == 6 && asn[0].CompareValue(X509PalImpl.signedData))
					{
						return X509ContentType.Pkcs7;
					}
					return X509ContentType.Unknown;
				}
				catch (Exception)
				{
					return X509ContentType.Unknown;
				}
			}
			if (Encoding.ASCII.GetString(rawData).IndexOf("-----BEGIN CERTIFICATE-----") >= 0)
			{
				return X509ContentType.Cert;
			}
			X509ContentType x509ContentType;
			try
			{
				new AuthenticodeDeformatter(rawData);
				x509ContentType = X509ContentType.Authenticode;
			}
			catch
			{
				x509ContentType = X509ContentType.Unknown;
			}
			return x509ContentType;
		}

		// Token: 0x040000B3 RID: 179
		private static byte[] signedData = new byte[] { 42, 134, 72, 134, 247, 13, 1, 7, 2 };
	}
}
