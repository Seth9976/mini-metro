using System;

namespace System.Xml.Schema
{
	// Token: 0x020001C4 RID: 452
	internal class LeafNode : SyntaxTreeNode
	{
		// Token: 0x06001740 RID: 5952 RVA: 0x00084810 File Offset: 0x00082A10
		public LeafNode(int pos)
		{
			this.pos = pos;
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001741 RID: 5953 RVA: 0x0008481F File Offset: 0x00082A1F
		// (set) Token: 0x06001742 RID: 5954 RVA: 0x00084827 File Offset: 0x00082A27
		public int Pos
		{
			get
			{
				return this.pos;
			}
			set
			{
				this.pos = value;
			}
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x00003060 File Offset: 0x00001260
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x00084830 File Offset: 0x00082A30
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			firstpos.Set(this.pos);
			lastpos.Set(this.pos);
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06001745 RID: 5957 RVA: 0x00004CFD File Offset: 0x00002EFD
		public override bool IsNullable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000905 RID: 2309
		private int pos;
	}
}
