using System;

namespace System.Xml.Schema
{
	// Token: 0x020001F0 RID: 496
	internal class Datatype_date : Datatype_dateTimeBase
	{
		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x0600186B RID: 6251 RVA: 0x000889C5 File Offset: 0x00086BC5
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Date;
			}
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x000889C9 File Offset: 0x00086BC9
		internal Datatype_date()
			: base(XsdDateTimeFlags.Date)
		{
		}
	}
}
