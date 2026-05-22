using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000E0 RID: 224
	[Il2CppEagerStaticClassConstruction]
	[DefaultMember("Item")]
	[UsedByNativeCode]
	public struct Vector3Int : IEquatable<Vector3Int>, IFormattable
	{
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x0000D1BC File Offset: 0x0000B3BC
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x0000D1D4 File Offset: 0x0000B3D4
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

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0000D1E0 File Offset: 0x0000B3E0
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x0000D1F8 File Offset: 0x0000B3F8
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

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0000D204 File Offset: 0x0000B404
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x0000D21C File Offset: 0x0000B41C
		public int z
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_Z;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.m_Z = value;
			}
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0000D226 File Offset: 0x0000B426
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Vector3Int(int x, int y, int z)
		{
			this.m_X = x;
			this.m_Y = y;
			this.m_Z = z;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0000D240 File Offset: 0x0000B440
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator ==(Vector3Int lhs, Vector3Int rhs)
		{
			return lhs.x == rhs.x && lhs.y == rhs.y && lhs.z == rhs.z;
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0000D288 File Offset: 0x0000B488
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override bool Equals(object other)
		{
			bool flag = !(other is Vector3Int);
			return !flag && this.Equals((Vector3Int)other);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0000D2BC File Offset: 0x0000B4BC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(Vector3Int other)
		{
			return this == other;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0000D2DC File Offset: 0x0000B4DC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override int GetHashCode()
		{
			int hashCode = this.y.GetHashCode();
			int hashCode2 = this.z.GetHashCode();
			return this.x.GetHashCode() ^ (hashCode << 4) ^ (hashCode >> 28) ^ (hashCode2 >> 4) ^ (hashCode2 << 28);
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0000D32C File Offset: 0x0000B52C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0000D348 File Offset: 0x0000B548
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = formatProvider == null;
			if (flag)
			{
				formatProvider = CultureInfo.InvariantCulture.NumberFormat;
			}
			return UnityString.Format("({0}, {1}, {2})", new object[]
			{
				this.x.ToString(format, formatProvider),
				this.y.ToString(format, formatProvider),
				this.z.ToString(format, formatProvider)
			});
		}

		// Token: 0x04000463 RID: 1123
		private int m_X;

		// Token: 0x04000464 RID: 1124
		private int m_Y;

		// Token: 0x04000465 RID: 1125
		private int m_Z;

		// Token: 0x04000466 RID: 1126
		private static readonly Vector3Int s_Zero = new Vector3Int(0, 0, 0);

		// Token: 0x04000467 RID: 1127
		private static readonly Vector3Int s_One = new Vector3Int(1, 1, 1);

		// Token: 0x04000468 RID: 1128
		private static readonly Vector3Int s_Up = new Vector3Int(0, 1, 0);

		// Token: 0x04000469 RID: 1129
		private static readonly Vector3Int s_Down = new Vector3Int(0, -1, 0);

		// Token: 0x0400046A RID: 1130
		private static readonly Vector3Int s_Left = new Vector3Int(-1, 0, 0);

		// Token: 0x0400046B RID: 1131
		private static readonly Vector3Int s_Right = new Vector3Int(1, 0, 0);

		// Token: 0x0400046C RID: 1132
		private static readonly Vector3Int s_Forward = new Vector3Int(0, 0, 1);

		// Token: 0x0400046D RID: 1133
		private static readonly Vector3Int s_Back = new Vector3Int(0, 0, -1);
	}
}
