using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020001AD RID: 429
	internal class ActiveAxis
	{
		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06001697 RID: 5783 RVA: 0x00082286 File Offset: 0x00080486
		public int CurrentDepth
		{
			get
			{
				return this._currentDepth;
			}
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x0008228E File Offset: 0x0008048E
		internal void Reactivate()
		{
			this._isActive = true;
			this._currentDepth = -1;
		}

		// Token: 0x06001699 RID: 5785 RVA: 0x000822A0 File Offset: 0x000804A0
		internal ActiveAxis(Asttree axisTree)
		{
			this._axisTree = axisTree;
			this._currentDepth = -1;
			this._axisStack = new ArrayList(axisTree.SubtreeArray.Count);
			for (int i = 0; i < axisTree.SubtreeArray.Count; i++)
			{
				AxisStack axisStack = new AxisStack((ForwardAxis)axisTree.SubtreeArray[i], this);
				this._axisStack.Add(axisStack);
			}
			this._isActive = true;
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x0008231C File Offset: 0x0008051C
		public bool MoveToStartElement(string localname, string URN)
		{
			if (!this._isActive)
			{
				return false;
			}
			this._currentDepth++;
			bool flag = false;
			for (int i = 0; i < this._axisStack.Count; i++)
			{
				AxisStack axisStack = (AxisStack)this._axisStack[i];
				if (axisStack.Subtree.IsSelfAxis)
				{
					if (axisStack.Subtree.IsDss || this.CurrentDepth == 0)
					{
						flag = true;
					}
				}
				else if (this.CurrentDepth != 0 && axisStack.MoveToChild(localname, URN, this._currentDepth))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x000823AC File Offset: 0x000805AC
		public virtual bool EndElement(string localname, string URN)
		{
			if (this._currentDepth == 0)
			{
				this._isActive = false;
				this._currentDepth--;
			}
			if (!this._isActive)
			{
				return false;
			}
			for (int i = 0; i < this._axisStack.Count; i++)
			{
				((AxisStack)this._axisStack[i]).MoveToParent(localname, URN, this._currentDepth);
			}
			this._currentDepth--;
			return false;
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x00082424 File Offset: 0x00080624
		public bool MoveToAttribute(string localname, string URN)
		{
			if (!this._isActive)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < this._axisStack.Count; i++)
			{
				if (((AxisStack)this._axisStack[i]).MoveToAttribute(localname, URN, this._currentDepth + 1))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x040008AB RID: 2219
		private int _currentDepth;

		// Token: 0x040008AC RID: 2220
		private bool _isActive;

		// Token: 0x040008AD RID: 2221
		private Asttree _axisTree;

		// Token: 0x040008AE RID: 2222
		private ArrayList _axisStack;
	}
}
