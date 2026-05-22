using System;

namespace System.Xml.Schema
{
	// Token: 0x020001F1 RID: 497
	internal class Datatype_yearMonth : Datatype_dateTimeBase
	{
		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x0600186D RID: 6253 RVA: 0x000889D2 File Offset: 0x00086BD2
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GYearMonth;
			}
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x000889D6 File Offset: 0x00086BD6
		internal Datatype_yearMonth()
			: base(XsdDateTimeFlags.GYearMonth)
		{
		}
	}
}
