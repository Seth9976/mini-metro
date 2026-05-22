using System;
using System.Runtime.CompilerServices;

namespace Mono
{
	// Token: 0x02000036 RID: 54
	internal struct RuntimeGPtrArrayHandle
	{
		// Token: 0x06000072 RID: 114 RVA: 0x0000296D File Offset: 0x00000B6D
		internal unsafe RuntimeGPtrArrayHandle(IntPtr ptr)
		{
			this.value = (RuntimeStructs.GPtrArray*)(void*)ptr;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000073 RID: 115 RVA: 0x0000297B File Offset: 0x00000B7B
		internal unsafe int Length
		{
			get
			{
				return this.value->len;
			}
		}

		// Token: 0x1700000B RID: 11
		internal IntPtr this[int i]
		{
			get
			{
				return this.Lookup(i);
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00002991 File Offset: 0x00000B91
		internal unsafe IntPtr Lookup(int i)
		{
			if (i >= 0 && i < this.Length)
			{
				return this.value->data[i];
			}
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06000076 RID: 118
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void GPtrArrayFree(RuntimeStructs.GPtrArray* value);

		// Token: 0x06000077 RID: 119 RVA: 0x000029BC File Offset: 0x00000BBC
		internal static void DestroyAndFree(ref RuntimeGPtrArrayHandle h)
		{
			RuntimeGPtrArrayHandle.GPtrArrayFree(h.value);
			h.value = null;
		}

		// Token: 0x040000FB RID: 251
		private unsafe RuntimeStructs.GPtrArray* value;
	}
}
