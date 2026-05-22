using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000194 RID: 404
	internal sealed class RegexTree
	{
		// Token: 0x06000988 RID: 2440 RVA: 0x0002F872 File Offset: 0x0002DA72
		internal RegexTree(RegexNode root, Hashtable caps, int[] capNumList, int capTop, Hashtable capNames, string[] capsList, RegexOptions options)
		{
			this.Root = root;
			this.Caps = caps;
			this.CapNumList = capNumList;
			this.CapTop = capTop;
			this.CapNames = capNames;
			this.CapsList = capsList;
			this.Options = options;
		}

		// Token: 0x04000711 RID: 1809
		public readonly RegexNode Root;

		// Token: 0x04000712 RID: 1810
		public readonly Hashtable Caps;

		// Token: 0x04000713 RID: 1811
		public readonly int[] CapNumList;

		// Token: 0x04000714 RID: 1812
		public readonly int CapTop;

		// Token: 0x04000715 RID: 1813
		public readonly Hashtable CapNames;

		// Token: 0x04000716 RID: 1814
		public readonly string[] CapsList;

		// Token: 0x04000717 RID: 1815
		public readonly RegexOptions Options;
	}
}
