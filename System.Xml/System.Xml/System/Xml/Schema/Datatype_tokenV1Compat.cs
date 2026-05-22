using System;

namespace System.Xml.Schema
{
	// Token: 0x020001FD RID: 509
	internal class Datatype_tokenV1Compat : Datatype_normalizedStringV1Compat
	{
		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x00088CD0 File Offset: 0x00086ED0
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Token;
			}
		}
	}
}
