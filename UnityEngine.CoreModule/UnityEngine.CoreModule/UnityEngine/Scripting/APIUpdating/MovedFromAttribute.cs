using System;

namespace UnityEngine.Scripting.APIUpdating
{
	// Token: 0x020001A3 RID: 419
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Delegate)]
	public class MovedFromAttribute : Attribute
	{
		// Token: 0x06000864 RID: 2148 RVA: 0x00013B94 File Offset: 0x00011D94
		public MovedFromAttribute(bool autoUpdateAPI, string sourceNamespace = null, string sourceAssembly = null, string sourceClassName = null)
		{
			this.data.Set(autoUpdateAPI, sourceNamespace, sourceAssembly, sourceClassName);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00013BAF File Offset: 0x00011DAF
		public MovedFromAttribute(string sourceNamespace)
		{
			this.data.Set(true, sourceNamespace, null, null);
		}

		// Token: 0x040005D7 RID: 1495
		internal MovedFromAttributeData data;
	}
}
