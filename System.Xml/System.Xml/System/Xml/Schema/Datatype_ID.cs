using System;

namespace System.Xml.Schema
{
	// Token: 0x02000202 RID: 514
	internal class Datatype_ID : Datatype_NCName
	{
		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x060018BA RID: 6330 RVA: 0x00088D41 File Offset: 0x00086F41
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Id;
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x060018BB RID: 6331 RVA: 0x000075BF File Offset: 0x000057BF
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.ID;
			}
		}
	}
}
