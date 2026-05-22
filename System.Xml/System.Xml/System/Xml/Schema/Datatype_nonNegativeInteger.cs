using System;

namespace System.Xml.Schema
{
	// Token: 0x0200020D RID: 525
	internal class Datatype_nonNegativeInteger : Datatype_integer
	{
		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x060018FC RID: 6396 RVA: 0x0008926E File Offset: 0x0008746E
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_nonNegativeInteger.numeric10FacetsChecker;
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x060018FD RID: 6397 RVA: 0x00089275 File Offset: 0x00087475
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NonNegativeInteger;
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x060018FE RID: 6398 RVA: 0x000075BF File Offset: 0x000057BF
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}

		// Token: 0x040009E4 RID: 2532
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(0m, decimal.MaxValue);
	}
}
