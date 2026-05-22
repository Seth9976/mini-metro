using System;

namespace System.Xml.Schema
{
	// Token: 0x020002AD RID: 685
	internal enum ValidatorState
	{
		// Token: 0x04000D8D RID: 3469
		None,
		// Token: 0x04000D8E RID: 3470
		Start,
		// Token: 0x04000D8F RID: 3471
		TopLevelAttribute,
		// Token: 0x04000D90 RID: 3472
		TopLevelTextOrWS,
		// Token: 0x04000D91 RID: 3473
		Element,
		// Token: 0x04000D92 RID: 3474
		Attribute,
		// Token: 0x04000D93 RID: 3475
		EndOfAttributes,
		// Token: 0x04000D94 RID: 3476
		Text,
		// Token: 0x04000D95 RID: 3477
		Whitespace,
		// Token: 0x04000D96 RID: 3478
		EndElement,
		// Token: 0x04000D97 RID: 3479
		SkipToEndElement,
		// Token: 0x04000D98 RID: 3480
		Finish
	}
}
