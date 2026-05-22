using System;

namespace System.Reflection.Emit
{
	// Token: 0x02000662 RID: 1634
	internal interface TokenGenerator
	{
		// Token: 0x06003295 RID: 12949
		int GetToken(string str);

		// Token: 0x06003296 RID: 12950
		int GetToken(MemberInfo member, bool create_open_instance);

		// Token: 0x06003297 RID: 12951
		int GetToken(MethodBase method, Type[] opt_param_types);

		// Token: 0x06003298 RID: 12952
		int GetToken(SignatureHelper helper);
	}
}
