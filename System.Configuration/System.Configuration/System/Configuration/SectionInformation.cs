using System;

namespace System.Configuration
{
	/// <summary>Contains metadata about an individual section within the configuration hierarchy. This class cannot be inherited.</summary>
	// Token: 0x02000044 RID: 68
	public sealed class SectionInformation
	{
		// Token: 0x060001E8 RID: 488 RVA: 0x000083FC File Offset: 0x000065FC
		[MonoTODO("default value for require_permission")]
		internal SectionInformation()
		{
			this.allow_definition = ConfigurationAllowDefinition.Everywhere;
			this.allow_location = true;
			this.allow_override = true;
			this.inherit_on_child_apps = true;
			this.restart_on_external_changes = true;
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00008454 File Offset: 0x00006654
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000845C File Offset: 0x0000665C
		internal string ConfigFilePath { get; set; }

		/// <summary>Gets or sets a value that indicates where in the configuration file hierarchy the associated configuration section can be defined. </summary>
		/// <returns>A value that indicates where in the configuration file hierarchy the associated <see cref="T:System.Configuration.ConfigurationSection" /> object can be declared.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00008465 File Offset: 0x00006665
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000846D File Offset: 0x0000666D
		public ConfigurationAllowDefinition AllowDefinition
		{
			get
			{
				return this.allow_definition;
			}
			set
			{
				this.allow_definition = value;
			}
		}

		/// <summary>Gets or sets a value that indicates where in the configuration file hierarchy the associated configuration section can be declared.</summary>
		/// <returns>A value that indicates where in the configuration file hierarchy the associated <see cref="T:System.Configuration.ConfigurationSection" /> object can be declared for .exe files.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00008476 File Offset: 0x00006676
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000847E File Offset: 0x0000667E
		public ConfigurationAllowExeDefinition AllowExeDefinition
		{
			get
			{
				return this.allow_exe_definition;
			}
			set
			{
				this.allow_exe_definition = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the configuration section allows the location attribute.</summary>
		/// <returns>true if the location attribute is allowed; otherwise, false. The default is true.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00008487 File Offset: 0x00006687
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000848F File Offset: 0x0000668F
		public bool AllowLocation
		{
			get
			{
				return this.allow_location;
			}
			set
			{
				this.allow_location = value;
			}
		}

		/// <summary>Gets or sets the name of the include file in which the associated configuration section is defined, if such a file exists.</summary>
		/// <returns>The name of the include file in which the associated <see cref="T:System.Configuration.ConfigurationSection" /> is defined, if such a file exists; otherwise, an empty string ("").</returns>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00008498 File Offset: 0x00006698
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x000084A0 File Offset: 0x000066A0
		public string ConfigSource
		{
			get
			{
				return this.config_source;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.config_source = value;
			}
		}

		/// <summary>Gets a value that indicates whether the associated configuration section is protected.</summary>
		/// <returns>true if this <see cref="T:System.Configuration.ConfigurationSection" /> is protected; otherwise, false. The default is false.</returns>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x000084B3 File Offset: 0x000066B3
		public bool IsProtected
		{
			get
			{
				return this.protection_provider != null;
			}
		}

		/// <summary>Gets the name of the associated configuration section.</summary>
		/// <returns>The complete name of the configuration section.</returns>
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x000084BE File Offset: 0x000066BE
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the protected configuration provider for the associated configuration section.</summary>
		/// <returns>The protected configuration provider for this <see cref="T:System.Configuration.ConfigurationSection" /> object.</returns>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x000084C6 File Offset: 0x000066C6
		public ProtectedConfigurationProvider ProtectionProvider
		{
			get
			{
				return this.protection_provider;
			}
		}

		/// <summary>Gets a value that indicates whether the associated configuration section requires access permissions.</summary>
		/// <returns>true if the requirePermission attribute is set to true; otherwise, false. The default is true.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x000084CE File Offset: 0x000066CE
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x000084D6 File Offset: 0x000066D6
		[MonoTODO]
		public bool RequirePermission
		{
			get
			{
				return this.require_permission;
			}
			set
			{
				this.require_permission = value;
			}
		}

		/// <summary>Gets or sets a value that specifies whether a change in an external configuration include file requires an application restart.</summary>
		/// <returns>true if a change in an external configuration include file requires an application restart; otherwise, false. The default is true.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x000084DF File Offset: 0x000066DF
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x000084E7 File Offset: 0x000066E7
		[MonoTODO]
		public bool RestartOnExternalChanges
		{
			get
			{
				return this.restart_on_external_changes;
			}
			set
			{
				this.restart_on_external_changes = value;
			}
		}

		/// <summary>Gets or sets the section class name.</summary>
		/// <returns>The name of the class that is associated with this <see cref="T:System.Configuration.ConfigurationSection" /> section.</returns>
		/// <exception cref="T:System.ArgumentException">The selected value is null or an empty string ("").</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060001FA RID: 506 RVA: 0x000084F0 File Offset: 0x000066F0
		// (set) Token: 0x060001FB RID: 507 RVA: 0x000084F8 File Offset: 0x000066F8
		public string Type
		{
			get
			{
				return this.type_name;
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					throw new ArgumentException("Value cannot be null or empty.");
				}
				this.type_name = value;
			}
		}

		/// <summary>Gets the configuration section that contains the configuration section associated with this object.</summary>
		/// <returns>The configuration section that contains the <see cref="T:System.Configuration.ConfigurationSection" /> that is associated with this <see cref="T:System.Configuration.SectionInformation" /> object.</returns>
		/// <exception cref="T:System.InvalidOperationException">The method is invoked from a parent section.</exception>
		// Token: 0x060001FC RID: 508 RVA: 0x00008517 File Offset: 0x00006717
		public ConfigurationSection GetParentSection()
		{
			return this.parent;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000851F File Offset: 0x0000671F
		internal void SetParentSection(ConfigurationSection parent)
		{
			this.parent = parent;
		}

		/// <summary>Marks a configuration section for protection. </summary>
		/// <param name="protectionProvider">The name of the protection provider to use.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Configuration.SectionInformation.AllowLocation" /> property is set to false.- or -The target section is already a protected data section.</exception>
		// Token: 0x060001FE RID: 510 RVA: 0x00008528 File Offset: 0x00006728
		public void ProtectSection(string protectionProvider)
		{
			this.protection_provider = ProtectedConfiguration.GetProvider(protectionProvider, true);
		}

		/// <summary>Sets the object to an XML representation of the associated configuration section within the configuration file.</summary>
		/// <param name="rawXml">The XML to use.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="rawXml" /> is null.</exception>
		// Token: 0x060001FF RID: 511 RVA: 0x00008537 File Offset: 0x00006737
		public void SetRawXml(string rawXml)
		{
			this.raw_xml = rawXml;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00008540 File Offset: 0x00006740
		[MonoTODO]
		internal void SetName(string name)
		{
			this.name = name;
		}

		// Token: 0x040000D3 RID: 211
		private ConfigurationSection parent;

		// Token: 0x040000D4 RID: 212
		private ConfigurationAllowDefinition allow_definition = ConfigurationAllowDefinition.Everywhere;

		// Token: 0x040000D5 RID: 213
		private ConfigurationAllowExeDefinition allow_exe_definition = ConfigurationAllowExeDefinition.MachineToApplication;

		// Token: 0x040000D6 RID: 214
		private bool allow_location;

		// Token: 0x040000D7 RID: 215
		private bool allow_override;

		// Token: 0x040000D8 RID: 216
		private bool inherit_on_child_apps;

		// Token: 0x040000D9 RID: 217
		private bool restart_on_external_changes;

		// Token: 0x040000DA RID: 218
		private bool require_permission;

		// Token: 0x040000DB RID: 219
		private string config_source = string.Empty;

		// Token: 0x040000DC RID: 220
		private string name;

		// Token: 0x040000DD RID: 221
		private string type_name;

		// Token: 0x040000DE RID: 222
		private string raw_xml;

		// Token: 0x040000DF RID: 223
		private ProtectedConfigurationProvider protection_provider;
	}
}
