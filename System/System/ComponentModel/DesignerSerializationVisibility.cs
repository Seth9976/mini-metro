using System;

namespace System.ComponentModel
{
	/// <summary>Specifies the visibility a property has to the design-time serializer.</summary>
	// Token: 0x0200028B RID: 651
	public enum DesignerSerializationVisibility
	{
		/// <summary>The code generator does not produce code for the object.</summary>
		// Token: 0x04000AA6 RID: 2726
		Hidden,
		/// <summary>The code generator produces code for the object.</summary>
		// Token: 0x04000AA7 RID: 2727
		Visible,
		/// <summary>The code generator produces code for the contents of the object, rather than for the object itself.</summary>
		// Token: 0x04000AA8 RID: 2728
		Content
	}
}
