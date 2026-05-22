using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Wraps a managed object holding a handle to a resource that is passed to unmanaged code using platform invoke.</summary>
	// Token: 0x02000519 RID: 1305
	public readonly struct HandleRef
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.HandleRef" /> class with the object to wrap and a handle to the resource used by unmanaged code.</summary>
		/// <param name="wrapper">A managed object that should not be finalized until the platform invoke call returns. </param>
		/// <param name="handle">An <see cref="T:System.IntPtr" /> that indicates a handle to a resource. </param>
		// Token: 0x0600295C RID: 10588 RVA: 0x000A7317 File Offset: 0x000A5517
		public HandleRef(object wrapper, IntPtr handle)
		{
			this._wrapper = wrapper;
			this._handle = handle;
		}

		/// <summary>Gets the handle to a resource.</summary>
		/// <returns>The handle to a resource.</returns>
		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x0600295D RID: 10589 RVA: 0x000A7327 File Offset: 0x000A5527
		public IntPtr Handle
		{
			get
			{
				return this._handle;
			}
		}

		// Token: 0x040015D2 RID: 5586
		private readonly object _wrapper;

		// Token: 0x040015D3 RID: 5587
		private readonly IntPtr _handle;
	}
}
