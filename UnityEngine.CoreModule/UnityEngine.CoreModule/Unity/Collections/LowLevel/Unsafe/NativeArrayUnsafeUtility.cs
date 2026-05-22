using System;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x0200005D RID: 93
	public static class NativeArrayUnsafeUtility
	{
		// Token: 0x060000B7 RID: 183 RVA: 0x0000339C File Offset: 0x0000159C
		public unsafe static NativeArray<T> ConvertExistingDataToNativeArray<T>(void* dataPointer, int length, Allocator allocator) where T : struct
		{
			return new NativeArray<T>
			{
				m_Buffer = dataPointer,
				m_Length = length,
				m_AllocatorLabel = allocator
			};
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000033D4 File Offset: 0x000015D4
		public unsafe static void* GetUnsafePtr<T>(this NativeArray<T> nativeArray) where T : struct
		{
			return nativeArray.m_Buffer;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000033EC File Offset: 0x000015EC
		public unsafe static void* GetUnsafeReadOnlyPtr<T>(this NativeArray<T> nativeArray) where T : struct
		{
			return nativeArray.m_Buffer;
		}
	}
}
