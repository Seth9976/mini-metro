using System;
using System.Collections;
using System.ComponentModel;
using System.Reflection;

namespace System.Configuration
{
	// Token: 0x02000010 RID: 16
	internal class ElementMap
	{
		// Token: 0x06000079 RID: 121 RVA: 0x00003E64 File Offset: 0x00002064
		public static ElementMap GetMap(Type t)
		{
			ElementMap elementMap = ElementMap.elementMaps[t] as ElementMap;
			if (elementMap != null)
			{
				return elementMap;
			}
			elementMap = new ElementMap(t);
			ElementMap.elementMaps[t] = elementMap;
			return elementMap;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003E9C File Offset: 0x0000209C
		public ElementMap(Type t)
		{
			this.properties = new ConfigurationPropertyCollection();
			this.collectionAttribute = Attribute.GetCustomAttribute(t, typeof(ConfigurationCollectionAttribute)) as ConfigurationCollectionAttribute;
			foreach (PropertyInfo propertyInfo in t.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
			{
				ConfigurationPropertyAttribute configurationPropertyAttribute = Attribute.GetCustomAttribute(propertyInfo, typeof(ConfigurationPropertyAttribute)) as ConfigurationPropertyAttribute;
				if (configurationPropertyAttribute != null)
				{
					string text = ((configurationPropertyAttribute.Name != null) ? configurationPropertyAttribute.Name : propertyInfo.Name);
					ConfigurationValidatorAttribute configurationValidatorAttribute = Attribute.GetCustomAttribute(propertyInfo, typeof(ConfigurationValidatorAttribute)) as ConfigurationValidatorAttribute;
					ConfigurationValidatorBase configurationValidatorBase = ((configurationValidatorAttribute != null) ? configurationValidatorAttribute.ValidatorInstance : null);
					TypeConverterAttribute typeConverterAttribute = (TypeConverterAttribute)Attribute.GetCustomAttribute(propertyInfo, typeof(TypeConverterAttribute));
					TypeConverter typeConverter = ((typeConverterAttribute != null) ? ((TypeConverter)Activator.CreateInstance(Type.GetType(typeConverterAttribute.ConverterTypeName), true)) : null);
					ConfigurationProperty configurationProperty = new ConfigurationProperty(text, propertyInfo.PropertyType, configurationPropertyAttribute.DefaultValue, typeConverter, configurationValidatorBase, configurationPropertyAttribute.Options);
					configurationProperty.CollectionAttribute = Attribute.GetCustomAttribute(propertyInfo, typeof(ConfigurationCollectionAttribute)) as ConfigurationCollectionAttribute;
					this.properties.Add(configurationProperty);
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00003FCC File Offset: 0x000021CC
		public ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x0400003A RID: 58
		private static readonly Hashtable elementMaps = Hashtable.Synchronized(new Hashtable());

		// Token: 0x0400003B RID: 59
		private readonly ConfigurationPropertyCollection properties;

		// Token: 0x0400003C RID: 60
		private readonly ConfigurationCollectionAttribute collectionAttribute;
	}
}
