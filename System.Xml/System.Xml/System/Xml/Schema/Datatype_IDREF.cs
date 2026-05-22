using System;

namespace System.Xml.Schema
{
	// Token: 0x02000203 RID: 515
	internal class Datatype_IDREF : Datatype_NCName
	{
		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x00088D4D File Offset: 0x00086F4D
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Idref;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x060018BE RID: 6334 RVA: 0x000258B1 File Offset: 0x00023AB1
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.IDREF;
			}
		}
	}
}
