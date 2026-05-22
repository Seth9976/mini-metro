using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x0200001C RID: 28
	internal interface IDtdAttributeListInfo
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600008F RID: 143
		bool HasNonCDataAttributes { get; }

		// Token: 0x06000090 RID: 144
		IDtdAttributeInfo LookupAttribute(string prefix, string localName);

		// Token: 0x06000091 RID: 145
		IEnumerable<IDtdDefaultAttributeInfo> LookupDefaultAttributes();
	}
}
