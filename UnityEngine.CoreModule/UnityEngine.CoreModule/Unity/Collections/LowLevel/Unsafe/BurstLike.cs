using System;
using System.Runtime.CompilerServices;
using Unity.Burst.LowLevel;
using UnityEngine;
using UnityEngine.Bindings;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x0200004C RID: 76
	[StaticAccessor("BurstLike", StaticAccessorType.DoubleColon)]
	[NativeHeader("Runtime/Export/BurstLike/BurstLike.bindings.h")]
	internal static class BurstLike
	{
		// Token: 0x0200004D RID: 77
		internal readonly struct SharedStatic<[IsUnmanaged] T> where T : struct, ValueType
		{
			// Token: 0x060000A8 RID: 168 RVA: 0x000032A9 File Offset: 0x000014A9
			private unsafe SharedStatic(void* buffer)
			{
				this._buffer = buffer;
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x060000A9 RID: 169 RVA: 0x000032B2 File Offset: 0x000014B2
			public ref T Data
			{
				get
				{
					return UnsafeUtility.AsRef<T>(this._buffer);
				}
			}

			// Token: 0x060000AA RID: 170 RVA: 0x000032BF File Offset: 0x000014BF
			public static BurstLike.SharedStatic<T> GetOrCreate<TContext>(uint alignment = 0U)
			{
				return new BurstLike.SharedStatic<T>(BurstLike.SharedStatic.GetOrCreateSharedStaticInternal(BurstRuntime.GetHashCode64<TContext>(), 0L, (uint)UnsafeUtility.SizeOf<T>(), alignment));
			}

			// Token: 0x040000CE RID: 206
			private unsafe readonly void* _buffer;
		}

		// Token: 0x0200004E RID: 78
		internal static class SharedStatic
		{
			// Token: 0x060000AB RID: 171 RVA: 0x000032D8 File Offset: 0x000014D8
			public unsafe static void* GetOrCreateSharedStaticInternal(long getHashCode64, long getSubHashCode64, uint sizeOf, uint alignment)
			{
				Hash128 hash = new Hash128((ulong)getHashCode64, (ulong)getSubHashCode64);
				return BurstCompilerService.GetOrCreateSharedMemory(ref hash, sizeOf, (alignment == 0U) ? 4U : alignment);
			}
		}
	}
}
