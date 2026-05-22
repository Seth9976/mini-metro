using System;

namespace System.Xml
{
	// Token: 0x0200001D RID: 29
	internal interface IDtdAttributeInfo
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000092 RID: 146
		string Prefix { get; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000093 RID: 147
		string LocalName { get; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000094 RID: 148
		int LineNumber { get; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000095 RID: 149
		int LinePosition { get; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000096 RID: 150
		bool IsNonCDataType { get; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000097 RID: 151
		bool IsDeclaredInExternal { get; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000098 RID: 152
		bool IsXmlAttribute { get; }
	}
}
