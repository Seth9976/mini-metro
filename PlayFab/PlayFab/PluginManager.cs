using System;
using System.Collections.Concurrent;
using PlayFab.Internal;
using PlayFab.Json;

namespace PlayFab
{
	// Token: 0x02000032 RID: 50
	public class PluginManager
	{
		// Token: 0x0600039B RID: 923 RVA: 0x000134DE File Offset: 0x000116DE
		private PluginManager()
		{
		}

		// Token: 0x0600039C RID: 924 RVA: 0x000134F6 File Offset: 0x000116F6
		public static T GetPlugin<T>(PluginContract contract, string instanceName = "") where T : IPlayFabPlugin
		{
			return (T)((object)PluginManager.Instance.GetPluginInternal(contract, instanceName));
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00013509 File Offset: 0x00011709
		public static void SetPlugin(IPlayFabPlugin plugin, PluginContract contract, string instanceName = "")
		{
			PluginManager.Instance.SetPluginInternal(plugin, contract, instanceName);
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00013518 File Offset: 0x00011718
		private IPlayFabPlugin GetPluginInternal(PluginContract contract, string instanceName)
		{
			PluginContractKey pluginContractKey = new PluginContractKey
			{
				_pluginContract = contract,
				_pluginName = instanceName
			};
			IPlayFabPlugin playFabPlugin;
			if (!this.plugins.TryGetValue(pluginContractKey, out playFabPlugin))
			{
				if (contract != PluginContract.PlayFab_Serializer)
				{
					if (contract != PluginContract.PlayFab_Transport)
					{
						throw new ArgumentException("This contract is not supported", "contract");
					}
					playFabPlugin = this.CreatePlayFabTransportPlugin();
				}
				else
				{
					playFabPlugin = this.CreatePlugin<SimpleJsonInstance>();
				}
				this.plugins[pluginContractKey] = playFabPlugin;
			}
			return playFabPlugin;
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00013588 File Offset: 0x00011788
		private void SetPluginInternal(IPlayFabPlugin plugin, PluginContract contract, string instanceName)
		{
			if (plugin == null)
			{
				throw new ArgumentNullException("plugin", "Plugin instance cannot be null");
			}
			PluginContractKey pluginContractKey = new PluginContractKey
			{
				_pluginContract = contract,
				_pluginName = instanceName
			};
			this.plugins[pluginContractKey] = plugin;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x000135CF File Offset: 0x000117CF
		private IPlayFabPlugin CreatePlugin<T>() where T : IPlayFabPlugin, new()
		{
			return (IPlayFabPlugin)Activator.CreateInstance(typeof(T));
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x000135E8 File Offset: 0x000117E8
		private ITransportPlugin CreatePlayFabTransportPlugin()
		{
			ITransportPlugin transportPlugin = null;
			if (PlayFabSettings.RequestType == WebRequestType.HttpWebRequest)
			{
				transportPlugin = new PlayFabWebRequest();
			}
			if (transportPlugin == null)
			{
				transportPlugin = new PlayFabUnityHttp();
			}
			return transportPlugin;
		}

		// Token: 0x0400033D RID: 829
		private ConcurrentDictionary<PluginContractKey, IPlayFabPlugin> plugins = new ConcurrentDictionary<PluginContractKey, IPlayFabPlugin>(new PluginContractKeyComparator());

		// Token: 0x0400033E RID: 830
		private static readonly PluginManager Instance = new PluginManager();
	}
}
