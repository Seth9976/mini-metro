using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x020001A4 RID: 420
	[ConfigurationCollection(typeof(SwitchElement))]
	internal class SwitchElementsCollection : ConfigurationElementCollection
	{
		// Token: 0x170001C5 RID: 453
		public SwitchElement this[string name]
		{
			get
			{
				return (SwitchElement)base.BaseGet(name);
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x00003C98 File Offset: 0x00001E98
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.AddRemoveClearMap;
			}
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x000313AB File Offset: 0x0002F5AB
		protected override ConfigurationElement CreateNewElement()
		{
			return new SwitchElement();
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x000313B2 File Offset: 0x0002F5B2
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((SwitchElement)element).Name;
		}
	}
}
