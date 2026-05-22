using System;

namespace System.Runtime.InteropServices.ComTypes
{
	/// <summary>Provides the managed definition of the ITypeLib interface.</summary>
	// Token: 0x0200056C RID: 1388
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("00020402-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ITypeLib
	{
		// Token: 0x06002B26 RID: 11046
		void $__Stripped0_GetTypeInfoCount();

		// Token: 0x06002B27 RID: 11047
		void $__Stripped1_GetTypeInfo();

		// Token: 0x06002B28 RID: 11048
		void $__Stripped2_GetTypeInfoType();

		// Token: 0x06002B29 RID: 11049
		void $__Stripped3_GetTypeInfoOfGuid();

		// Token: 0x06002B2A RID: 11050
		void $__Stripped4_GetLibAttr();

		// Token: 0x06002B2B RID: 11051
		void $__Stripped5_GetTypeComp();

		// Token: 0x06002B2C RID: 11052
		void $__Stripped6_GetDocumentation();

		// Token: 0x06002B2D RID: 11053
		void $__Stripped7_IsName();

		// Token: 0x06002B2E RID: 11054
		void $__Stripped8_FindName();

		// Token: 0x06002B2F RID: 11055
		void $__Stripped9_ReleaseTLibAttr();
	}
}
