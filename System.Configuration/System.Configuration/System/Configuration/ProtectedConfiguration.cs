using System;

namespace System.Configuration
{
	/// <summary>Provides access to the protected-configuration providers for the current application's configuration file. </summary>
	// Token: 0x0200003B RID: 59
	public static class ProtectedConfiguration
	{
		/// <summary>Gets a collection of the installed protected-configuration providers.</summary>
		/// <returns>A <see cref="T:System.Configuration.ProtectedConfigurationProviderCollection" /> collection of installed <see cref="T:System.Configuration.ProtectedConfigurationProvider" /> objects.</returns>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00006CBF File Offset: 0x00004EBF
		public static ProtectedConfigurationProviderCollection Providers
		{
			get
			{
				return ProtectedConfiguration.Section.GetAllProviders();
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00006CCB File Offset: 0x00004ECB
		internal static ProtectedConfigurationSection Section
		{
			get
			{
				return (ProtectedConfigurationSection)ConfigurationManager.GetSection("configProtectedData");
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00006CDC File Offset: 0x00004EDC
		internal static ProtectedConfigurationProvider GetProvider(string name, bool throwOnError)
		{
			ProtectedConfigurationProvider protectedConfigurationProvider = ProtectedConfiguration.Providers[name];
			if (protectedConfigurationProvider == null && throwOnError)
			{
				throw new Exception(string.Format("The protection provider '{0}' was not found.", name));
			}
			return protectedConfigurationProvider;
		}
	}
}
