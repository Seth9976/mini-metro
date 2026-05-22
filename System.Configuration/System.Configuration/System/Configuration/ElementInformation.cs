using System;

namespace System.Configuration
{
	/// <summary>Contains meta-information about an individual element within the configuration. This class cannot be inherited.</summary>
	// Token: 0x0200002F RID: 47
	public sealed class ElementInformation
	{
		// Token: 0x06000158 RID: 344 RVA: 0x000063D4 File Offset: 0x000045D4
		internal ElementInformation(ConfigurationElement owner, PropertyInformation propertyInfo)
		{
			this.propertyInfo = propertyInfo;
			this.owner = owner;
			this.properties = new PropertyInformationCollection();
			foreach (object obj in owner.Properties)
			{
				ConfigurationProperty configurationProperty = (ConfigurationProperty)obj;
				this.properties.Add(new PropertyInformation(owner, configurationProperty));
			}
		}

		/// <summary>Gets the source file where the associated <see cref="T:System.Configuration.ConfigurationElement" /> object originated.</summary>
		/// <returns>The source file where the associated <see cref="T:System.Configuration.ConfigurationElement" /> object originated.</returns>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00006458 File Offset: 0x00004658
		public string Source
		{
			get
			{
				if (this.propertyInfo == null)
				{
					return null;
				}
				return this.propertyInfo.Source;
			}
		}

		/// <summary>Gets the type of the associated <see cref="T:System.Configuration.ConfigurationElement" /> object.</summary>
		/// <returns>The type of the associated <see cref="T:System.Configuration.ConfigurationElement" /> object.</returns>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600015A RID: 346 RVA: 0x0000646F File Offset: 0x0000466F
		public Type Type
		{
			get
			{
				if (this.propertyInfo == null)
				{
					return this.owner.GetType();
				}
				return this.propertyInfo.Type;
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.PropertyInformationCollection" /> collection of the properties in the associated <see cref="T:System.Configuration.ConfigurationElement" /> object.</summary>
		/// <returns>A <see cref="T:System.Configuration.PropertyInformationCollection" /> collection of the properties in the associated <see cref="T:System.Configuration.ConfigurationElement" /> object.</returns>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00006490 File Offset: 0x00004690
		public PropertyInformationCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00006498 File Offset: 0x00004698
		internal void Reset(ElementInformation parentInfo)
		{
			foreach (object obj in this.Properties)
			{
				PropertyInformation propertyInformation = (PropertyInformation)obj;
				PropertyInformation propertyInformation2 = parentInfo.Properties[propertyInformation.Name];
				propertyInformation.Reset(propertyInformation2);
			}
		}

		// Token: 0x040000A5 RID: 165
		private readonly PropertyInformation propertyInfo;

		// Token: 0x040000A6 RID: 166
		private readonly ConfigurationElement owner;

		// Token: 0x040000A7 RID: 167
		private readonly PropertyInformationCollection properties;
	}
}
