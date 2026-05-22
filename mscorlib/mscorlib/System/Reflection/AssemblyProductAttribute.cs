using System;

namespace System.Reflection
{
	/// <summary>Defines a product name custom attribute for an assembly manifest.</summary>
	// Token: 0x020005E5 RID: 1509
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyProductAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyProductAttribute" /> class.</summary>
		/// <param name="product">The product name information. </param>
		// Token: 0x06002CE7 RID: 11495 RVA: 0x000B0A78 File Offset: 0x000AEC78
		public AssemblyProductAttribute(string product)
		{
			this.Product = product;
		}

		/// <summary>Gets product name information.</summary>
		/// <returns>A string containing the product name.</returns>
		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06002CE8 RID: 11496 RVA: 0x000B0A87 File Offset: 0x000AEC87
		public string Product { get; }
	}
}
