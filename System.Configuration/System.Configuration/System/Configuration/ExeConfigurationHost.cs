using System;
using System.Configuration.Internal;

namespace System.Configuration
{
	// Token: 0x02000035 RID: 53
	internal class ExeConfigurationHost : InternalConfigurationHost
	{
		// Token: 0x06000181 RID: 385 RVA: 0x0000677C File Offset: 0x0000497C
		private static void CheckFileMap(ConfigurationUserLevel level, ExeConfigurationFileMap map)
		{
			if (level != ConfigurationUserLevel.None)
			{
				if (level != ConfigurationUserLevel.PerUserRoaming)
				{
					if (level != ConfigurationUserLevel.PerUserRoamingAndLocal)
					{
						return;
					}
					if (string.IsNullOrEmpty(map.LocalUserConfigFilename))
					{
						throw new ArgumentException("The 'LocalUserConfigFilename' argument cannot be null.");
					}
				}
				if (string.IsNullOrEmpty(map.RoamingUserConfigFilename))
				{
					throw new ArgumentException("The 'RoamingUserConfigFilename' argument cannot be null.");
				}
			}
			if (string.IsNullOrEmpty(map.ExeConfigFilename))
			{
				throw new ArgumentException("The 'ExeConfigFilename' argument cannot be null.");
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x000067E0 File Offset: 0x000049E0
		public override string GetStreamName(string configPath)
		{
			if (configPath == "exe")
			{
				return this.map.ExeConfigFilename;
			}
			if (configPath == "local")
			{
				return this.map.LocalUserConfigFilename;
			}
			if (configPath == "roaming")
			{
				return this.map.RoamingUserConfigFilename;
			}
			if (configPath == "machine")
			{
				return this.map.MachineConfigFilename;
			}
			ConfigurationUserLevel configurationUserLevel = this.level;
			if (configurationUserLevel == ConfigurationUserLevel.None)
			{
				return this.map.ExeConfigFilename;
			}
			if (configurationUserLevel == ConfigurationUserLevel.PerUserRoaming)
			{
				return this.map.RoamingUserConfigFilename;
			}
			if (configurationUserLevel != ConfigurationUserLevel.PerUserRoamingAndLocal)
			{
				return this.map.MachineConfigFilename;
			}
			return this.map.LocalUserConfigFilename;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00006898 File Offset: 0x00004A98
		public override void InitForConfiguration(ref string locationSubPath, out string configPath, out string locationConfigPath, IInternalConfigRoot root, params object[] hostInitConfigurationParams)
		{
			this.map = (ExeConfigurationFileMap)hostInitConfigurationParams[0];
			if (hostInitConfigurationParams.Length > 1 && hostInitConfigurationParams[1] is ConfigurationUserLevel)
			{
				this.level = (ConfigurationUserLevel)hostInitConfigurationParams[1];
			}
			ExeConfigurationHost.CheckFileMap(this.level, this.map);
			if (locationSubPath == null)
			{
				ConfigurationUserLevel configurationUserLevel = this.level;
				if (configurationUserLevel != ConfigurationUserLevel.PerUserRoaming)
				{
					if (configurationUserLevel == ConfigurationUserLevel.PerUserRoamingAndLocal)
					{
						if (this.map.LocalUserConfigFilename == null)
						{
							throw new ArgumentException("LocalUserConfigFilename must be set correctly");
						}
						locationSubPath = "local";
					}
				}
				else
				{
					if (this.map.RoamingUserConfigFilename == null)
					{
						throw new ArgumentException("RoamingUserConfigFilename must be set correctly");
					}
					locationSubPath = "roaming";
				}
			}
			if (locationSubPath == "exe" || (locationSubPath == null && this.map.ExeConfigFilename != null))
			{
				configPath = "exe";
				locationSubPath = "machine";
				locationConfigPath = this.map.ExeConfigFilename;
				return;
			}
			if (locationSubPath == "local" && this.map.LocalUserConfigFilename != null)
			{
				configPath = "local";
				locationSubPath = "roaming";
				locationConfigPath = this.map.LocalUserConfigFilename;
				return;
			}
			if (locationSubPath == "roaming" && this.map.RoamingUserConfigFilename != null)
			{
				configPath = "roaming";
				locationSubPath = "exe";
				locationConfigPath = this.map.RoamingUserConfigFilename;
				return;
			}
			if (locationSubPath == "machine" && this.map.MachineConfigFilename != null)
			{
				configPath = "machine";
				locationSubPath = null;
				locationConfigPath = null;
				return;
			}
			throw new NotImplementedException();
		}

		// Token: 0x040000B0 RID: 176
		private ExeConfigurationFileMap map;

		// Token: 0x040000B1 RID: 177
		private ConfigurationUserLevel level;
	}
}
