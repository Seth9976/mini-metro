using System;

namespace System.Reflection
{
	/// <summary>Specifies the build configuration, such as retail or debug, for an assembly.</summary>
	// Token: 0x020005DB RID: 1499
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyConfigurationAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyConfigurationAttribute" /> class.</summary>
		/// <param name="configuration">The assembly configuration. </param>
		// Token: 0x06002CDE RID: 11486 RVA: 0x000B09EA File Offset: 0x000AEBEA
		public AssemblyConfigurationAttribute(string configuration)
		{
			this.<Configuration>k__BackingField = configuration;
		}
	}
}
