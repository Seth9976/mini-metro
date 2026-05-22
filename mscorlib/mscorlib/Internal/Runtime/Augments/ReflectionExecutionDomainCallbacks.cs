using System;
using System.Reflection;

namespace Internal.Runtime.Augments
{
	// Token: 0x02000095 RID: 149
	internal class ReflectionExecutionDomainCallbacks
	{
		// Token: 0x060002D3 RID: 723 RVA: 0x000112AF File Offset: 0x0000F4AF
		internal Exception CreateMissingMetadataException(Type attributeType)
		{
			return new MissingMetadataException();
		}
	}
}
