using System;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x020001C7 RID: 455
	internal sealed class SequenceNode : InteriorNode
	{
		// Token: 0x06001752 RID: 5970 RVA: 0x000849F0 File Offset: 0x00082BF0
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			Stack<SequenceNode.SequenceConstructPosContext> stack = new Stack<SequenceNode.SequenceConstructPosContext>();
			SequenceNode.SequenceConstructPosContext sequenceConstructPosContext = new SequenceNode.SequenceConstructPosContext(this, firstpos, lastpos);
			SequenceNode sequenceNode;
			for (;;)
			{
				sequenceNode = sequenceConstructPosContext.this_;
				sequenceConstructPosContext.lastposLeft = new BitSet(lastpos.Count);
				if (!(sequenceNode.LeftChild is SequenceNode))
				{
					break;
				}
				stack.Push(sequenceConstructPosContext);
				sequenceConstructPosContext = new SequenceNode.SequenceConstructPosContext((SequenceNode)sequenceNode.LeftChild, sequenceConstructPosContext.firstpos, sequenceConstructPosContext.lastposLeft);
			}
			sequenceNode.LeftChild.ConstructPos(sequenceConstructPosContext.firstpos, sequenceConstructPosContext.lastposLeft, followpos);
			for (;;)
			{
				sequenceConstructPosContext.firstposRight = new BitSet(firstpos.Count);
				sequenceNode.RightChild.ConstructPos(sequenceConstructPosContext.firstposRight, sequenceConstructPosContext.lastpos, followpos);
				if (sequenceNode.LeftChild.IsNullable && !sequenceNode.RightChild.IsRangeNode)
				{
					sequenceConstructPosContext.firstpos.Or(sequenceConstructPosContext.firstposRight);
				}
				if (sequenceNode.RightChild.IsNullable)
				{
					sequenceConstructPosContext.lastpos.Or(sequenceConstructPosContext.lastposLeft);
				}
				for (int num = sequenceConstructPosContext.lastposLeft.NextSet(-1); num != -1; num = sequenceConstructPosContext.lastposLeft.NextSet(num))
				{
					followpos[num].Or(sequenceConstructPosContext.firstposRight);
				}
				if (sequenceNode.RightChild.IsRangeNode)
				{
					((LeafRangeNode)sequenceNode.RightChild).NextIteration = sequenceConstructPosContext.firstpos.Clone();
				}
				if (stack.Count == 0)
				{
					break;
				}
				sequenceConstructPosContext = stack.Pop();
				sequenceNode = sequenceConstructPosContext.this_;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001753 RID: 5971 RVA: 0x00084B58 File Offset: 0x00082D58
		public override bool IsNullable
		{
			get
			{
				SequenceNode sequenceNode = this;
				while (!sequenceNode.RightChild.IsRangeNode || !(((LeafRangeNode)sequenceNode.RightChild).Min == 0m))
				{
					if (!sequenceNode.RightChild.IsNullable && !sequenceNode.RightChild.IsRangeNode)
					{
						return false;
					}
					SyntaxTreeNode leftChild = sequenceNode.LeftChild;
					sequenceNode = leftChild as SequenceNode;
					if (sequenceNode == null)
					{
						return leftChild.IsNullable;
					}
				}
				return true;
			}
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x00084BC5 File Offset: 0x00082DC5
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
			base.ExpandTreeNoRecursive(parent, symbols, positions);
		}

		// Token: 0x020001C8 RID: 456
		private struct SequenceConstructPosContext
		{
			// Token: 0x06001756 RID: 5974 RVA: 0x00084BD8 File Offset: 0x00082DD8
			public SequenceConstructPosContext(SequenceNode node, BitSet firstpos, BitSet lastpos)
			{
				this.this_ = node;
				this.firstpos = firstpos;
				this.lastpos = lastpos;
				this.lastposLeft = null;
				this.firstposRight = null;
			}

			// Token: 0x0400090A RID: 2314
			public SequenceNode this_;

			// Token: 0x0400090B RID: 2315
			public BitSet firstpos;

			// Token: 0x0400090C RID: 2316
			public BitSet lastpos;

			// Token: 0x0400090D RID: 2317
			public BitSet lastposLeft;

			// Token: 0x0400090E RID: 2318
			public BitSet firstposRight;
		}
	}
}
