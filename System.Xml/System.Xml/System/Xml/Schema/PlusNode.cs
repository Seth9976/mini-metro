using System;

namespace System.Xml.Schema
{
	// Token: 0x020001CA RID: 458
	internal sealed class PlusNode : InteriorNode
	{
		// Token: 0x0600175C RID: 5980 RVA: 0x00084CD4 File Offset: 0x00082ED4
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			base.LeftChild.ConstructPos(firstpos, lastpos, followpos);
			for (int num = lastpos.NextSet(-1); num != -1; num = lastpos.NextSet(num))
			{
				followpos[num].Or(firstpos);
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x0600175D RID: 5981 RVA: 0x00084D0E File Offset: 0x00082F0E
		public override bool IsNullable
		{
			get
			{
				return base.LeftChild.IsNullable;
			}
		}
	}
}
