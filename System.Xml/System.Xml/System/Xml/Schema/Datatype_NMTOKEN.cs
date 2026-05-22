using System;

namespace System.Xml.Schema
{
	// Token: 0x020001FF RID: 511
	internal class Datatype_NMTOKEN : Datatype_token
	{
		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x060018B2 RID: 6322 RVA: 0x0000A13E File Offset: 0x0000833E
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NmToken;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x060018B3 RID: 6323 RVA: 0x00028454 File Offset: 0x00026654
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.NMTOKEN;
			}
		}
	}
}
