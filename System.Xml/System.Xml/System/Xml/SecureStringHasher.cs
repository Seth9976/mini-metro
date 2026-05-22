using System;
using System.Collections.Generic;
using System.Reflection;

namespace System.Xml
{
	// Token: 0x02000031 RID: 49
	internal class SecureStringHasher : IEqualityComparer<string>
	{
		// Token: 0x0600010A RID: 266 RVA: 0x00005A17 File Offset: 0x00003C17
		public SecureStringHasher()
		{
			this.hashCodeRandomizer = Environment.TickCount;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00005A2A File Offset: 0x00003C2A
		public bool Equals(string x, string y)
		{
			return string.Equals(x, y, StringComparison.Ordinal);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00005A34 File Offset: 0x00003C34
		public int GetHashCode(string key)
		{
			if (SecureStringHasher.hashCodeDelegate == null)
			{
				SecureStringHasher.hashCodeDelegate = SecureStringHasher.GetHashCodeDelegate();
			}
			return SecureStringHasher.hashCodeDelegate(key, key.Length, (long)this.hashCodeRandomizer);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00005A60 File Offset: 0x00003C60
		private static int GetHashCodeOfString(string key, int sLen, long additionalEntropy)
		{
			int num = (int)additionalEntropy;
			for (int i = 0; i < key.Length; i++)
			{
				num += (num << 7) ^ (int)key[i];
			}
			num -= num >> 17;
			num -= num >> 11;
			return num - (num >> 5);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00005AA4 File Offset: 0x00003CA4
		private static SecureStringHasher.HashCodeOfStringDelegate GetHashCodeDelegate()
		{
			MethodInfo method = typeof(string).GetMethod("InternalMarvin32HashString", BindingFlags.Static | BindingFlags.NonPublic);
			if (method != null)
			{
				return (SecureStringHasher.HashCodeOfStringDelegate)Delegate.CreateDelegate(typeof(SecureStringHasher.HashCodeOfStringDelegate), method);
			}
			return new SecureStringHasher.HashCodeOfStringDelegate(SecureStringHasher.GetHashCodeOfString);
		}

		// Token: 0x04000090 RID: 144
		private static SecureStringHasher.HashCodeOfStringDelegate hashCodeDelegate;

		// Token: 0x04000091 RID: 145
		private int hashCodeRandomizer;

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x06000110 RID: 272
		private delegate int HashCodeOfStringDelegate(string s, int sLen, long additionalEntropy);
	}
}
