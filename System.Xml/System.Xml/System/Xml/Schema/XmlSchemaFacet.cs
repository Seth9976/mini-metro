using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Abstract class for all facets that are used when simple types are derived by restriction.</summary>
	// Token: 0x02000274 RID: 628
	public abstract class XmlSchemaFacet : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the value attribute of the facet.</summary>
		/// <returns>The value attribute.</returns>
		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06001DA7 RID: 7591 RVA: 0x000A672F File Offset: 0x000A492F
		// (set) Token: 0x06001DA8 RID: 7592 RVA: 0x000A6737 File Offset: 0x000A4937
		[XmlAttribute("value")]
		public string Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		/// <summary>Gets or sets information that indicates that this facet is fixed.</summary>
		/// <returns>If true, value is fixed; otherwise, false. The default is false.Optional.</returns>
		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06001DA9 RID: 7593 RVA: 0x000A6740 File Offset: 0x000A4940
		// (set) Token: 0x06001DAA RID: 7594 RVA: 0x000A6748 File Offset: 0x000A4948
		[XmlAttribute("fixed")]
		[DefaultValue(false)]
		public virtual bool IsFixed
		{
			get
			{
				return this.isFixed;
			}
			set
			{
				if (!(this is XmlSchemaEnumerationFacet) && !(this is XmlSchemaPatternFacet))
				{
					this.isFixed = value;
				}
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06001DAB RID: 7595 RVA: 0x000A6761 File Offset: 0x000A4961
		// (set) Token: 0x06001DAC RID: 7596 RVA: 0x000A6769 File Offset: 0x000A4969
		internal FacetType FacetType
		{
			get
			{
				return this.facetType;
			}
			set
			{
				this.facetType = value;
			}
		}

		// Token: 0x04000D01 RID: 3329
		private string value;

		// Token: 0x04000D02 RID: 3330
		private bool isFixed;

		// Token: 0x04000D03 RID: 3331
		private FacetType facetType;
	}
}
