using System;

namespace System.Xml.Schema
{
	// Token: 0x0200022C RID: 556
	internal class NamespaceListV1Compat : NamespaceList
	{
		// Token: 0x060019D3 RID: 6611 RVA: 0x0008D598 File Offset: 0x0008B798
		public NamespaceListV1Compat(string namespaces, string targetNamespace)
			: base(namespaces, targetNamespace)
		{
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x0008D5A2 File Offset: 0x0008B7A2
		public override bool Allows(string ns)
		{
			if (base.Type == NamespaceList.ListType.Other)
			{
				return ns != base.Excluded;
			}
			return base.Allows(ns);
		}
	}
}
