using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Configuration
{
	// Token: 0x0200012E RID: 302
	internal class ConfigNameValueCollection : NameValueCollection
	{
		// Token: 0x060005D8 RID: 1496 RVA: 0x0001E210 File Offset: 0x0001C410
		public ConfigNameValueCollection()
		{
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0001E218 File Offset: 0x0001C418
		public ConfigNameValueCollection(ConfigNameValueCollection col)
			: base(col.Count, col)
		{
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0001E227 File Offset: 0x0001C427
		public ConfigNameValueCollection(IHashCodeProvider hashProvider, IComparer comparer)
			: base(hashProvider, comparer)
		{
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001E231 File Offset: 0x0001C431
		public void ResetModified()
		{
			this.modified = false;
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0001E23A File Offset: 0x0001C43A
		public bool IsModified
		{
			get
			{
				return this.modified;
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0001E242 File Offset: 0x0001C442
		public override void Set(string name, string value)
		{
			base.Set(name, value);
			this.modified = true;
		}

		// Token: 0x0400053F RID: 1343
		private bool modified;
	}
}
