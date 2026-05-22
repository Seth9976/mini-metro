using System;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit
{
	/// <summary>Represents the class that describes how to marshal a field from managed to unmanaged code. This class cannot be inherited.</summary>
	// Token: 0x0200067C RID: 1660
	[Obsolete("An alternate API is available: Emit the MarshalAs custom attribute instead.")]
	[ComVisible(true)]
	[Serializable]
	[StructLayout(0)]
	public sealed class UnmanagedMarshal
	{
		// Token: 0x06003498 RID: 13464 RVA: 0x00017FA9 File Offset: 0x000161A9
		internal UnmanagedMarshal()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001BF4 RID: 7156
		private int count;

		// Token: 0x04001BF5 RID: 7157
		private UnmanagedType t;

		// Token: 0x04001BF6 RID: 7158
		private UnmanagedType tbase;

		// Token: 0x04001BF7 RID: 7159
		private string guid;

		// Token: 0x04001BF8 RID: 7160
		private string mcookie;

		// Token: 0x04001BF9 RID: 7161
		private string marshaltype;

		// Token: 0x04001BFA RID: 7162
		internal Type marshaltyperef;

		// Token: 0x04001BFB RID: 7163
		private int param_num;

		// Token: 0x04001BFC RID: 7164
		private bool has_size;
	}
}
