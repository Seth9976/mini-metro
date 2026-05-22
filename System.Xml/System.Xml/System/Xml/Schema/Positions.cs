using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020001C2 RID: 450
	internal class Positions
	{
		// Token: 0x06001737 RID: 5943 RVA: 0x000847C4 File Offset: 0x000829C4
		public int Add(int symbol, object particle)
		{
			return this.positions.Add(new Position(symbol, particle));
		}

		// Token: 0x1700059B RID: 1435
		public Position this[int pos]
		{
			get
			{
				return (Position)this.positions[pos];
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06001739 RID: 5945 RVA: 0x000847F0 File Offset: 0x000829F0
		public int Count
		{
			get
			{
				return this.positions.Count;
			}
		}

		// Token: 0x04000904 RID: 2308
		private ArrayList positions = new ArrayList();
	}
}
