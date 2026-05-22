using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020001C5 RID: 453
	internal class NamespaceListNode : SyntaxTreeNode
	{
		// Token: 0x06001746 RID: 5958 RVA: 0x0008484A File Offset: 0x00082A4A
		public NamespaceListNode(NamespaceList namespaceList, object particle)
		{
			this.namespaceList = namespaceList;
			this.particle = particle;
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x00084860 File Offset: 0x00082A60
		public virtual ICollection GetResolvedSymbols(SymbolsDictionary symbols)
		{
			return symbols.GetNamespaceListSymbols(this.namespaceList);
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x00084870 File Offset: 0x00082A70
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
			SyntaxTreeNode syntaxTreeNode = null;
			foreach (object obj in this.GetResolvedSymbols(symbols))
			{
				int num = (int)obj;
				if (symbols.GetParticle(num) != this.particle)
				{
					symbols.IsUpaEnforced = false;
				}
				LeafNode leafNode = new LeafNode(positions.Add(num, this.particle));
				if (syntaxTreeNode == null)
				{
					syntaxTreeNode = leafNode;
				}
				else
				{
					syntaxTreeNode = new ChoiceNode
					{
						LeftChild = syntaxTreeNode,
						RightChild = leafNode
					};
				}
			}
			if (parent.LeftChild == this)
			{
				parent.LeftChild = syntaxTreeNode;
				return;
			}
			parent.RightChild = syntaxTreeNode;
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x0002255D File Offset: 0x0002075D
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x0600174A RID: 5962 RVA: 0x0002255D File Offset: 0x0002075D
		public override bool IsNullable
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x04000906 RID: 2310
		protected NamespaceList namespaceList;

		// Token: 0x04000907 RID: 2311
		protected object particle;
	}
}
