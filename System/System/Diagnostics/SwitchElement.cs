using System;
using System.Collections;
using System.Configuration;
using System.Xml;

namespace System.Diagnostics
{
	// Token: 0x020001A5 RID: 421
	internal class SwitchElement : ConfigurationElement
	{
		// Token: 0x060009EF RID: 2543 RVA: 0x000313C0 File Offset: 0x0002F5C0
		static SwitchElement()
		{
			SwitchElement._properties.Add(SwitchElement._propName);
			SwitchElement._properties.Add(SwitchElement._propValue);
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x0003142F File Offset: 0x0002F62F
		public Hashtable Attributes
		{
			get
			{
				if (this._attributes == null)
				{
					this._attributes = new Hashtable(StringComparer.OrdinalIgnoreCase);
				}
				return this._attributes;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x0003144F File Offset: 0x0002F64F
		[ConfigurationProperty("name", DefaultValue = "", IsRequired = true, IsKey = true)]
		public string Name
		{
			get
			{
				return (string)base[SwitchElement._propName];
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x00031461 File Offset: 0x0002F661
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SwitchElement._properties;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x00031468 File Offset: 0x0002F668
		[ConfigurationProperty("value", IsRequired = true)]
		public string Value
		{
			get
			{
				return (string)base[SwitchElement._propValue];
			}
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x0003147A File Offset: 0x0002F67A
		protected override bool OnDeserializeUnrecognizedAttribute(string name, string value)
		{
			this.Attributes.Add(name, value);
			return true;
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0003148C File Offset: 0x0002F68C
		protected override void PreSerialize(XmlWriter writer)
		{
			if (this._attributes != null)
			{
				IDictionaryEnumerator enumerator = this._attributes.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text = (string)enumerator.Value;
					string text2 = (string)enumerator.Key;
					if (text != null && writer != null)
					{
						writer.WriteAttributeString(text2, text);
					}
				}
			}
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x000314DD File Offset: 0x0002F6DD
		protected override bool SerializeElement(XmlWriter writer, bool serializeCollectionKey)
		{
			return base.SerializeElement(writer, serializeCollectionKey) || (this._attributes != null && this._attributes.Count > 0);
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x00031504 File Offset: 0x0002F704
		protected override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			base.Unmerge(sourceElement, parentElement, saveMode);
			SwitchElement switchElement = sourceElement as SwitchElement;
			if (switchElement != null && switchElement._attributes != null)
			{
				this._attributes = switchElement._attributes;
			}
		}

		// Token: 0x0400074C RID: 1868
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400074D RID: 1869
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), "", ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x0400074E RID: 1870
		private static readonly ConfigurationProperty _propValue = new ConfigurationProperty("value", typeof(string), null, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x0400074F RID: 1871
		private Hashtable _attributes;
	}
}
