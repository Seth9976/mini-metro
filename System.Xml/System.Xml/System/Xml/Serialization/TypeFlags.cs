using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000141 RID: 321
	internal enum TypeFlags
	{
		// Token: 0x0400069A RID: 1690
		None,
		// Token: 0x0400069B RID: 1691
		Abstract,
		// Token: 0x0400069C RID: 1692
		Reference,
		// Token: 0x0400069D RID: 1693
		Special = 4,
		// Token: 0x0400069E RID: 1694
		CanBeAttributeValue = 8,
		// Token: 0x0400069F RID: 1695
		CanBeTextValue = 16,
		// Token: 0x040006A0 RID: 1696
		CanBeElementValue = 32,
		// Token: 0x040006A1 RID: 1697
		HasCustomFormatter = 64,
		// Token: 0x040006A2 RID: 1698
		AmbiguousDataType = 128,
		// Token: 0x040006A3 RID: 1699
		IgnoreDefault = 512,
		// Token: 0x040006A4 RID: 1700
		HasIsEmpty = 1024,
		// Token: 0x040006A5 RID: 1701
		HasDefaultConstructor = 2048,
		// Token: 0x040006A6 RID: 1702
		XmlEncodingNotRequired = 4096,
		// Token: 0x040006A7 RID: 1703
		UseReflection = 16384,
		// Token: 0x040006A8 RID: 1704
		CollapseWhitespace = 32768,
		// Token: 0x040006A9 RID: 1705
		OptionalValue = 65536,
		// Token: 0x040006AA RID: 1706
		CtorInaccessible = 131072,
		// Token: 0x040006AB RID: 1707
		UsePrivateImplementation = 262144,
		// Token: 0x040006AC RID: 1708
		GenericInterface = 524288,
		// Token: 0x040006AD RID: 1709
		Unsupported = 1048576
	}
}
