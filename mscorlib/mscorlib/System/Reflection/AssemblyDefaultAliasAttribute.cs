using System;

namespace System.Reflection
{
	/// <summary>Defines a friendly default alias for an assembly manifest.</summary>
	// Token: 0x020005DE RID: 1502
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyDefaultAliasAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyDefaultAliasAttribute" /> class.</summary>
		/// <param name="defaultAlias">The assembly default alias information. </param>
		// Token: 0x06002CE0 RID: 11488 RVA: 0x000B0A08 File Offset: 0x000AEC08
		public AssemblyDefaultAliasAttribute(string defaultAlias)
		{
			this.<DefaultAlias>k__BackingField = defaultAlias;
		}
	}
}
