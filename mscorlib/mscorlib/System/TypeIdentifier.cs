using System;

namespace System
{
	// Token: 0x020001D9 RID: 473
	internal interface TypeIdentifier : TypeName, IEquatable<TypeName>
	{
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06001235 RID: 4661
		string InternalName { get; }
	}
}
