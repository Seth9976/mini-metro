using System;
using Unity;

namespace System.Security.Cryptography
{
	// Token: 0x0200036E RID: 878
	public sealed class RSAEncryptionPadding : IEquatable<RSAEncryptionPadding>
	{
		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x00078734 File Offset: 0x00076934
		public static RSAEncryptionPadding Pkcs1
		{
			get
			{
				return RSAEncryptionPadding.s_pkcs1;
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06001E43 RID: 7747 RVA: 0x0007873B File Offset: 0x0007693B
		public static RSAEncryptionPadding OaepSHA1
		{
			get
			{
				return RSAEncryptionPadding.s_oaepSHA1;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06001E44 RID: 7748 RVA: 0x00078742 File Offset: 0x00076942
		public static RSAEncryptionPadding OaepSHA256
		{
			get
			{
				return RSAEncryptionPadding.s_oaepSHA256;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06001E45 RID: 7749 RVA: 0x00078749 File Offset: 0x00076949
		public static RSAEncryptionPadding OaepSHA384
		{
			get
			{
				return RSAEncryptionPadding.s_oaepSHA384;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06001E46 RID: 7750 RVA: 0x00078750 File Offset: 0x00076950
		public static RSAEncryptionPadding OaepSHA512
		{
			get
			{
				return RSAEncryptionPadding.s_oaepSHA512;
			}
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x00078757 File Offset: 0x00076957
		private RSAEncryptionPadding(RSAEncryptionPaddingMode mode, HashAlgorithmName oaepHashAlgorithm)
		{
			this._mode = mode;
			this._oaepHashAlgorithm = oaepHashAlgorithm;
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x0007876D File Offset: 0x0007696D
		public static RSAEncryptionPadding CreateOaep(HashAlgorithmName hashAlgorithm)
		{
			if (string.IsNullOrEmpty(hashAlgorithm.Name))
			{
				throw new ArgumentException(Environment.GetResourceString("The hash algorithm name cannot be null or empty."), "hashAlgorithm");
			}
			return new RSAEncryptionPadding(RSAEncryptionPaddingMode.Oaep, hashAlgorithm);
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06001E49 RID: 7753 RVA: 0x00078799 File Offset: 0x00076999
		public RSAEncryptionPaddingMode Mode
		{
			get
			{
				return this._mode;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06001E4A RID: 7754 RVA: 0x000787A1 File Offset: 0x000769A1
		public HashAlgorithmName OaepHashAlgorithm
		{
			get
			{
				return this._oaepHashAlgorithm;
			}
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x000787A9 File Offset: 0x000769A9
		public override int GetHashCode()
		{
			return RSAEncryptionPadding.CombineHashCodes(this._mode.GetHashCode(), this._oaepHashAlgorithm.GetHashCode());
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x0002896B File Offset: 0x00026B6B
		private static int CombineHashCodes(int h1, int h2)
		{
			return ((h1 << 5) + h1) ^ h2;
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x000787D2 File Offset: 0x000769D2
		public override bool Equals(object obj)
		{
			return this.Equals(obj as RSAEncryptionPadding);
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x000787E0 File Offset: 0x000769E0
		public bool Equals(RSAEncryptionPadding other)
		{
			return other != null && this._mode == other._mode && this._oaepHashAlgorithm == other._oaepHashAlgorithm;
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x0007880C File Offset: 0x00076A0C
		public static bool operator ==(RSAEncryptionPadding left, RSAEncryptionPadding right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x0007881D File Offset: 0x00076A1D
		public static bool operator !=(RSAEncryptionPadding left, RSAEncryptionPadding right)
		{
			return !(left == right);
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x00078829 File Offset: 0x00076A29
		public override string ToString()
		{
			return this._mode.ToString() + this._oaepHashAlgorithm.Name;
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x00017FA9 File Offset: 0x000161A9
		internal RSAEncryptionPadding()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04000EFB RID: 3835
		private static readonly RSAEncryptionPadding s_pkcs1 = new RSAEncryptionPadding(RSAEncryptionPaddingMode.Pkcs1, default(HashAlgorithmName));

		// Token: 0x04000EFC RID: 3836
		private static readonly RSAEncryptionPadding s_oaepSHA1 = RSAEncryptionPadding.CreateOaep(HashAlgorithmName.SHA1);

		// Token: 0x04000EFD RID: 3837
		private static readonly RSAEncryptionPadding s_oaepSHA256 = RSAEncryptionPadding.CreateOaep(HashAlgorithmName.SHA256);

		// Token: 0x04000EFE RID: 3838
		private static readonly RSAEncryptionPadding s_oaepSHA384 = RSAEncryptionPadding.CreateOaep(HashAlgorithmName.SHA384);

		// Token: 0x04000EFF RID: 3839
		private static readonly RSAEncryptionPadding s_oaepSHA512 = RSAEncryptionPadding.CreateOaep(HashAlgorithmName.SHA512);

		// Token: 0x04000F00 RID: 3840
		private RSAEncryptionPaddingMode _mode;

		// Token: 0x04000F01 RID: 3841
		private HashAlgorithmName _oaepHashAlgorithm;
	}
}
