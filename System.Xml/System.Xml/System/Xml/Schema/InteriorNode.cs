using System;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x020001C6 RID: 454
	internal abstract class InteriorNode : SyntaxTreeNode
	{
		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x0600174B RID: 5963 RVA: 0x00084924 File Offset: 0x00082B24
		// (set) Token: 0x0600174C RID: 5964 RVA: 0x0008492C File Offset: 0x00082B2C
		public SyntaxTreeNode LeftChild
		{
			get
			{
				return this.leftChild;
			}
			set
			{
				this.leftChild = value;
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x0600174D RID: 5965 RVA: 0x00084935 File Offset: 0x00082B35
		// (set) Token: 0x0600174E RID: 5966 RVA: 0x0008493D File Offset: 0x00082B3D
		public SyntaxTreeNode RightChild
		{
			get
			{
				return this.rightChild;
			}
			set
			{
				this.rightChild = value;
			}
		}

		// Token: 0x0600174F RID: 5967 RVA: 0x00084948 File Offset: 0x00082B48
		protected void ExpandTreeNoRecursive(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
			Stack<InteriorNode> stack = new Stack<InteriorNode>();
			InteriorNode interiorNode = this;
			while (interiorNode.leftChild is ChoiceNode || interiorNode.leftChild is SequenceNode)
			{
				stack.Push(interiorNode);
				interiorNode = (InteriorNode)interiorNode.leftChild;
			}
			interiorNode.leftChild.ExpandTree(interiorNode, symbols, positions);
			for (;;)
			{
				if (interiorNode.rightChild != null)
				{
					interiorNode.rightChild.ExpandTree(interiorNode, symbols, positions);
				}
				if (stack.Count == 0)
				{
					break;
				}
				interiorNode = stack.Pop();
			}
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x000849C1 File Offset: 0x00082BC1
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
			this.leftChild.ExpandTree(this, symbols, positions);
			if (this.rightChild != null)
			{
				this.rightChild.ExpandTree(this, symbols, positions);
			}
		}

		// Token: 0x04000908 RID: 2312
		private SyntaxTreeNode leftChild;

		// Token: 0x04000909 RID: 2313
		private SyntaxTreeNode rightChild;
	}
}
