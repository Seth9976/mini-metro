using System;
using System.Runtime.InteropServices;

namespace System.Configuration
{
	/// <summary>Defines the configuration file mapping for the machine configuration file. </summary>
	// Token: 0x02000015 RID: 21
	public class ConfigurationFileMap : ICloneable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationFileMap" /> class. </summary>
		// Token: 0x060000BE RID: 190 RVA: 0x00004D75 File Offset: 0x00002F75
		public ConfigurationFileMap()
		{
			this.machineConfigFilename = RuntimeEnvironment.SystemConfigurationFile;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationFileMap" /> class based on the supplied parameter.</summary>
		/// <param name="machineConfigFilename">The name of the machine configuration file.</param>
		// Token: 0x060000BF RID: 191 RVA: 0x00004D88 File Offset: 0x00002F88
		public ConfigurationFileMap(string machineConfigFilename)
		{
			this.machineConfigFilename = machineConfigFilename;
		}

		/// <summary>Gets or sets the name of the machine configuration file name.</summary>
		/// <returns>The machine configuration file name.</returns>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00004D97 File Offset: 0x00002F97
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00004D9F File Offset: 0x00002F9F
		public string MachineConfigFilename
		{
			get
			{
				return this.machineConfigFilename;
			}
			set
			{
				this.machineConfigFilename = value;
			}
		}

		/// <summary>Creates a copy of the existing <see cref="T:System.Configuration.ConfigurationFileMap" /> object.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConfigurationFileMap" /> object.</returns>
		// Token: 0x060000C2 RID: 194 RVA: 0x00004DA8 File Offset: 0x00002FA8
		public virtual object Clone()
		{
			return new ConfigurationFileMap(this.machineConfigFilename);
		}

		// Token: 0x04000051 RID: 81
		private string machineConfigFilename;
	}
}
