using System;
using System.Text;

namespace System
{
	// Token: 0x020001E1 RID: 481
	internal interface ModifierSpec
	{
		// Token: 0x06001253 RID: 4691
		Type Resolve(Type type);

		// Token: 0x06001254 RID: 4692
		StringBuilder Append(StringBuilder sb);
	}
}
