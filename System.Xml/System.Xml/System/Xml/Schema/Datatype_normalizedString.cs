using System;

namespace System.Xml.Schema
{
	// Token: 0x020001FA RID: 506
	internal class Datatype_normalizedString : Datatype_string
	{
		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x060018A4 RID: 6308 RVA: 0x00088CC4 File Offset: 0x00086EC4
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NormalizedString;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x060018A5 RID: 6309 RVA: 0x000075BF File Offset: 0x000057BF
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Replace;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x060018A6 RID: 6310 RVA: 0x000075BF File Offset: 0x000057BF
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}
	}
}
