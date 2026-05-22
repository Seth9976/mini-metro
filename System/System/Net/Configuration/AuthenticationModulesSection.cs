using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents the configuration section for authentication modules. This class cannot be inherited.</summary>
	// Token: 0x0200058C RID: 1420
	public sealed class AuthenticationModulesSection : ConfigurationSection
	{
		// Token: 0x060025CB RID: 9675 RVA: 0x00097654 File Offset: 0x00095854
		static AuthenticationModulesSection()
		{
			AuthenticationModulesSection.properties.Add(AuthenticationModulesSection.authenticationModulesProp);
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x060025CD RID: 9677 RVA: 0x0009768A File Offset: 0x0009588A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AuthenticationModulesSection.properties;
			}
		}

		/// <summary>Gets the collection of authentication modules in the section.</summary>
		/// <returns>A <see cref="T:System.Net.Configuration.AuthenticationModuleElementCollection" /> that contains the registered authentication modules. </returns>
		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x060025CE RID: 9678 RVA: 0x00097691 File Offset: 0x00095891
		[ConfigurationProperty("", Options = ConfigurationPropertyOptions.IsDefaultCollection)]
		public AuthenticationModuleElementCollection AuthenticationModules
		{
			get
			{
				return (AuthenticationModuleElementCollection)base[AuthenticationModulesSection.authenticationModulesProp];
			}
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x0000306C File Offset: 0x0000126C
		[MonoTODO]
		protected override void PostDeserialize()
		{
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x0000306C File Offset: 0x0000126C
		[MonoTODO]
		protected override void InitializeDefault()
		{
		}

		// Token: 0x04001898 RID: 6296
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001899 RID: 6297
		private static ConfigurationProperty authenticationModulesProp = new ConfigurationProperty("", typeof(AuthenticationModuleElementCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
