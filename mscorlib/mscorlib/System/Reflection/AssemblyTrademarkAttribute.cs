using System;

namespace System.Reflection
{
	/// <summary>Defines a trademark custom attribute for an assembly manifest.</summary>
	// Token: 0x020005E7 RID: 1511
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyTrademarkAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyTrademarkAttribute" /> class.</summary>
		/// <param name="trademark">The trademark information. </param>
		// Token: 0x06002CEA RID: 11498 RVA: 0x000B0A9E File Offset: 0x000AEC9E
		public AssemblyTrademarkAttribute(string trademark)
		{
			this.<Trademark>k__BackingField = trademark;
		}
	}
}
