using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000575 RID: 1397
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false, AllowMultiple = false)]
	public sealed class AsyncMethodBuilderAttribute : Attribute
	{
		// Token: 0x06002B3C RID: 11068 RVA: 0x000AA12C File Offset: 0x000A832C
		public AsyncMethodBuilderAttribute(Type builderType)
		{
			this.<BuilderType>k__BackingField = builderType;
		}
	}
}
