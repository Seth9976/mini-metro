using System;

namespace System.Reflection
{
	/// <summary>Specifies the resource location.</summary>
	// Token: 0x02000612 RID: 1554
	[Flags]
	public enum ResourceLocation
	{
		/// <summary>Specifies that the resource is contained in another assembly.</summary>
		// Token: 0x04001858 RID: 6232
		ContainedInAnotherAssembly = 2,
		/// <summary>Specifies that the resource is contained in the manifest file.</summary>
		// Token: 0x04001859 RID: 6233
		ContainedInManifestFile = 4,
		/// <summary>Specifies an embedded (that is, non-linked) resource.</summary>
		// Token: 0x0400185A RID: 6234
		Embedded = 1
	}
}
