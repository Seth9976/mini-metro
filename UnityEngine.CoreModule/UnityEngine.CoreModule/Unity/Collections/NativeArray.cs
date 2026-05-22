using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Internal;

namespace Unity.Collections
{
	// Token: 0x02000040 RID: 64
	[DebuggerDisplay("Length = {m_Length}")]
	[NativeContainerSupportsDeallocateOnJobCompletion]
	[NativeContainerSupportsMinMaxWriteRestriction]
	[NativeContainer]
	[NativeContainerSupportsDeferredConvertListToArray]
	[DebuggerTypeProxy(typeof(NativeArrayDebugView<>))]
	public struct NativeArray<T> : IDisposable, IEnumerable<T>, IEnumerable, IEquatable<NativeArray<T>> where T : struct
	{
		// Token: 0x06000065 RID: 101 RVA: 0x000029A4 File Offset: 0x00000BA4
		public NativeArray(int length, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.ClearMemory)
		{
			NativeArray<T>.Allocate(length, allocator, out this);
			bool flag = (options & NativeArrayOptions.ClearMemory) == NativeArrayOptions.ClearMemory;
			if (flag)
			{
				UnsafeUtility.MemClear(this.m_Buffer, (long)this.Length * (long)UnsafeUtility.SizeOf<T>());
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000029DF File Offset: 0x00000BDF
		public NativeArray(T[] array, Allocator allocator)
		{
			NativeArray<T>.Allocate(array.Length, allocator, out this);
			NativeArray<T>.Copy(array, this);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000029FC File Offset: 0x00000BFC
		private static void Allocate(int length, Allocator allocator, out NativeArray<T> array)
		{
			long num = (long)UnsafeUtility.SizeOf<T>() * (long)length;
			array = default(NativeArray<T>);
			array.m_Buffer = UnsafeUtility.MallocTracked(num, UnsafeUtility.AlignOf<T>(), allocator, 0);
			array.m_Length = length;
			array.m_AllocatorLabel = allocator;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002A3C File Offset: 0x00000C3C
		public int Length
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_Length;
			}
		}

		// Token: 0x1700000E RID: 14
		public T this[int index]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return UnsafeUtility.ReadArrayElement<T>(this.m_Buffer, index);
			}
			[WriteAccessRequired]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				UnsafeUtility.WriteArrayElement<T>(this.m_Buffer, index, value);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002A83 File Offset: 0x00000C83
		public bool IsCreated
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_Buffer != null;
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002A94 File Offset: 0x00000C94
		[WriteAccessRequired]
		public void Dispose()
		{
			bool flag = !this.IsCreated;
			if (!flag)
			{
				bool flag2 = this.m_AllocatorLabel == Allocator.Invalid;
				if (flag2)
				{
					throw new InvalidOperationException("The NativeArray can not be Disposed because it was not allocated with a valid allocator.");
				}
				bool flag3 = this.m_AllocatorLabel > Allocator.None;
				if (flag3)
				{
					UnsafeUtility.FreeTracked(this.m_Buffer, this.m_AllocatorLabel);
					this.m_AllocatorLabel = Allocator.Invalid;
				}
				this.m_Buffer = null;
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002AFC File Offset: 0x00000CFC
		public T[] ToArray()
		{
			T[] array = new T[this.Length];
			NativeArray<T>.Copy(this, array, this.Length);
			return array;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002B30 File Offset: 0x00000D30
		public NativeArray<T>.Enumerator GetEnumerator()
		{
			return new NativeArray<T>.Enumerator(ref this);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00002B48 File Offset: 0x00000D48
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return new NativeArray<T>.Enumerator(ref this);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00002B68 File Offset: 0x00000D68
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002B88 File Offset: 0x00000D88
		public bool Equals(NativeArray<T> other)
		{
			return this.m_Buffer == other.m_Buffer && this.m_Length == other.m_Length;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002BBC File Offset: 0x00000DBC
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is NativeArray<T> && this.Equals((NativeArray<T>)obj);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002BF4 File Offset: 0x00000DF4
		public override int GetHashCode()
		{
			return (this.m_Buffer * 397) ^ this.m_Length;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00002C1B File Offset: 0x00000E1B
		public static void Copy(T[] src, NativeArray<T> dst)
		{
			NativeArray<T>.CopySafe(src, 0, dst, 0, src.Length);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00002C2B File Offset: 0x00000E2B
		public static void Copy(NativeArray<T> src, NativeArray<T> dst, int length)
		{
			NativeArray<T>.CopySafe(src, 0, dst, 0, length);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00002C39 File Offset: 0x00000E39
		public static void Copy(NativeArray<T> src, T[] dst, int length)
		{
			NativeArray<T>.CopySafe(src, 0, dst, 0, length);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00002C47 File Offset: 0x00000E47
		private unsafe static void CopySafe(NativeArray<T> src, int srcIndex, NativeArray<T> dst, int dstIndex, int length)
		{
			UnsafeUtility.MemCpy((void*)((byte*)dst.m_Buffer + dstIndex * UnsafeUtility.SizeOf<T>()), (void*)((byte*)src.m_Buffer + srcIndex * UnsafeUtility.SizeOf<T>()), (long)(length * UnsafeUtility.SizeOf<T>()));
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00002C78 File Offset: 0x00000E78
		private unsafe static void CopySafe(T[] src, int srcIndex, NativeArray<T> dst, int dstIndex, int length)
		{
			GCHandle gchandle = GCHandle.Alloc(src, GCHandleType.Pinned);
			IntPtr intPtr = gchandle.AddrOfPinnedObject();
			UnsafeUtility.MemCpy((void*)((byte*)dst.m_Buffer + dstIndex * UnsafeUtility.SizeOf<T>()), (void*)((byte*)(void*)intPtr + srcIndex * UnsafeUtility.SizeOf<T>()), (long)(length * UnsafeUtility.SizeOf<T>()));
			gchandle.Free();
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002CCC File Offset: 0x00000ECC
		private unsafe static void CopySafe(NativeArray<T> src, int srcIndex, T[] dst, int dstIndex, int length)
		{
			GCHandle gchandle = GCHandle.Alloc(dst, GCHandleType.Pinned);
			IntPtr intPtr = gchandle.AddrOfPinnedObject();
			UnsafeUtility.MemCpy((void*)((byte*)(void*)intPtr + dstIndex * UnsafeUtility.SizeOf<T>()), (void*)((byte*)src.m_Buffer + srcIndex * UnsafeUtility.SizeOf<T>()), (long)(length * UnsafeUtility.SizeOf<T>()));
			gchandle.Free();
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002D20 File Offset: 0x00000F20
		public NativeArray<T>.ReadOnly AsReadOnly()
		{
			return new NativeArray<T>.ReadOnly(this.m_Buffer, this.m_Length);
		}

		// Token: 0x040000BB RID: 187
		[NativeDisableUnsafePtrRestriction]
		internal unsafe void* m_Buffer;

		// Token: 0x040000BC RID: 188
		internal int m_Length;

		// Token: 0x040000BD RID: 189
		internal Allocator m_AllocatorLabel;

		// Token: 0x02000041 RID: 65
		[ExcludeFromDocs]
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			// Token: 0x0600007B RID: 123 RVA: 0x00002D43 File Offset: 0x00000F43
			public Enumerator(ref NativeArray<T> array)
			{
				this.m_Array = array;
				this.m_Index = -1;
				this.value = default(T);
			}

			// Token: 0x0600007C RID: 124 RVA: 0x00002D65 File Offset: 0x00000F65
			public void Dispose()
			{
			}

			// Token: 0x0600007D RID: 125 RVA: 0x00002D68 File Offset: 0x00000F68
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool MoveNext()
			{
				this.m_Index++;
				bool flag = this.m_Index < this.m_Array.m_Length;
				bool flag2;
				if (flag)
				{
					this.value = UnsafeUtility.ReadArrayElement<T>(this.m_Array.m_Buffer, this.m_Index);
					flag2 = true;
				}
				else
				{
					this.value = default(T);
					flag2 = false;
				}
				return flag2;
			}

			// Token: 0x0600007E RID: 126 RVA: 0x00002DCD File Offset: 0x00000FCD
			public void Reset()
			{
				this.m_Index = -1;
			}

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x0600007F RID: 127 RVA: 0x00002DD8 File Offset: 0x00000FD8
			public T Current
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return this.value;
				}
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x06000080 RID: 128 RVA: 0x00002DF0 File Offset: 0x00000FF0
			object IEnumerator.Current
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return this.Current;
				}
			}

			// Token: 0x040000BE RID: 190
			private NativeArray<T> m_Array;

			// Token: 0x040000BF RID: 191
			private int m_Index;

			// Token: 0x040000C0 RID: 192
			private T value;
		}

		// Token: 0x02000042 RID: 66
		[NativeContainer]
		[DebuggerTypeProxy(typeof(NativeArrayReadOnlyDebugView<>))]
		[DebuggerDisplay("Length = {Length}")]
		[NativeContainerIsReadOnly]
		public struct ReadOnly : IEnumerable<T>, IEnumerable
		{
			// Token: 0x06000081 RID: 129 RVA: 0x00002E0D File Offset: 0x0000100D
			internal unsafe ReadOnly(void* buffer, int length)
			{
				this.m_Buffer = buffer;
				this.m_Length = length;
			}

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x06000082 RID: 130 RVA: 0x00002E20 File Offset: 0x00001020
			public int Length
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return this.m_Length;
				}
			}

			// Token: 0x17000013 RID: 19
			public T this[int index]
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return UnsafeUtility.ReadArrayElement<T>(this.m_Buffer, index);
				}
			}

			// Token: 0x06000084 RID: 132 RVA: 0x00002E58 File Offset: 0x00001058
			public NativeArray<T>.ReadOnly.Enumerator GetEnumerator()
			{
				return new NativeArray<T>.ReadOnly.Enumerator(in this);
			}

			// Token: 0x06000085 RID: 133 RVA: 0x00002E70 File Offset: 0x00001070
			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06000086 RID: 134 RVA: 0x00002E90 File Offset: 0x00001090
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x040000C1 RID: 193
			[NativeDisableUnsafePtrRestriction]
			internal unsafe void* m_Buffer;

			// Token: 0x040000C2 RID: 194
			internal int m_Length;

			// Token: 0x02000043 RID: 67
			[ExcludeFromDocs]
			public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
			{
				// Token: 0x06000087 RID: 135 RVA: 0x00002EAD File Offset: 0x000010AD
				public Enumerator(in NativeArray<T>.ReadOnly array)
				{
					this.m_Array = array;
					this.m_Index = -1;
					this.value = default(T);
				}

				// Token: 0x06000088 RID: 136 RVA: 0x00002D65 File Offset: 0x00000F65
				public void Dispose()
				{
				}

				// Token: 0x06000089 RID: 137 RVA: 0x00002ED0 File Offset: 0x000010D0
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public bool MoveNext()
				{
					this.m_Index++;
					bool flag = this.m_Index < this.m_Array.m_Length;
					bool flag2;
					if (flag)
					{
						this.value = UnsafeUtility.ReadArrayElement<T>(this.m_Array.m_Buffer, this.m_Index);
						flag2 = true;
					}
					else
					{
						this.value = default(T);
						flag2 = false;
					}
					return flag2;
				}

				// Token: 0x0600008A RID: 138 RVA: 0x00002F35 File Offset: 0x00001135
				public void Reset()
				{
					this.m_Index = -1;
				}

				// Token: 0x17000014 RID: 20
				// (get) Token: 0x0600008B RID: 139 RVA: 0x00002F3F File Offset: 0x0000113F
				public T Current
				{
					[MethodImpl(MethodImplOptions.AggressiveInlining)]
					get
					{
						return this.value;
					}
				}

				// Token: 0x17000015 RID: 21
				// (get) Token: 0x0600008C RID: 140 RVA: 0x00002F47 File Offset: 0x00001147
				object IEnumerator.Current
				{
					get
					{
						return this.Current;
					}
				}

				// Token: 0x040000C3 RID: 195
				private NativeArray<T>.ReadOnly m_Array;

				// Token: 0x040000C4 RID: 196
				private int m_Index;

				// Token: 0x040000C5 RID: 197
				private T value;
			}
		}
	}
}
