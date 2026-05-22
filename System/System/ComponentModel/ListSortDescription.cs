using System;

namespace System.ComponentModel
{
	/// <summary>Provides a description of the sort operation applied to a data source.</summary>
	// Token: 0x020002F2 RID: 754
	public class ListSortDescription
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ListSortDescription" /> class with the specified property description and direction.</summary>
		/// <param name="property">The <see cref="T:System.ComponentModel.PropertyDescriptor" /> that describes the property by which the data source is sorted.</param>
		/// <param name="direction">One of the <see cref="T:System.ComponentModel.ListSortDescription" />  values.</param>
		// Token: 0x06001220 RID: 4640 RVA: 0x000480D0 File Offset: 0x000462D0
		public ListSortDescription(PropertyDescriptor property, ListSortDirection direction)
		{
			this.PropertyDescriptor = property;
			this.SortDirection = direction;
		}

		/// <summary>Gets or sets the abstract description of a class property associated with this <see cref="T:System.ComponentModel.ListSortDescription" /></summary>
		/// <returns>The <see cref="T:System.ComponentModel.PropertyDescriptor" /> associated with this <see cref="T:System.ComponentModel.ListSortDescription" />. </returns>
		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001221 RID: 4641 RVA: 0x000480E6 File Offset: 0x000462E6
		// (set) Token: 0x06001222 RID: 4642 RVA: 0x000480EE File Offset: 0x000462EE
		public PropertyDescriptor PropertyDescriptor { get; set; }

		/// <summary>Gets or sets the direction of the sort operation associated with this <see cref="T:System.ComponentModel.ListSortDescription" />.</summary>
		/// <returns>One of the <see cref="T:System.ComponentModel.ListSortDirection" /> values. </returns>
		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06001223 RID: 4643 RVA: 0x000480F7 File Offset: 0x000462F7
		// (set) Token: 0x06001224 RID: 4644 RVA: 0x000480FF File Offset: 0x000462FF
		public ListSortDirection SortDirection { get; set; }
	}
}
