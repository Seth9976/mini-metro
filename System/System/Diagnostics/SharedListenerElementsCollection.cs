using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x0200019D RID: 413
	[ConfigurationCollection(typeof(ListenerElement), AddItemName = "add", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	internal class SharedListenerElementsCollection : ListenerElementsCollection
	{
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x0000297A File Offset: 0x00000B7A
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00030764 File Offset: 0x0002E964
		protected override ConfigurationElement CreateNewElement()
		{
			return new ListenerElement(false);
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x0003076C File Offset: 0x0002E96C
		protected override string ElementName
		{
			get
			{
				return "add";
			}
		}
	}
}
