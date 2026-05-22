using System;

namespace Steamworks
{
	// Token: 0x020001DD RID: 477
	[Serializable]
	public struct AccountID_t : IEquatable<AccountID_t>, IComparable<AccountID_t>
	{
		// Token: 0x06000B60 RID: 2912 RVA: 0x00010070 File Offset: 0x0000E270
		public AccountID_t(uint value)
		{
			this.m_AccountID = value;
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x00010079 File Offset: 0x0000E279
		public override string ToString()
		{
			return this.m_AccountID.ToString();
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x00010086 File Offset: 0x0000E286
		public override bool Equals(object other)
		{
			return other is AccountID_t && this == (AccountID_t)other;
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x000100A3 File Offset: 0x0000E2A3
		public override int GetHashCode()
		{
			return this.m_AccountID.GetHashCode();
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x000100B0 File Offset: 0x0000E2B0
		public static bool operator ==(AccountID_t x, AccountID_t y)
		{
			return x.m_AccountID == y.m_AccountID;
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x000100C0 File Offset: 0x0000E2C0
		public static bool operator !=(AccountID_t x, AccountID_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x000100CC File Offset: 0x0000E2CC
		public static explicit operator AccountID_t(uint value)
		{
			return new AccountID_t(value);
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x000100D4 File Offset: 0x0000E2D4
		public static explicit operator uint(AccountID_t that)
		{
			return that.m_AccountID;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x000100B0 File Offset: 0x0000E2B0
		public bool Equals(AccountID_t other)
		{
			return this.m_AccountID == other.m_AccountID;
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x000100DC File Offset: 0x0000E2DC
		public int CompareTo(AccountID_t other)
		{
			return this.m_AccountID.CompareTo(other.m_AccountID);
		}

		// Token: 0x04000B92 RID: 2962
		public uint m_AccountID;
	}
}
