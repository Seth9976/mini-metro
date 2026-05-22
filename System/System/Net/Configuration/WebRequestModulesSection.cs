using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents the configuration section for Web request modules. This class cannot be inherited.</summary>
	// Token: 0x020005B0 RID: 1456
	public sealed class WebRequestModulesSection : ConfigurationSection
	{
		// Token: 0x060026DE RID: 9950 RVA: 0x00099794 File Offset: 0x00097994
		static WebRequestModulesSection()
		{
			WebRequestModulesSection.properties.Add(WebRequestModulesSection.webRequestModulesProp);
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x060026DF RID: 9951 RVA: 0x000997CA File Offset: 0x000979CA
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return WebRequestModulesSection.properties;
			}
		}

		/// <summary>Gets the collection of Web request modules in the section.</summary>
		/// <returns>A <see cref="T:System.Net.Configuration.WebRequestModuleElementCollection" /> containing the registered Web request modules. </returns>
		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x060026E0 RID: 9952 RVA: 0x000997D1 File Offset: 0x000979D1
		[ConfigurationProperty("", Options = ConfigurationPropertyOptions.IsDefaultCollection)]
		public WebRequestModuleElementCollection WebRequestModules
		{
			get
			{
				return (WebRequestModuleElementCollection)base[WebRequestModulesSection.webRequestModulesProp];
			}
		}

		// Token: 0x060026E1 RID: 9953 RVA: 0x0000306C File Offset: 0x0000126C
		[MonoTODO]
		protected override void PostDeserialize()
		{
		}

		// Token: 0x060026E2 RID: 9954 RVA: 0x0000306C File Offset: 0x0000126C
		[MonoTODO]
		protected override void InitializeDefault()
		{
		}

		// Token: 0x040018EC RID: 6380
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x040018ED RID: 6381
		private static ConfigurationProperty webRequestModulesProp = new ConfigurationProperty("", typeof(WebRequestModuleElementCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
