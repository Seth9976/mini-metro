using System;
using System.Collections;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020002A6 RID: 678
	internal class XmlSchemaSubstitutionGroup : XmlSchemaObject
	{
		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06001ED2 RID: 7890 RVA: 0x000A964C File Offset: 0x000A784C
		[XmlIgnore]
		internal ArrayList Members
		{
			get
			{
				return this.membersList;
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06001ED3 RID: 7891 RVA: 0x000A9654 File Offset: 0x000A7854
		// (set) Token: 0x06001ED4 RID: 7892 RVA: 0x000A965C File Offset: 0x000A785C
		[XmlIgnore]
		internal XmlQualifiedName Examplar
		{
			get
			{
				return this.examplar;
			}
			set
			{
				this.examplar = value;
			}
		}

		// Token: 0x04000D73 RID: 3443
		private ArrayList membersList = new ArrayList();

		// Token: 0x04000D74 RID: 3444
		private XmlQualifiedName examplar = XmlQualifiedName.Empty;
	}
}
