using System;
using Microsoft.Win32.SafeHandles;

namespace System.IO.MemoryMappedFiles
{
	// Token: 0x02000031 RID: 49
	internal class MemoryMappedView : IDisposable
	{
		// Token: 0x0600014F RID: 335 RVA: 0x00007ABF File Offset: 0x00005CBF
		private MemoryMappedView(SafeMemoryMappedViewHandle viewHandle, long pointerOffset, long size, MemoryMappedFileAccess access)
		{
			this.m_viewHandle = viewHandle;
			this.m_pointerOffset = pointerOffset;
			this.m_size = size;
			this.m_access = access;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00007AE4 File Offset: 0x00005CE4
		internal SafeMemoryMappedViewHandle ViewHandle
		{
			get
			{
				return this.m_viewHandle;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00007AEC File Offset: 0x00005CEC
		internal long PointerOffset
		{
			get
			{
				return this.m_pointerOffset;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00007AF4 File Offset: 0x00005CF4
		internal long Size
		{
			get
			{
				return this.m_size;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00007AFC File Offset: 0x00005CFC
		internal MemoryMappedFileAccess Access
		{
			get
			{
				return this.m_access;
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00007B04 File Offset: 0x00005D04
		internal static MemoryMappedView Create(IntPtr handle, long offset, long size, MemoryMappedFileAccess access)
		{
			IntPtr intPtr;
			IntPtr intPtr2;
			MemoryMapImpl.Map(handle, offset, ref size, access, out intPtr, out intPtr2);
			return new MemoryMappedView(new SafeMemoryMappedViewHandle(intPtr, intPtr2, size), 0L, size, access);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00007B30 File Offset: 0x00005D30
		public void Flush(IntPtr capacity)
		{
			this.m_viewHandle.Flush();
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00007B3D File Offset: 0x00005D3D
		protected virtual void Dispose(bool disposing)
		{
			if (this.m_viewHandle != null && !this.m_viewHandle.IsClosed)
			{
				this.m_viewHandle.Dispose();
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00007B5F File Offset: 0x00005D5F
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00007B6E File Offset: 0x00005D6E
		internal bool IsClosed
		{
			get
			{
				return this.m_viewHandle == null || this.m_viewHandle.IsClosed;
			}
		}

		// Token: 0x04000072 RID: 114
		private SafeMemoryMappedViewHandle m_viewHandle;

		// Token: 0x04000073 RID: 115
		private long m_pointerOffset;

		// Token: 0x04000074 RID: 116
		private long m_size;

		// Token: 0x04000075 RID: 117
		private MemoryMappedFileAccess m_access;
	}
}
