using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents the type information for a custom <see cref="T:System.Net.IWebProxy" /> module. This class cannot be inherited.</summary>
	// Token: 0x0200059C RID: 1436
	public sealed class ModuleElement : ConfigurationElement
	{
		// Token: 0x06002641 RID: 9793 RVA: 0x000985A1 File Offset: 0x000967A1
		static ModuleElement()
		{
			ModuleElement.properties.Add(ModuleElement.typeProp);
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06002643 RID: 9795 RVA: 0x000985D6 File Offset: 0x000967D6
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ModuleElement.properties;
			}
		}

		/// <summary>Gets or sets the type and assembly information for the current instance.</summary>
		/// <returns>A string that identifies a type that implements the <see cref="T:System.Net.IWebProxy" /> interface or null if no value has been specified.</returns>
		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06002644 RID: 9796 RVA: 0x000985DD File Offset: 0x000967DD
		// (set) Token: 0x06002645 RID: 9797 RVA: 0x000985EF File Offset: 0x000967EF
		[ConfigurationProperty("type")]
		public string Type
		{
			get
			{
				return (string)base[ModuleElement.typeProp];
			}
			set
			{
				base[ModuleElement.typeProp] = value;
			}
		}

		// Token: 0x040018B7 RID: 6327
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x040018B8 RID: 6328
		private static ConfigurationProperty typeProp = new ConfigurationProperty("type", typeof(string), null);
	}
}
