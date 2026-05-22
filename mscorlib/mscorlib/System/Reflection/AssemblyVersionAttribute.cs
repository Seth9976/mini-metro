using System;

namespace System.Reflection
{
	/// <summary>Specifies the version of the assembly being attributed.</summary>
	// Token: 0x020005E8 RID: 1512
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyVersionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the AssemblyVersionAttribute class with the version number of the assembly being attributed.</summary>
		/// <param name="version">The version number of the attributed assembly. </param>
		// Token: 0x06002CEB RID: 11499 RVA: 0x000B0AAD File Offset: 0x000AECAD
		public AssemblyVersionAttribute(string version)
		{
			this.Version = version;
		}

		/// <summary>Gets the version number of the attributed assembly.</summary>
		/// <returns>A string containing the assembly version number.</returns>
		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06002CEC RID: 11500 RVA: 0x000B0ABC File Offset: 0x000AECBC
		public string Version { get; }
	}
}
