using System;

namespace System.Xml.Schema
{
	// Token: 0x020001EF RID: 495
	internal class Datatype_time : Datatype_dateTimeBase
	{
		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06001869 RID: 6249 RVA: 0x000889C1 File Offset: 0x00086BC1
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Time;
			}
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x000889B8 File Offset: 0x00086BB8
		internal Datatype_time()
			: base(XsdDateTimeFlags.Time)
		{
		}
	}
}
