using System;

namespace System.Xml.Schema
{
	// Token: 0x020001FB RID: 507
	internal class Datatype_normalizedStringV1Compat : Datatype_string
	{
		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x060018A8 RID: 6312 RVA: 0x00088CC4 File Offset: 0x00086EC4
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NormalizedString;
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x060018A9 RID: 6313 RVA: 0x000075BF File Offset: 0x000057BF
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}
	}
}
