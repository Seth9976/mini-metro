using System;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000041 RID: 65
	internal class SectionGroupInfo : ConfigInfo
	{
		// Token: 0x060001BD RID: 445 RVA: 0x00006FF0 File Offset: 0x000051F0
		public SectionGroupInfo()
		{
			this.Type = typeof(ConfigurationSectionGroup);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00007008 File Offset: 0x00005208
		public SectionGroupInfo(string groupName, string typeName)
		{
			this.Name = groupName;
			this.TypeName = typeName;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00007020 File Offset: 0x00005220
		public void AddChild(ConfigInfo data)
		{
			this.modified = true;
			data.Parent = this;
			if (data is SectionInfo)
			{
				if (this.sections == null)
				{
					this.sections = new ConfigInfoCollection();
				}
				this.sections[data.Name] = data;
				return;
			}
			if (this.groups == null)
			{
				this.groups = new ConfigInfoCollection();
			}
			this.groups[data.Name] = data;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000708E File Offset: 0x0000528E
		public void Clear()
		{
			this.modified = true;
			if (this.sections != null)
			{
				this.sections.Clear();
			}
			if (this.groups != null)
			{
				this.groups.Clear();
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000070BD File Offset: 0x000052BD
		public bool HasChild(string name)
		{
			return (this.sections != null && this.sections[name] != null) || (this.groups != null && this.groups[name] != null);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000070F0 File Offset: 0x000052F0
		public void RemoveChild(string name)
		{
			this.modified = true;
			if (this.sections != null)
			{
				this.sections.Remove(name);
			}
			if (this.groups != null)
			{
				this.groups.Remove(name);
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00007121 File Offset: 0x00005321
		public ConfigInfoCollection Sections
		{
			get
			{
				if (this.sections == null)
				{
					return SectionGroupInfo.emptyList;
				}
				return this.sections;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00007137 File Offset: 0x00005337
		public ConfigInfoCollection Groups
		{
			get
			{
				if (this.groups == null)
				{
					return SectionGroupInfo.emptyList;
				}
				return this.groups;
			}
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00007150 File Offset: 0x00005350
		public override bool HasDataContent(Configuration config)
		{
			foreach (ConfigInfoCollection configInfoCollection in new object[] { this.Sections, this.Groups })
			{
				foreach (object obj in configInfoCollection)
				{
					string text = (string)obj;
					if (configInfoCollection[text].HasDataContent(config))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000071EC File Offset: 0x000053EC
		public override bool HasConfigContent(Configuration cfg)
		{
			if (base.StreamName == cfg.FileName)
			{
				return true;
			}
			foreach (ConfigInfoCollection configInfoCollection in new object[] { this.Sections, this.Groups })
			{
				foreach (object obj in configInfoCollection)
				{
					string text = (string)obj;
					if (configInfoCollection[text].HasConfigContent(cfg))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000729C File Offset: 0x0000549C
		public override void ReadConfig(Configuration cfg, string streamName, XmlReader reader)
		{
			base.StreamName = streamName;
			this.ConfigHost = cfg.ConfigHost;
			if (reader.LocalName != "configSections")
			{
				while (reader.MoveToNextAttribute())
				{
					if (reader.Name == "name")
					{
						this.Name = reader.Value;
					}
					else if (reader.Name == "type")
					{
						this.TypeName = reader.Value;
						this.Type = null;
					}
					else
					{
						base.ThrowException("Unrecognized attribute", reader);
					}
				}
				if (this.Name == null)
				{
					base.ThrowException("sectionGroup must have a 'name' attribute", reader);
				}
				if (this.Name == "location")
				{
					base.ThrowException("location is a reserved section name", reader);
				}
			}
			if (this.TypeName == null)
			{
				this.TypeName = "System.Configuration.ConfigurationSectionGroup";
			}
			if (reader.IsEmptyElement)
			{
				reader.Skip();
				return;
			}
			reader.ReadStartElement();
			reader.MoveToContent();
			while (reader.NodeType != XmlNodeType.EndElement)
			{
				if (reader.NodeType != XmlNodeType.Element)
				{
					reader.Skip();
				}
				else
				{
					string localName = reader.LocalName;
					ConfigInfo configInfo = null;
					if (localName == "remove")
					{
						this.ReadRemoveSection(reader);
					}
					else if (localName == "clear")
					{
						if (reader.HasAttributes)
						{
							base.ThrowException("Unrecognized attribute.", reader);
						}
						this.Clear();
						reader.Skip();
					}
					else
					{
						if (localName == "section")
						{
							configInfo = new SectionInfo();
						}
						else if (localName == "sectionGroup")
						{
							configInfo = new SectionGroupInfo();
						}
						else
						{
							base.ThrowException("Unrecognized element: " + reader.Name, reader);
						}
						configInfo.ReadConfig(cfg, streamName, reader);
						ConfigInfo configInfo2 = this.Groups[configInfo.Name];
						if (configInfo2 == null)
						{
							configInfo2 = this.Sections[configInfo.Name];
						}
						if (configInfo2 != null)
						{
							if (configInfo2.GetType() != configInfo.GetType())
							{
								base.ThrowException("A section or section group named '" + configInfo.Name + "' already exists", reader);
							}
							configInfo2.Merge(configInfo);
							configInfo2.StreamName = streamName;
						}
						else
						{
							this.AddChild(configInfo);
						}
					}
				}
			}
			reader.ReadEndElement();
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000074CC File Offset: 0x000056CC
		public override void WriteConfig(Configuration cfg, XmlWriter writer, ConfigurationSaveMode mode)
		{
			if (this.Name != null)
			{
				writer.WriteStartElement("sectionGroup");
				writer.WriteAttributeString("name", this.Name);
				if (this.TypeName != null && this.TypeName != "" && this.TypeName != "System.Configuration.ConfigurationSectionGroup")
				{
					writer.WriteAttributeString("type", this.TypeName);
				}
			}
			else
			{
				writer.WriteStartElement("configSections");
			}
			foreach (ConfigInfoCollection configInfoCollection in new object[] { this.Sections, this.Groups })
			{
				foreach (object obj in configInfoCollection)
				{
					string text = (string)obj;
					ConfigInfo configInfo = configInfoCollection[text];
					if (configInfo.HasConfigContent(cfg))
					{
						configInfo.WriteConfig(cfg, writer, mode);
					}
				}
			}
			writer.WriteEndElement();
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x000075E0 File Offset: 0x000057E0
		private void ReadRemoveSection(XmlReader reader)
		{
			if (!reader.MoveToNextAttribute() || reader.Name != "name")
			{
				base.ThrowException("Unrecognized attribute.", reader);
			}
			string value = reader.Value;
			if (string.IsNullOrEmpty(value))
			{
				base.ThrowException("Empty name to remove", reader);
			}
			reader.MoveToElement();
			if (!this.HasChild(value))
			{
				base.ThrowException("No factory for " + value, reader);
			}
			this.RemoveChild(value);
			reader.Skip();
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000765D File Offset: 0x0000585D
		public void ReadRootData(XmlReader reader, Configuration config, bool overrideAllowed)
		{
			reader.MoveToContent();
			this.ReadContent(reader, config, overrideAllowed, true);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00007670 File Offset: 0x00005870
		public override void ReadData(Configuration config, XmlReader reader, bool overrideAllowed)
		{
			reader.MoveToContent();
			if (!reader.IsEmptyElement)
			{
				reader.ReadStartElement();
				this.ReadContent(reader, config, overrideAllowed, false);
				reader.MoveToContent();
				reader.ReadEndElement();
				return;
			}
			reader.Read();
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000076A8 File Offset: 0x000058A8
		private void ReadContent(XmlReader reader, Configuration config, bool overrideAllowed, bool root)
		{
			while (reader.NodeType != XmlNodeType.EndElement && reader.NodeType != XmlNodeType.None)
			{
				if (reader.NodeType != XmlNodeType.Element)
				{
					reader.Skip();
				}
				else if (reader.LocalName == "dllmap")
				{
					reader.Skip();
				}
				else if (reader.LocalName == "location")
				{
					if (!root)
					{
						base.ThrowException("<location> elements are only allowed in <configuration> elements.", reader);
					}
					string attribute = reader.GetAttribute("allowOverride");
					bool flag = attribute == null || attribute.Length == 0 || bool.Parse(attribute);
					string attribute2 = reader.GetAttribute("path");
					if (attribute2 != null && attribute2.Length > 0)
					{
						string text = reader.ReadOuterXml();
						string[] array = attribute2.Split(',', StringSplitOptions.None);
						for (int i = 0; i < array.Length; i++)
						{
							string text2 = array[i].Trim();
							if (config.Locations.Find(text2) != null)
							{
								base.ThrowException("Sections must only appear once per config file.", reader);
							}
							ConfigurationLocation configurationLocation = new ConfigurationLocation(text2, text, config, flag);
							config.Locations.Add(configurationLocation);
						}
					}
					else
					{
						this.ReadData(config, reader, flag);
					}
				}
				else
				{
					ConfigInfo configInfo = this.GetConfigInfo(reader, this);
					if (configInfo != null)
					{
						configInfo.ReadData(config, reader, overrideAllowed);
					}
					else
					{
						base.ThrowException("Unrecognized configuration section <" + reader.LocalName + ">", reader);
					}
				}
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00007808 File Offset: 0x00005A08
		private ConfigInfo GetConfigInfo(XmlReader reader, SectionGroupInfo current)
		{
			ConfigInfo configInfo = null;
			if (current.sections != null)
			{
				configInfo = current.sections[reader.LocalName];
			}
			if (configInfo != null)
			{
				return configInfo;
			}
			if (current.groups != null)
			{
				configInfo = current.groups[reader.LocalName];
			}
			if (configInfo != null)
			{
				return configInfo;
			}
			if (current.groups == null)
			{
				return null;
			}
			foreach (object obj in current.groups.AllKeys)
			{
				string text = (string)obj;
				configInfo = this.GetConfigInfo(reader, (SectionGroupInfo)current.groups[text]);
				if (configInfo != null)
				{
					return configInfo;
				}
			}
			return null;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x000078D0 File Offset: 0x00005AD0
		internal override void Merge(ConfigInfo newData)
		{
			SectionGroupInfo sectionGroupInfo = newData as SectionGroupInfo;
			if (sectionGroupInfo == null)
			{
				return;
			}
			if (sectionGroupInfo.sections != null && sectionGroupInfo.sections.Count > 0)
			{
				foreach (object obj in sectionGroupInfo.sections.AllKeys)
				{
					string text = (string)obj;
					if (this.sections[text] == null)
					{
						this.sections.Add(text, sectionGroupInfo.sections[text]);
					}
				}
			}
			if (sectionGroupInfo.groups != null && sectionGroupInfo.sections != null && sectionGroupInfo.sections.Count > 0)
			{
				foreach (object obj2 in sectionGroupInfo.groups.AllKeys)
				{
					string text2 = (string)obj2;
					if (this.groups[text2] == null)
					{
						this.groups.Add(text2, sectionGroupInfo.groups[text2]);
					}
				}
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x000079FC File Offset: 0x00005BFC
		public void WriteRootData(XmlWriter writer, Configuration config, ConfigurationSaveMode mode)
		{
			this.WriteContent(writer, config, mode, false);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00007A08 File Offset: 0x00005C08
		public override void WriteData(Configuration config, XmlWriter writer, ConfigurationSaveMode mode)
		{
			writer.WriteStartElement(this.Name);
			this.WriteContent(writer, config, mode, true);
			writer.WriteEndElement();
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00007A28 File Offset: 0x00005C28
		public void WriteContent(XmlWriter writer, Configuration config, ConfigurationSaveMode mode, bool writeElem)
		{
			foreach (ConfigInfoCollection configInfoCollection in new object[] { this.Sections, this.Groups })
			{
				foreach (object obj in configInfoCollection)
				{
					string text = (string)obj;
					ConfigInfo configInfo = configInfoCollection[text];
					if (configInfo.HasDataContent(config))
					{
						configInfo.WriteData(config, writer, mode);
					}
				}
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00007AC8 File Offset: 0x00005CC8
		internal override bool HasValues(Configuration config, ConfigurationSaveMode mode)
		{
			if (this.modified && mode == ConfigurationSaveMode.Modified)
			{
				return true;
			}
			foreach (ConfigInfoCollection configInfoCollection in new object[] { this.Sections, this.Groups })
			{
				foreach (object obj in configInfoCollection)
				{
					string text = (string)obj;
					if (configInfoCollection[text].HasValues(config, mode))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00007B70 File Offset: 0x00005D70
		internal override void ResetModified(Configuration config)
		{
			this.modified = false;
			foreach (ConfigInfoCollection configInfoCollection in new object[] { this.Sections, this.Groups })
			{
				foreach (object obj in configInfoCollection)
				{
					string text = (string)obj;
					configInfoCollection[text].ResetModified(config);
				}
			}
		}

		// Token: 0x040000CA RID: 202
		private bool modified;

		// Token: 0x040000CB RID: 203
		private ConfigInfoCollection sections;

		// Token: 0x040000CC RID: 204
		private ConfigInfoCollection groups;

		// Token: 0x040000CD RID: 205
		private static ConfigInfoCollection emptyList = new ConfigInfoCollection();
	}
}
