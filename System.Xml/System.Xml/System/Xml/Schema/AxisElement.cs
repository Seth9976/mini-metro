using System;

namespace System.Xml.Schema
{
	// Token: 0x020001AB RID: 427
	internal class AxisElement
	{
		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06001689 RID: 5769 RVA: 0x00081E43 File Offset: 0x00080043
		internal DoubleLinkAxis CurNode
		{
			get
			{
				return this.curNode;
			}
		}

		// Token: 0x0600168A RID: 5770 RVA: 0x00081E4C File Offset: 0x0008004C
		internal AxisElement(DoubleLinkAxis node, int depth)
		{
			this.curNode = node;
			this.curDepth = depth;
			this.rootDepth = depth;
			this.isMatch = false;
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x00081E80 File Offset: 0x00080080
		internal void SetDepth(int depth)
		{
			this.curDepth = depth;
			this.rootDepth = depth;
		}

		// Token: 0x0600168C RID: 5772 RVA: 0x00081EA0 File Offset: 0x000800A0
		internal void MoveToParent(int depth, ForwardAxis parent)
		{
			if (depth != this.curDepth - 1)
			{
				if (depth == this.curDepth && this.isMatch)
				{
					this.isMatch = false;
				}
				return;
			}
			if (this.curNode.Input == parent.RootNode && parent.IsDss)
			{
				this.curNode = parent.RootNode;
				this.rootDepth = (this.curDepth = -1);
				return;
			}
			if (this.curNode.Input != null)
			{
				this.curNode = (DoubleLinkAxis)this.curNode.Input;
				this.curDepth--;
				return;
			}
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x00081F3C File Offset: 0x0008013C
		internal bool MoveToChild(string name, string URN, int depth, ForwardAxis parent)
		{
			if (Asttree.IsAttribute(this.curNode))
			{
				return false;
			}
			if (this.isMatch)
			{
				this.isMatch = false;
			}
			if (!AxisStack.Equal(this.curNode.Name, this.curNode.Urn, name, URN))
			{
				return false;
			}
			if (this.curDepth == -1)
			{
				this.SetDepth(depth);
			}
			else if (depth > this.curDepth)
			{
				return false;
			}
			if (this.curNode == parent.TopNode)
			{
				this.isMatch = true;
				return true;
			}
			DoubleLinkAxis doubleLinkAxis = (DoubleLinkAxis)this.curNode.Next;
			if (Asttree.IsAttribute(doubleLinkAxis))
			{
				this.isMatch = true;
				return false;
			}
			this.curNode = doubleLinkAxis;
			this.curDepth++;
			return false;
		}

		// Token: 0x040008A4 RID: 2212
		internal DoubleLinkAxis curNode;

		// Token: 0x040008A5 RID: 2213
		internal int rootDepth;

		// Token: 0x040008A6 RID: 2214
		internal int curDepth;

		// Token: 0x040008A7 RID: 2215
		internal bool isMatch;
	}
}
