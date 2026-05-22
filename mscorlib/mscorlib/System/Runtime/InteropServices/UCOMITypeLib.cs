using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Use <see cref="T:System.Runtime.InteropServices.ComTypes.ITypeLib" /> instead.</summary>
	// Token: 0x0200054F RID: 1359
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("00020402-0000-0000-c000-000000000046")]
	[Obsolete]
	[ComImport]
	public interface UCOMITypeLib
	{
		// Token: 0x06002AEA RID: 10986
		void $__Stripped0_GetTypeInfoCount();

		// Token: 0x06002AEB RID: 10987
		void $__Stripped1_GetTypeInfo();

		// Token: 0x06002AEC RID: 10988
		void $__Stripped2_GetTypeInfoType();

		// Token: 0x06002AED RID: 10989
		void $__Stripped3_GetTypeInfoOfGuid();

		// Token: 0x06002AEE RID: 10990
		void $__Stripped4_GetLibAttr();

		// Token: 0x06002AEF RID: 10991
		void $__Stripped5_GetTypeComp();

		// Token: 0x06002AF0 RID: 10992
		void $__Stripped6_GetDocumentation();

		// Token: 0x06002AF1 RID: 10993
		void $__Stripped7_IsName();

		// Token: 0x06002AF2 RID: 10994
		void $__Stripped8_FindName();

		// Token: 0x06002AF3 RID: 10995
		void $__Stripped9_ReleaseTLibAttr();
	}
}
