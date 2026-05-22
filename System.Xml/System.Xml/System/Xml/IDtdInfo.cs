using System;

namespace System.Xml
{
	// Token: 0x0200001B RID: 27
	internal interface IDtdInfo
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000089 RID: 137
		XmlQualifiedName Name { get; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600008A RID: 138
		string InternalDtdSubset { get; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600008B RID: 139
		bool HasDefaultAttributes { get; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600008C RID: 140
		bool HasNonCDataAttributes { get; }

		// Token: 0x0600008D RID: 141
		IDtdAttributeListInfo LookupAttributeList(string prefix, string localName);

		// Token: 0x0600008E RID: 142
		IDtdEntityInfo LookupEntity(string name);
	}
}
