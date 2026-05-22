using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004DB RID: 1243
	internal enum BinaryHeaderEnum
	{
		// Token: 0x040013B6 RID: 5046
		SerializedStreamHeader,
		// Token: 0x040013B7 RID: 5047
		Object,
		// Token: 0x040013B8 RID: 5048
		ObjectWithMap,
		// Token: 0x040013B9 RID: 5049
		ObjectWithMapAssemId,
		// Token: 0x040013BA RID: 5050
		ObjectWithMapTyped,
		// Token: 0x040013BB RID: 5051
		ObjectWithMapTypedAssemId,
		// Token: 0x040013BC RID: 5052
		ObjectString,
		// Token: 0x040013BD RID: 5053
		Array,
		// Token: 0x040013BE RID: 5054
		MemberPrimitiveTyped,
		// Token: 0x040013BF RID: 5055
		MemberReference,
		// Token: 0x040013C0 RID: 5056
		ObjectNull,
		// Token: 0x040013C1 RID: 5057
		MessageEnd,
		// Token: 0x040013C2 RID: 5058
		Assembly,
		// Token: 0x040013C3 RID: 5059
		ObjectNullMultiple256,
		// Token: 0x040013C4 RID: 5060
		ObjectNullMultiple,
		// Token: 0x040013C5 RID: 5061
		ArraySinglePrimitive,
		// Token: 0x040013C6 RID: 5062
		ArraySingleObject,
		// Token: 0x040013C7 RID: 5063
		ArraySingleString,
		// Token: 0x040013C8 RID: 5064
		CrossAppDomainMap,
		// Token: 0x040013C9 RID: 5065
		CrossAppDomainString,
		// Token: 0x040013CA RID: 5066
		CrossAppDomainAssembly,
		// Token: 0x040013CB RID: 5067
		MethodCall,
		// Token: 0x040013CC RID: 5068
		MethodReturn
	}
}
