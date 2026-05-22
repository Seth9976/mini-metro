using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020002A7 RID: 679
	internal class XmlSchemaSubstitutionGroupV1Compat : XmlSchemaSubstitutionGroup
	{
		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06001ED6 RID: 7894 RVA: 0x000A9683 File Offset: 0x000A7883
		[XmlIgnore]
		internal XmlSchemaChoice Choice
		{
			get
			{
				return this.choice;
			}
		}

		// Token: 0x04000D75 RID: 3445
		private XmlSchemaChoice choice = new XmlSchemaChoice();
	}
}
