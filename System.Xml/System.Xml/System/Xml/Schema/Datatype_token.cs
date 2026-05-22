using System;

namespace System.Xml.Schema
{
	// Token: 0x020001FC RID: 508
	internal class Datatype_token : Datatype_normalizedString
	{
		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x060018AB RID: 6315 RVA: 0x00088CD0 File Offset: 0x00086ED0
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Token;
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x060018AC RID: 6316 RVA: 0x000258B1 File Offset: 0x00023AB1
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}
	}
}
