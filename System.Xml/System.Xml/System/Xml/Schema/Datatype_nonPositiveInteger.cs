using System;

namespace System.Xml.Schema
{
	// Token: 0x02000207 RID: 519
	internal class Datatype_nonPositiveInteger : Datatype_integer
	{
		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x060018D2 RID: 6354 RVA: 0x00088EEC File Offset: 0x000870EC
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_nonPositiveInteger.numeric10FacetsChecker;
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x060018D3 RID: 6355 RVA: 0x00088EF3 File Offset: 0x000870F3
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NonPositiveInteger;
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x060018D4 RID: 6356 RVA: 0x000075BF File Offset: 0x000057BF
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}

		// Token: 0x040009D6 RID: 2518
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(decimal.MinValue, 0m);
	}
}
