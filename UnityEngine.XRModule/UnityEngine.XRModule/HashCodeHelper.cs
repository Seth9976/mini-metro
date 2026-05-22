using System;

namespace UnityEngine.XR
{
	// Token: 0x02000018 RID: 24
	internal static class HashCodeHelper
	{
		// Token: 0x0600002B RID: 43 RVA: 0x0000271C File Offset: 0x0000091C
		public static int Combine(int hash1, int hash2)
		{
			return hash1 * 486187739 + hash2;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002738 File Offset: 0x00000938
		public static int Combine(int hash1, int hash2, int hash3)
		{
			return HashCodeHelper.Combine(HashCodeHelper.Combine(hash1, hash2), hash3);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002747 File Offset: 0x00000947
		public static int Combine(int hash1, int hash2, int hash3, int hash4)
		{
			return HashCodeHelper.Combine(HashCodeHelper.Combine(hash1, hash2, hash3), hash4);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002757 File Offset: 0x00000957
		public static int Combine(int hash1, int hash2, int hash3, int hash4, int hash5)
		{
			return HashCodeHelper.Combine(HashCodeHelper.Combine(hash1, hash2, hash3, hash4), hash5);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002769 File Offset: 0x00000969
		public static int Combine(int hash1, int hash2, int hash3, int hash4, int hash5, int hash6)
		{
			return HashCodeHelper.Combine(HashCodeHelper.Combine(hash1, hash2, hash3, hash4, hash5), hash6);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000277D File Offset: 0x0000097D
		public static int Combine(int hash1, int hash2, int hash3, int hash4, int hash5, int hash6, int hash7)
		{
			return HashCodeHelper.Combine(HashCodeHelper.Combine(hash1, hash2, hash3, hash4, hash5, hash6), hash7);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002793 File Offset: 0x00000993
		public static int Combine(int hash1, int hash2, int hash3, int hash4, int hash5, int hash6, int hash7, int hash8)
		{
			return HashCodeHelper.Combine(HashCodeHelper.Combine(hash1, hash2, hash3, hash4, hash5, hash6, hash7), hash8);
		}
	}
}
