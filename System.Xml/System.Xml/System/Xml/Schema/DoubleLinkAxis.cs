using System;
using MS.Internal.Xml.XPath;

namespace System.Xml.Schema
{
	// Token: 0x020001AE RID: 430
	internal class DoubleLinkAxis : Axis
	{
		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x0600169D RID: 5789 RVA: 0x00082478 File Offset: 0x00080678
		// (set) Token: 0x0600169E RID: 5790 RVA: 0x00082480 File Offset: 0x00080680
		internal Axis Next
		{
			get
			{
				return this.next;
			}
			set
			{
				this.next = value;
			}
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x0008248C File Offset: 0x0008068C
		internal DoubleLinkAxis(Axis axis, DoubleLinkAxis inputaxis)
			: base(axis.TypeOfAxis, inputaxis, axis.Prefix, axis.Name, axis.NodeType)
		{
			this.next = null;
			base.Urn = axis.Urn;
			this.abbrAxis = axis.AbbrAxis;
			if (inputaxis != null)
			{
				inputaxis.Next = this;
			}
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x000824E1 File Offset: 0x000806E1
		internal static DoubleLinkAxis ConvertTree(Axis axis)
		{
			if (axis == null)
			{
				return null;
			}
			return new DoubleLinkAxis(axis, DoubleLinkAxis.ConvertTree((Axis)axis.Input));
		}

		// Token: 0x040008AF RID: 2223
		internal Axis next;
	}
}
