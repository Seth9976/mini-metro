using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Configuration
{
	// Token: 0x02000042 RID: 66
	internal class ConfigInfoCollection : NameObjectCollectionBase
	{
		// Token: 0x060001D5 RID: 469 RVA: 0x00006C0A File Offset: 0x00004E0A
		public ConfigInfoCollection()
			: base(StringComparer.Ordinal)
		{
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00007C14 File Offset: 0x00005E14
		public ICollection AllKeys
		{
			get
			{
				return this.Keys;
			}
		}

		// Token: 0x1700008D RID: 141
		public ConfigInfo this[string name]
		{
			get
			{
				return (ConfigInfo)base.BaseGet(name);
			}
			set
			{
				base.BaseSet(name, value);
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00007C34 File Offset: 0x00005E34
		public void Add(string name, ConfigInfo config)
		{
			base.BaseAdd(name, config);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00007C3E File Offset: 0x00005E3E
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00007C46 File Offset: 0x00005E46
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}
	}
}
