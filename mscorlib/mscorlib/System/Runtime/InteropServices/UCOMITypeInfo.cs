using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Use <see cref="T:System.Runtime.InteropServices.ComTypes.ITypeInfo" /> instead.</summary>
	// Token: 0x02000544 RID: 1348
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("00020401-0000-0000-C000-000000000046")]
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.ITypeInfo instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[ComImport]
	public interface UCOMITypeInfo
	{
		// Token: 0x060029C8 RID: 10696
		void $__Stripped0_GetTypeAttr();

		// Token: 0x060029C9 RID: 10697
		void $__Stripped1_GetTypeComp();

		// Token: 0x060029CA RID: 10698
		void $__Stripped2_GetFuncDesc();

		// Token: 0x060029CB RID: 10699
		void $__Stripped3_GetVarDesc();

		// Token: 0x060029CC RID: 10700
		void $__Stripped4_GetNames();

		// Token: 0x060029CD RID: 10701
		void $__Stripped5_GetRefTypeOfImplType();

		// Token: 0x060029CE RID: 10702
		void $__Stripped6_GetImplTypeFlags();

		// Token: 0x060029CF RID: 10703
		void $__Stripped7_GetIDsOfNames();

		// Token: 0x060029D0 RID: 10704
		void $__Stripped8_Invoke();

		// Token: 0x060029D1 RID: 10705
		void $__Stripped9_GetDocumentation();

		// Token: 0x060029D2 RID: 10706
		void $__Stripped10_GetDllEntry();

		// Token: 0x060029D3 RID: 10707
		void $__Stripped11_GetRefTypeInfo();

		// Token: 0x060029D4 RID: 10708
		void $__Stripped12_AddressOfMember();

		// Token: 0x060029D5 RID: 10709
		void $__Stripped13_CreateInstance();

		// Token: 0x060029D6 RID: 10710
		void $__Stripped14_GetMops();

		// Token: 0x060029D7 RID: 10711
		void $__Stripped15_GetContainingTypeLib();

		// Token: 0x060029D8 RID: 10712
		void $__Stripped16_ReleaseTypeAttr();

		// Token: 0x060029D9 RID: 10713
		void $__Stripped17_ReleaseFuncDesc();

		// Token: 0x060029DA RID: 10714
		void $__Stripped18_ReleaseVarDesc();
	}
}
