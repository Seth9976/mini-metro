using System;

namespace System.Xml.Schema
{
	// Token: 0x02000212 RID: 530
	internal class Datatype_positiveInteger : Datatype_nonNegativeInteger
	{
		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06001921 RID: 6433 RVA: 0x0008959F File Offset: 0x0008779F
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_positiveInteger.numeric10FacetsChecker;
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06001922 RID: 6434 RVA: 0x000895A6 File Offset: 0x000877A6
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.PositiveInteger;
			}
		}

		// Token: 0x040009F1 RID: 2545
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(1m, decimal.MaxValue);
	}
}
