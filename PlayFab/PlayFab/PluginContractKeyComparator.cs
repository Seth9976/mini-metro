using System;
using System.Collections.Generic;

namespace PlayFab
{
	// Token: 0x02000031 RID: 49
	public class PluginContractKeyComparator : EqualityComparer<PluginContractKey>
	{
		// Token: 0x06000398 RID: 920 RVA: 0x0001349F File Offset: 0x0001169F
		public override bool Equals(PluginContractKey x, PluginContractKey y)
		{
			return x._pluginContract == y._pluginContract && x._pluginName.Equals(y._pluginName);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x000134C2 File Offset: 0x000116C2
		public override int GetHashCode(PluginContractKey obj)
		{
			return (int)(obj._pluginContract + obj._pluginName.GetHashCode());
		}
	}
}
