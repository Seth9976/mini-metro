using System;

namespace System.Xml.Schema
{
	// Token: 0x020001F4 RID: 500
	internal class Datatype_day : Datatype_dateTimeBase
	{
		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001873 RID: 6259 RVA: 0x000880CB File Offset: 0x000862CB
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GDay;
			}
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x000889FB File Offset: 0x00086BFB
		internal Datatype_day()
			: base(XsdDateTimeFlags.GDay)
		{
		}
	}
}
