using System;
using System.CodeDom.Compiler;

namespace Unity.Cloud.UserReporting.Plugin.SimpleJson
{
	// Token: 0x0200036C RID: 876
	[GeneratedCode("simple-json", "1.0.0")]
	public interface IJsonSerializerStrategy
	{
		// Token: 0x0600243E RID: 9278
		bool TrySerializeNonPrimitiveObject(object input, out object output);

		// Token: 0x0600243F RID: 9279
		object DeserializeObject(object value, Type type);
	}
}
