using System;

namespace System.Xml.Schema
{
	// Token: 0x020001B9 RID: 441
	internal class LocatedActiveAxis : ActiveAxis
	{
		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x00083B46 File Offset: 0x00081D46
		internal int Column
		{
			get
			{
				return this.column;
			}
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x00083B4E File Offset: 0x00081D4E
		internal LocatedActiveAxis(Asttree astfield, KeySequence ks, int column)
			: base(astfield)
		{
			this.Ks = ks;
			this.column = column;
			this.isMatched = false;
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x00083B6C File Offset: 0x00081D6C
		internal void Reactivate(KeySequence ks)
		{
			base.Reactivate();
			this.Ks = ks;
		}

		// Token: 0x040008E4 RID: 2276
		private int column;

		// Token: 0x040008E5 RID: 2277
		internal bool isMatched;

		// Token: 0x040008E6 RID: 2278
		internal KeySequence Ks;
	}
}
