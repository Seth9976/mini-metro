using System;
using System.Runtime.InteropServices;

namespace System.IO
{
	// Token: 0x02000787 RID: 1927
	internal sealed class PinnedBufferMemoryStream : UnmanagedMemoryStream
	{
		// Token: 0x06003DFC RID: 15868 RVA: 0x000EC4A8 File Offset: 0x000EA6A8
		internal unsafe PinnedBufferMemoryStream(byte[] array)
		{
			this._array = array;
			this._pinningHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			int num = array.Length;
			fixed (byte* reference = MemoryMarshal.GetReference<byte>(array))
			{
				byte* ptr = reference;
				base.Initialize(ptr, (long)num, (long)num, FileAccess.Read);
			}
		}

		// Token: 0x06003DFD RID: 15869 RVA: 0x000EC4F1 File Offset: 0x000EA6F1
		public override int Read(Span<byte> buffer)
		{
			return base.ReadCore(buffer);
		}

		// Token: 0x06003DFE RID: 15870 RVA: 0x000EC4FA File Offset: 0x000EA6FA
		public override void Write(ReadOnlySpan<byte> buffer)
		{
			base.WriteCore(buffer);
		}

		// Token: 0x06003DFF RID: 15871 RVA: 0x000EC504 File Offset: 0x000EA704
		~PinnedBufferMemoryStream()
		{
			this.Dispose(false);
		}

		// Token: 0x06003E00 RID: 15872 RVA: 0x000EC534 File Offset: 0x000EA734
		protected override void Dispose(bool disposing)
		{
			if (this._pinningHandle.IsAllocated)
			{
				this._pinningHandle.Free();
			}
			base.Dispose(disposing);
		}

		// Token: 0x040020B6 RID: 8374
		private byte[] _array;

		// Token: 0x040020B7 RID: 8375
		private GCHandle _pinningHandle;
	}
}
