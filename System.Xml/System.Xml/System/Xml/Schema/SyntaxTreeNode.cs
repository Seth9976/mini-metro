using System;

namespace System.Xml.Schema
{
	// Token: 0x020001C3 RID: 451
	internal abstract class SyntaxTreeNode
	{
		// Token: 0x0600173B RID: 5947
		public abstract void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions);

		// Token: 0x0600173C RID: 5948
		public abstract void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos);

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x0600173D RID: 5949
		public abstract bool IsNullable { get; }

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x0600173E RID: 5950 RVA: 0x00004CFD File Offset: 0x00002EFD
		public virtual bool IsRangeNode
		{
			get
			{
				return false;
			}
		}
	}
}
