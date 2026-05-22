using System;

namespace UnityEngine
{
	// Token: 0x02000126 RID: 294
	public struct RangeInt
	{
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x0000FB18 File Offset: 0x0000DD18
		public int end
		{
			get
			{
				return this.start + this.length;
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0000FB37 File Offset: 0x0000DD37
		public RangeInt(int start, int length)
		{
			this.start = start;
			this.length = length;
		}

		// Token: 0x040004D1 RID: 1233
		public int start;

		// Token: 0x040004D2 RID: 1234
		public int length;
	}
}
