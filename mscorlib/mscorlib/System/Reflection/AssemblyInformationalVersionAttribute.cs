using System;

namespace System.Reflection
{
	/// <summary>Defines additional version information for an assembly manifest.</summary>
	// Token: 0x020005E2 RID: 1506
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyInformationalVersionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyInformationalVersionAttribute" /> class.</summary>
		/// <param name="informationalVersion">The assembly version information. </param>
		// Token: 0x06002CE4 RID: 11492 RVA: 0x000B0A52 File Offset: 0x000AEC52
		public AssemblyInformationalVersionAttribute(string informationalVersion)
		{
			this.InformationalVersion = informationalVersion;
		}

		/// <summary>Gets version information.</summary>
		/// <returns>A string containing the version information.</returns>
		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06002CE5 RID: 11493 RVA: 0x000B0A61 File Offset: 0x000AEC61
		public string InformationalVersion { get; }
	}
}
