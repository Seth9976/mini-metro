using System;
using System.Configuration;
using System.Reflection;

namespace System.Diagnostics
{
	// Token: 0x020001A0 RID: 416
	[ConfigurationCollection(typeof(SourceElement), AddItemName = "source", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	[DefaultMember("Item")]
	internal class SourceElementsCollection : ConfigurationElementCollection
	{
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x00030C66 File Offset: 0x0002EE66
		protected override string ElementName
		{
			get
			{
				return "source";
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x0000297A File Offset: 0x00000B7A
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00030C6D File Offset: 0x0002EE6D
		protected override ConfigurationElement CreateNewElement()
		{
			SourceElement sourceElement = new SourceElement();
			sourceElement.Listeners.InitializeDefaultInternal();
			return sourceElement;
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x00030C7F File Offset: 0x0002EE7F
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((SourceElement)element).Name;
		}
	}
}
