using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000111 RID: 273
	internal class ConstantMapping : Mapping
	{
		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x0003E1B5 File Offset: 0x0003C3B5
		// (set) Token: 0x06000DFE RID: 3582 RVA: 0x0003E1CB File Offset: 0x0003C3CB
		internal string XmlName
		{
			get
			{
				if (this.xmlName != null)
				{
					return this.xmlName;
				}
				return string.Empty;
			}
			set
			{
				this.xmlName = value;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x0003E1D4 File Offset: 0x0003C3D4
		// (set) Token: 0x06000E00 RID: 3584 RVA: 0x0003E1EA File Offset: 0x0003C3EA
		internal string Name
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x0003E1F3 File Offset: 0x0003C3F3
		// (set) Token: 0x06000E02 RID: 3586 RVA: 0x0003E1FB File Offset: 0x0003C3FB
		internal long Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x040005ED RID: 1517
		private string xmlName;

		// Token: 0x040005EE RID: 1518
		private string name;

		// Token: 0x040005EF RID: 1519
		private long value;
	}
}
