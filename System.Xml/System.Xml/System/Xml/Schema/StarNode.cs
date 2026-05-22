using System;

namespace System.Xml.Schema
{
	// Token: 0x020001CC RID: 460
	internal sealed class StarNode : InteriorNode
	{
		// Token: 0x06001762 RID: 5986 RVA: 0x00084D2C File Offset: 0x00082F2C
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			base.LeftChild.ConstructPos(firstpos, lastpos, followpos);
			for (int num = lastpos.NextSet(-1); num != -1; num = lastpos.NextSet(num))
			{
				followpos[num].Or(firstpos);
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06001763 RID: 5987 RVA: 0x000075BF File Offset: 0x000057BF
		public override bool IsNullable
		{
			get
			{
				return true;
			}
		}
	}
}
