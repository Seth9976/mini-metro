using System;

namespace UnityEngine
{
	// Token: 0x020000F8 RID: 248
	public class ResourcesAPI
	{
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0000E0B1 File Offset: 0x0000C2B1
		internal static ResourcesAPI ActiveAPI
		{
			get
			{
				return ResourcesAPI.overrideAPI ?? ResourcesAPI.s_DefaultAPI;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0000E0C1 File Offset: 0x0000C2C1
		public static ResourcesAPI overrideAPI { get; }

		// Token: 0x06000591 RID: 1425 RVA: 0x0000E0C8 File Offset: 0x0000C2C8
		protected internal ResourcesAPI()
		{
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0000E0D2 File Offset: 0x0000C2D2
		protected internal virtual Shader FindShaderByName(string name)
		{
			return ResourcesAPIInternal.FindShaderByName(name);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0000E0DA File Offset: 0x0000C2DA
		protected internal virtual Object Load(string path, Type systemTypeInstance)
		{
			return ResourcesAPIInternal.Load(path, systemTypeInstance);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0000E0E3 File Offset: 0x0000C2E3
		protected internal virtual Object[] LoadAll(string path, Type systemTypeInstance)
		{
			return ResourcesAPIInternal.LoadAll(path, systemTypeInstance);
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0000E0EC File Offset: 0x0000C2EC
		protected internal virtual void UnloadAsset(Object assetToUnload)
		{
			ResourcesAPIInternal.UnloadAsset(assetToUnload);
		}

		// Token: 0x04000491 RID: 1169
		private static ResourcesAPI s_DefaultAPI = new ResourcesAPI();
	}
}
