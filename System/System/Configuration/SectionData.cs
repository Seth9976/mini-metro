using System;

namespace System.Configuration
{
	// Token: 0x02000139 RID: 313
	internal class SectionData
	{
		// Token: 0x0600061B RID: 1563 RVA: 0x0001E90B File Offset: 0x0001CB0B
		public SectionData(string sectionName, string typeName, bool allowLocation, AllowDefinition allowDefinition, bool requirePermission)
		{
			this.SectionName = sectionName;
			this.TypeName = typeName;
			this.AllowLocation = allowLocation;
			this.AllowDefinition = allowDefinition;
			this.RequirePermission = requirePermission;
		}

		// Token: 0x04000557 RID: 1367
		public readonly string SectionName;

		// Token: 0x04000558 RID: 1368
		public readonly string TypeName;

		// Token: 0x04000559 RID: 1369
		public readonly bool AllowLocation;

		// Token: 0x0400055A RID: 1370
		public readonly AllowDefinition AllowDefinition;

		// Token: 0x0400055B RID: 1371
		public string FileName;

		// Token: 0x0400055C RID: 1372
		public readonly bool RequirePermission;
	}
}
