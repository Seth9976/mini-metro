using System;
using System.CodeDom.Compiler;

namespace PlayFab.Json
{
	// Token: 0x02000042 RID: 66
	[GeneratedCode("simple-json", "1.0.0")]
	public interface IJsonSerializerStrategy
	{
		// Token: 0x060003E8 RID: 1000
		bool TrySerializeNonPrimitiveObject(object input, out object output);

		// Token: 0x060003E9 RID: 1001
		object DeserializeObject(object value, Type type);
	}
}
