using System;

namespace System
{
	// Token: 0x020001D8 RID: 472
	internal interface TypeName : IEquatable<TypeName>
	{
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06001233 RID: 4659
		string DisplayName { get; }

		// Token: 0x06001234 RID: 4660
		TypeName NestedName(TypeIdentifier innerName);
	}
}
