using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200010F RID: 271
	internal class ArrayMapping : TypeMapping
	{
		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x0003E0EA File Offset: 0x0003C2EA
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x0003E0F2 File Offset: 0x0003C2F2
		internal ElementAccessor[] Elements
		{
			get
			{
				return this.elements;
			}
			set
			{
				this.elements = value;
				this.sortedElements = null;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x0003E104 File Offset: 0x0003C304
		internal ElementAccessor[] ElementsSortedByDerivation
		{
			get
			{
				if (this.sortedElements != null)
				{
					return this.sortedElements;
				}
				if (this.elements == null)
				{
					return null;
				}
				this.sortedElements = new ElementAccessor[this.elements.Length];
				Array.Copy(this.elements, 0, this.sortedElements, 0, this.elements.Length);
				AccessorMapping.SortMostToLeastDerived(this.sortedElements);
				return this.sortedElements;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x0003E169 File Offset: 0x0003C369
		// (set) Token: 0x06000DF4 RID: 3572 RVA: 0x0003E171 File Offset: 0x0003C371
		internal ArrayMapping Next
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

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x0003E17A File Offset: 0x0003C37A
		// (set) Token: 0x06000DF6 RID: 3574 RVA: 0x0003E182 File Offset: 0x0003C382
		internal StructMapping TopLevelMapping
		{
			get
			{
				return this.topLevelMapping;
			}
			set
			{
				this.topLevelMapping = value;
			}
		}

		// Token: 0x040005E7 RID: 1511
		private ElementAccessor[] elements;

		// Token: 0x040005E8 RID: 1512
		private ElementAccessor[] sortedElements;

		// Token: 0x040005E9 RID: 1513
		private ArrayMapping next;

		// Token: 0x040005EA RID: 1514
		private StructMapping topLevelMapping;
	}
}
