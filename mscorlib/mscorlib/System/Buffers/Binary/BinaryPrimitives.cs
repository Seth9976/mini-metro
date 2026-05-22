using System;
using System.Runtime.CompilerServices;

namespace System.Buffers.Binary
{
	// Token: 0x02000776 RID: 1910
	public static class BinaryPrimitives
	{
		// Token: 0x06003D7B RID: 15739 RVA: 0x000EA572 File Offset: 0x000E8772
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static short ReverseEndianness(short value)
		{
			return (short)(((int)(value & 255) << 8) | (((int)value & 65280) >> 8));
		}

		// Token: 0x06003D7C RID: 15740 RVA: 0x000EA588 File Offset: 0x000E8788
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int ReverseEndianness(int value)
		{
			return (int)BinaryPrimitives.ReverseEndianness((uint)value);
		}

		// Token: 0x06003D7D RID: 15741 RVA: 0x000EA590 File Offset: 0x000E8790
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long ReverseEndianness(long value)
		{
			return (long)BinaryPrimitives.ReverseEndianness((ulong)value);
		}

		// Token: 0x06003D7E RID: 15742 RVA: 0x000EA598 File Offset: 0x000E8798
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ushort ReverseEndianness(ushort value)
		{
			return (ushort)((value >> 8) + ((int)value << 8));
		}

		// Token: 0x06003D7F RID: 15743 RVA: 0x000EA5A4 File Offset: 0x000E87A4
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint ReverseEndianness(uint value)
		{
			uint num = value & 16711935U;
			uint num2 = value & 4278255360U;
			return ((num >> 8) | (num << 24)) + ((num2 << 8) | (num2 >> 24));
		}

		// Token: 0x06003D80 RID: 15744 RVA: 0x000EA5D2 File Offset: 0x000E87D2
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong ReverseEndianness(ulong value)
		{
			return ((ulong)BinaryPrimitives.ReverseEndianness((uint)value) << 32) + (ulong)BinaryPrimitives.ReverseEndianness((uint)(value >> 32));
		}
	}
}
