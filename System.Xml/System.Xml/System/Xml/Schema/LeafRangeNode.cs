using System;

namespace System.Xml.Schema
{
	// Token: 0x020001CD RID: 461
	internal sealed class LeafRangeNode : LeafNode
	{
		// Token: 0x06001765 RID: 5989 RVA: 0x00084D66 File Offset: 0x00082F66
		public LeafRangeNode(decimal min, decimal max)
			: this(-1, min, max)
		{
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x00084D71 File Offset: 0x00082F71
		public LeafRangeNode(int pos, decimal min, decimal max)
			: base(pos)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06001767 RID: 5991 RVA: 0x00084D88 File Offset: 0x00082F88
		public decimal Max
		{
			get
			{
				return this.max;
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06001768 RID: 5992 RVA: 0x00084D90 File Offset: 0x00082F90
		public decimal Min
		{
			get
			{
				return this.min;
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06001769 RID: 5993 RVA: 0x00084D98 File Offset: 0x00082F98
		// (set) Token: 0x0600176A RID: 5994 RVA: 0x00084DA0 File Offset: 0x00082FA0
		public BitSet NextIteration
		{
			get
			{
				return this.nextIteration;
			}
			set
			{
				this.nextIteration = value;
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x0600176B RID: 5995 RVA: 0x000075BF File Offset: 0x000057BF
		public override bool IsRangeNode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x00084DA9 File Offset: 0x00082FA9
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
			if (parent.LeftChild.IsNullable)
			{
				this.min = 0m;
			}
		}

		// Token: 0x0400090F RID: 2319
		private decimal min;

		// Token: 0x04000910 RID: 2320
		private decimal max;

		// Token: 0x04000911 RID: 2321
		private BitSet nextIteration;
	}
}
