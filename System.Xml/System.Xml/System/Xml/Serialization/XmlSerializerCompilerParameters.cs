using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Xml.Serialization.Configuration;

namespace System.Xml.Serialization
{
	// Token: 0x020000FC RID: 252
	internal sealed class XmlSerializerCompilerParameters
	{
		// Token: 0x06000D6C RID: 3436 RVA: 0x0003C659 File Offset: 0x0003A859
		private XmlSerializerCompilerParameters(CompilerParameters parameters, bool needTempDirAccess)
		{
			this.needTempDirAccess = needTempDirAccess;
			this.parameters = parameters;
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x0003C66F File Offset: 0x0003A86F
		internal bool IsNeedTempDirAccess
		{
			get
			{
				return this.needTempDirAccess;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x0003C677 File Offset: 0x0003A877
		internal CompilerParameters CodeDomParameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0003C680 File Offset: 0x0003A880
		internal static XmlSerializerCompilerParameters Create(string location)
		{
			CompilerParameters compilerParameters = new CompilerParameters();
			compilerParameters.GenerateInMemory = true;
			if (string.IsNullOrEmpty(location))
			{
				XmlSerializerSection xmlSerializerSection = ConfigurationManager.GetSection(ConfigurationStrings.XmlSerializerSectionPath) as XmlSerializerSection;
				location = ((xmlSerializerSection == null) ? location : xmlSerializerSection.TempFilesLocation);
				if (!string.IsNullOrEmpty(location))
				{
					location = location.Trim();
				}
			}
			compilerParameters.TempFiles = new TempFileCollection(location);
			return new XmlSerializerCompilerParameters(compilerParameters, string.IsNullOrEmpty(location));
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0003C6E6 File Offset: 0x0003A8E6
		internal static XmlSerializerCompilerParameters Create(CompilerParameters parameters, bool needTempDirAccess)
		{
			return new XmlSerializerCompilerParameters(parameters, needTempDirAccess);
		}

		// Token: 0x040005B5 RID: 1461
		private bool needTempDirAccess;

		// Token: 0x040005B6 RID: 1462
		private CompilerParameters parameters;
	}
}
