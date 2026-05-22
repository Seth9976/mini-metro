using System;

namespace System.Runtime.CompilerServices
{
	/// <summary>Specifies that types that are ordinarily visible only within the current assembly are visible to a specified assembly.</summary>
	// Token: 0x020005AE RID: 1454
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
	public sealed class InternalsVisibleToAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.InternalsVisibleToAttribute" /> class with the name of the specified friend assembly. </summary>
		/// <param name="assemblyName">The name of a friend assembly.</param>
		// Token: 0x06002BD5 RID: 11221 RVA: 0x000AB51B File Offset: 0x000A971B
		public InternalsVisibleToAttribute(string assemblyName)
		{
			this._assemblyName = assemblyName;
		}

		/// <summary>This property is not implemented.</summary>
		/// <returns>This property does not return a value.</returns>
		// Token: 0x170005C8 RID: 1480
		// (set) Token: 0x06002BD6 RID: 11222 RVA: 0x000AB531 File Offset: 0x000A9731
		public bool AllInternalsVisible
		{
			set
			{
				this._allInternalsVisible = value;
			}
		}

		// Token: 0x040016DC RID: 5852
		private string _assemblyName;

		// Token: 0x040016DD RID: 5853
		private bool _allInternalsVisible = true;
	}
}
