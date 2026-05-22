using System;

namespace System.Xml
{
	// Token: 0x02000020 RID: 32
	internal interface IDtdParser
	{
		// Token: 0x060000A9 RID: 169
		IDtdInfo ParseInternalDtd(IDtdParserAdapter adapter, bool saveInternalSubset);

		// Token: 0x060000AA RID: 170
		IDtdInfo ParseFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter);
	}
}
