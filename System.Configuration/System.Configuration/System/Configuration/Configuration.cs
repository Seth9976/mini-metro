using System;
using System.Collections;
using System.Configuration.Internal;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml;

namespace System.Configuration
{
	/// <summary>Represents a configuration file that is applicable to a particular computer, application, or resource. This class cannot be inherited.</summary>
	// Token: 0x0200000A RID: 10
	public sealed class Configuration
	{
		// Token: 0x06000020 RID: 32 RVA: 0x000021EC File Offset: 0x000003EC
		internal Configuration(Configuration parent, string locationSubPath)
		{
			this.parent = parent;
			this.system = parent.system;
			this.rootGroup = parent.rootGroup;
			this.locationSubPath = locationSubPath;
			this.configPath = parent.ConfigPath;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000223C File Offset: 0x0000043C
		internal Configuration(InternalConfigurationSystem system, string locationSubPath)
		{
			this.hasFile = true;
			this.system = system;
			system.InitForConfiguration(ref locationSubPath, out this.configPath, out this.locationConfigPath);
			Configuration configuration = null;
			if (locationSubPath != null)
			{
				configuration = new Configuration(system, locationSubPath);
				if (this.locationConfigPath != null)
				{
					configuration = configuration.FindLocationConfiguration(this.locationConfigPath, configuration);
				}
			}
			this.Init(system, this.configPath, configuration);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000022B0 File Offset: 0x000004B0
		internal Configuration FindLocationConfiguration(string relativePath, Configuration defaultConfiguration)
		{
			Configuration configuration = defaultConfiguration;
			if (!string.IsNullOrEmpty(this.LocationConfigPath))
			{
				Configuration parentWithFile = this.GetParentWithFile();
				if (parentWithFile != null)
				{
					string configPathFromLocationSubPath = this.system.Host.GetConfigPathFromLocationSubPath(this.configPath, relativePath);
					configuration = parentWithFile.FindLocationConfiguration(configPathFromLocationSubPath, defaultConfiguration);
				}
			}
			string text = this.configPath.Substring(1) + "/";
			if (relativePath.StartsWith(text, StringComparison.Ordinal))
			{
				relativePath = relativePath.Substring(text.Length);
			}
			ConfigurationLocation configurationLocation = this.Locations.FindBest(relativePath);
			if (configurationLocation == null)
			{
				return configuration;
			}
			configurationLocation.SetParentConfiguration(configuration);
			return configurationLocation.OpenConfiguration();
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002348 File Offset: 0x00000548
		internal void Init(IConfigSystem system, string configPath, Configuration parent)
		{
			this.system = system;
			this.configPath = configPath;
			this.streamName = system.Host.GetStreamName(configPath);
			this.parent = parent;
			if (parent != null)
			{
				this.rootGroup = parent.rootGroup;
			}
			else
			{
				this.rootGroup = new SectionGroupInfo();
				this.rootGroup.StreamName = this.streamName;
			}
			try
			{
				if (this.streamName != null)
				{
					this.Load();
				}
			}
			catch (XmlException ex)
			{
				throw new ConfigurationErrorsException(ex.Message, ex, this.streamName, 0);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000023E0 File Offset: 0x000005E0
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000023E8 File Offset: 0x000005E8
		internal Configuration Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				this.parent = value;
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000023F4 File Offset: 0x000005F4
		internal Configuration GetParentWithFile()
		{
			Configuration configuration = this.Parent;
			while (configuration != null && !configuration.HasFile)
			{
				configuration = configuration.Parent;
			}
			return configuration;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000027 RID: 39 RVA: 0x0000241D File Offset: 0x0000061D
		internal string FileName
		{
			get
			{
				return this.streamName;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002425 File Offset: 0x00000625
		internal IInternalConfigHost ConfigHost
		{
			get
			{
				return this.system.Host;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002432 File Offset: 0x00000632
		internal string LocationConfigPath
		{
			get
			{
				return this.locationConfigPath;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002A RID: 42 RVA: 0x0000243A File Offset: 0x0000063A
		internal string ConfigPath
		{
			get
			{
				return this.configPath;
			}
		}

		/// <summary>Gets the physical path to the configuration file represented by this <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <returns>The physical path to the configuration file represented by this <see cref="T:System.Configuration.Configuration" /> object.</returns>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002442 File Offset: 0x00000642
		public string FilePath
		{
			get
			{
				if (this.streamName == null && this.parent != null)
				{
					return this.parent.FilePath;
				}
				return this.streamName;
			}
		}

		/// <summary>Gets a value that indicates whether a file exists for the resource represented by this <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <returns>true if there is a configuration file; otherwise, false.</returns>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002466 File Offset: 0x00000666
		public bool HasFile
		{
			get
			{
				return this.hasFile;
			}
		}

		/// <summary>Gets the locations defined within this <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConfigurationLocationCollection" /> containing the locations defined within this <see cref="T:System.Configuration.Configuration" /> object.</returns>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002D RID: 45 RVA: 0x0000246E File Offset: 0x0000066E
		public ConfigurationLocationCollection Locations
		{
			get
			{
				if (this.locations == null)
				{
					this.locations = new ConfigurationLocationCollection();
				}
				return this.locations;
			}
		}

		/// <summary>Gets the root <see cref="T:System.Configuration.ConfigurationSectionGroup" /> for this <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <returns>The root section group for this <see cref="T:System.Configuration.Configuration" /> object.</returns>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002489 File Offset: 0x00000689
		public ConfigurationSectionGroup RootSectionGroup
		{
			get
			{
				if (this.rootSectionGroup == null)
				{
					this.rootSectionGroup = new ConfigurationSectionGroup();
					this.rootSectionGroup.Initialize(this, this.rootGroup);
				}
				return this.rootSectionGroup;
			}
		}

		/// <summary>Gets a collection of the section groups defined by this configuration.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConfigurationSectionGroupCollection" /> collection representing the collection of section groups for this <see cref="T:System.Configuration.Configuration" /> object.</returns>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000024B6 File Offset: 0x000006B6
		public ConfigurationSectionGroupCollection SectionGroups
		{
			get
			{
				return this.RootSectionGroup.SectionGroups;
			}
		}

		/// <summary>Gets a collection of the sections defined by this <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <returns>A collection of the sections defined by this <see cref="T:System.Configuration.Configuration" /> object.</returns>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000024C3 File Offset: 0x000006C3
		public ConfigurationSectionCollection Sections
		{
			get
			{
				return this.RootSectionGroup.Sections;
			}
		}

		/// <summary>Returns the specified <see cref="T:System.Configuration.ConfigurationSection" /> object.</summary>
		/// <returns>The specified <see cref="T:System.Configuration.ConfigurationSection" /> object.</returns>
		/// <param name="sectionName">The path to the section to be returned.</param>
		// Token: 0x06000031 RID: 49 RVA: 0x000024D0 File Offset: 0x000006D0
		public ConfigurationSection GetSection(string sectionName)
		{
			string[] array = sectionName.Split('/', StringSplitOptions.None);
			if (array.Length == 1)
			{
				return this.Sections[array[0]];
			}
			ConfigurationSectionGroup configurationSectionGroup = this.SectionGroups[array[0]];
			int num = 1;
			while (configurationSectionGroup != null && num < array.Length - 1)
			{
				configurationSectionGroup = configurationSectionGroup.SectionGroups[array[num]];
				num++;
			}
			if (configurationSectionGroup != null)
			{
				return configurationSectionGroup.Sections[array[array.Length - 1]];
			}
			return null;
		}

		/// <summary>Gets the specified <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationSectionGroup" /> specified.</returns>
		/// <param name="sectionGroupName">The path name of the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> to return.</param>
		// Token: 0x06000032 RID: 50 RVA: 0x00002544 File Offset: 0x00000744
		public ConfigurationSectionGroup GetSectionGroup(string sectionGroupName)
		{
			string[] array = sectionGroupName.Split('/', StringSplitOptions.None);
			ConfigurationSectionGroup configurationSectionGroup = this.SectionGroups[array[0]];
			int num = 1;
			while (configurationSectionGroup != null && num < array.Length)
			{
				configurationSectionGroup = configurationSectionGroup.SectionGroups[array[num]];
				num++;
			}
			return configurationSectionGroup;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000258C File Offset: 0x0000078C
		internal ConfigurationSection GetSectionInstance(SectionInfo config, bool createDefaultInstance)
		{
			object obj = this.elementData[config];
			ConfigurationSection configurationSection = obj as ConfigurationSection;
			if (configurationSection != null || !createDefaultInstance)
			{
				return configurationSection;
			}
			object obj2 = config.CreateInstance();
			configurationSection = obj2 as ConfigurationSection;
			if (configurationSection == null)
			{
				configurationSection = new DefaultSection
				{
					SectionHandler = (obj2 as IConfigurationSectionHandler)
				};
			}
			configurationSection.Configuration = this;
			ConfigurationSection configurationSection2 = null;
			if (this.parent != null)
			{
				configurationSection2 = this.parent.GetSectionInstance(config, true);
				configurationSection.SectionInformation.SetParentSection(configurationSection2);
			}
			configurationSection.SectionInformation.ConfigFilePath = this.FilePath;
			configurationSection.ConfigContext = this.system.Host.CreateDeprecatedConfigContext(this.configPath);
			string text = obj as string;
			configurationSection.RawXml = text;
			configurationSection.Reset(configurationSection2);
			if (text != null)
			{
				XmlTextReader xmlTextReader = new ConfigXmlTextReader(new StringReader(text), this.FilePath);
				configurationSection.DeserializeSection(xmlTextReader);
				xmlTextReader.Close();
				if (!string.IsNullOrEmpty(configurationSection.SectionInformation.ConfigSource) && !string.IsNullOrEmpty(this.FilePath))
				{
					configurationSection.DeserializeConfigSource(Path.GetDirectoryName(this.FilePath));
				}
			}
			this.elementData[config] = configurationSection;
			return configurationSection;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000026AC File Offset: 0x000008AC
		internal ConfigurationSectionGroup GetSectionGroupInstance(SectionGroupInfo group)
		{
			ConfigurationSectionGroup configurationSectionGroup = group.CreateInstance() as ConfigurationSectionGroup;
			if (configurationSectionGroup != null)
			{
				configurationSectionGroup.Initialize(this, group);
			}
			return configurationSectionGroup;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000026D1 File Offset: 0x000008D1
		internal void SetSectionXml(SectionInfo config, string data)
		{
			this.elementData[config] = data;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000026E0 File Offset: 0x000008E0
		internal string GetSectionXml(SectionInfo config)
		{
			return this.elementData[config] as string;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000026F4 File Offset: 0x000008F4
		internal void CreateSection(SectionGroupInfo group, string name, ConfigurationSection sec)
		{
			if (group.HasChild(name))
			{
				throw new ConfigurationErrorsException("Cannot add a ConfigurationSection. A section or section group already exists with the name '" + name + "'");
			}
			if (!this.HasFile && !sec.SectionInformation.AllowLocation)
			{
				throw new ConfigurationErrorsException("The configuration section <" + name + "> cannot be defined inside a <location> element.");
			}
			if (!this.system.Host.IsDefinitionAllowed(this.configPath, sec.SectionInformation.AllowDefinition, sec.SectionInformation.AllowExeDefinition))
			{
				object obj = ((sec.SectionInformation.AllowExeDefinition != ConfigurationAllowExeDefinition.MachineToApplication) ? sec.SectionInformation.AllowExeDefinition : sec.SectionInformation.AllowDefinition);
				throw new ConfigurationErrorsException(string.Concat(new string[]
				{
					"The section <",
					name,
					"> can't be defined in this configuration file (the allowed definition context is '",
					(obj != null) ? obj.ToString() : null,
					"')."
				}));
			}
			if (sec.SectionInformation.Type == null)
			{
				sec.SectionInformation.Type = this.system.Host.GetConfigTypeName(sec.GetType());
			}
			SectionInfo sectionInfo = new SectionInfo(name, sec.SectionInformation);
			sectionInfo.StreamName = this.streamName;
			sectionInfo.ConfigHost = this.system.Host;
			group.AddChild(sectionInfo);
			this.elementData[sectionInfo] = sec;
			sec.Configuration = this;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000285C File Offset: 0x00000A5C
		internal void CreateSectionGroup(SectionGroupInfo parentGroup, string name, ConfigurationSectionGroup sec)
		{
			if (parentGroup.HasChild(name))
			{
				throw new ConfigurationErrorsException("Cannot add a ConfigurationSectionGroup. A section or section group already exists with the name '" + name + "'");
			}
			if (sec.Type == null)
			{
				sec.Type = this.system.Host.GetConfigTypeName(sec.GetType());
			}
			sec.SetName(name);
			SectionGroupInfo sectionGroupInfo = new SectionGroupInfo(name, sec.Type);
			sectionGroupInfo.StreamName = this.streamName;
			sectionGroupInfo.ConfigHost = this.system.Host;
			parentGroup.AddChild(sectionGroupInfo);
			this.elementData[sectionGroupInfo] = sec;
			sec.Initialize(this, sectionGroupInfo);
		}

		/// <summary>Writes the configuration settings contained within this <see cref="T:System.Configuration.Configuration" /> object to the current XML configuration file.</summary>
		/// <param name="saveMode">A <see cref="T:System.Configuration.ConfigurationSaveMode" /> value that determines which property values to save.</param>
		/// <param name="forceSaveAll">true to save even if the configuration was not modified; otherwise, false.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration file could not be written to.- or -The configuration file has changed. </exception>
		// Token: 0x06000039 RID: 57 RVA: 0x000028FC File Offset: 0x00000AFC
		public void Save(ConfigurationSaveMode saveMode, bool forceSaveAll)
		{
			if (!forceSaveAll && saveMode != ConfigurationSaveMode.Full && !this.HasValues(saveMode))
			{
				this.ResetModified();
				return;
			}
			ConfigurationSaveEventHandler saveStart = Configuration.SaveStart;
			ConfigurationSaveEventHandler saveEnd = Configuration.SaveEnd;
			object obj = null;
			Exception ex = null;
			Stream stream = this.system.Host.OpenStreamForWrite(this.streamName, null, ref obj);
			try
			{
				if (saveStart != null)
				{
					saveStart(this, new ConfigurationSaveEventArgs(this.streamName, true, null, obj));
				}
				this.Save(stream, saveMode, forceSaveAll);
				this.system.Host.WriteCompleted(this.streamName, true, obj);
			}
			catch (Exception ex)
			{
				this.system.Host.WriteCompleted(this.streamName, false, obj);
				throw;
			}
			finally
			{
				stream.Close();
				if (saveEnd != null)
				{
					saveEnd(this, new ConfigurationSaveEventArgs(this.streamName, false, ex, obj));
				}
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000029E0 File Offset: 0x00000BE0
		private void Save(Stream stream, ConfigurationSaveMode mode, bool forceUpdateAll)
		{
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StreamWriter(stream));
			xmlTextWriter.Formatting = Formatting.Indented;
			try
			{
				xmlTextWriter.WriteStartDocument();
				if (this.rootNamespace != null)
				{
					xmlTextWriter.WriteStartElement("configuration", this.rootNamespace);
				}
				else
				{
					xmlTextWriter.WriteStartElement("configuration");
				}
				if (this.rootGroup.HasConfigContent(this))
				{
					this.rootGroup.WriteConfig(this, xmlTextWriter, mode);
				}
				foreach (object obj in this.Locations)
				{
					ConfigurationLocation configurationLocation = (ConfigurationLocation)obj;
					if (configurationLocation.OpenedConfiguration == null)
					{
						xmlTextWriter.WriteRaw("\n");
						xmlTextWriter.WriteRaw(configurationLocation.XmlContent);
					}
					else
					{
						xmlTextWriter.WriteStartElement("location");
						xmlTextWriter.WriteAttributeString("path", configurationLocation.Path);
						if (!configurationLocation.AllowOverride)
						{
							xmlTextWriter.WriteAttributeString("allowOverride", "false");
						}
						configurationLocation.OpenedConfiguration.SaveData(xmlTextWriter, mode, forceUpdateAll);
						xmlTextWriter.WriteEndElement();
					}
				}
				this.SaveData(xmlTextWriter, mode, forceUpdateAll);
				xmlTextWriter.WriteEndElement();
				this.ResetModified();
			}
			finally
			{
				xmlTextWriter.Flush();
				xmlTextWriter.Close();
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002B28 File Offset: 0x00000D28
		private void SaveData(XmlTextWriter tw, ConfigurationSaveMode mode, bool forceUpdateAll)
		{
			this.rootGroup.WriteRootData(tw, this, mode);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002B38 File Offset: 0x00000D38
		private bool HasValues(ConfigurationSaveMode mode)
		{
			foreach (object obj in this.Locations)
			{
				ConfigurationLocation configurationLocation = (ConfigurationLocation)obj;
				if (configurationLocation.OpenedConfiguration != null && configurationLocation.OpenedConfiguration.HasValues(mode))
				{
					return true;
				}
			}
			return this.rootGroup.HasValues(this, mode);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002BB4 File Offset: 0x00000DB4
		private void ResetModified()
		{
			foreach (object obj in this.Locations)
			{
				ConfigurationLocation configurationLocation = (ConfigurationLocation)obj;
				if (configurationLocation.OpenedConfiguration != null)
				{
					configurationLocation.OpenedConfiguration.ResetModified();
				}
			}
			this.rootGroup.ResetModified(this);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002C28 File Offset: 0x00000E28
		private bool Load()
		{
			if (string.IsNullOrEmpty(this.streamName))
			{
				return true;
			}
			Stream stream = null;
			try
			{
				stream = this.system.Host.OpenStreamForRead(this.streamName);
				if (stream == null)
				{
					return false;
				}
			}
			catch
			{
				return false;
			}
			using (XmlTextReader xmlTextReader = new ConfigXmlTextReader(stream, this.streamName))
			{
				this.ReadConfigFile(xmlTextReader, this.streamName);
			}
			this.ResetModified();
			return true;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002CB8 File Offset: 0x00000EB8
		private void ReadConfigFile(XmlReader reader, string fileName)
		{
			reader.MoveToContent();
			if (reader.NodeType != XmlNodeType.Element || reader.Name != "configuration")
			{
				this.ThrowException("Configuration file does not have a valid root element", reader);
			}
			if (reader.HasAttributes)
			{
				while (reader.MoveToNextAttribute())
				{
					if (reader.LocalName == "xmlns")
					{
						this.rootNamespace = reader.Value;
					}
					else
					{
						this.ThrowException(string.Format("Unrecognized attribute '{0}' in root element", reader.LocalName), reader);
					}
				}
			}
			reader.MoveToElement();
			if (reader.IsEmptyElement)
			{
				reader.Skip();
				return;
			}
			reader.ReadStartElement();
			reader.MoveToContent();
			if (reader.LocalName == "configSections")
			{
				if (reader.HasAttributes)
				{
					this.ThrowException("Unrecognized attribute in <configSections>.", reader);
				}
				this.rootGroup.ReadConfig(this, fileName, reader);
			}
			this.rootGroup.ReadRootData(reader, this, true);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002DA1 File Offset: 0x00000FA1
		internal void ReadData(XmlReader reader, bool allowOverride)
		{
			this.rootGroup.ReadData(this, reader, allowOverride);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002DB4 File Offset: 0x00000FB4
		private void ThrowException(string text, XmlReader reader)
		{
			IXmlLineInfo xmlLineInfo = reader as IXmlLineInfo;
			throw new ConfigurationErrorsException(text, this.streamName, (xmlLineInfo != null) ? xmlLineInfo.LineNumber : 0);
		}

		// Token: 0x0400000B RID: 11
		private Configuration parent;

		// Token: 0x0400000C RID: 12
		private Hashtable elementData = new Hashtable();

		// Token: 0x0400000D RID: 13
		private string streamName;

		// Token: 0x0400000E RID: 14
		private ConfigurationSectionGroup rootSectionGroup;

		// Token: 0x0400000F RID: 15
		private ConfigurationLocationCollection locations;

		// Token: 0x04000010 RID: 16
		private SectionGroupInfo rootGroup;

		// Token: 0x04000011 RID: 17
		private IConfigSystem system;

		// Token: 0x04000012 RID: 18
		private bool hasFile;

		// Token: 0x04000013 RID: 19
		private string rootNamespace;

		// Token: 0x04000014 RID: 20
		private string configPath;

		// Token: 0x04000015 RID: 21
		private string locationConfigPath;

		// Token: 0x04000016 RID: 22
		private string locationSubPath;

		// Token: 0x04000017 RID: 23
		[CompilerGenerated]
		private static ConfigurationSaveEventHandler SaveStart;

		// Token: 0x04000018 RID: 24
		[CompilerGenerated]
		private static ConfigurationSaveEventHandler SaveEnd;
	}
}
