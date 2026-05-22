using System;

namespace PlayFab
{
	// Token: 0x02000025 RID: 37
	public interface ISerializerPlugin : IPlayFabPlugin
	{
		// Token: 0x06000348 RID: 840
		T DeserializeObject<T>(string serialized);

		// Token: 0x06000349 RID: 841
		T DeserializeObject<T>(string serialized, object serializerStrategy);

		// Token: 0x0600034A RID: 842
		object DeserializeObject(string serialized);

		// Token: 0x0600034B RID: 843
		string SerializeObject(object obj);

		// Token: 0x0600034C RID: 844
		string SerializeObject(object obj, object serializerStrategy);
	}
}
