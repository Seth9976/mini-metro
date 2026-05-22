using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000161 RID: 353
	internal class ImportStructWorkItem
	{
		// Token: 0x060011E7 RID: 4583 RVA: 0x00053064 File Offset: 0x00051264
		internal ImportStructWorkItem(StructModel model, StructMapping mapping)
		{
			this.model = model;
			this.mapping = mapping;
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060011E8 RID: 4584 RVA: 0x0005307A File Offset: 0x0005127A
		internal StructModel Model
		{
			get
			{
				return this.model;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x00053082 File Offset: 0x00051282
		internal StructMapping Mapping
		{
			get
			{
				return this.mapping;
			}
		}

		// Token: 0x04000733 RID: 1843
		private StructModel model;

		// Token: 0x04000734 RID: 1844
		private StructMapping mapping;
	}
}
