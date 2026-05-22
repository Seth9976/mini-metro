using System;

namespace System.Xml.Schema
{
	// Token: 0x0200022F RID: 559
	internal class RedefineEntry
	{
		// Token: 0x060019E3 RID: 6627 RVA: 0x0008E098 File Offset: 0x0008C298
		public RedefineEntry(XmlSchemaRedefine external, XmlSchema schema)
		{
			this.redefine = external;
			this.schemaToUpdate = schema;
		}

		// Token: 0x04000A31 RID: 2609
		internal XmlSchemaRedefine redefine;

		// Token: 0x04000A32 RID: 2610
		internal XmlSchema schemaToUpdate;
	}
}
