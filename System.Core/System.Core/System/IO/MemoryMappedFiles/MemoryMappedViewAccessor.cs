using System;

namespace System.IO.MemoryMappedFiles
{
	/// <summary>Represents a randomly accessed view of a memory-mapped file.</summary>
	// Token: 0x0200002E RID: 46
	public sealed class MemoryMappedViewAccessor : UnmanagedMemoryAccessor
	{
		// Token: 0x0600013A RID: 314 RVA: 0x00007714 File Offset: 0x00005914
		internal MemoryMappedViewAccessor(MemoryMappedView view)
		{
			this.m_view = view;
			base.Initialize(this.m_view.ViewHandle, this.m_view.PointerOffset, this.m_view.Size, MemoryMappedFile.GetFileAccess(this.m_view.Access));
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00007768 File Offset: 0x00005968
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.m_view != null && !this.m_view.IsClosed)
				{
					this.Flush();
				}
			}
			finally
			{
				try
				{
					if (this.m_view != null)
					{
						this.m_view.Dispose();
					}
				}
				finally
				{
					base.Dispose(disposing);
				}
			}
		}

		/// <summary>Clears all buffers for this view and causes any buffered data to be written to the underlying file.</summary>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the accessor was closed.</exception>
		// Token: 0x0600013C RID: 316 RVA: 0x000077D0 File Offset: 0x000059D0
		public void Flush()
		{
			if (!base.IsOpen)
			{
				throw new ObjectDisposedException("MemoryMappedViewAccessor", global::SR.GetString("Cannot access a closed accessor."));
			}
			if (this.m_view != null)
			{
				this.m_view.Flush((IntPtr)base.Capacity);
			}
		}

		// Token: 0x0400006E RID: 110
		private MemoryMappedView m_view;
	}
}
