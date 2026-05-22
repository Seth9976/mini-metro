using System;

namespace System.Xml.Schema
{
	// Token: 0x020001F5 RID: 501
	internal class Datatype_month : Datatype_dateTimeBase
	{
		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001875 RID: 6261 RVA: 0x00088A05 File Offset: 0x00086C05
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GMonth;
			}
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x00088A09 File Offset: 0x00086C09
		internal Datatype_month()
			: base(XsdDateTimeFlags.GMonth)
		{
		}
	}
}
