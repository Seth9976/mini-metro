using System;

namespace System.Reflection
{
	/// <summary>Defines the attributes that can be associated with a property. These attribute values are defined in corhdr.h.</summary>
	// Token: 0x0200060E RID: 1550
	[Flags]
	public enum PropertyAttributes
	{
		/// <summary>Specifies that no attributes are associated with a property.</summary>
		// Token: 0x0400184A RID: 6218
		None = 0,
		/// <summary>Specifies that the property is special, with the name describing how the property is special.</summary>
		// Token: 0x0400184B RID: 6219
		SpecialName = 512,
		/// <summary>Specifies that the metadata internal APIs check the name encoding.</summary>
		// Token: 0x0400184C RID: 6220
		RTSpecialName = 1024,
		/// <summary>Specifies that the property has a default value.</summary>
		// Token: 0x0400184D RID: 6221
		HasDefault = 4096,
		/// <summary>Reserved.</summary>
		// Token: 0x0400184E RID: 6222
		Reserved2 = 8192,
		/// <summary>Reserved.</summary>
		// Token: 0x0400184F RID: 6223
		Reserved3 = 16384,
		/// <summary>Reserved.</summary>
		// Token: 0x04001850 RID: 6224
		Reserved4 = 32768,
		/// <summary>Specifies a flag reserved for runtime use only.</summary>
		// Token: 0x04001851 RID: 6225
		ReservedMask = 62464
	}
}
