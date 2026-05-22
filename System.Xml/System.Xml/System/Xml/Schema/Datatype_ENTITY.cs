using System;

namespace System.Xml.Schema
{
	// Token: 0x02000204 RID: 516
	internal class Datatype_ENTITY : Datatype_NCName
	{
		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x00088D51 File Offset: 0x00086F51
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Entity;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x000261BF File Offset: 0x000243BF
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.ENTITY;
			}
		}
	}
}
