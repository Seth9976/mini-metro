using System;
using System.Reflection;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000506 RID: 1286
	internal sealed class SerObjectInfoCache
	{
		// Token: 0x060028AE RID: 10414 RVA: 0x000A1E3C File Offset: 0x000A003C
		internal SerObjectInfoCache(string typeName, string assemblyName, bool hasTypeForwardedFrom)
		{
			this.fullTypeName = typeName;
			this.assemblyString = assemblyName;
			this.hasTypeForwardedFrom = hasTypeForwardedFrom;
		}

		// Token: 0x060028AF RID: 10415 RVA: 0x000A1E5C File Offset: 0x000A005C
		internal SerObjectInfoCache(Type type)
		{
			TypeInformation typeInformation = BinaryFormatter.GetTypeInformation(type);
			this.fullTypeName = typeInformation.FullTypeName;
			this.assemblyString = typeInformation.AssemblyString;
			this.hasTypeForwardedFrom = typeInformation.HasTypeForwardedFrom;
		}

		// Token: 0x0400150F RID: 5391
		internal string fullTypeName;

		// Token: 0x04001510 RID: 5392
		internal string assemblyString;

		// Token: 0x04001511 RID: 5393
		internal bool hasTypeForwardedFrom;

		// Token: 0x04001512 RID: 5394
		internal MemberInfo[] memberInfos;

		// Token: 0x04001513 RID: 5395
		internal string[] memberNames;

		// Token: 0x04001514 RID: 5396
		internal Type[] memberTypes;
	}
}
