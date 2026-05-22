using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000150 RID: 336
	internal enum XmlAttributeFlags
	{
		// Token: 0x040006E8 RID: 1768
		Enum = 1,
		// Token: 0x040006E9 RID: 1769
		Array,
		// Token: 0x040006EA RID: 1770
		Text = 4,
		// Token: 0x040006EB RID: 1771
		ArrayItems = 8,
		// Token: 0x040006EC RID: 1772
		Elements = 16,
		// Token: 0x040006ED RID: 1773
		Attribute = 32,
		// Token: 0x040006EE RID: 1774
		Root = 64,
		// Token: 0x040006EF RID: 1775
		Type = 128,
		// Token: 0x040006F0 RID: 1776
		AnyElements = 256,
		// Token: 0x040006F1 RID: 1777
		AnyAttribute = 512,
		// Token: 0x040006F2 RID: 1778
		ChoiceIdentifier = 1024,
		// Token: 0x040006F3 RID: 1779
		XmlnsDeclarations = 2048
	}
}
