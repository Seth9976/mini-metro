using System;

namespace System.Xml.Schema
{
	// Token: 0x020001AF RID: 431
	internal class ForwardAxis
	{
		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x060016A1 RID: 5793 RVA: 0x000824FE File Offset: 0x000806FE
		internal DoubleLinkAxis RootNode
		{
			get
			{
				return this._rootNode;
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x060016A2 RID: 5794 RVA: 0x00082506 File Offset: 0x00080706
		internal DoubleLinkAxis TopNode
		{
			get
			{
				return this._topNode;
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x060016A3 RID: 5795 RVA: 0x0008250E File Offset: 0x0008070E
		internal bool IsAttribute
		{
			get
			{
				return this._isAttribute;
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x060016A4 RID: 5796 RVA: 0x00082516 File Offset: 0x00080716
		internal bool IsDss
		{
			get
			{
				return this._isDss;
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x060016A5 RID: 5797 RVA: 0x0008251E File Offset: 0x0008071E
		internal bool IsSelfAxis
		{
			get
			{
				return this._isSelfAxis;
			}
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x00082528 File Offset: 0x00080728
		public ForwardAxis(DoubleLinkAxis axis, bool isdesorself)
		{
			this._isDss = isdesorself;
			this._isAttribute = Asttree.IsAttribute(axis);
			this._topNode = axis;
			this._rootNode = axis;
			while (this._rootNode.Input != null)
			{
				this._rootNode = (DoubleLinkAxis)this._rootNode.Input;
			}
			this._isSelfAxis = Asttree.IsSelf(this._topNode);
		}

		// Token: 0x040008B0 RID: 2224
		private DoubleLinkAxis _topNode;

		// Token: 0x040008B1 RID: 2225
		private DoubleLinkAxis _rootNode;

		// Token: 0x040008B2 RID: 2226
		private bool _isAttribute;

		// Token: 0x040008B3 RID: 2227
		private bool _isDss;

		// Token: 0x040008B4 RID: 2228
		private bool _isSelfAxis;
	}
}
