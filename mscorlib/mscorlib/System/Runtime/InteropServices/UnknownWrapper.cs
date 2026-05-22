using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Wraps objects the marshaler should marshal as a VT_UNKNOWN.</summary>
	// Token: 0x0200052A RID: 1322
	public sealed class UnknownWrapper
	{
		/// <summary>Gets the object contained by this wrapper.</summary>
		/// <returns>The wrapped object.</returns>
		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06002995 RID: 10645 RVA: 0x000A79C3 File Offset: 0x000A5BC3
		public object WrappedObject
		{
			get
			{
				return this.m_WrappedObject;
			}
		}

		// Token: 0x040015EE RID: 5614
		private object m_WrappedObject;
	}
}
