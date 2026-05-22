using System;

namespace System.Reflection
{
	/// <summary>Provides a text description for an assembly.</summary>
	// Token: 0x020005E0 RID: 1504
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyDescriptionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyDescriptionAttribute" /> class.</summary>
		/// <param name="description">The assembly description. </param>
		// Token: 0x06002CE2 RID: 11490 RVA: 0x000B0A26 File Offset: 0x000AEC26
		public AssemblyDescriptionAttribute(string description)
		{
			this.<Description>k__BackingField = description;
		}
	}
}
