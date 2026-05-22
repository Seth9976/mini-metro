using System;

namespace System.Reflection
{
	/// <summary>Defines a company name custom attribute for an assembly manifest.</summary>
	// Token: 0x020005DA RID: 1498
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyCompanyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyCompanyAttribute" /> class.</summary>
		/// <param name="company">The company name information. </param>
		// Token: 0x06002CDC RID: 11484 RVA: 0x000B09D3 File Offset: 0x000AEBD3
		public AssemblyCompanyAttribute(string company)
		{
			this.Company = company;
		}

		/// <summary>Gets company name information.</summary>
		/// <returns>A string containing the company name.</returns>
		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06002CDD RID: 11485 RVA: 0x000B09E2 File Offset: 0x000AEBE2
		public string Company { get; }
	}
}
