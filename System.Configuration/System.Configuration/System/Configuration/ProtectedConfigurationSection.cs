using System;
using System.Xml;

namespace System.Configuration
{
	/// <summary>Provides programmatic access to the configProtectedData configuration section. This class cannot be inherited.</summary>
	// Token: 0x0200003E RID: 62
	public sealed class ProtectedConfigurationSection : ConfigurationSection
	{
		// Token: 0x060001AB RID: 427 RVA: 0x00006D24 File Offset: 0x00004F24
		static ProtectedConfigurationSection()
		{
			ProtectedConfigurationSection.properties.Add(ProtectedConfigurationSection.defaultProviderProp);
			ProtectedConfigurationSection.properties.Add(ProtectedConfigurationSection.providersProp);
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ProviderSettingsCollection" /> collection of all the <see cref="T:System.Configuration.ProtectedConfigurationProvider" /> objects in all participating configuration files.</summary>
		/// <returns>A <see cref="T:System.Configuration.ProviderSettingsCollection" /> collection of all the <see cref="T:System.Configuration.ProtectedConfigurationProvider" /> objects in all participating configuration files. </returns>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00006D91 File Offset: 0x00004F91
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[ProtectedConfigurationSection.providersProp];
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00006DA4 File Offset: 0x00004FA4
		internal string EncryptSection(string clearXml, ProtectedConfigurationProvider protectionProvider)
		{
			XmlDocument xmlDocument = new ConfigurationXmlDocument();
			xmlDocument.LoadXml(clearXml);
			return protectionProvider.Encrypt(xmlDocument.DocumentElement).OuterXml;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00006DD0 File Offset: 0x00004FD0
		internal ProtectedConfigurationProviderCollection GetAllProviders()
		{
			if (this.providers == null)
			{
				this.providers = new ProtectedConfigurationProviderCollection();
				foreach (object obj in this.Providers)
				{
					ProviderSettings providerSettings = (ProviderSettings)obj;
					this.providers.Add(this.InstantiateProvider(providerSettings));
				}
			}
			return this.providers;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00006E50 File Offset: 0x00005050
		private ProtectedConfigurationProvider InstantiateProvider(ProviderSettings ps)
		{
			ProtectedConfigurationProvider protectedConfigurationProvider = Activator.CreateInstance(Type.GetType(ps.Type, true)) as ProtectedConfigurationProvider;
			if (protectedConfigurationProvider == null)
			{
				throw new Exception("The type specified does not extend ProtectedConfigurationProvider class.");
			}
			protectedConfigurationProvider.Initialize(ps.Name, ps.Parameters);
			return protectedConfigurationProvider;
		}

		// Token: 0x040000C1 RID: 193
		private static ConfigurationProperty defaultProviderProp = new ConfigurationProperty("defaultProvider", typeof(string), "RsaProtectedConfigurationProvider");

		// Token: 0x040000C2 RID: 194
		private static ConfigurationProperty providersProp = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null);

		// Token: 0x040000C3 RID: 195
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x040000C4 RID: 196
		private ProtectedConfigurationProviderCollection providers;
	}
}
