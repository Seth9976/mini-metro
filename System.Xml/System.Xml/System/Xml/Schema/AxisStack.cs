using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020001AC RID: 428
	internal class AxisStack
	{
		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x0600168E RID: 5774 RVA: 0x00081FF5 File Offset: 0x000801F5
		internal ForwardAxis Subtree
		{
			get
			{
				return this._subtree;
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x0600168F RID: 5775 RVA: 0x00081FFD File Offset: 0x000801FD
		internal int Length
		{
			get
			{
				return this._stack.Count;
			}
		}

		// Token: 0x06001690 RID: 5776 RVA: 0x0008200A File Offset: 0x0008020A
		public AxisStack(ForwardAxis faxis, ActiveAxis parent)
		{
			this._subtree = faxis;
			this._stack = new ArrayList();
			this._parent = parent;
			if (!faxis.IsDss)
			{
				this.Push(1);
			}
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x0008203C File Offset: 0x0008023C
		internal void Push(int depth)
		{
			AxisElement axisElement = new AxisElement(this._subtree.RootNode, depth);
			this._stack.Add(axisElement);
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x00082068 File Offset: 0x00080268
		internal void Pop()
		{
			this._stack.RemoveAt(this.Length - 1);
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x0008207D File Offset: 0x0008027D
		internal static bool Equal(string thisname, string thisURN, string name, string URN)
		{
			if (thisURN == null)
			{
				if (URN != null && URN.Length != 0)
				{
					return false;
				}
			}
			else if (thisURN.Length != 0 && thisURN != URN)
			{
				return false;
			}
			return thisname.Length == 0 || !(thisname != name);
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x000820B8 File Offset: 0x000802B8
		internal void MoveToParent(string name, string URN, int depth)
		{
			if (this._subtree.IsSelfAxis)
			{
				return;
			}
			for (int i = 0; i < this._stack.Count; i++)
			{
				((AxisElement)this._stack[i]).MoveToParent(depth, this._subtree);
			}
			if (this._subtree.IsDss && AxisStack.Equal(this._subtree.RootNode.Name, this._subtree.RootNode.Urn, name, URN))
			{
				this.Pop();
			}
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x00082144 File Offset: 0x00080344
		internal bool MoveToChild(string name, string URN, int depth)
		{
			bool flag = false;
			if (this._subtree.IsDss && AxisStack.Equal(this._subtree.RootNode.Name, this._subtree.RootNode.Urn, name, URN))
			{
				this.Push(-1);
			}
			for (int i = 0; i < this._stack.Count; i++)
			{
				if (((AxisElement)this._stack[i]).MoveToChild(name, URN, depth, this._subtree))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x000821CC File Offset: 0x000803CC
		internal bool MoveToAttribute(string name, string URN, int depth)
		{
			if (!this._subtree.IsAttribute)
			{
				return false;
			}
			if (!AxisStack.Equal(this._subtree.TopNode.Name, this._subtree.TopNode.Urn, name, URN))
			{
				return false;
			}
			bool flag = false;
			if (this._subtree.TopNode.Input == null)
			{
				return this._subtree.IsDss || depth == 1;
			}
			for (int i = 0; i < this._stack.Count; i++)
			{
				AxisElement axisElement = (AxisElement)this._stack[i];
				if (axisElement.isMatch && axisElement.CurNode == this._subtree.TopNode.Input)
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x040008A8 RID: 2216
		private ArrayList _stack;

		// Token: 0x040008A9 RID: 2217
		private ForwardAxis _subtree;

		// Token: 0x040008AA RID: 2218
		private ActiveAxis _parent;
	}
}
