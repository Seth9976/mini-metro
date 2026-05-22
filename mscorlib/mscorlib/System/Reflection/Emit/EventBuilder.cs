using System;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit
{
	/// <summary>Defines events for a class.</summary>
	// Token: 0x0200065A RID: 1626
	[ComVisible(true)]
	[ComDefaultInterface(typeof(_EventBuilder))]
	[ClassInterface(ClassInterfaceType.None)]
	[StructLayout(0)]
	public sealed class EventBuilder : _EventBuilder
	{
		// Token: 0x06003221 RID: 12833 RVA: 0x00017FA9 File Offset: 0x000161A9
		internal EventBuilder()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001A1F RID: 6687
		internal string name;

		// Token: 0x04001A20 RID: 6688
		private Type type;

		// Token: 0x04001A21 RID: 6689
		private TypeBuilder typeb;

		// Token: 0x04001A22 RID: 6690
		private CustomAttributeBuilder[] cattrs;

		// Token: 0x04001A23 RID: 6691
		internal MethodBuilder add_method;

		// Token: 0x04001A24 RID: 6692
		internal MethodBuilder remove_method;

		// Token: 0x04001A25 RID: 6693
		internal MethodBuilder raise_method;

		// Token: 0x04001A26 RID: 6694
		internal MethodBuilder[] other_methods;

		// Token: 0x04001A27 RID: 6695
		internal EventAttributes attrs;

		// Token: 0x04001A28 RID: 6696
		private int table_idx;
	}
}
