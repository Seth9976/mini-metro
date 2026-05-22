using System;
using System.Globalization;

namespace System.Xml.Serialization.Configuration
{
	// Token: 0x0200019A RID: 410
	internal static class ConfigurationStrings
	{
		// Token: 0x06001629 RID: 5673 RVA: 0x00080ED1 File Offset: 0x0007F0D1
		private static string GetSectionPath(string sectionName)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}/{1}", "system.xml.serialization", sectionName);
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x0600162A RID: 5674 RVA: 0x00080EE8 File Offset: 0x0007F0E8
		internal static string SchemaImporterExtensionsSectionPath
		{
			get
			{
				return ConfigurationStrings.GetSectionPath("schemaImporterExtensions");
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x0600162B RID: 5675 RVA: 0x00080EF4 File Offset: 0x0007F0F4
		internal static string DateTimeSerializationSectionPath
		{
			get
			{
				return ConfigurationStrings.GetSectionPath("dateTimeSerialization");
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x0600162C RID: 5676 RVA: 0x00080F00 File Offset: 0x0007F100
		internal static string XmlSerializerSectionPath
		{
			get
			{
				return ConfigurationStrings.GetSectionPath("xmlSerializer");
			}
		}

		// Token: 0x0400085F RID: 2143
		internal const string Name = "name";

		// Token: 0x04000860 RID: 2144
		internal const string SchemaImporterExtensionsSectionName = "schemaImporterExtensions";

		// Token: 0x04000861 RID: 2145
		internal const string DateTimeSerializationSectionName = "dateTimeSerialization";

		// Token: 0x04000862 RID: 2146
		internal const string XmlSerializerSectionName = "xmlSerializer";

		// Token: 0x04000863 RID: 2147
		internal const string SectionGroupName = "system.xml.serialization";

		// Token: 0x04000864 RID: 2148
		internal const string SqlTypesSchemaImporterChar = "SqlTypesSchemaImporterChar";

		// Token: 0x04000865 RID: 2149
		internal const string SqlTypesSchemaImporterNChar = "SqlTypesSchemaImporterNChar";

		// Token: 0x04000866 RID: 2150
		internal const string SqlTypesSchemaImporterVarChar = "SqlTypesSchemaImporterVarChar";

		// Token: 0x04000867 RID: 2151
		internal const string SqlTypesSchemaImporterNVarChar = "SqlTypesSchemaImporterNVarChar";

		// Token: 0x04000868 RID: 2152
		internal const string SqlTypesSchemaImporterText = "SqlTypesSchemaImporterText";

		// Token: 0x04000869 RID: 2153
		internal const string SqlTypesSchemaImporterNText = "SqlTypesSchemaImporterNText";

		// Token: 0x0400086A RID: 2154
		internal const string SqlTypesSchemaImporterVarBinary = "SqlTypesSchemaImporterVarBinary";

		// Token: 0x0400086B RID: 2155
		internal const string SqlTypesSchemaImporterBinary = "SqlTypesSchemaImporterBinary";

		// Token: 0x0400086C RID: 2156
		internal const string SqlTypesSchemaImporterImage = "SqlTypesSchemaImporterImage";

		// Token: 0x0400086D RID: 2157
		internal const string SqlTypesSchemaImporterDecimal = "SqlTypesSchemaImporterDecimal";

		// Token: 0x0400086E RID: 2158
		internal const string SqlTypesSchemaImporterNumeric = "SqlTypesSchemaImporterNumeric";

		// Token: 0x0400086F RID: 2159
		internal const string SqlTypesSchemaImporterBigInt = "SqlTypesSchemaImporterBigInt";

		// Token: 0x04000870 RID: 2160
		internal const string SqlTypesSchemaImporterInt = "SqlTypesSchemaImporterInt";

		// Token: 0x04000871 RID: 2161
		internal const string SqlTypesSchemaImporterSmallInt = "SqlTypesSchemaImporterSmallInt";

		// Token: 0x04000872 RID: 2162
		internal const string SqlTypesSchemaImporterTinyInt = "SqlTypesSchemaImporterTinyInt";

		// Token: 0x04000873 RID: 2163
		internal const string SqlTypesSchemaImporterBit = "SqlTypesSchemaImporterBit";

		// Token: 0x04000874 RID: 2164
		internal const string SqlTypesSchemaImporterFloat = "SqlTypesSchemaImporterFloat";

		// Token: 0x04000875 RID: 2165
		internal const string SqlTypesSchemaImporterReal = "SqlTypesSchemaImporterReal";

		// Token: 0x04000876 RID: 2166
		internal const string SqlTypesSchemaImporterDateTime = "SqlTypesSchemaImporterDateTime";

		// Token: 0x04000877 RID: 2167
		internal const string SqlTypesSchemaImporterSmallDateTime = "SqlTypesSchemaImporterSmallDateTime";

		// Token: 0x04000878 RID: 2168
		internal const string SqlTypesSchemaImporterMoney = "SqlTypesSchemaImporterMoney";

		// Token: 0x04000879 RID: 2169
		internal const string SqlTypesSchemaImporterSmallMoney = "SqlTypesSchemaImporterSmallMoney";

		// Token: 0x0400087A RID: 2170
		internal const string SqlTypesSchemaImporterUniqueIdentifier = "SqlTypesSchemaImporterUniqueIdentifier";

		// Token: 0x0400087B RID: 2171
		internal const string Type = "type";

		// Token: 0x0400087C RID: 2172
		internal const string Mode = "mode";

		// Token: 0x0400087D RID: 2173
		internal const string CheckDeserializeAdvances = "checkDeserializeAdvances";

		// Token: 0x0400087E RID: 2174
		internal const string TempFilesLocation = "tempFilesLocation";

		// Token: 0x0400087F RID: 2175
		internal const string UseLegacySerializerGeneration = "useLegacySerializerGeneration";
	}
}
