using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000110 RID: 272
	internal class EnumMapping : PrimitiveMapping
	{
		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x0003E18B File Offset: 0x0003C38B
		// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x0003E193 File Offset: 0x0003C393
		internal bool IsFlags
		{
			get
			{
				return this.isFlags;
			}
			set
			{
				this.isFlags = value;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x0003E19C File Offset: 0x0003C39C
		// (set) Token: 0x06000DFB RID: 3579 RVA: 0x0003E1A4 File Offset: 0x0003C3A4
		internal ConstantMapping[] Constants
		{
			get
			{
				return this.constants;
			}
			set
			{
				this.constants = value;
			}
		}

		// Token: 0x040005EB RID: 1515
		private ConstantMapping[] constants;

		// Token: 0x040005EC RID: 1516
		private bool isFlags;
	}
}
