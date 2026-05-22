using System;

namespace System.Security.Cryptography
{
	// Token: 0x0200036D RID: 877
	public readonly struct HashAlgorithmName : IEquatable<HashAlgorithmName>
	{
		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06001E35 RID: 7733 RVA: 0x0007867E File Offset: 0x0007687E
		public static HashAlgorithmName MD5
		{
			get
			{
				return new HashAlgorithmName("MD5");
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06001E36 RID: 7734 RVA: 0x0007868A File Offset: 0x0007688A
		public static HashAlgorithmName SHA1
		{
			get
			{
				return new HashAlgorithmName("SHA1");
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06001E37 RID: 7735 RVA: 0x00078696 File Offset: 0x00076896
		public static HashAlgorithmName SHA256
		{
			get
			{
				return new HashAlgorithmName("SHA256");
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x000786A2 File Offset: 0x000768A2
		public static HashAlgorithmName SHA384
		{
			get
			{
				return new HashAlgorithmName("SHA384");
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06001E39 RID: 7737 RVA: 0x000786AE File Offset: 0x000768AE
		public static HashAlgorithmName SHA512
		{
			get
			{
				return new HashAlgorithmName("SHA512");
			}
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x000786BA File Offset: 0x000768BA
		public HashAlgorithmName(string name)
		{
			this._name = name;
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06001E3B RID: 7739 RVA: 0x000786C3 File Offset: 0x000768C3
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x000786CB File Offset: 0x000768CB
		public override string ToString()
		{
			return this._name ?? string.Empty;
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x000786DC File Offset: 0x000768DC
		public override bool Equals(object obj)
		{
			return obj is HashAlgorithmName && this.Equals((HashAlgorithmName)obj);
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x000786F4 File Offset: 0x000768F4
		public bool Equals(HashAlgorithmName other)
		{
			return this._name == other._name;
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x00078707 File Offset: 0x00076907
		public override int GetHashCode()
		{
			if (this._name != null)
			{
				return this._name.GetHashCode();
			}
			return 0;
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x0007871E File Offset: 0x0007691E
		public static bool operator ==(HashAlgorithmName left, HashAlgorithmName right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x00078728 File Offset: 0x00076928
		public static bool operator !=(HashAlgorithmName left, HashAlgorithmName right)
		{
			return !(left == right);
		}

		// Token: 0x04000EFA RID: 3834
		private readonly string _name;
	}
}
