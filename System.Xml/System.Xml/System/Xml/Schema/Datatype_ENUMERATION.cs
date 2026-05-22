using System;

namespace System.Xml.Schema
{
	// Token: 0x02000216 RID: 534
	internal class Datatype_ENUMERATION : Datatype_NMTOKEN
	{
		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x0600192F RID: 6447 RVA: 0x00026BF6 File Offset: 0x00024DF6
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.ENUMERATION;
			}
		}
	}
}
