using System;
using System.Reflection;
using System.Xml;

namespace System.Configuration
{
	/// <summary>Contains the XML representing the serialized value of the setting. This class cannot be inherited.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000151 RID: 337
	public sealed class SettingValueElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.SettingValueElement" /> class. </summary>
		// Token: 0x060006C2 RID: 1730 RVA: 0x00020658 File Offset: 0x0001E858
		[MonoTODO]
		public SettingValueElement()
		{
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x00020BA7 File Offset: 0x0001EDA7
		[MonoTODO]
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return base.Properties;
			}
		}

		/// <summary>Gets or sets the value of a <see cref="T:System.Configuration.SettingValueElement" /> object by using an <see cref="T:System.Xml.XmlNode" /> object.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlNode" /> object containing the value of a <see cref="T:System.Configuration.SettingElement" />.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00020BAF File Offset: 0x0001EDAF
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x00020BB7 File Offset: 0x0001EDB7
		public XmlNode ValueXml
		{
			get
			{
				return this.node;
			}
			set
			{
				this.node = value;
			}
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00020BC0 File Offset: 0x0001EDC0
		[MonoTODO]
		protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
		{
			this.original = new XmlDocument().ReadNode(reader);
			this.node = this.original.CloneNode(true);
		}

		/// <summary>Compares the current <see cref="T:System.Configuration.SettingValueElement" /> instance to the specified object.</summary>
		/// <returns>true if the <see cref="T:System.Configuration.SettingValueElement" /> instance is equal to the specified object; otherwise, false.</returns>
		/// <param name="settingValue">The object to compare.</param>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060006C7 RID: 1735 RVA: 0x0000AA5B File Offset: 0x00008C5B
		public override bool Equals(object settingValue)
		{
			throw new NotImplementedException();
		}

		/// <summary>Gets a unique value representing the <see cref="T:System.Configuration.SettingValueElement" /> current instance.</summary>
		/// <returns>A unique value representing the <see cref="T:System.Configuration.SettingValueElement" /> current instance.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060006C8 RID: 1736 RVA: 0x0000AA5B File Offset: 0x00008C5B
		public override int GetHashCode()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00020BE5 File Offset: 0x0001EDE5
		protected override bool IsModified()
		{
			return this.original != this.node;
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00020BF8 File Offset: 0x0001EDF8
		protected override void Reset(ConfigurationElement parentElement)
		{
			this.node = null;
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00020C01 File Offset: 0x0001EE01
		protected override void ResetModified()
		{
			this.node = this.original;
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00020C0F File Offset: 0x0001EE0F
		protected override bool SerializeToXmlElement(XmlWriter writer, string elementName)
		{
			if (this.node == null)
			{
				return false;
			}
			this.node.WriteTo(writer);
			return true;
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00020C28 File Offset: 0x0001EE28
		protected override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			if (parentElement != null && sourceElement.GetType() != parentElement.GetType())
			{
				throw new ConfigurationErrorsException("Can't unmerge two elements of different type");
			}
			bool flag = saveMode == ConfigurationSaveMode.Minimal || saveMode == ConfigurationSaveMode.Modified;
			foreach (object obj in sourceElement.ElementInformation.Properties)
			{
				PropertyInformation propertyInformation = (PropertyInformation)obj;
				if (propertyInformation.ValueOrigin != PropertyValueOrigin.Default)
				{
					PropertyInformation propertyInformation2 = base.ElementInformation.Properties[propertyInformation.Name];
					object value = propertyInformation.Value;
					if (parentElement == null || !this.HasValue(parentElement, propertyInformation.Name))
					{
						propertyInformation2.Value = value;
					}
					else if (value != null)
					{
						object item = this.GetItem(parentElement, propertyInformation.Name);
						if (!this.PropertyIsElement(propertyInformation))
						{
							if (!object.Equals(value, item) || saveMode == ConfigurationSaveMode.Full || (saveMode == ConfigurationSaveMode.Modified && propertyInformation.ValueOrigin == PropertyValueOrigin.SetHere))
							{
								propertyInformation2.Value = value;
							}
						}
						else
						{
							ConfigurationElement configurationElement = (ConfigurationElement)value;
							if (!flag || this.ElementIsModified(configurationElement))
							{
								if (item == null)
								{
									propertyInformation2.Value = value;
								}
								else
								{
									ConfigurationElement configurationElement2 = (ConfigurationElement)item;
									ConfigurationElement configurationElement3 = (ConfigurationElement)propertyInformation2.Value;
									this.ElementUnmerge(configurationElement3, configurationElement, configurationElement2, saveMode);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00020D8C File Offset: 0x0001EF8C
		private bool HasValue(ConfigurationElement element, string propName)
		{
			PropertyInformation propertyInformation = element.ElementInformation.Properties[propName];
			return propertyInformation != null && propertyInformation.ValueOrigin > PropertyValueOrigin.Default;
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00020DB9 File Offset: 0x0001EFB9
		private object GetItem(ConfigurationElement element, string property)
		{
			PropertyInformation propertyInformation = base.ElementInformation.Properties[property];
			if (propertyInformation == null)
			{
				throw new InvalidOperationException("Property '" + property + "' not found in configuration element");
			}
			return propertyInformation.Value;
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00020DEA File Offset: 0x0001EFEA
		private bool PropertyIsElement(PropertyInformation prop)
		{
			return typeof(ConfigurationElement).IsAssignableFrom(prop.Type);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00020E01 File Offset: 0x0001F001
		private bool ElementIsModified(ConfigurationElement element)
		{
			return (bool)element.GetType().GetMethod("IsModified", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(element, new object[0]);
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x00020E26 File Offset: 0x0001F026
		private void ElementUnmerge(ConfigurationElement target, ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			target.GetType().GetMethod("Unmerge", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, new object[] { sourceElement, parentElement, saveMode });
		}

		// Token: 0x0400059B RID: 1435
		private XmlNode node;

		// Token: 0x0400059C RID: 1436
		private XmlNode original;
	}
}
