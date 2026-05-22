using System;

namespace System.ComponentModel
{
	/// <summary>Specifies the filter string and filter type to use for a toolbox item.</summary>
	// Token: 0x02000312 RID: 786
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
	[Serializable]
	public sealed class ToolboxItemFilterAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ToolboxItemFilterAttribute" /> class using the specified filter string.</summary>
		/// <param name="filterString">The filter string for the toolbox item. </param>
		// Token: 0x06001393 RID: 5011 RVA: 0x0004C587 File Offset: 0x0004A787
		public ToolboxItemFilterAttribute(string filterString)
			: this(filterString, ToolboxItemFilterType.Allow)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ToolboxItemFilterAttribute" /> class using the specified filter string and type.</summary>
		/// <param name="filterString">The filter string for the toolbox item. </param>
		/// <param name="filterType">A <see cref="T:System.ComponentModel.ToolboxItemFilterType" /> indicating the type of the filter. </param>
		// Token: 0x06001394 RID: 5012 RVA: 0x0004C591 File Offset: 0x0004A791
		public ToolboxItemFilterAttribute(string filterString, ToolboxItemFilterType filterType)
		{
			this.FilterString = filterString ?? string.Empty;
			this.FilterType = filterType;
		}

		/// <summary>Gets the filter string for the toolbox item.</summary>
		/// <returns>The filter string for the toolbox item.</returns>
		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001395 RID: 5013 RVA: 0x0004C5B0 File Offset: 0x0004A7B0
		public string FilterString { get; }

		/// <summary>Gets the type of the filter.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.ToolboxItemFilterType" /> that indicates the type of the filter.</returns>
		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001396 RID: 5014 RVA: 0x0004C5B8 File Offset: 0x0004A7B8
		public ToolboxItemFilterType FilterType { get; }

		/// <summary>Gets the type ID for the attribute.</summary>
		/// <returns>The type ID for this attribute. All <see cref="T:System.ComponentModel.ToolboxItemFilterAttribute" /> objects with the same filter string return the same type ID.</returns>
		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001397 RID: 5015 RVA: 0x0004C5C0 File Offset: 0x0004A7C0
		public override object TypeId
		{
			get
			{
				string text;
				if ((text = this._typeId) == null)
				{
					text = (this._typeId = base.GetType().FullName + this.FilterString);
				}
				return text;
			}
		}

		/// <param name="obj">The object to compare.</param>
		// Token: 0x06001398 RID: 5016 RVA: 0x0004C5F8 File Offset: 0x0004A7F8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ToolboxItemFilterAttribute toolboxItemFilterAttribute = obj as ToolboxItemFilterAttribute;
			return toolboxItemFilterAttribute != null && toolboxItemFilterAttribute.FilterType.Equals(this.FilterType) && toolboxItemFilterAttribute.FilterString.Equals(this.FilterString);
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x0004C649 File Offset: 0x0004A849
		public override int GetHashCode()
		{
			return this.FilterString.GetHashCode();
		}

		/// <summary>Indicates whether the specified object has a matching filter string.</summary>
		/// <returns>true if the specified object has a matching filter string; otherwise, false.</returns>
		/// <param name="obj">The object to test for a matching filter string. </param>
		// Token: 0x0600139A RID: 5018 RVA: 0x0004C658 File Offset: 0x0004A858
		public override bool Match(object obj)
		{
			ToolboxItemFilterAttribute toolboxItemFilterAttribute = obj as ToolboxItemFilterAttribute;
			return toolboxItemFilterAttribute != null && toolboxItemFilterAttribute.FilterString.Equals(this.FilterString);
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x0004C687 File Offset: 0x0004A887
		public override string ToString()
		{
			return this.FilterString + "," + Enum.GetName(typeof(ToolboxItemFilterType), this.FilterType);
		}

		// Token: 0x04000BE1 RID: 3041
		private string _typeId;
	}
}
