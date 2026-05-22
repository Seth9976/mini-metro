using System;

namespace System.Reflection
{
	/// <summary>Specifies the attributes of an event.</summary>
	// Token: 0x020005EF RID: 1519
	[Flags]
	public enum EventAttributes
	{
		/// <summary>Specifies that the event has no attributes.</summary>
		// Token: 0x040017BD RID: 6077
		None = 0,
		/// <summary>Specifies that the event is special in a way described by the name.</summary>
		// Token: 0x040017BE RID: 6078
		SpecialName = 512,
		/// <summary>Specifies that the common language runtime should check name encoding.</summary>
		// Token: 0x040017BF RID: 6079
		RTSpecialName = 1024,
		/// <summary>Specifies a reserved flag for common language runtime use only.</summary>
		// Token: 0x040017C0 RID: 6080
		ReservedMask = 1024
	}
}
