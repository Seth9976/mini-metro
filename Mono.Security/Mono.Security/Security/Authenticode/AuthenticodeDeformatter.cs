using System;
using System.Security;
using System.Security.Cryptography;
using Mono.Security.Cryptography;
using Mono.Security.X509;

namespace Mono.Security.Authenticode
{
	// Token: 0x02000069 RID: 105
	public class AuthenticodeDeformatter : AuthenticodeBase
	{
		// Token: 0x060002DC RID: 732 RVA: 0x000110AE File Offset: 0x0000F2AE
		public AuthenticodeDeformatter()
		{
			this.reason = -1;
			this.signerChain = new X509Chain();
			this.timestampChain = new X509Chain();
		}

		// Token: 0x060002DD RID: 733 RVA: 0x000110D3 File Offset: 0x0000F2D3
		public AuthenticodeDeformatter(byte[] rawData)
			: this()
		{
			this.RawData = rawData;
		}

		// Token: 0x170000C7 RID: 199
		// (set) Token: 0x060002DE RID: 734 RVA: 0x000110E4 File Offset: 0x0000F2E4
		public byte[] RawData
		{
			set
			{
				this.Reset();
				this.rawdata = value;
				try
				{
					this.CheckSignature();
				}
				catch (SecurityException)
				{
					throw;
				}
				catch
				{
					this.reason = 1;
				}
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002DF RID: 735 RVA: 0x00011130 File Offset: 0x0000F330
		public X509Certificate SigningCertificate
		{
			get
			{
				return this.signingCertificate;
			}
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00011138 File Offset: 0x0000F338
		private bool CheckSignature()
		{
			if (this.filename != null)
			{
				base.Open(this.filename);
			}
			else
			{
				base.Open(this.rawdata);
			}
			this.entry = base.GetSecurityEntry();
			if (this.entry == null)
			{
				this.reason = 1;
				base.Close();
				return false;
			}
			PKCS7.ContentInfo contentInfo = new PKCS7.ContentInfo(this.entry);
			if (contentInfo.ContentType != "1.2.840.113549.1.7.2")
			{
				base.Close();
				return false;
			}
			PKCS7.SignedData signedData = new PKCS7.SignedData(contentInfo.Content);
			if (signedData.ContentInfo.ContentType != "1.3.6.1.4.1.311.2.1.4")
			{
				base.Close();
				return false;
			}
			this.coll = signedData.Certificates;
			ASN1 content = signedData.ContentInfo.Content;
			this.signedHash = content[0][1][1];
			int length = this.signedHash.Length;
			HashAlgorithm hashAlgorithm;
			if (length <= 20)
			{
				if (length == 16)
				{
					hashAlgorithm = MD5.Create();
					this.hash = base.GetHash(hashAlgorithm);
					goto IL_0176;
				}
				if (length == 20)
				{
					hashAlgorithm = SHA1.Create();
					this.hash = base.GetHash(hashAlgorithm);
					goto IL_0176;
				}
			}
			else
			{
				if (length == 32)
				{
					hashAlgorithm = SHA256.Create();
					this.hash = base.GetHash(hashAlgorithm);
					goto IL_0176;
				}
				if (length == 48)
				{
					hashAlgorithm = SHA384.Create();
					this.hash = base.GetHash(hashAlgorithm);
					goto IL_0176;
				}
				if (length == 64)
				{
					hashAlgorithm = SHA512.Create();
					this.hash = base.GetHash(hashAlgorithm);
					goto IL_0176;
				}
			}
			this.reason = 5;
			base.Close();
			return false;
			IL_0176:
			base.Close();
			if (!this.signedHash.CompareValue(this.hash))
			{
				this.reason = 2;
			}
			byte[] value = content[0].Value;
			hashAlgorithm.Initialize();
			byte[] array = hashAlgorithm.ComputeHash(value);
			return this.VerifySignature(signedData, array, hashAlgorithm) && this.reason == 0;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00011310 File Offset: 0x0000F510
		private bool CompareIssuerSerial(string issuer, byte[] serial, X509Certificate x509)
		{
			if (issuer != x509.IssuerName)
			{
				return false;
			}
			if (serial.Length != x509.SerialNumber.Length)
			{
				return false;
			}
			int num = serial.Length;
			for (int i = 0; i < serial.Length; i++)
			{
				if (serial[i] != x509.SerialNumber[--num])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00011364 File Offset: 0x0000F564
		private bool VerifySignature(PKCS7.SignedData sd, byte[] calculatedMessageDigest, HashAlgorithm ha)
		{
			string text = null;
			ASN1 asn = null;
			for (int i = 0; i < sd.SignerInfo.AuthenticatedAttributes.Count; i++)
			{
				ASN1 asn2 = (ASN1)sd.SignerInfo.AuthenticatedAttributes[i];
				string text2 = ASN1Convert.ToOid(asn2[0]);
				if (!(text2 == "1.2.840.113549.1.9.3"))
				{
					if (!(text2 == "1.2.840.113549.1.9.4"))
					{
						if (!(text2 == "1.3.6.1.4.1.311.2.1.11") && !(text2 == "1.3.6.1.4.1.311.2.1.12"))
						{
						}
					}
					else
					{
						asn = asn2[1][0];
					}
				}
				else
				{
					text = ASN1Convert.ToOid(asn2[1][0]);
				}
			}
			if (text != "1.3.6.1.4.1.311.2.1.4")
			{
				return false;
			}
			if (asn == null)
			{
				return false;
			}
			if (!asn.CompareValue(calculatedMessageDigest))
			{
				return false;
			}
			string text3 = CryptoConfig.MapNameToOID(ha.ToString());
			ASN1 asn3 = new ASN1(49);
			foreach (object obj in sd.SignerInfo.AuthenticatedAttributes)
			{
				ASN1 asn4 = (ASN1)obj;
				asn3.Add(asn4);
			}
			ha.Initialize();
			byte[] array = ha.ComputeHash(asn3.GetBytes());
			byte[] signature = sd.SignerInfo.Signature;
			string issuerName = sd.SignerInfo.IssuerName;
			byte[] serialNumber = sd.SignerInfo.SerialNumber;
			foreach (X509Certificate x509Certificate in this.coll)
			{
				if (this.CompareIssuerSerial(issuerName, serialNumber, x509Certificate) && x509Certificate.PublicKey.Length > signature.Length >> 3)
				{
					this.signingCertificate = x509Certificate;
					if (((RSACryptoServiceProvider)x509Certificate.RSA).VerifyHash(array, text3, signature))
					{
						this.signerChain.LoadCertificates(this.coll);
						this.trustedRoot = this.signerChain.Build(x509Certificate);
						break;
					}
				}
			}
			if (sd.SignerInfo.UnauthenticatedAttributes.Count == 0)
			{
				this.trustedTimestampRoot = true;
			}
			else
			{
				for (int j = 0; j < sd.SignerInfo.UnauthenticatedAttributes.Count; j++)
				{
					ASN1 asn5 = (ASN1)sd.SignerInfo.UnauthenticatedAttributes[j];
					if (ASN1Convert.ToOid(asn5[0]) == "1.2.840.113549.1.9.6")
					{
						PKCS7.SignerInfo signerInfo = new PKCS7.SignerInfo(asn5[1]);
						this.trustedTimestampRoot = this.VerifyCounterSignature(signerInfo, signature);
					}
				}
			}
			return this.trustedRoot && this.trustedTimestampRoot;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00011630 File Offset: 0x0000F830
		private bool VerifyCounterSignature(PKCS7.SignerInfo cs, byte[] signature)
		{
			if (cs.Version > 1)
			{
				return false;
			}
			string text = null;
			ASN1 asn = null;
			for (int i = 0; i < cs.AuthenticatedAttributes.Count; i++)
			{
				ASN1 asn2 = (ASN1)cs.AuthenticatedAttributes[i];
				string text2 = ASN1Convert.ToOid(asn2[0]);
				if (!(text2 == "1.2.840.113549.1.9.3"))
				{
					if (!(text2 == "1.2.840.113549.1.9.4"))
					{
						if (text2 == "1.2.840.113549.1.9.5")
						{
							this.timestamp = ASN1Convert.ToDateTime(asn2[1][0]);
						}
					}
					else
					{
						asn = asn2[1][0];
					}
				}
				else
				{
					text = ASN1Convert.ToOid(asn2[1][0]);
				}
			}
			if (text != "1.2.840.113549.1.7.1")
			{
				return false;
			}
			if (asn == null)
			{
				return false;
			}
			string text3 = null;
			int length = asn.Length;
			if (length <= 20)
			{
				if (length != 16)
				{
					if (length == 20)
					{
						text3 = "SHA1";
					}
				}
				else
				{
					text3 = "MD5";
				}
			}
			else if (length != 32)
			{
				if (length != 48)
				{
					if (length == 64)
					{
						text3 = "SHA512";
					}
				}
				else
				{
					text3 = "SHA384";
				}
			}
			else
			{
				text3 = "SHA256";
			}
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create(text3);
			if (!asn.CompareValue(hashAlgorithm.ComputeHash(signature)))
			{
				return false;
			}
			byte[] signature2 = cs.Signature;
			ASN1 asn3 = new ASN1(49);
			foreach (object obj in cs.AuthenticatedAttributes)
			{
				ASN1 asn4 = (ASN1)obj;
				asn3.Add(asn4);
			}
			byte[] array = hashAlgorithm.ComputeHash(asn3.GetBytes());
			string issuerName = cs.IssuerName;
			byte[] serialNumber = cs.SerialNumber;
			foreach (X509Certificate x509Certificate in this.coll)
			{
				if (this.CompareIssuerSerial(issuerName, serialNumber, x509Certificate) && x509Certificate.PublicKey.Length > signature2.Length)
				{
					RSACryptoServiceProvider rsacryptoServiceProvider = (RSACryptoServiceProvider)x509Certificate.RSA;
					RSAManaged rsamanaged = new RSAManaged();
					rsamanaged.ImportParameters(rsacryptoServiceProvider.ExportParameters(false));
					if (PKCS1.Verify_v15(rsamanaged, hashAlgorithm, array, signature2, true))
					{
						this.timestampChain.LoadCertificates(this.coll);
						return this.timestampChain.Build(x509Certificate);
					}
				}
			}
			return false;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000118BC File Offset: 0x0000FABC
		private void Reset()
		{
			this.filename = null;
			this.rawdata = null;
			this.entry = null;
			this.hash = null;
			this.signedHash = null;
			this.signingCertificate = null;
			this.reason = -1;
			this.trustedRoot = false;
			this.trustedTimestampRoot = false;
			this.signerChain.Reset();
			this.timestampChain.Reset();
			this.timestamp = DateTime.MinValue;
		}

		// Token: 0x0400029D RID: 669
		private string filename;

		// Token: 0x0400029E RID: 670
		private byte[] rawdata;

		// Token: 0x0400029F RID: 671
		private byte[] hash;

		// Token: 0x040002A0 RID: 672
		private X509CertificateCollection coll;

		// Token: 0x040002A1 RID: 673
		private ASN1 signedHash;

		// Token: 0x040002A2 RID: 674
		private DateTime timestamp;

		// Token: 0x040002A3 RID: 675
		private X509Certificate signingCertificate;

		// Token: 0x040002A4 RID: 676
		private int reason;

		// Token: 0x040002A5 RID: 677
		private bool trustedRoot;

		// Token: 0x040002A6 RID: 678
		private bool trustedTimestampRoot;

		// Token: 0x040002A7 RID: 679
		private byte[] entry;

		// Token: 0x040002A8 RID: 680
		private X509Chain signerChain;

		// Token: 0x040002A9 RID: 681
		private X509Chain timestampChain;
	}
}
