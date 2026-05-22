using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x0200013C RID: 316
	internal class CustomizableFileSettingsProvider : SettingsProvider, IApplicationSettingsProvider
	{
		// Token: 0x06000632 RID: 1586 RVA: 0x0001F489 File Offset: 0x0001D689
		public override void Initialize(string name, NameValueCollection config)
		{
			base.Initialize(name, config);
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0001F493 File Offset: 0x0001D693
		internal static string UserRoamingFullPath
		{
			get
			{
				return Path.Combine(CustomizableFileSettingsProvider.userRoamingPath, CustomizableFileSettingsProvider.userRoamingName);
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0001F4A4 File Offset: 0x0001D6A4
		internal static string UserLocalFullPath
		{
			get
			{
				return Path.Combine(CustomizableFileSettingsProvider.userLocalPath, CustomizableFileSettingsProvider.userLocalName);
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0001F4B5 File Offset: 0x0001D6B5
		public static string PrevUserRoamingFullPath
		{
			get
			{
				return Path.Combine(CustomizableFileSettingsProvider.userRoamingPathPrevVersion, CustomizableFileSettingsProvider.userRoamingName);
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x0001F4C6 File Offset: 0x0001D6C6
		public static string PrevUserLocalFullPath
		{
			get
			{
				return Path.Combine(CustomizableFileSettingsProvider.userLocalPathPrevVersion, CustomizableFileSettingsProvider.userLocalName);
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0001F4D7 File Offset: 0x0001D6D7
		public static string UserRoamingPath
		{
			get
			{
				return CustomizableFileSettingsProvider.userRoamingPath;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0001F4DE File Offset: 0x0001D6DE
		public static string UserLocalPath
		{
			get
			{
				return CustomizableFileSettingsProvider.userLocalPath;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0001F4E5 File Offset: 0x0001D6E5
		public static string UserRoamingName
		{
			get
			{
				return CustomizableFileSettingsProvider.userRoamingName;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x0001F4EC File Offset: 0x0001D6EC
		public static string UserLocalName
		{
			get
			{
				return CustomizableFileSettingsProvider.userLocalName;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0001F4F3 File Offset: 0x0001D6F3
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x0001F4FC File Offset: 0x0001D6FC
		public static UserConfigLocationOption UserConfigSelector
		{
			get
			{
				return CustomizableFileSettingsProvider.userConfig;
			}
			set
			{
				CustomizableFileSettingsProvider.userConfig = value;
				if ((CustomizableFileSettingsProvider.userConfig & UserConfigLocationOption.Other) != (UserConfigLocationOption)0U)
				{
					CustomizableFileSettingsProvider.isVersionMajor = false;
					CustomizableFileSettingsProvider.isVersionMinor = false;
					CustomizableFileSettingsProvider.isVersionBuild = false;
					CustomizableFileSettingsProvider.isVersionRevision = false;
					CustomizableFileSettingsProvider.isCompany = false;
					return;
				}
				CustomizableFileSettingsProvider.isVersionRevision = (CustomizableFileSettingsProvider.userConfig & (UserConfigLocationOption)8U) > (UserConfigLocationOption)0U;
				CustomizableFileSettingsProvider.isVersionBuild = CustomizableFileSettingsProvider.isVersionRevision | ((CustomizableFileSettingsProvider.userConfig & (UserConfigLocationOption)4U) > (UserConfigLocationOption)0U);
				CustomizableFileSettingsProvider.isVersionMinor = CustomizableFileSettingsProvider.isVersionBuild | ((CustomizableFileSettingsProvider.userConfig & (UserConfigLocationOption)2U) > (UserConfigLocationOption)0U);
				CustomizableFileSettingsProvider.isVersionMajor = CustomizableFileSettingsProvider.IsVersionMinor | ((CustomizableFileSettingsProvider.userConfig & (UserConfigLocationOption)1U) > (UserConfigLocationOption)0U);
				CustomizableFileSettingsProvider.isCompany = (CustomizableFileSettingsProvider.userConfig & (UserConfigLocationOption)16U) > (UserConfigLocationOption)0U;
				CustomizableFileSettingsProvider.isProduct = (CustomizableFileSettingsProvider.userConfig & UserConfigLocationOption.Product) > (UserConfigLocationOption)0U;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0001F5A9 File Offset: 0x0001D7A9
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x0001F5B0 File Offset: 0x0001D7B0
		public static bool IsVersionMajor
		{
			get
			{
				return CustomizableFileSettingsProvider.isVersionMajor;
			}
			set
			{
				CustomizableFileSettingsProvider.isVersionMajor = value;
				CustomizableFileSettingsProvider.isVersionMinor = false;
				CustomizableFileSettingsProvider.isVersionBuild = false;
				CustomizableFileSettingsProvider.isVersionRevision = false;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0001F5CA File Offset: 0x0001D7CA
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x0001F5D1 File Offset: 0x0001D7D1
		public static bool IsVersionMinor
		{
			get
			{
				return CustomizableFileSettingsProvider.isVersionMinor;
			}
			set
			{
				CustomizableFileSettingsProvider.isVersionMinor = value;
				if (CustomizableFileSettingsProvider.isVersionMinor)
				{
					CustomizableFileSettingsProvider.isVersionMajor = true;
				}
				CustomizableFileSettingsProvider.isVersionBuild = false;
				CustomizableFileSettingsProvider.isVersionRevision = false;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x0001F5F2 File Offset: 0x0001D7F2
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x0001F5F9 File Offset: 0x0001D7F9
		public static bool IsVersionBuild
		{
			get
			{
				return CustomizableFileSettingsProvider.isVersionBuild;
			}
			set
			{
				CustomizableFileSettingsProvider.isVersionBuild = value;
				if (CustomizableFileSettingsProvider.isVersionBuild)
				{
					CustomizableFileSettingsProvider.isVersionMajor = true;
					CustomizableFileSettingsProvider.isVersionMinor = true;
				}
				CustomizableFileSettingsProvider.isVersionRevision = false;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0001F61A File Offset: 0x0001D81A
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x0001F621 File Offset: 0x0001D821
		public static bool IsVersionRevision
		{
			get
			{
				return CustomizableFileSettingsProvider.isVersionRevision;
			}
			set
			{
				CustomizableFileSettingsProvider.isVersionRevision = value;
				if (CustomizableFileSettingsProvider.isVersionRevision)
				{
					CustomizableFileSettingsProvider.isVersionMajor = true;
					CustomizableFileSettingsProvider.isVersionMinor = true;
					CustomizableFileSettingsProvider.isVersionBuild = true;
				}
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x0001F642 File Offset: 0x0001D842
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x0001F649 File Offset: 0x0001D849
		public static bool IsCompany
		{
			get
			{
				return CustomizableFileSettingsProvider.isCompany;
			}
			set
			{
				CustomizableFileSettingsProvider.isCompany = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0001F651 File Offset: 0x0001D851
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x0001F658 File Offset: 0x0001D858
		public static bool IsEvidence
		{
			get
			{
				return CustomizableFileSettingsProvider.isEvidence;
			}
			set
			{
				CustomizableFileSettingsProvider.isEvidence = value;
			}
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001F660 File Offset: 0x0001D860
		private static string GetCompanyName()
		{
			Assembly assembly = Assembly.GetEntryAssembly();
			if (assembly == null)
			{
				assembly = Assembly.GetCallingAssembly();
			}
			AssemblyCompanyAttribute[] array = (AssemblyCompanyAttribute[])assembly.GetCustomAttributes(typeof(AssemblyCompanyAttribute), true);
			if (array != null && array.Length != 0)
			{
				return array[0].Company;
			}
			MethodInfo entryPoint = assembly.EntryPoint;
			Type type = ((entryPoint != null) ? entryPoint.DeclaringType : null);
			if (!(type != null) || string.IsNullOrEmpty(type.Namespace))
			{
				return "Program";
			}
			int num = type.Namespace.IndexOf('.');
			if (num >= 0)
			{
				return type.Namespace.Substring(0, num);
			}
			return type.Namespace;
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001F708 File Offset: 0x0001D908
		private static string GetProductName()
		{
			Assembly assembly = Assembly.GetEntryAssembly();
			if (assembly == null)
			{
				assembly = Assembly.GetCallingAssembly();
			}
			byte[] publicKeyToken = assembly.GetName().GetPublicKeyToken();
			return string.Format("{0}_{1}_{2}", AppDomain.CurrentDomain.FriendlyName, (publicKeyToken != null && publicKeyToken.Length != 0) ? "StrongName" : "Url", CustomizableFileSettingsProvider.GetEvidenceHash());
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001F764 File Offset: 0x0001D964
		private static string GetEvidenceHash()
		{
			Assembly assembly = Assembly.GetEntryAssembly();
			if (assembly == null)
			{
				assembly = Assembly.GetCallingAssembly();
			}
			byte[] publicKeyToken = assembly.GetName().GetPublicKeyToken();
			byte[] array = SHA1.Create().ComputeHash((publicKeyToken != null && publicKeyToken.Length != 0) ? publicKeyToken : Encoding.UTF8.GetBytes(assembly.EscapedCodeBase));
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in array)
			{
				stringBuilder.AppendFormat("{0:x2}", b);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0001F7F0 File Offset: 0x0001D9F0
		private static string GetProductVersion()
		{
			Assembly assembly = Assembly.GetEntryAssembly();
			if (assembly == null)
			{
				assembly = Assembly.GetCallingAssembly();
			}
			if (assembly == null)
			{
				return string.Empty;
			}
			return assembly.GetName().Version.ToString();
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0001F834 File Offset: 0x0001DA34
		private static void CreateUserConfigPath()
		{
			if (CustomizableFileSettingsProvider.userDefine)
			{
				return;
			}
			if (CustomizableFileSettingsProvider.ProductName == "")
			{
				CustomizableFileSettingsProvider.ProductName = CustomizableFileSettingsProvider.GetProductName();
			}
			if (CustomizableFileSettingsProvider.CompanyName == "")
			{
				CustomizableFileSettingsProvider.CompanyName = CustomizableFileSettingsProvider.GetCompanyName();
			}
			if (CustomizableFileSettingsProvider.ForceVersion == "")
			{
				CustomizableFileSettingsProvider.ProductVersion = CustomizableFileSettingsProvider.GetProductVersion().Split('.', StringSplitOptions.None);
			}
			if (CustomizableFileSettingsProvider.userRoamingBasePath == "")
			{
				CustomizableFileSettingsProvider.userRoamingPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			}
			else
			{
				CustomizableFileSettingsProvider.userRoamingPath = CustomizableFileSettingsProvider.userRoamingBasePath;
			}
			if (CustomizableFileSettingsProvider.userLocalBasePath == "")
			{
				CustomizableFileSettingsProvider.userLocalPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
			}
			else
			{
				CustomizableFileSettingsProvider.userLocalPath = CustomizableFileSettingsProvider.userLocalBasePath;
			}
			if (CustomizableFileSettingsProvider.isCompany)
			{
				CustomizableFileSettingsProvider.userRoamingPath = Path.Combine(CustomizableFileSettingsProvider.userRoamingPath, CustomizableFileSettingsProvider.CompanyName);
				CustomizableFileSettingsProvider.userLocalPath = Path.Combine(CustomizableFileSettingsProvider.userLocalPath, CustomizableFileSettingsProvider.CompanyName);
			}
			if (CustomizableFileSettingsProvider.isProduct)
			{
				if (CustomizableFileSettingsProvider.isEvidence)
				{
					Assembly assembly = Assembly.GetEntryAssembly();
					if (assembly == null)
					{
						assembly = Assembly.GetCallingAssembly();
					}
					byte[] publicKeyToken = assembly.GetName().GetPublicKeyToken();
					CustomizableFileSettingsProvider.ProductName = string.Format("{0}_{1}_{2}", CustomizableFileSettingsProvider.ProductName, (publicKeyToken != null) ? "StrongName" : "Url", CustomizableFileSettingsProvider.GetEvidenceHash());
				}
				CustomizableFileSettingsProvider.userRoamingPath = Path.Combine(CustomizableFileSettingsProvider.userRoamingPath, CustomizableFileSettingsProvider.ProductName);
				CustomizableFileSettingsProvider.userLocalPath = Path.Combine(CustomizableFileSettingsProvider.userLocalPath, CustomizableFileSettingsProvider.ProductName);
			}
			string text;
			if (CustomizableFileSettingsProvider.ForceVersion == "")
			{
				if (CustomizableFileSettingsProvider.isVersionRevision)
				{
					text = string.Format("{0}.{1}.{2}.{3}", new object[]
					{
						CustomizableFileSettingsProvider.ProductVersion[0],
						CustomizableFileSettingsProvider.ProductVersion[1],
						CustomizableFileSettingsProvider.ProductVersion[2],
						CustomizableFileSettingsProvider.ProductVersion[3]
					});
				}
				else if (CustomizableFileSettingsProvider.isVersionBuild)
				{
					text = string.Format("{0}.{1}.{2}", CustomizableFileSettingsProvider.ProductVersion[0], CustomizableFileSettingsProvider.ProductVersion[1], CustomizableFileSettingsProvider.ProductVersion[2]);
				}
				else if (CustomizableFileSettingsProvider.isVersionMinor)
				{
					text = string.Format("{0}.{1}", CustomizableFileSettingsProvider.ProductVersion[0], CustomizableFileSettingsProvider.ProductVersion[1]);
				}
				else if (CustomizableFileSettingsProvider.isVersionMajor)
				{
					text = CustomizableFileSettingsProvider.ProductVersion[0];
				}
				else
				{
					text = "";
				}
			}
			else
			{
				text = CustomizableFileSettingsProvider.ForceVersion;
			}
			string text2 = CustomizableFileSettingsProvider.PrevVersionPath(CustomizableFileSettingsProvider.userRoamingPath, text);
			string text3 = CustomizableFileSettingsProvider.PrevVersionPath(CustomizableFileSettingsProvider.userLocalPath, text);
			CustomizableFileSettingsProvider.userRoamingPath = Path.Combine(CustomizableFileSettingsProvider.userRoamingPath, text);
			CustomizableFileSettingsProvider.userLocalPath = Path.Combine(CustomizableFileSettingsProvider.userLocalPath, text);
			if (text2 != "")
			{
				CustomizableFileSettingsProvider.userRoamingPathPrevVersion = Path.Combine(CustomizableFileSettingsProvider.userRoamingPath, text2);
			}
			if (text3 != "")
			{
				CustomizableFileSettingsProvider.userLocalPathPrevVersion = Path.Combine(CustomizableFileSettingsProvider.userLocalPath, text3);
			}
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0001FAD8 File Offset: 0x0001DCD8
		private static string PrevVersionPath(string dirName, string currentVersion)
		{
			string text = "";
			if (!Directory.Exists(dirName))
			{
				return text;
			}
			foreach (DirectoryInfo directoryInfo in new DirectoryInfo(dirName).GetDirectories())
			{
				if (string.Compare(currentVersion, directoryInfo.Name, StringComparison.Ordinal) > 0 && string.Compare(text, directoryInfo.Name, StringComparison.Ordinal) < 0)
				{
					text = directoryInfo.Name;
				}
			}
			return text;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0001FB3B File Offset: 0x0001DD3B
		public static bool SetUserRoamingPath(string configPath)
		{
			if (CustomizableFileSettingsProvider.CheckPath(configPath))
			{
				CustomizableFileSettingsProvider.userRoamingBasePath = configPath;
				return true;
			}
			return false;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001FB4E File Offset: 0x0001DD4E
		public static bool SetUserLocalPath(string configPath)
		{
			if (CustomizableFileSettingsProvider.CheckPath(configPath))
			{
				CustomizableFileSettingsProvider.userLocalBasePath = configPath;
				return true;
			}
			return false;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0001FB61 File Offset: 0x0001DD61
		private static bool CheckFileName(string configFile)
		{
			return configFile.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0001FB71 File Offset: 0x0001DD71
		public static bool SetUserRoamingFileName(string configFile)
		{
			if (CustomizableFileSettingsProvider.CheckFileName(configFile))
			{
				CustomizableFileSettingsProvider.userRoamingName = configFile;
				return true;
			}
			return false;
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0001FB84 File Offset: 0x0001DD84
		public static bool SetUserLocalFileName(string configFile)
		{
			if (CustomizableFileSettingsProvider.CheckFileName(configFile))
			{
				CustomizableFileSettingsProvider.userLocalName = configFile;
				return true;
			}
			return false;
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0001FB97 File Offset: 0x0001DD97
		public static bool SetCompanyName(string companyName)
		{
			if (CustomizableFileSettingsProvider.CheckFileName(companyName))
			{
				CustomizableFileSettingsProvider.CompanyName = companyName;
				return true;
			}
			return false;
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0001FBAA File Offset: 0x0001DDAA
		public static bool SetProductName(string productName)
		{
			if (CustomizableFileSettingsProvider.CheckFileName(productName))
			{
				CustomizableFileSettingsProvider.ProductName = productName;
				return true;
			}
			return false;
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0001FBBD File Offset: 0x0001DDBD
		public static bool SetVersion(int major)
		{
			CustomizableFileSettingsProvider.ForceVersion = string.Format("{0}", major);
			return true;
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0001FBD5 File Offset: 0x0001DDD5
		public static bool SetVersion(int major, int minor)
		{
			CustomizableFileSettingsProvider.ForceVersion = string.Format("{0}.{1}", major, minor);
			return true;
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0001FBF3 File Offset: 0x0001DDF3
		public static bool SetVersion(int major, int minor, int build)
		{
			CustomizableFileSettingsProvider.ForceVersion = string.Format("{0}.{1}.{2}", major, minor, build);
			return true;
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x0001FC17 File Offset: 0x0001DE17
		public static bool SetVersion(int major, int minor, int build, int revision)
		{
			CustomizableFileSettingsProvider.ForceVersion = string.Format("{0}.{1}.{2}.{3}", new object[] { major, minor, build, revision });
			return true;
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0001FC53 File Offset: 0x0001DE53
		public static bool SetVersion(string forceVersion)
		{
			if (CustomizableFileSettingsProvider.CheckFileName(forceVersion))
			{
				CustomizableFileSettingsProvider.ForceVersion = forceVersion;
				return true;
			}
			return false;
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0001FC68 File Offset: 0x0001DE68
		private static bool CheckPath(string configPath)
		{
			char[] invalidPathChars = Path.GetInvalidPathChars();
			if (configPath.IndexOfAny(invalidPathChars) >= 0)
			{
				return false;
			}
			string text = configPath;
			string fileName;
			while ((fileName = Path.GetFileName(text)) != "")
			{
				if (!CustomizableFileSettingsProvider.CheckFileName(fileName))
				{
					return false;
				}
				text = Path.GetDirectoryName(text);
			}
			return true;
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x0001FCB1 File Offset: 0x0001DEB1
		public override string Name
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0001FCB9 File Offset: 0x0001DEB9
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x0001FCC1 File Offset: 0x0001DEC1
		public override string ApplicationName
		{
			get
			{
				return this.app_name;
			}
			set
			{
				this.app_name = value;
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0001FCCC File Offset: 0x0001DECC
		private string StripXmlHeader(string serializedValue)
		{
			if (serializedValue == null)
			{
				return string.Empty;
			}
			XmlElement xmlElement = new XmlDocument().CreateElement("value");
			xmlElement.InnerXml = serializedValue;
			foreach (object obj in xmlElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.XmlDeclaration)
				{
					xmlElement.RemoveChild(xmlNode);
					break;
				}
			}
			return xmlElement.InnerXml;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0001FD58 File Offset: 0x0001DF58
		private void SaveProperties(ExeConfigurationFileMap exeMap, SettingsPropertyValueCollection collection, ConfigurationUserLevel level, SettingsContext context, bool checkUserLevel)
		{
			Configuration configuration = ConfigurationManager.OpenMappedExeConfiguration(exeMap, level);
			UserSettingsGroup userSettingsGroup = configuration.GetSectionGroup("userSettings") as UserSettingsGroup;
			bool flag = level == ConfigurationUserLevel.PerUserRoaming;
			if (userSettingsGroup == null)
			{
				userSettingsGroup = new UserSettingsGroup();
				configuration.SectionGroups.Add("userSettings", userSettingsGroup);
			}
			ApplicationSettingsBase currentSettings = context.CurrentSettings;
			string text = this.NormalizeInvalidXmlChars(((currentSettings != null) ? currentSettings.GetType() : typeof(ApplicationSettingsBase)).FullName);
			ClientSettingsSection clientSettingsSection = userSettingsGroup.Sections.Get(text) as ClientSettingsSection;
			if (clientSettingsSection == null)
			{
				clientSettingsSection = new ClientSettingsSection();
				userSettingsGroup.Sections.Add(text, clientSettingsSection);
			}
			bool flag2 = false;
			if (clientSettingsSection == null)
			{
				return;
			}
			foreach (object obj in collection)
			{
				SettingsPropertyValue settingsPropertyValue = (SettingsPropertyValue)obj;
				if ((!checkUserLevel || settingsPropertyValue.Property.Attributes.Contains(typeof(SettingsManageabilityAttribute)) == flag) && !settingsPropertyValue.Property.Attributes.Contains(typeof(ApplicationScopedSettingAttribute)))
				{
					flag2 = true;
					SettingElement settingElement = clientSettingsSection.Settings.Get(settingsPropertyValue.Name);
					if (settingElement == null)
					{
						settingElement = new SettingElement(settingsPropertyValue.Name, settingsPropertyValue.Property.SerializeAs);
						clientSettingsSection.Settings.Add(settingElement);
					}
					if (settingElement.Value.ValueXml == null)
					{
						settingElement.Value.ValueXml = new XmlDocument().CreateElement("value");
					}
					switch (settingsPropertyValue.Property.SerializeAs)
					{
					case SettingsSerializeAs.String:
						settingElement.Value.ValueXml.InnerText = settingsPropertyValue.SerializedValue as string;
						break;
					case SettingsSerializeAs.Xml:
						settingElement.Value.ValueXml.InnerXml = this.StripXmlHeader(settingsPropertyValue.SerializedValue as string);
						break;
					case SettingsSerializeAs.Binary:
						settingElement.Value.ValueXml.InnerText = ((settingsPropertyValue.SerializedValue != null) ? Convert.ToBase64String(settingsPropertyValue.SerializedValue as byte[]) : string.Empty);
						break;
					default:
						throw new NotImplementedException();
					}
				}
			}
			if (flag2)
			{
				configuration.Save(ConfigurationSaveMode.Minimal, true);
			}
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0001FFBC File Offset: 0x0001E1BC
		private string NormalizeInvalidXmlChars(string str)
		{
			char[] array = new char[] { '+' };
			if (str == null || str.IndexOfAny(array) == -1)
			{
				return str;
			}
			str = str.Replace("+", "_x002B_");
			return str;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0001FFF8 File Offset: 0x0001E1F8
		private void LoadPropertyValue(SettingsPropertyCollection collection, SettingElement element, bool allowOverwrite)
		{
			SettingsProperty settingsProperty = collection[element.Name];
			if (settingsProperty == null)
			{
				settingsProperty = new SettingsProperty(element.Name);
				collection.Add(settingsProperty);
			}
			SettingsPropertyValue settingsPropertyValue = new SettingsPropertyValue(settingsProperty);
			settingsPropertyValue.IsDirty = false;
			if (element.Value.ValueXml != null)
			{
				switch (settingsPropertyValue.Property.SerializeAs)
				{
				case SettingsSerializeAs.String:
					settingsPropertyValue.SerializedValue = element.Value.ValueXml.InnerText.Trim();
					break;
				case SettingsSerializeAs.Xml:
					settingsPropertyValue.SerializedValue = element.Value.ValueXml.InnerXml;
					break;
				case SettingsSerializeAs.Binary:
					settingsPropertyValue.SerializedValue = Convert.FromBase64String(element.Value.ValueXml.InnerText);
					break;
				}
			}
			else
			{
				settingsPropertyValue.SerializedValue = settingsProperty.DefaultValue;
			}
			try
			{
				if (allowOverwrite)
				{
					this.values.Remove(element.Name);
				}
				this.values.Add(settingsPropertyValue);
			}
			catch (ArgumentException ex)
			{
				throw new ConfigurationErrorsException(string.Format(CultureInfo.InvariantCulture, "Failed to load value for '{0}'.", element.Name), ex);
			}
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00020114 File Offset: 0x0001E314
		private void LoadProperties(ExeConfigurationFileMap exeMap, SettingsPropertyCollection collection, ConfigurationUserLevel level, string sectionGroupName, bool allowOverwrite, string groupName)
		{
			ConfigurationSectionGroup sectionGroup = ConfigurationManager.OpenMappedExeConfiguration(exeMap, level).GetSectionGroup(sectionGroupName);
			if (sectionGroup != null)
			{
				foreach (object obj in sectionGroup.Sections)
				{
					ConfigurationSection configurationSection = (ConfigurationSection)obj;
					if (!(configurationSection.SectionInformation.Name != groupName))
					{
						ClientSettingsSection clientSettingsSection = configurationSection as ClientSettingsSection;
						if (clientSettingsSection != null)
						{
							using (IEnumerator enumerator2 = clientSettingsSection.Settings.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									object obj2 = enumerator2.Current;
									SettingElement settingElement = (SettingElement)obj2;
									this.LoadPropertyValue(collection, settingElement, allowOverwrite);
								}
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x000201F0 File Offset: 0x0001E3F0
		public override void SetPropertyValues(SettingsContext context, SettingsPropertyValueCollection collection)
		{
			this.CreateExeMap();
			if (CustomizableFileSettingsProvider.UserLocalFullPath == CustomizableFileSettingsProvider.UserRoamingFullPath)
			{
				this.SaveProperties(this.exeMapCurrent, collection, ConfigurationUserLevel.PerUserRoaming, context, false);
				return;
			}
			this.SaveProperties(this.exeMapCurrent, collection, ConfigurationUserLevel.PerUserRoaming, context, true);
			this.SaveProperties(this.exeMapCurrent, collection, ConfigurationUserLevel.PerUserRoamingAndLocal, context, true);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00020248 File Offset: 0x0001E448
		public override SettingsPropertyValueCollection GetPropertyValues(SettingsContext context, SettingsPropertyCollection collection)
		{
			this.CreateExeMap();
			this.values = new SettingsPropertyValueCollection();
			string text = context["GroupName"] as string;
			text = this.NormalizeInvalidXmlChars(text);
			this.LoadProperties(this.exeMapCurrent, collection, ConfigurationUserLevel.None, "applicationSettings", false, text);
			this.LoadProperties(this.exeMapCurrent, collection, ConfigurationUserLevel.None, "userSettings", false, text);
			this.LoadProperties(this.exeMapCurrent, collection, ConfigurationUserLevel.PerUserRoaming, "userSettings", true, text);
			this.LoadProperties(this.exeMapCurrent, collection, ConfigurationUserLevel.PerUserRoamingAndLocal, "userSettings", true, text);
			foreach (object obj in collection)
			{
				SettingsProperty settingsProperty = (SettingsProperty)obj;
				if (this.values[settingsProperty.Name] == null)
				{
					this.values.Add(new SettingsPropertyValue(settingsProperty));
				}
			}
			return this.values;
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00020340 File Offset: 0x0001E540
		private void CreateExeMap()
		{
			if (this.exeMapCurrent == null)
			{
				CustomizableFileSettingsProvider.CreateUserConfigPath();
				this.exeMapCurrent = new ExeConfigurationFileMap();
				Assembly assembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
				this.exeMapCurrent.ExeConfigFilename = assembly.Location + ".config";
				this.exeMapCurrent.LocalUserConfigFilename = CustomizableFileSettingsProvider.UserLocalFullPath;
				this.exeMapCurrent.RoamingUserConfigFilename = CustomizableFileSettingsProvider.UserRoamingFullPath;
				if (CustomizableFileSettingsProvider.webConfigurationFileMapType != null && typeof(ConfigurationFileMap).IsAssignableFrom(CustomizableFileSettingsProvider.webConfigurationFileMapType))
				{
					try
					{
						ConfigurationFileMap configurationFileMap = Activator.CreateInstance(CustomizableFileSettingsProvider.webConfigurationFileMapType) as ConfigurationFileMap;
						if (configurationFileMap != null)
						{
							string machineConfigFilename = configurationFileMap.MachineConfigFilename;
							if (!string.IsNullOrEmpty(machineConfigFilename))
							{
								this.exeMapCurrent.ExeConfigFilename = machineConfigFilename;
							}
						}
					}
					catch
					{
					}
				}
				if (CustomizableFileSettingsProvider.PrevUserLocalFullPath != "" && CustomizableFileSettingsProvider.PrevUserRoamingFullPath != "")
				{
					this.exeMapPrev = new ExeConfigurationFileMap();
					this.exeMapPrev.ExeConfigFilename = assembly.Location + ".config";
					this.exeMapPrev.LocalUserConfigFilename = CustomizableFileSettingsProvider.PrevUserLocalFullPath;
					this.exeMapPrev.RoamingUserConfigFilename = CustomizableFileSettingsProvider.PrevUserRoamingFullPath;
				}
			}
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00002882 File Offset: 0x00000A82
		public SettingsPropertyValue GetPreviousVersion(SettingsContext context, SettingsProperty property)
		{
			return null;
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00020480 File Offset: 0x0001E680
		public void Reset(SettingsContext context)
		{
			if (this.values == null)
			{
				SettingsPropertyCollection settingsPropertyCollection = new SettingsPropertyCollection();
				this.GetPropertyValues(context, settingsPropertyCollection);
			}
			if (this.values != null)
			{
				foreach (object obj in this.values)
				{
					SettingsPropertyValue settingsPropertyValue = (SettingsPropertyValue)obj;
					this.values[settingsPropertyValue.Name].PropertyValue = settingsPropertyValue.Reset();
				}
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x0000306C File Offset: 0x0000126C
		public void Upgrade(SettingsContext context, SettingsPropertyCollection properties)
		{
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00020510 File Offset: 0x0001E710
		public static void setCreate()
		{
			CustomizableFileSettingsProvider.CreateUserConfigPath();
		}

		// Token: 0x04000572 RID: 1394
		private static Type webConfigurationFileMapType;

		// Token: 0x04000573 RID: 1395
		private static string userRoamingPath = "";

		// Token: 0x04000574 RID: 1396
		private static string userLocalPath = "";

		// Token: 0x04000575 RID: 1397
		private static string userRoamingPathPrevVersion = "";

		// Token: 0x04000576 RID: 1398
		private static string userLocalPathPrevVersion = "";

		// Token: 0x04000577 RID: 1399
		private static string userRoamingName = "user.config";

		// Token: 0x04000578 RID: 1400
		private static string userLocalName = "user.config";

		// Token: 0x04000579 RID: 1401
		private static string userRoamingBasePath = "";

		// Token: 0x0400057A RID: 1402
		private static string userLocalBasePath = "";

		// Token: 0x0400057B RID: 1403
		private static string CompanyName = "";

		// Token: 0x0400057C RID: 1404
		private static string ProductName = "";

		// Token: 0x0400057D RID: 1405
		private static string ForceVersion = "";

		// Token: 0x0400057E RID: 1406
		private static string[] ProductVersion;

		// Token: 0x0400057F RID: 1407
		private static bool isVersionMajor = false;

		// Token: 0x04000580 RID: 1408
		private static bool isVersionMinor = false;

		// Token: 0x04000581 RID: 1409
		private static bool isVersionBuild = false;

		// Token: 0x04000582 RID: 1410
		private static bool isVersionRevision = false;

		// Token: 0x04000583 RID: 1411
		private static bool isCompany = true;

		// Token: 0x04000584 RID: 1412
		private static bool isProduct = true;

		// Token: 0x04000585 RID: 1413
		private static bool isEvidence = false;

		// Token: 0x04000586 RID: 1414
		private static bool userDefine = false;

		// Token: 0x04000587 RID: 1415
		private static UserConfigLocationOption userConfig = UserConfigLocationOption.Company_Product;

		// Token: 0x04000588 RID: 1416
		private string app_name = string.Empty;

		// Token: 0x04000589 RID: 1417
		private ExeConfigurationFileMap exeMapCurrent;

		// Token: 0x0400058A RID: 1418
		private ExeConfigurationFileMap exeMapPrev;

		// Token: 0x0400058B RID: 1419
		private SettingsPropertyValueCollection values;
	}
}
