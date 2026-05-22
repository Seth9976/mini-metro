using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Diagnostics
{
	/// <summary>Provides version information for a physical file on disk.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001D2 RID: 466
	public sealed class FileVersionInfo
	{
		// Token: 0x06000B05 RID: 2821 RVA: 0x00035934 File Offset: 0x00033B34
		private FileVersionInfo()
		{
			this.comments = null;
			this.companyname = null;
			this.filedescription = null;
			this.filename = null;
			this.fileversion = null;
			this.internalname = null;
			this.language = null;
			this.legalcopyright = null;
			this.legaltrademarks = null;
			this.originalfilename = null;
			this.privatebuild = null;
			this.productname = null;
			this.productversion = null;
			this.specialbuild = null;
			this.isdebug = false;
			this.ispatched = false;
			this.isprerelease = false;
			this.isprivatebuild = false;
			this.isspecialbuild = false;
			this.filemajorpart = 0;
			this.fileminorpart = 0;
			this.filebuildpart = 0;
			this.fileprivatepart = 0;
			this.productmajorpart = 0;
			this.productminorpart = 0;
			this.productbuildpart = 0;
			this.productprivatepart = 0;
		}

		/// <summary>Gets the name of the file that this instance of <see cref="T:System.Diagnostics.FileVersionInfo" /> describes.</summary>
		/// <returns>The name of the file described by this instance of <see cref="T:System.Diagnostics.FileVersionInfo" />.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000B06 RID: 2822 RVA: 0x00035A04 File Offset: 0x00033C04
		public string FileName
		{
			get
			{
				return this.filename;
			}
		}

		/// <summary>Gets the file version number.</summary>
		/// <returns>The version number of the file or null if the file did not contain version information.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000B07 RID: 2823 RVA: 0x00035A0C File Offset: 0x00033C0C
		public string FileVersion
		{
			get
			{
				return this.fileversion;
			}
		}

		// Token: 0x06000B08 RID: 2824
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe extern void GetVersionInfo_icall(char* fileName, int fileName_length);

		// Token: 0x06000B09 RID: 2825 RVA: 0x00035A14 File Offset: 0x00033C14
		private unsafe void GetVersionInfo_internal(string fileName)
		{
			fixed (string text = fileName)
			{
				char* ptr = text;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				this.GetVersionInfo_icall(ptr, (fileName != null) ? fileName.Length : 0);
			}
		}

		/// <summary>Returns a <see cref="T:System.Diagnostics.FileVersionInfo" /> representing the version information associated with the specified file.</summary>
		/// <returns>A <see cref="T:System.Diagnostics.FileVersionInfo" /> containing information about the file. If the file did not contain version information, the <see cref="T:System.Diagnostics.FileVersionInfo" /> contains only the name of the file requested.</returns>
		/// <param name="fileName">The fully qualified path and name of the file to retrieve the version information for. </param>
		/// <exception cref="T:System.IO.FileNotFoundException">The file specified cannot be found. </exception>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000B0A RID: 2826 RVA: 0x00035A46 File Offset: 0x00033C46
		public static FileVersionInfo GetVersionInfo(string fileName)
		{
			if (!File.Exists(Path.GetFullPath(fileName)))
			{
				throw new FileNotFoundException(fileName);
			}
			FileVersionInfo fileVersionInfo = new FileVersionInfo();
			fileVersionInfo.GetVersionInfo_internal(fileName);
			return fileVersionInfo;
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x00035A68 File Offset: 0x00033C68
		private static void AppendFormat(StringBuilder sb, string format, params object[] args)
		{
			sb.AppendFormat(format, args);
		}

		/// <summary>Returns a partial list of properties in the <see cref="T:System.Diagnostics.FileVersionInfo" /> and their values.</summary>
		/// <returns>A list of the following properties in this class and their values: <see cref="P:System.Diagnostics.FileVersionInfo.FileName" />, <see cref="P:System.Diagnostics.FileVersionInfo.InternalName" />, <see cref="P:System.Diagnostics.FileVersionInfo.OriginalFilename" />, <see cref="P:System.Diagnostics.FileVersionInfo.FileVersion" />, <see cref="P:System.Diagnostics.FileVersionInfo.FileDescription" />, <see cref="P:System.Diagnostics.FileVersionInfo.ProductName" />, <see cref="P:System.Diagnostics.FileVersionInfo.ProductVersion" />, <see cref="P:System.Diagnostics.FileVersionInfo.IsDebug" />, <see cref="P:System.Diagnostics.FileVersionInfo.IsPatched" />, <see cref="P:System.Diagnostics.FileVersionInfo.IsPreRelease" />, <see cref="P:System.Diagnostics.FileVersionInfo.IsPrivateBuild" />, <see cref="P:System.Diagnostics.FileVersionInfo.IsSpecialBuild" />,<see cref="P:System.Diagnostics.FileVersionInfo.Language" />.If the file did not contain version information, this list will contain only the name of the requested file. Boolean values will be false, and all other entries will be null.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06000B0C RID: 2828 RVA: 0x00035A74 File Offset: 0x00033C74
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			FileVersionInfo.AppendFormat(stringBuilder, "File:             {0}{1}", new object[]
			{
				this.FileName,
				Environment.NewLine
			});
			FileVersionInfo.AppendFormat(stringBuilder, "InternalName:     {0}{1}", new object[]
			{
				this.internalname,
				Environment.NewLine
			});
			FileVersionInfo.AppendFormat(stringBuilder, "OriginalFilename: {0}{1}", new object[]
			{
				this.originalfilename,
				Environment.NewLine
			});
			FileVersionInfo.AppendFormat(stringBuilder, "FileVersion:      {0}{1}", new object[]
			{
				this.fileversion,
				Environment.NewLine
			});
			FileVersionInfo.AppendFormat(stringBuilder, "FileDescription:  {0}{1}", new object[]
			{
				this.filedescription,
				Environment.NewLine
			});
			FileVersionInfo.AppendFormat(stringBuilder, "Product:          {0}{1}", new object[]
			{
				this.productname,
				Environment.NewLine
			});
			FileVersionInfo.AppendFormat(stringBuilder, "ProductVersion:   {0}{1}", new object[]
			{
				this.productversion,
				Environment.NewLine
			});
			FileVersionInfo.AppendFormat(stringBuilder, "Debug:            {0}{1}", new object[]
			{
				this.isdebug,
				Environment.NewLine
			});
			FileVersionInfo.AppendFormat(stringBuilder, "Patched:          {0}{1}", new object[]
			{
				this.ispatched,
				Environment.NewLine
			});
			FileVersionInfo.AppendFormat(stringBuilder, "PreRelease:       {0}{1}", new object[]
			{
				this.isprerelease,
				Environment.NewLine
			});
			FileVersionInfo.AppendFormat(stringBuilder, "PrivateBuild:     {0}{1}", new object[]
			{
				this.isprivatebuild,
				Environment.NewLine
			});
			FileVersionInfo.AppendFormat(stringBuilder, "SpecialBuild:     {0}{1}", new object[]
			{
				this.isspecialbuild,
				Environment.NewLine
			});
			FileVersionInfo.AppendFormat(stringBuilder, "Language          {0}{1}", new object[]
			{
				this.language,
				Environment.NewLine
			});
			return stringBuilder.ToString();
		}

		// Token: 0x0400081A RID: 2074
		private string comments;

		// Token: 0x0400081B RID: 2075
		private string companyname;

		// Token: 0x0400081C RID: 2076
		private string filedescription;

		// Token: 0x0400081D RID: 2077
		private string filename;

		// Token: 0x0400081E RID: 2078
		private string fileversion;

		// Token: 0x0400081F RID: 2079
		private string internalname;

		// Token: 0x04000820 RID: 2080
		private string language;

		// Token: 0x04000821 RID: 2081
		private string legalcopyright;

		// Token: 0x04000822 RID: 2082
		private string legaltrademarks;

		// Token: 0x04000823 RID: 2083
		private string originalfilename;

		// Token: 0x04000824 RID: 2084
		private string privatebuild;

		// Token: 0x04000825 RID: 2085
		private string productname;

		// Token: 0x04000826 RID: 2086
		private string productversion;

		// Token: 0x04000827 RID: 2087
		private string specialbuild;

		// Token: 0x04000828 RID: 2088
		private bool isdebug;

		// Token: 0x04000829 RID: 2089
		private bool ispatched;

		// Token: 0x0400082A RID: 2090
		private bool isprerelease;

		// Token: 0x0400082B RID: 2091
		private bool isprivatebuild;

		// Token: 0x0400082C RID: 2092
		private bool isspecialbuild;

		// Token: 0x0400082D RID: 2093
		private int filemajorpart;

		// Token: 0x0400082E RID: 2094
		private int fileminorpart;

		// Token: 0x0400082F RID: 2095
		private int filebuildpart;

		// Token: 0x04000830 RID: 2096
		private int fileprivatepart;

		// Token: 0x04000831 RID: 2097
		private int productmajorpart;

		// Token: 0x04000832 RID: 2098
		private int productminorpart;

		// Token: 0x04000833 RID: 2099
		private int productbuildpart;

		// Token: 0x04000834 RID: 2100
		private int productprivatepart;
	}
}
