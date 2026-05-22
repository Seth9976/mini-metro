using System;

namespace System.Xml.Schema
{
	// Token: 0x020001F3 RID: 499
	internal class Datatype_monthDay : Datatype_dateTimeBase
	{
		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001871 RID: 6257 RVA: 0x000889ED File Offset: 0x00086BED
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GMonthDay;
			}
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x000889F1 File Offset: 0x00086BF1
		internal Datatype_monthDay()
			: base(XsdDateTimeFlags.GMonthDay)
		{
		}
	}
}
