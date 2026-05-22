using System;

namespace System.Xml.Schema
{
	// Token: 0x020001F2 RID: 498
	internal class Datatype_year : Datatype_dateTimeBase
	{
		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x0600186F RID: 6255 RVA: 0x000889DF File Offset: 0x00086BDF
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GYear;
			}
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x000889E3 File Offset: 0x00086BE3
		internal Datatype_year()
			: base(XsdDateTimeFlags.GYear)
		{
		}
	}
}
