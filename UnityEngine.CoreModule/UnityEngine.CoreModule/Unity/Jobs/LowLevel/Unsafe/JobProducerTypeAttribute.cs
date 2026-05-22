using System;

namespace Unity.Jobs.LowLevel.Unsafe
{
	// Token: 0x02000012 RID: 18
	[AttributeUsage(AttributeTargets.Interface)]
	public sealed class JobProducerTypeAttribute : Attribute
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00002300 File Offset: 0x00000500
		public JobProducerTypeAttribute(Type producerType)
		{
			this.<ProducerType>k__BackingField = producerType;
		}
	}
}
