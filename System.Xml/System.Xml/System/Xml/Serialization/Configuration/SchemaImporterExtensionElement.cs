using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;

namespace System.Xml.Serialization.Configuration
{
	/// <summary>Handles the configuration for the <see cref="T:System.Xml.Serialization.XmlSchemaImporter" /> class. This class cannot be inherited.</summary>
	// Token: 0x0200019D RID: 413
	public sealed class SchemaImporterExtensionElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> class.</summary>
		// Token: 0x06001631 RID: 5681 RVA: 0x00080F9C File Offset: 0x0007F19C
		public SchemaImporterExtensionElement()
		{
			this.properties.Add(this.name);
			this.properties.Add(this.type);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> class and specifies the name and type of the extension.</summary>
		/// <param name="name">The name of the new extension. The name must be unique.</param>
		/// <param name="type">The type of the new extension, specified as a string.</param>
		// Token: 0x06001632 RID: 5682 RVA: 0x0008101A File Offset: 0x0007F21A
		public SchemaImporterExtensionElement(string name, string type)
			: this()
		{
			this.Name = name;
			base[this.type] = new SchemaImporterExtensionElement.TypeAndName(type);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> class using the specified name and type.</summary>
		/// <param name="name">The name of the new extension. The name must be unique.</param>
		/// <param name="type">The <see cref="T:System.Type" /> of the new extension.</param>
		// Token: 0x06001633 RID: 5683 RVA: 0x0008103B File Offset: 0x0007F23B
		public SchemaImporterExtensionElement(string name, Type type)
			: this()
		{
			this.Name = name;
			this.Type = type;
		}

		/// <summary>Gets or sets the name of the extension.</summary>
		/// <returns>The name of the extension.</returns>
		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001634 RID: 5684 RVA: 0x00081051 File Offset: 0x0007F251
		// (set) Token: 0x06001635 RID: 5685 RVA: 0x00081064 File Offset: 0x0007F264
		[ConfigurationProperty("name", IsRequired = true, IsKey = true)]
		public string Name
		{
			get
			{
				return (string)base[this.name];
			}
			set
			{
				base[this.name] = value;
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001636 RID: 5686 RVA: 0x00081073 File Offset: 0x0007F273
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>Gets or sets the type of the extension.</summary>
		/// <returns>A type of the extension.</returns>
		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001637 RID: 5687 RVA: 0x0008107B File Offset: 0x0007F27B
		// (set) Token: 0x06001638 RID: 5688 RVA: 0x00081093 File Offset: 0x0007F293
		[ConfigurationProperty("type", IsRequired = true, IsKey = false)]
		[TypeConverter(typeof(SchemaImporterExtensionElement.TypeTypeConverter))]
		public Type Type
		{
			get
			{
				return ((SchemaImporterExtensionElement.TypeAndName)base[this.type]).type;
			}
			set
			{
				base[this.type] = new SchemaImporterExtensionElement.TypeAndName(value);
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06001639 RID: 5689 RVA: 0x000810A7 File Offset: 0x0007F2A7
		internal string Key
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x04000886 RID: 2182
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04000887 RID: 2183
		private readonly ConfigurationProperty name = new ConfigurationProperty("name", typeof(string), null, ConfigurationPropertyOptions.IsKey);

		// Token: 0x04000888 RID: 2184
		private readonly ConfigurationProperty type = new ConfigurationProperty("type", typeof(Type), null, new SchemaImporterExtensionElement.TypeTypeConverter(), null, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x0200019E RID: 414
		private class TypeAndName
		{
			// Token: 0x0600163A RID: 5690 RVA: 0x000810AF File Offset: 0x0007F2AF
			public TypeAndName(string name)
			{
				this.type = Type.GetType(name, true, true);
				this.name = name;
			}

			// Token: 0x0600163B RID: 5691 RVA: 0x000810CC File Offset: 0x0007F2CC
			public TypeAndName(Type type)
			{
				this.type = type;
			}

			// Token: 0x0600163C RID: 5692 RVA: 0x000810DB File Offset: 0x0007F2DB
			public override int GetHashCode()
			{
				return this.type.GetHashCode();
			}

			// Token: 0x0600163D RID: 5693 RVA: 0x000810E8 File Offset: 0x0007F2E8
			public override bool Equals(object comparand)
			{
				return this.type.Equals(((SchemaImporterExtensionElement.TypeAndName)comparand).type);
			}

			// Token: 0x04000889 RID: 2185
			public readonly Type type;

			// Token: 0x0400088A RID: 2186
			public readonly string name;
		}

		// Token: 0x0200019F RID: 415
		private class TypeTypeConverter : TypeConverter
		{
			// Token: 0x0600163E RID: 5694 RVA: 0x00081100 File Offset: 0x0007F300
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
			}

			// Token: 0x0600163F RID: 5695 RVA: 0x0008111E File Offset: 0x0007F31E
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				if (value is string)
				{
					return new SchemaImporterExtensionElement.TypeAndName((string)value);
				}
				return base.ConvertFrom(context, culture, value);
			}

			// Token: 0x06001640 RID: 5696 RVA: 0x00081140 File Offset: 0x0007F340
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (!(destinationType == typeof(string)))
				{
					return base.ConvertTo(context, culture, value, destinationType);
				}
				SchemaImporterExtensionElement.TypeAndName typeAndName = (SchemaImporterExtensionElement.TypeAndName)value;
				if (typeAndName.name != null)
				{
					return typeAndName.name;
				}
				return typeAndName.type.AssemblyQualifiedName;
			}
		}
	}
}
