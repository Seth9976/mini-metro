using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000118 RID: 280
	internal class SpecialMapping : TypeMapping
	{
		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x0003EE31 File Offset: 0x0003D031
		// (set) Token: 0x06000E62 RID: 3682 RVA: 0x0003EE39 File Offset: 0x0003D039
		internal bool NamedAny
		{
			get
			{
				return this.namedAny;
			}
			set
			{
				this.namedAny = value;
			}
		}

		// Token: 0x04000611 RID: 1553
		private bool namedAny;
	}
}
