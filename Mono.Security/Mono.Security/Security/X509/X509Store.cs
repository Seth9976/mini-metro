using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Mono.Security.Cryptography;
using Mono.Security.X509.Extensions;

namespace Mono.Security.X509
{
	// Token: 0x02000025 RID: 37
	public class X509Store
	{
		// Token: 0x06000175 RID: 373 RVA: 0x0000AB58 File Offset: 0x00008D58
		internal X509Store(string path, bool crl, bool newFormat)
		{
			this._storePath = path;
			this._crl = crl;
			this._newFormat = newFormat;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000176 RID: 374 RVA: 0x0000AB75 File Offset: 0x00008D75
		public X509CertificateCollection Certificates
		{
			get
			{
				if (this._certificates == null)
				{
					this._certificates = this.BuildCertificatesCollection(this._storePath);
				}
				return this._certificates;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000177 RID: 375 RVA: 0x0000AB97 File Offset: 0x00008D97
		public ArrayList Crls
		{
			get
			{
				if (!this._crl)
				{
					this._crls = new ArrayList();
				}
				if (this._crls == null)
				{
					this._crls = this.BuildCrlsCollection(this._storePath);
				}
				return this._crls;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000178 RID: 376 RVA: 0x0000ABCC File Offset: 0x00008DCC
		public string Name
		{
			get
			{
				if (this._name == null)
				{
					int num = this._storePath.LastIndexOf(Path.DirectorySeparatorChar);
					this._name = this._storePath.Substring(num + 1);
				}
				return this._name;
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000AC0C File Offset: 0x00008E0C
		public void Clear()
		{
			this.ClearCertificates();
			this.ClearCrls();
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000AC1A File Offset: 0x00008E1A
		private void ClearCertificates()
		{
			if (this._certificates != null)
			{
				this._certificates.Clear();
			}
			this._certificates = null;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000AC36 File Offset: 0x00008E36
		private void ClearCrls()
		{
			if (this._crls != null)
			{
				this._crls.Clear();
			}
			this._crls = null;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000AC54 File Offset: 0x00008E54
		public void Import(X509Certificate certificate)
		{
			this.CheckStore(this._storePath, true);
			if (this._newFormat)
			{
				this.ImportNewFormat(certificate);
				return;
			}
			string text = Path.Combine(this._storePath, this.GetUniqueName(certificate, null));
			if (!File.Exists(text))
			{
				text = Path.Combine(this._storePath, this.GetUniqueNameWithSerial(certificate));
				if (!File.Exists(text))
				{
					using (FileStream fileStream = File.Create(text))
					{
						byte[] rawData = certificate.RawData;
						fileStream.Write(rawData, 0, rawData.Length);
						fileStream.Close();
					}
					this.ClearCertificates();
				}
			}
			else
			{
				string text2 = Path.Combine(this._storePath, this.GetUniqueNameWithSerial(certificate));
				if (this.GetUniqueNameWithSerial(this.LoadCertificate(text)) != this.GetUniqueNameWithSerial(certificate))
				{
					using (FileStream fileStream2 = File.Create(text2))
					{
						byte[] rawData2 = certificate.RawData;
						fileStream2.Write(rawData2, 0, rawData2.Length);
						fileStream2.Close();
					}
					this.ClearCertificates();
				}
			}
			CspParameters cspParameters = new CspParameters();
			cspParameters.KeyContainerName = CryptoConvert.ToHex(certificate.Hash);
			if (this._storePath.StartsWith(X509StoreManager.LocalMachinePath) || this._storePath.StartsWith(X509StoreManager.NewLocalMachinePath))
			{
				cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
			}
			this.ImportPrivateKey(certificate, cspParameters);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000ADBC File Offset: 0x00008FBC
		public void Import(X509Crl crl)
		{
			this.CheckStore(this._storePath, true);
			if (this._newFormat)
			{
				throw new NotSupportedException();
			}
			string text = Path.Combine(this._storePath, this.GetUniqueName(crl));
			if (!File.Exists(text))
			{
				using (FileStream fileStream = File.Create(text))
				{
					byte[] rawData = crl.RawData;
					fileStream.Write(rawData, 0, rawData.Length);
				}
				this.ClearCrls();
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000AE3C File Offset: 0x0000903C
		public void Remove(X509Certificate certificate)
		{
			if (this._newFormat)
			{
				this.RemoveNewFormat(certificate);
				return;
			}
			string text = Path.Combine(this._storePath, this.GetUniqueNameWithSerial(certificate));
			if (File.Exists(text))
			{
				File.Delete(text);
				this.ClearCertificates();
				return;
			}
			text = Path.Combine(this._storePath, this.GetUniqueName(certificate, null));
			if (File.Exists(text))
			{
				File.Delete(text);
				this.ClearCertificates();
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000AEAC File Offset: 0x000090AC
		public void Remove(X509Crl crl)
		{
			if (this._newFormat)
			{
				throw new NotSupportedException();
			}
			string text = Path.Combine(this._storePath, this.GetUniqueName(crl));
			if (File.Exists(text))
			{
				File.Delete(text);
				this.ClearCrls();
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000AEF0 File Offset: 0x000090F0
		private void ImportNewFormat(X509Certificate certificate)
		{
			using (X509Certificate x509Certificate = new X509Certificate(certificate.RawData))
			{
				long subjectNameHash = X509Helper2.GetSubjectNameHash(x509Certificate);
				string text = Path.Combine(this._storePath, string.Format("{0:x8}.0", subjectNameHash));
				if (!File.Exists(text))
				{
					using (FileStream fileStream = File.Create(text))
					{
						X509Helper2.ExportAsPEM(x509Certificate, fileStream, true);
					}
					this.ClearCertificates();
				}
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000AF80 File Offset: 0x00009180
		private void RemoveNewFormat(X509Certificate certificate)
		{
			using (X509Certificate x509Certificate = new X509Certificate(certificate.RawData))
			{
				long subjectNameHash = X509Helper2.GetSubjectNameHash(x509Certificate);
				string text = Path.Combine(this._storePath, string.Format("{0:x8}.0", subjectNameHash));
				if (File.Exists(text))
				{
					File.Delete(text);
					this.ClearCertificates();
				}
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000AFEC File Offset: 0x000091EC
		private string GetUniqueNameWithSerial(X509Certificate certificate)
		{
			return this.GetUniqueName(certificate, certificate.SerialNumber);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000AFFC File Offset: 0x000091FC
		private string GetUniqueName(X509Certificate certificate, byte[] serial = null)
		{
			byte[] array = this.GetUniqueName(certificate.Extensions, serial);
			string text;
			if (array == null)
			{
				text = "tbp";
				array = certificate.Hash;
			}
			else
			{
				text = "ski";
			}
			return this.GetUniqueName(text, array, ".cer");
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000B03C File Offset: 0x0000923C
		private string GetUniqueName(X509Crl crl)
		{
			byte[] array = this.GetUniqueName(crl.Extensions, null);
			string text;
			if (array == null)
			{
				text = "tbp";
				array = crl.Hash;
			}
			else
			{
				text = "ski";
			}
			return this.GetUniqueName(text, array, ".crl");
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000B07C File Offset: 0x0000927C
		private byte[] GetUniqueName(X509ExtensionCollection extensions, byte[] serial = null)
		{
			X509Extension x509Extension = extensions["2.5.29.14"];
			if (x509Extension == null)
			{
				return null;
			}
			SubjectKeyIdentifierExtension subjectKeyIdentifierExtension = new SubjectKeyIdentifierExtension(x509Extension);
			if (serial == null)
			{
				return subjectKeyIdentifierExtension.Identifier;
			}
			byte[] array = new byte[subjectKeyIdentifierExtension.Identifier.Length + serial.Length];
			Buffer.BlockCopy(subjectKeyIdentifierExtension.Identifier, 0, array, 0, subjectKeyIdentifierExtension.Identifier.Length);
			Buffer.BlockCopy(serial, 0, array, subjectKeyIdentifierExtension.Identifier.Length, serial.Length);
			return array;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000B0E8 File Offset: 0x000092E8
		private string GetUniqueName(string method, byte[] name, string fileExtension)
		{
			StringBuilder stringBuilder = new StringBuilder(method);
			stringBuilder.Append("-");
			foreach (byte b in name)
			{
				stringBuilder.Append(b.ToString("X2", CultureInfo.InvariantCulture));
			}
			stringBuilder.Append(fileExtension);
			return stringBuilder.ToString();
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000B144 File Offset: 0x00009344
		private byte[] Load(string filename)
		{
			byte[] array = null;
			using (FileStream fileStream = File.OpenRead(filename))
			{
				array = new byte[fileStream.Length];
				fileStream.Read(array, 0, array.Length);
				fileStream.Close();
			}
			return array;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000B198 File Offset: 0x00009398
		private X509Certificate LoadCertificate(string filename)
		{
			X509Certificate x509Certificate = new X509Certificate(this.Load(filename));
			CspParameters cspParameters = new CspParameters();
			cspParameters.KeyContainerName = CryptoConvert.ToHex(x509Certificate.Hash);
			if (this._storePath.StartsWith(X509StoreManager.LocalMachinePath) || this._storePath.StartsWith(X509StoreManager.NewLocalMachinePath))
			{
				cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
			}
			KeyPairPersistence keyPairPersistence = new KeyPairPersistence(cspParameters);
			try
			{
				if (!keyPairPersistence.Load())
				{
					return x509Certificate;
				}
			}
			catch
			{
				return x509Certificate;
			}
			if (x509Certificate.RSA != null)
			{
				x509Certificate.RSA = new RSACryptoServiceProvider(cspParameters);
			}
			else if (x509Certificate.DSA != null)
			{
				x509Certificate.DSA = new DSACryptoServiceProvider(cspParameters);
			}
			return x509Certificate;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000B24C File Offset: 0x0000944C
		private X509Crl LoadCrl(string filename)
		{
			return new X509Crl(this.Load(filename));
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000B25C File Offset: 0x0000945C
		private bool CheckStore(string path, bool throwException)
		{
			bool flag;
			try
			{
				if (Directory.Exists(path))
				{
					flag = true;
				}
				else
				{
					Directory.CreateDirectory(path);
					flag = Directory.Exists(path);
				}
			}
			catch
			{
				if (throwException)
				{
					throw;
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000B2A0 File Offset: 0x000094A0
		private X509CertificateCollection BuildCertificatesCollection(string storeName)
		{
			X509CertificateCollection x509CertificateCollection = new X509CertificateCollection();
			string text = Path.Combine(this._storePath, storeName);
			if (!this.CheckStore(text, false))
			{
				return x509CertificateCollection;
			}
			string[] files = Directory.GetFiles(text, this._newFormat ? "*.0" : "*.cer");
			if (files != null && files.Length != 0)
			{
				foreach (string text2 in files)
				{
					try
					{
						X509Certificate x509Certificate = this.LoadCertificate(text2);
						x509CertificateCollection.Add(x509Certificate);
					}
					catch
					{
					}
				}
			}
			return x509CertificateCollection;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000B334 File Offset: 0x00009534
		private ArrayList BuildCrlsCollection(string storeName)
		{
			ArrayList arrayList = new ArrayList();
			string text = Path.Combine(this._storePath, storeName);
			if (!this.CheckStore(text, false))
			{
				return arrayList;
			}
			string[] files = Directory.GetFiles(text, "*.crl");
			if (files != null && files.Length != 0)
			{
				foreach (string text2 in files)
				{
					try
					{
						X509Crl x509Crl = this.LoadCrl(text2);
						arrayList.Add(x509Crl);
					}
					catch
					{
					}
				}
			}
			return arrayList;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000B3B8 File Offset: 0x000095B8
		private void ImportPrivateKey(X509Certificate certificate, CspParameters cspParams)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = certificate.RSA as RSACryptoServiceProvider;
			if (rsacryptoServiceProvider != null)
			{
				if (rsacryptoServiceProvider.PublicOnly)
				{
					return;
				}
				RSACryptoServiceProvider rsacryptoServiceProvider2 = new RSACryptoServiceProvider(cspParams);
				rsacryptoServiceProvider2.ImportParameters(rsacryptoServiceProvider.ExportParameters(true));
				rsacryptoServiceProvider2.PersistKeyInCsp = true;
				return;
			}
			else
			{
				RSAManaged rsamanaged = certificate.RSA as RSAManaged;
				if (rsamanaged == null)
				{
					DSACryptoServiceProvider dsacryptoServiceProvider = certificate.DSA as DSACryptoServiceProvider;
					if (dsacryptoServiceProvider != null)
					{
						if (dsacryptoServiceProvider.PublicOnly)
						{
							return;
						}
						DSACryptoServiceProvider dsacryptoServiceProvider2 = new DSACryptoServiceProvider(cspParams);
						dsacryptoServiceProvider2.ImportParameters(dsacryptoServiceProvider.ExportParameters(true));
						dsacryptoServiceProvider2.PersistKeyInCsp = true;
					}
					return;
				}
				if (rsamanaged.PublicOnly)
				{
					return;
				}
				RSACryptoServiceProvider rsacryptoServiceProvider3 = new RSACryptoServiceProvider(cspParams);
				rsacryptoServiceProvider3.ImportParameters(rsamanaged.ExportParameters(true));
				rsacryptoServiceProvider3.PersistKeyInCsp = true;
				return;
			}
		}

		// Token: 0x040000B0 RID: 176
		private string _storePath;

		// Token: 0x040000B1 RID: 177
		private X509CertificateCollection _certificates;

		// Token: 0x040000B2 RID: 178
		private ArrayList _crls;

		// Token: 0x040000B3 RID: 179
		private bool _crl;

		// Token: 0x040000B4 RID: 180
		private bool _newFormat;

		// Token: 0x040000B5 RID: 181
		private string _name;
	}
}
