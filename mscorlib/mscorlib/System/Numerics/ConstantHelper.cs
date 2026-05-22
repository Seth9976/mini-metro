using System;
using System.Runtime.CompilerServices;

namespace System.Numerics
{
	// Token: 0x0200067D RID: 1661
	internal class ConstantHelper
	{
		// Token: 0x06003499 RID: 13465 RVA: 0x000C3424 File Offset: 0x000C1624
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static byte GetByteWithAllBitsSet()
		{
			byte b = 0;
			*(&b) = byte.MaxValue;
			return b;
		}

		// Token: 0x0600349A RID: 13466 RVA: 0x000C3440 File Offset: 0x000C1640
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static sbyte GetSByteWithAllBitsSet()
		{
			sbyte b = 0;
			*(&b) = -1;
			return b;
		}

		// Token: 0x0600349B RID: 13467 RVA: 0x000C3458 File Offset: 0x000C1658
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static ushort GetUInt16WithAllBitsSet()
		{
			ushort num = 0;
			*(&num) = ushort.MaxValue;
			return num;
		}

		// Token: 0x0600349C RID: 13468 RVA: 0x000C3474 File Offset: 0x000C1674
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static short GetInt16WithAllBitsSet()
		{
			short num = 0;
			*(&num) = -1;
			return num;
		}

		// Token: 0x0600349D RID: 13469 RVA: 0x000C348C File Offset: 0x000C168C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static uint GetUInt32WithAllBitsSet()
		{
			uint num = 0U;
			*(&num) = uint.MaxValue;
			return num;
		}

		// Token: 0x0600349E RID: 13470 RVA: 0x000C34A4 File Offset: 0x000C16A4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int GetInt32WithAllBitsSet()
		{
			int num = 0;
			*(&num) = -1;
			return num;
		}

		// Token: 0x0600349F RID: 13471 RVA: 0x000C34BC File Offset: 0x000C16BC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static ulong GetUInt64WithAllBitsSet()
		{
			ulong num = 0UL;
			*(&num) = ulong.MaxValue;
			return num;
		}

		// Token: 0x060034A0 RID: 13472 RVA: 0x000C34D4 File Offset: 0x000C16D4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static long GetInt64WithAllBitsSet()
		{
			long num = 0L;
			*(&num) = -1L;
			return num;
		}

		// Token: 0x060034A1 RID: 13473 RVA: 0x000C34EC File Offset: 0x000C16EC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static float GetSingleWithAllBitsSet()
		{
			float num = 0f;
			*(int*)(&num) = -1;
			return num;
		}

		// Token: 0x060034A2 RID: 13474 RVA: 0x000C3508 File Offset: 0x000C1708
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static double GetDoubleWithAllBitsSet()
		{
			double num = 0.0;
			*(long*)(&num) = -1L;
			return num;
		}
	}
}
