using System;

namespace System.Reflection
{
	/// <summary>Provides access to manifest resources, which are XML files that describe application dependencies.  </summary>
	// Token: 0x020005FD RID: 1533
	public class ManifestResourceInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.ManifestResourceInfo" /> class for a resource that is contained by the specified assembly and file, and that has the specified location.</summary>
		/// <param name="containingAssembly">The assembly that contains the manifest resource.</param>
		/// <param name="containingFileName">The name of the file that contains the manifest resource, if the file is not the same as the manifest file.</param>
		/// <param name="resourceLocation">A bitwise combination of enumeration values that provides information about the location of the manifest resource. </param>
		// Token: 0x06002D3D RID: 11581 RVA: 0x000B0FE0 File Offset: 0x000AF1E0
		public ManifestResourceInfo(Assembly containingAssembly, string containingFileName, ResourceLocation resourceLocation)
		{
			this.ReferencedAssembly = containingAssembly;
			this.FileName = containingFileName;
			this.ResourceLocation = resourceLocation;
		}

		/// <summary>Gets the containing assembly for the manifest resource. </summary>
		/// <returns>The manifest resource's containing assembly.</returns>
		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06002D3E RID: 11582 RVA: 0x000B0FFD File Offset: 0x000AF1FD
		public virtual Assembly ReferencedAssembly { get; }

		/// <summary>Gets the name of the file that contains the manifest resource, if it is not the same as the manifest file.  </summary>
		/// <returns>The manifest resource's file name.</returns>
		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06002D3F RID: 11583 RVA: 0x000B1005 File Offset: 0x000AF205
		public virtual string FileName { get; }

		/// <summary>Gets the manifest resource's location. </summary>
		/// <returns>A bitwise combination of <see cref="T:System.Reflection.ResourceLocation" /> flags that indicates the location of the manifest resource. </returns>
		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06002D40 RID: 11584 RVA: 0x000B100D File Offset: 0x000AF20D
		public virtual ResourceLocation ResourceLocation { get; }
	}
}
