using System;

namespace PlayFab.SharedModels
{
	// Token: 0x02000034 RID: 52
	public class PlayFabBaseModel
	{
		// Token: 0x060003A4 RID: 932 RVA: 0x0001361B File Offset: 0x0001181B
		public string ToJson()
		{
			return PluginManager.GetPlugin<ISerializerPlugin>(PluginContract.PlayFab_Serializer, "").SerializeObject(this);
		}
	}
}
