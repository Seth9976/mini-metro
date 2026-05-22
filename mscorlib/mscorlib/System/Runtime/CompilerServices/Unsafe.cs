using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020005B9 RID: 1465
	internal static class Unsafe
	{
		// Token: 0x06002BFD RID: 11261 RVA: 0x000ABE1B File Offset: 0x000AA01B
		public static ref T Add<T>(ref T source, int elementOffset)
		{
			return (ref source) + (IntPtr)elementOffset * (IntPtr)sizeof(T);
		}

		// Token: 0x06002BFE RID: 11262 RVA: 0x000ABE28 File Offset: 0x000AA028
		public static ref T Add<T>(ref T source, IntPtr elementOffset)
		{
			return (ref source) + elementOffset * (IntPtr)sizeof(T);
		}

		// Token: 0x06002BFF RID: 11263 RVA: 0x000ABE1B File Offset: 0x000AA01B
		public unsafe static void* Add<T>(void* source, int elementOffset)
		{
			return (void*)((byte*)source + (IntPtr)elementOffset * (IntPtr)sizeof(T));
		}

		// Token: 0x06002C00 RID: 11264 RVA: 0x000ABE34 File Offset: 0x000AA034
		public static ref T AddByteOffset<T>(ref T source, IntPtr byteOffset)
		{
			return (ref source) + byteOffset;
		}

		// Token: 0x06002C01 RID: 11265 RVA: 0x000331A7 File Offset: 0x000313A7
		public static bool AreSame<T>(ref T left, ref T right)
		{
			return (ref left) == (ref right);
		}

		// Token: 0x06002C02 RID: 11266 RVA: 0x000025B1 File Offset: 0x000007B1
		public static T As<T>(object o) where T : class
		{
			return o;
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x000025B1 File Offset: 0x000007B1
		public static ref TTo As<TFrom, TTo>(ref TFrom source)
		{
			return ref source;
		}

		// Token: 0x06002C04 RID: 11268 RVA: 0x000ABE39 File Offset: 0x000AA039
		public unsafe static void* AsPointer<T>(ref T value)
		{
			return (void*)(&value);
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x000025B1 File Offset: 0x000007B1
		public unsafe static ref T AsRef<T>(void* source)
		{
			return ref *(T*)source;
		}

		// Token: 0x06002C06 RID: 11270 RVA: 0x000025B1 File Offset: 0x000007B1
		public static ref T AsRef<T>(in T source)
		{
			return ref source;
		}

		// Token: 0x06002C07 RID: 11271 RVA: 0x000ABE3D File Offset: 0x000AA03D
		public static void InitBlockUnaligned(ref byte startAddress, byte value, uint byteCount)
		{
			initblk(ref startAddress, value, byteCount);
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x000ABE47 File Offset: 0x000AA047
		public unsafe static T Read<T>(void* source)
		{
			return *(T*)source;
		}

		// Token: 0x06002C09 RID: 11273 RVA: 0x000ABE4F File Offset: 0x000AA04F
		public static T ReadUnaligned<T>(ref byte source)
		{
			return source;
		}

		// Token: 0x06002C0A RID: 11274 RVA: 0x000ABE5A File Offset: 0x000AA05A
		public static int SizeOf<T>()
		{
			return sizeof(T);
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x000ABE62 File Offset: 0x000AA062
		public static void WriteUnaligned<T>(ref byte destination, T value)
		{
			destination = value;
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x000ABE6E File Offset: 0x000AA06E
		public static bool IsAddressLessThan<T>(ref T left, ref T right)
		{
			return (ref left) < (ref right);
		}

		// Token: 0x06002C0D RID: 11277 RVA: 0x000ABE74 File Offset: 0x000AA074
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static ref T AddByteOffset<T>(ref T source, ulong byteOffset)
		{
			return Unsafe.AddByteOffset<T>(ref source, (IntPtr)byteOffset);
		}
	}
}
