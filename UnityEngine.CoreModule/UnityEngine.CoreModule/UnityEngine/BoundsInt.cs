using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200008B RID: 139
	[UsedByNativeCode]
	public struct BoundsInt : IEquatable<BoundsInt>, IFormattable
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00005328 File Offset: 0x00003528
		// (set) Token: 0x0600019D RID: 413 RVA: 0x00005340 File Offset: 0x00003540
		public Vector3Int position
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_Position;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.m_Position = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600019E RID: 414 RVA: 0x0000534C File Offset: 0x0000354C
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00005364 File Offset: 0x00003564
		public Vector3Int size
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_Size;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.m_Size = value;
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000536E File Offset: 0x0000356E
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public BoundsInt(Vector3Int position, Vector3Int size)
		{
			this.m_Position = position;
			this.m_Size = size;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00005380 File Offset: 0x00003580
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000539C File Offset: 0x0000359C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = formatProvider == null;
			if (flag)
			{
				formatProvider = CultureInfo.InvariantCulture.NumberFormat;
			}
			return UnityString.Format("Position: {0}, Size: {1}", new object[]
			{
				this.m_Position.ToString(format, formatProvider),
				this.m_Size.ToString(format, formatProvider)
			});
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000053F4 File Offset: 0x000035F4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override bool Equals(object other)
		{
			bool flag = !(other is BoundsInt);
			return !flag && this.Equals((BoundsInt)other);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00005428 File Offset: 0x00003628
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(BoundsInt other)
		{
			return this.m_Position.Equals(other.m_Position) && this.m_Size.Equals(other.m_Size);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00005464 File Offset: 0x00003664
		public override int GetHashCode()
		{
			return this.m_Position.GetHashCode() ^ (this.m_Size.GetHashCode() << 2);
		}

		// Token: 0x040001A0 RID: 416
		private Vector3Int m_Position;

		// Token: 0x040001A1 RID: 417
		private Vector3Int m_Size;
	}
}
