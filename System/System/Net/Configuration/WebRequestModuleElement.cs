using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents a URI prefix and the associated class that handles creating Web requests for the prefix. This class cannot be inherited.</summary>
	// Token: 0x020005AD RID: 1453
	public sealed class WebRequestModuleElement : ConfigurationElement
	{
		// Token: 0x060026C6 RID: 9926 RVA: 0x00099518 File Offset: 0x00097718
		static WebRequestModuleElement()
		{
			WebRequestModuleElement.properties.Add(WebRequestModuleElement.prefixProp);
			WebRequestModuleElement.properties.Add(WebRequestModuleElement.typeProp);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.WebRequestModuleElement" /> class. </summary>
		// Token: 0x060026C7 RID: 9927 RVA: 0x00020658 File Offset: 0x0001E858
		public WebRequestModuleElement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.WebRequestModuleElement" /> class using the specified URI prefix and type information. </summary>
		/// <param name="prefix">A string containing a URI prefix.</param>
		/// <param name="type">A string containing the type and assembly information for the class that handles creating requests for resources that use the <paramref name="prefix" /> URI prefix. For more information, see the Remarks section.</param>
		// Token: 0x060026C8 RID: 9928 RVA: 0x00099581 File Offset: 0x00097781
		public WebRequestModuleElement(string prefix, string type)
		{
			base[WebRequestModuleElement.typeProp] = type;
			this.Prefix = prefix;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.WebRequestModuleElement" /> class using the specified URI prefix and type identifier.</summary>
		/// <param name="prefix">A string containing a URI prefix.</param>
		/// <param name="type">A <see cref="T:System.Type" /> that identifies the class that handles creating requests for resources that use the <paramref name="prefix" /> URI prefix. </param>
		// Token: 0x060026C9 RID: 9929 RVA: 0x0009959C File Offset: 0x0009779C
		public WebRequestModuleElement(string prefix, Type type)
			: this(prefix, type.FullName)
		{
		}

		/// <summary>Gets or sets the URI prefix for the current Web request module.</summary>
		/// <returns>A string that contains a URI prefix.</returns>
		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x060026CA RID: 9930 RVA: 0x000995AB File Offset: 0x000977AB
		// (set) Token: 0x060026CB RID: 9931 RVA: 0x000995BD File Offset: 0x000977BD
		[ConfigurationProperty("prefix", Options = ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey)]
		public string Prefix
		{
			get
			{
				return (string)base[WebRequestModuleElement.prefixProp];
			}
			set
			{
				base[WebRequestModuleElement.prefixProp] = value;
			}
		}

		/// <summary>Gets or sets a class that creates Web requests.</summary>
		/// <returns>A <see cref="T:System.Type" /> instance that identifies a Web request module.</returns>
		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x060026CC RID: 9932 RVA: 0x000995CB File Offset: 0x000977CB
		// (set) Token: 0x060026CD RID: 9933 RVA: 0x000995E2 File Offset: 0x000977E2
		[TypeConverter(typeof(TypeConverter))]
		[ConfigurationProperty("type")]
		public Type Type
		{
			get
			{
				return Type.GetType((string)base[WebRequestModuleElement.typeProp]);
			}
			set
			{
				base[WebRequestModuleElement.typeProp] = value.FullName;
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x060026CE RID: 9934 RVA: 0x000995F5 File Offset: 0x000977F5
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return WebRequestModuleElement.properties;
			}
		}

		// Token: 0x040018E9 RID: 6377
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x040018EA RID: 6378
		private static ConfigurationProperty prefixProp = new ConfigurationProperty("prefix", typeof(string), null, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x040018EB RID: 6379
		private static ConfigurationProperty typeProp = new ConfigurationProperty("type", typeof(string));
	}
}
