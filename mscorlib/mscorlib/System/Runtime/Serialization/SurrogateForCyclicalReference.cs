using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020004C1 RID: 1217
	internal sealed class SurrogateForCyclicalReference : ISerializationSurrogate
	{
		// Token: 0x06002701 RID: 9985 RVA: 0x0009B009 File Offset: 0x00099209
		public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			this.innerSurrogate.GetObjectData(obj, info, context);
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x0009B019 File Offset: 0x00099219
		public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			return this.innerSurrogate.SetObjectData(obj, info, context, selector);
		}

		// Token: 0x04001359 RID: 4953
		private ISerializationSurrogate innerSurrogate;
	}
}
