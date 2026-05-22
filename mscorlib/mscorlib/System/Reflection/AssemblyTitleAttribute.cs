using System;

namespace System.Reflection
{
	/// <summary>Specifies a description for an assembly.</summary>
	// Token: 0x020005E6 RID: 1510
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyTitleAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyTitleAttribute" /> class.</summary>
		/// <param name="title">The assembly title. </param>
		// Token: 0x06002CE9 RID: 11497 RVA: 0x000B0A8F File Offset: 0x000AEC8F
		public AssemblyTitleAttribute(string title)
		{
			this.<Title>k__BackingField = title;
		}
	}
}
