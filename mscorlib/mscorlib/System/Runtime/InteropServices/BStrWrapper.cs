using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Marshals data of type VT_BSTR from managed to unmanaged code. This class cannot be inherited.</summary>
	// Token: 0x02000522 RID: 1314
	public sealed class BStrWrapper
	{
		/// <summary>Gets the wrapped <see cref="T:System.String" /> object to marshal as type VT_BSTR.</summary>
		/// <returns>The object that is wrapped by <see cref="T:System.Runtime.InteropServices.BStrWrapper" />.</returns>
		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06002988 RID: 10632 RVA: 0x000A795F File Offset: 0x000A5B5F
		public string WrappedObject
		{
			get
			{
				return this.m_WrappedObject;
			}
		}

		// Token: 0x040015E5 RID: 5605
		private string m_WrappedObject;
	}
}
