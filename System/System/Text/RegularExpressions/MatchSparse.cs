using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000179 RID: 377
	internal class MatchSparse : Match
	{
		// Token: 0x060007D2 RID: 2002 RVA: 0x000228EE File Offset: 0x00020AEE
		internal MatchSparse(Regex regex, Hashtable caps, int capcount, string text, int begpos, int len, int startpos)
			: base(regex, capcount, text, begpos, len, startpos)
		{
			this._caps = caps;
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x00022907 File Offset: 0x00020B07
		public override GroupCollection Groups
		{
			get
			{
				if (this._groupcoll == null)
				{
					this._groupcoll = new GroupCollection(this, this._caps);
				}
				return this._groupcoll;
			}
		}

		// Token: 0x040005EF RID: 1519
		internal new readonly Hashtable _caps;
	}
}
