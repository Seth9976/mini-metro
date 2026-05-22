using System;

namespace System.Xml.Schema
{
	// Token: 0x020001CB RID: 459
	internal sealed class QmarkNode : InteriorNode
	{
		// Token: 0x0600175F RID: 5983 RVA: 0x00084D1B File Offset: 0x00082F1B
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			base.LeftChild.ConstructPos(firstpos, lastpos, followpos);
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06001760 RID: 5984 RVA: 0x000075BF File Offset: 0x000057BF
		public override bool IsNullable
		{
			get
			{
				return true;
			}
		}
	}
}
