using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;

namespace System.ComponentModel.Design
{
	// Token: 0x0200035F RID: 863
	internal class RuntimeLicenseContext : LicenseContext
	{
		// Token: 0x0600161F RID: 5663 RVA: 0x0005BAF4 File Offset: 0x00059CF4
		private string GetLocalPath(string fileName)
		{
			Uri uri = new Uri(fileName);
			return uri.LocalPath + uri.Fragment;
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x0005BB1C File Offset: 0x00059D1C
		public override string GetSavedLicenseKey(Type type, Assembly resourceAssembly)
		{
			if (this.savedLicenseKeys == null || this.savedLicenseKeys[type.AssemblyQualifiedName] == null)
			{
				if (this.savedLicenseKeys == null)
				{
					this.savedLicenseKeys = new Hashtable();
				}
				if (resourceAssembly == null)
				{
					resourceAssembly = Assembly.GetEntryAssembly();
				}
				if (resourceAssembly == null)
				{
					foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
					{
						if (!assembly.IsDynamic)
						{
							string text = this.GetLocalPath(assembly.EscapedCodeBase);
							text = new FileInfo(text).Name;
							Stream stream = assembly.GetManifestResourceStream(text + ".licenses");
							if (stream == null)
							{
								stream = this.CaseInsensitiveManifestResourceStreamLookup(assembly, text + ".licenses");
							}
							if (stream != null)
							{
								DesigntimeLicenseContextSerializer.Deserialize(stream, text.ToUpper(CultureInfo.InvariantCulture), this);
								break;
							}
						}
					}
				}
				else if (!resourceAssembly.IsDynamic)
				{
					string text2 = this.GetLocalPath(resourceAssembly.EscapedCodeBase);
					text2 = Path.GetFileName(text2);
					string text3 = text2 + ".licenses";
					Stream stream2 = resourceAssembly.GetManifestResourceStream(text3);
					if (stream2 == null)
					{
						string text4 = null;
						CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
						string name = resourceAssembly.GetName().Name;
						foreach (string text5 in resourceAssembly.GetManifestResourceNames())
						{
							if (compareInfo.Compare(text5, text3, CompareOptions.IgnoreCase) == 0 || compareInfo.Compare(text5, name + ".exe.licenses", CompareOptions.IgnoreCase) == 0 || compareInfo.Compare(text5, name + ".dll.licenses", CompareOptions.IgnoreCase) == 0)
							{
								text4 = text5;
								break;
							}
						}
						if (text4 != null)
						{
							stream2 = resourceAssembly.GetManifestResourceStream(text4);
						}
					}
					if (stream2 != null)
					{
						DesigntimeLicenseContextSerializer.Deserialize(stream2, text2.ToUpper(CultureInfo.InvariantCulture), this);
					}
				}
			}
			return (string)this.savedLicenseKeys[type.AssemblyQualifiedName];
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x0005BCFC File Offset: 0x00059EFC
		private Stream CaseInsensitiveManifestResourceStreamLookup(Assembly satellite, string name)
		{
			CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
			string name2 = satellite.GetName().Name;
			foreach (string text in satellite.GetManifestResourceNames())
			{
				if (compareInfo.Compare(text, name, CompareOptions.IgnoreCase) == 0 || compareInfo.Compare(text, name2 + ".exe.licenses") == 0 || compareInfo.Compare(text, name2 + ".dll.licenses") == 0)
				{
					name = text;
					break;
				}
			}
			return satellite.GetManifestResourceStream(name);
		}

		// Token: 0x04000CA3 RID: 3235
		private static TraceSwitch s_runtimeLicenseContextSwitch = new TraceSwitch("RuntimeLicenseContextTrace", "RuntimeLicenseContext tracing");

		// Token: 0x04000CA4 RID: 3236
		internal Hashtable savedLicenseKeys;
	}
}
