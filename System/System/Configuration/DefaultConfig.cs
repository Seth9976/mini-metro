using System;
using System.Runtime.CompilerServices;

namespace System.Configuration
{
	// Token: 0x02000137 RID: 311
	internal class DefaultConfig : IConfigurationSystem
	{
		// Token: 0x06000611 RID: 1553 RVA: 0x000027B1 File Offset: 0x000009B1
		private DefaultConfig()
		{
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0001E7FA File Offset: 0x0001C9FA
		public static DefaultConfig GetInstance()
		{
			return DefaultConfig.instance;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0001E801 File Offset: 0x0001CA01
		[Obsolete("This method is obsolete.  Please use System.Configuration.ConfigurationManager.GetConfig")]
		public object GetConfig(string sectionName)
		{
			this.Init();
			return this.config.GetConfig(sectionName);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0001E818 File Offset: 0x0001CA18
		public void Init()
		{
			lock (this)
			{
				if (this.config == null)
				{
					ConfigurationData configurationData = new ConfigurationData();
					if (!configurationData.LoadString(DefaultConfig.GetBundledMachineConfig()) && !configurationData.Load(DefaultConfig.GetMachineConfigPath()))
					{
						throw new ConfigurationException("Cannot find " + DefaultConfig.GetMachineConfigPath());
					}
					string appConfigPath = DefaultConfig.GetAppConfigPath();
					if (appConfigPath == null)
					{
						this.config = configurationData;
					}
					else
					{
						ConfigurationData configurationData2 = new ConfigurationData(configurationData);
						if (configurationData2.Load(appConfigPath))
						{
							this.config = configurationData2;
						}
						else
						{
							this.config = configurationData;
						}
					}
				}
			}
		}

		// Token: 0x06000615 RID: 1557
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string get_bundled_machine_config();

		// Token: 0x06000616 RID: 1558 RVA: 0x0001E8C4 File Offset: 0x0001CAC4
		internal static string GetBundledMachineConfig()
		{
			return DefaultConfig.get_bundled_machine_config();
		}

		// Token: 0x06000617 RID: 1559
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string get_machine_config_path();

		// Token: 0x06000618 RID: 1560 RVA: 0x0001E8CB File Offset: 0x0001CACB
		internal static string GetMachineConfigPath()
		{
			return DefaultConfig.get_machine_config_path();
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0001E8D4 File Offset: 0x0001CAD4
		private static string GetAppConfigPath()
		{
			string configurationFile = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
			if (configurationFile == null || configurationFile.Length == 0)
			{
				return null;
			}
			return configurationFile;
		}

		// Token: 0x04000551 RID: 1361
		private static readonly DefaultConfig instance = new DefaultConfig();

		// Token: 0x04000552 RID: 1362
		private ConfigurationData config;
	}
}
