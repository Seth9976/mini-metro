using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000DF RID: 223
	[DefaultMember("Item")]
	[NativeType("Runtime/Math/Vector2Int.h")]
	[UsedByNativeCode]
	[Il2CppEagerStaticClassConstruction]
	public struct Vector2Int : IEquatable<Vector2Int>, IFormattable
	{
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x0000CF68 File Offset: 0x0000B168
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x0000CF80 File Offset: 0x0000B180
		public int x
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_X;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.m_X = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x0000CF8C File Offset: 0x0000B18C
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x0000CFA4 File Offset: 0x0000B1A4
		public int y
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_Y;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.m_Y = value;
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0000CFAE File Offset: 0x0000B1AE
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Vector2Int(int x, int y)
		{
			this.m_X = x;
			this.m_Y = y;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0000CFC0 File Offset: 0x0000B1C0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static implicit operator Vector2(Vector2Int v)
		{
			return new Vector2((float)v.x, (float)v.y);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0000CFE8 File Offset: 0x0000B1E8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2Int FloorToInt(Vector2 v)
		{
			return new Vector2Int(Mathf.FloorToInt(v.x), Mathf.FloorToInt(v.y));
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0000D018 File Offset: 0x0000B218
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator ==(Vector2Int lhs, Vector2Int rhs)
		{
			return lhs.x == rhs.x && lhs.y == rhs.y;
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0000D050 File Offset: 0x0000B250
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override bool Equals(object other)
		{
			bool flag = !(other is Vector2Int);
			return !flag && this.Equals((Vector2Int)other);
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0000D084 File Offset: 0x0000B284
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(Vector2Int other)
		{
			return this.x == other.x && this.y == other.y;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0000D0B8 File Offset: 0x0000B2B8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ (this.y.GetHashCode() << 2);
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0000D0EC File Offset: 0x0000B2EC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0000D108 File Offset: 0x0000B308
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = formatProvider == null;
			if (flag)
			{
				formatProvider = CultureInfo.InvariantCulture.NumberFormat;
			}
			return UnityString.Format("({0}, {1})", new object[]
			{
				this.x.ToString(format, formatProvider),
				this.y.ToString(format, formatProvider)
			});
		}

		// Token: 0x0400045B RID: 1115
		private int m_X;

		// Token: 0x0400045C RID: 1116
		private int m_Y;

		// Token: 0x0400045D RID: 1117
		private static readonly Vector2Int s_Zero = new Vector2Int(0, 0);

		// Token: 0x0400045E RID: 1118
		private static readonly Vector2Int s_One = new Vector2Int(1, 1);

		// Token: 0x0400045F RID: 1119
		private static readonly Vector2Int s_Up = new Vector2Int(0, 1);

		// Token: 0x04000460 RID: 1120
		private static readonly Vector2Int s_Down = new Vector2Int(0, -1);

		// Token: 0x04000461 RID: 1121
		private static readonly Vector2Int s_Left = new Vector2Int(-1, 0);

		// Token: 0x04000462 RID: 1122
		private static readonly Vector2Int s_Right = new Vector2Int(1, 0);
	}
}
