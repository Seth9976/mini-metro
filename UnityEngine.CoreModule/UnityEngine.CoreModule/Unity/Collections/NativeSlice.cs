using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Internal;

namespace Unity.Collections
{
	// Token: 0x02000049 RID: 73
	[NativeContainer]
	[NativeContainerSupportsMinMaxWriteRestriction]
	[DebuggerTypeProxy(typeof(NativeSliceDebugView<>))]
	[DebuggerDisplay("Length = {Length}")]
	public struct NativeSlice<T> : IEnumerable<T>, IEnumerable, IEquatable<NativeSlice<T>> where T : struct
	{
		// Token: 0x06000092 RID: 146 RVA: 0x00002FBA File Offset: 0x000011BA
		public NativeSlice(NativeSlice<T> slice, int start, int length)
		{
			this.m_Stride = slice.m_Stride;
			this.m_Buffer = slice.m_Buffer + this.m_Stride * start;
			this.m_Length = length;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002FE5 File Offset: 0x000011E5
		public NativeSlice(NativeArray<T> array)
		{
			this = new NativeSlice<T>(array, 0, array.Length);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00002FF8 File Offset: 0x000011F8
		public static implicit operator NativeSlice<T>(NativeArray<T> array)
		{
			return new NativeSlice<T>(array);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00003010 File Offset: 0x00001210
		public unsafe NativeSlice(NativeArray<T> array, int start, int length)
		{
			this.m_Stride = UnsafeUtility.SizeOf<T>();
			byte* ptr = (byte*)array.m_Buffer + this.m_Stride * start;
			this.m_Buffer = ptr;
			this.m_Length = length;
		}

		// Token: 0x17000016 RID: 22
		public unsafe T this[int index]
		{
			get
			{
				return UnsafeUtility.ReadArrayElementWithStride<T>((void*)this.m_Buffer, index, this.m_Stride);
			}
			[WriteAccessRequired]
			set
			{
				UnsafeUtility.WriteArrayElementWithStride<T>((void*)this.m_Buffer, index, this.m_Stride, value);
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00003083 File Offset: 0x00001283
		[WriteAccessRequired]
		public void CopyFrom(NativeSlice<T> slice)
		{
			UnsafeUtility.MemCpyStride(this.GetUnsafePtr<T>(), this.Stride, slice.GetUnsafeReadOnlyPtr<T>(), slice.Stride, UnsafeUtility.SizeOf<T>(), this.m_Length);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000030B8 File Offset: 0x000012B8
		[WriteAccessRequired]
		public unsafe void CopyFrom(T[] array)
		{
			GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			IntPtr intPtr = gchandle.AddrOfPinnedObject();
			int num = UnsafeUtility.SizeOf<T>();
			UnsafeUtility.MemCpyStride(this.GetUnsafePtr<T>(), this.Stride, (void*)intPtr, num, num, this.m_Length);
			gchandle.Free();
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600009A RID: 154 RVA: 0x0000310B File Offset: 0x0000130B
		public int Stride
		{
			get
			{
				return this.m_Stride;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00003114 File Offset: 0x00001314
		public int Length
		{
			get
			{
				return this.m_Length;
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000312C File Offset: 0x0000132C
		public NativeSlice<T>.Enumerator GetEnumerator()
		{
			return new NativeSlice<T>.Enumerator(ref this);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00003144 File Offset: 0x00001344
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return new NativeSlice<T>.Enumerator(ref this);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00003164 File Offset: 0x00001364
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00003184 File Offset: 0x00001384
		public bool Equals(NativeSlice<T> other)
		{
			return this.m_Buffer == other.m_Buffer && this.m_Stride == other.m_Stride && this.m_Length == other.m_Length;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000031C4 File Offset: 0x000013C4
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is NativeSlice<T> && this.Equals((NativeSlice<T>)obj);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000031FC File Offset: 0x000013FC
		public override int GetHashCode()
		{
			int num = this.m_Buffer;
			num = (num * 397) ^ this.m_Stride;
			return (num * 397) ^ this.m_Length;
		}

		// Token: 0x040000C9 RID: 201
		[NativeDisableUnsafePtrRestriction]
		internal unsafe byte* m_Buffer;

		// Token: 0x040000CA RID: 202
		internal int m_Stride;

		// Token: 0x040000CB RID: 203
		internal int m_Length;

		// Token: 0x0200004A RID: 74
		[ExcludeFromDocs]
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			// Token: 0x060000A2 RID: 162 RVA: 0x00003236 File Offset: 0x00001436
			public Enumerator(ref NativeSlice<T> array)
			{
				this.m_Array = array;
				this.m_Index = -1;
			}

			// Token: 0x060000A3 RID: 163 RVA: 0x00002D65 File Offset: 0x00000F65
			public void Dispose()
			{
			}

			// Token: 0x060000A4 RID: 164 RVA: 0x0000324C File Offset: 0x0000144C
			public bool MoveNext()
			{
				this.m_Index++;
				return this.m_Index < this.m_Array.Length;
			}

			// Token: 0x060000A5 RID: 165 RVA: 0x0000327F File Offset: 0x0000147F
			public void Reset()
			{
				this.m_Index = -1;
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x060000A6 RID: 166 RVA: 0x00003289 File Offset: 0x00001489
			public T Current
			{
				get
				{
					return this.m_Array[this.m_Index];
				}
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x060000A7 RID: 167 RVA: 0x0000329C File Offset: 0x0000149C
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x040000CC RID: 204
			private NativeSlice<T> m_Array;

			// Token: 0x040000CD RID: 205
			private int m_Index;
		}
	}
}
