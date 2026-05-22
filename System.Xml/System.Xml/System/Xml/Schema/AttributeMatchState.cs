using System;

namespace System.Xml.Schema
{
	// Token: 0x0200023B RID: 571
	internal enum AttributeMatchState
	{
		// Token: 0x04000A94 RID: 2708
		AttributeFound,
		// Token: 0x04000A95 RID: 2709
		AnyIdAttributeFound,
		// Token: 0x04000A96 RID: 2710
		UndeclaredElementAndAttribute,
		// Token: 0x04000A97 RID: 2711
		UndeclaredAttribute,
		// Token: 0x04000A98 RID: 2712
		AnyAttributeLax,
		// Token: 0x04000A99 RID: 2713
		AnyAttributeSkip,
		// Token: 0x04000A9A RID: 2714
		ProhibitedAnyAttribute,
		// Token: 0x04000A9B RID: 2715
		ProhibitedAttribute,
		// Token: 0x04000A9C RID: 2716
		AttributeNameMismatch,
		// Token: 0x04000A9D RID: 2717
		ValidateAttributeInvalidCall
	}
}
