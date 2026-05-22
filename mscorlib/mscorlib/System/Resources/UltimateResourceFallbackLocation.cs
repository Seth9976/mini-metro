using System;

namespace System.Resources
{
	/// <summary>Specifies whether a <see cref="T:System.Resources.ResourceManager" /> object looks for the resources of the app's default culture in the main assembly or in a satellite assembly. </summary>
	// Token: 0x020005C3 RID: 1475
	public enum UltimateResourceFallbackLocation
	{
		/// <summary>Fallback resources are located in the main assembly.</summary>
		// Token: 0x0400171E RID: 5918
		MainAssembly,
		/// <summary>Fallback resources are located in a satellite assembly. </summary>
		// Token: 0x0400171F RID: 5919
		Satellite
	}
}
