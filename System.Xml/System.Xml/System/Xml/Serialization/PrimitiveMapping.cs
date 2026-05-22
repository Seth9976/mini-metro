using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200010D RID: 269
	internal class PrimitiveMapping : TypeMapping
	{
		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x0003E0B3 File Offset: 0x0003C2B3
		// (set) Token: 0x06000DEA RID: 3562 RVA: 0x0003E0BB File Offset: 0x0003C2BB
		internal override bool IsList
		{
			get
			{
				return this.isList;
			}
			set
			{
				this.isList = value;
			}
		}

		// Token: 0x040005E5 RID: 1509
		private bool isList;
	}
}
