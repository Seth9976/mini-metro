using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000CE RID: 206
	[UsedByNativeCode]
	[NativeHeader("Runtime/Utilities/Hash128.h")]
	[NativeHeader("Runtime/Export/Hashing/Hash128.bindings.h")]
	[Serializable]
	public struct Hash128 : IComparable, IComparable<Hash128>, IEquatable<Hash128>
	{
		// Token: 0x060003F8 RID: 1016 RVA: 0x00009337 File Offset: 0x00007537
		public Hash128(ulong u64_0, ulong u64_1)
		{
			this.u64_0 = u64_0;
			this.u64_1 = u64_1;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00009348 File Offset: 0x00007548
		public int CompareTo(Hash128 rhs)
		{
			bool flag = this < rhs;
			int num;
			if (flag)
			{
				num = -1;
			}
			else
			{
				bool flag2 = this > rhs;
				if (flag2)
				{
					num = 1;
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00009384 File Offset: 0x00007584
		public override string ToString()
		{
			return Hash128.Hash128ToStringImpl(this);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x000093A4 File Offset: 0x000075A4
		[FreeFunction("StringToHash128", IsThreadSafe = true)]
		public static Hash128 Parse(string hashString)
		{
			Hash128 hash;
			Hash128.Parse_Injected(hashString, out hash);
			return hash;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x000093BA File Offset: 0x000075BA
		[FreeFunction("Hash128ToString", IsThreadSafe = true)]
		private static string Hash128ToStringImpl(Hash128 hash)
		{
			return Hash128.Hash128ToStringImpl_Injected(ref hash);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x000093C4 File Offset: 0x000075C4
		public override bool Equals(object obj)
		{
			return obj is Hash128 && this == (Hash128)obj;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x000093F4 File Offset: 0x000075F4
		public bool Equals(Hash128 obj)
		{
			return this == obj;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00009414 File Offset: 0x00007614
		public override int GetHashCode()
		{
			return this.u64_0.GetHashCode() ^ this.u64_1.GetHashCode();
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00009440 File Offset: 0x00007640
		public int CompareTo(object obj)
		{
			bool flag = obj == null || !(obj is Hash128);
			int num;
			if (flag)
			{
				num = 1;
			}
			else
			{
				Hash128 hash = (Hash128)obj;
				num = this.CompareTo(hash);
			}
			return num;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0000947C File Offset: 0x0000767C
		public static bool operator ==(Hash128 hash1, Hash128 hash2)
		{
			return hash1.u64_0 == hash2.u64_0 && hash1.u64_1 == hash2.u64_1;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x000094B0 File Offset: 0x000076B0
		public static bool operator <(Hash128 x, Hash128 y)
		{
			bool flag = x.u64_0 != y.u64_0;
			bool flag2;
			if (flag)
			{
				flag2 = x.u64_0 < y.u64_0;
			}
			else
			{
				flag2 = x.u64_1 < y.u64_1;
			}
			return flag2;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x000094F8 File Offset: 0x000076F8
		public static bool operator >(Hash128 x, Hash128 y)
		{
			bool flag = x < y;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = x == y;
				flag2 = !flag3;
			}
			return flag2;
		}

		// Token: 0x06000404 RID: 1028
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Parse_Injected(string hashString, out Hash128 ret);

		// Token: 0x06000405 RID: 1029
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string Hash128ToStringImpl_Injected(ref Hash128 hash);

		// Token: 0x040002C0 RID: 704
		internal ulong u64_0;

		// Token: 0x040002C1 RID: 705
		internal ulong u64_1;
	}
}
