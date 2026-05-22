using System;

namespace UnityEngine.Scripting.APIUpdating
{
	// Token: 0x020001A2 RID: 418
	internal struct MovedFromAttributeData
	{
		// Token: 0x06000863 RID: 2147 RVA: 0x00013B3C File Offset: 0x00011D3C
		public void Set(bool autoUpdateAPI, string sourceNamespace = null, string sourceAssembly = null, string sourceClassName = null)
		{
			this.className = sourceClassName;
			this.classHasChanged = this.className != null;
			this.nameSpace = sourceNamespace;
			this.nameSpaceHasChanged = this.nameSpace != null;
			this.assembly = sourceAssembly;
			this.assemblyHasChanged = this.assembly != null;
			this.autoUdpateAPI = autoUpdateAPI;
		}

		// Token: 0x040005D0 RID: 1488
		public string className;

		// Token: 0x040005D1 RID: 1489
		public string nameSpace;

		// Token: 0x040005D2 RID: 1490
		public string assembly;

		// Token: 0x040005D3 RID: 1491
		public bool classHasChanged;

		// Token: 0x040005D4 RID: 1492
		public bool nameSpaceHasChanged;

		// Token: 0x040005D5 RID: 1493
		public bool assemblyHasChanged;

		// Token: 0x040005D6 RID: 1494
		public bool autoUdpateAPI;
	}
}
