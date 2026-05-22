using System;

namespace System.ComponentModel
{
	/// <summary>Specifies values to indicate whether a property can be bound to a data element or another property.</summary>
	// Token: 0x020002A5 RID: 677
	public enum BindableSupport
	{
		/// <summary>The property is not bindable at design time.</summary>
		// Token: 0x04000ADB RID: 2779
		No,
		/// <summary>The property is bindable at design time.</summary>
		// Token: 0x04000ADC RID: 2780
		Yes,
		/// <summary>The property is set to the default.</summary>
		// Token: 0x04000ADD RID: 2781
		Default
	}
}
