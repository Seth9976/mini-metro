using System;

namespace System.Xml.Schema
{
	// Token: 0x02000208 RID: 520
	internal class Datatype_negativeInteger : Datatype_nonPositiveInteger
	{
		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x060018D7 RID: 6359 RVA: 0x00088F1A File Offset: 0x0008711A
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_negativeInteger.numeric10FacetsChecker;
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x060018D8 RID: 6360 RVA: 0x00088F21 File Offset: 0x00087121
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NegativeInteger;
			}
		}

		// Token: 0x040009D7 RID: 2519
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(decimal.MinValue, -1m);
	}
}
