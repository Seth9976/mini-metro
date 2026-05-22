using System;
using System.Collections.Specialized;
using System.Security.Policy;

namespace System.CodeDom.Compiler
{
	/// <summary>Represents the parameters used to invoke a compiler.</summary>
	// Token: 0x0200027A RID: 634
	[Serializable]
	public class CompilerParameters
	{
		/// <summary>Specifies an evidence object that represents the security policy permissions to grant the compiled assembly.</summary>
		/// <returns>An  object that represents the security policy permissions to grant the compiled assembly.</returns>
		// Token: 0x17000342 RID: 834
		// (set) Token: 0x06000F12 RID: 3858 RVA: 0x00041FE1 File Offset: 0x000401E1
		[Obsolete("CAS policy is obsolete and will be removed in a future release of the .NET Framework. Please see http://go2.microsoft.com/fwlink/?LinkId=131738 for more information.")]
		public Evidence Evidence
		{
			set
			{
				this._evidence = ((value != null) ? value.Clone() : null);
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerParameters" /> class.</summary>
		// Token: 0x06000F13 RID: 3859 RVA: 0x00041FF5 File Offset: 0x000401F5
		public CompilerParameters()
			: this(null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerParameters" /> class using the specified assembly names and output file name.</summary>
		/// <param name="assemblyNames">The names of the assemblies to reference. </param>
		/// <param name="outputName">The output file name. </param>
		// Token: 0x06000F14 RID: 3860 RVA: 0x00041FFF File Offset: 0x000401FF
		public CompilerParameters(string[] assemblyNames, string outputName)
			: this(assemblyNames, outputName, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerParameters" /> class using the specified assembly names, output name, and a value indicating whether to include debug information.</summary>
		/// <param name="assemblyNames">The names of the assemblies to reference. </param>
		/// <param name="outputName">The output file name. </param>
		/// <param name="includeDebugInformation">true to include debug information; false to exclude debug information. </param>
		// Token: 0x06000F15 RID: 3861 RVA: 0x0004200C File Offset: 0x0004020C
		public CompilerParameters(string[] assemblyNames, string outputName, bool includeDebugInformation)
		{
			this.<CoreAssemblyFileName>k__BackingField = string.Empty;
			this.WarningLevel = -1;
			base..ctor();
			if (assemblyNames != null)
			{
				this.ReferencedAssemblies.AddRange(assemblyNames);
			}
			this.OutputAssembly = outputName;
			this.IncludeDebugInformation = includeDebugInformation;
		}

		/// <summary>Gets or sets a value indicating whether to generate an executable.</summary>
		/// <returns>true if an executable should be generated; otherwise, false.</returns>
		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000F16 RID: 3862 RVA: 0x0004206F File Offset: 0x0004026F
		public bool GenerateExecutable { get; }

		/// <summary>Gets or sets a value indicating whether to generate the output in memory.</summary>
		/// <returns>true if the compiler should generate the output in memory; otherwise, false.</returns>
		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000F17 RID: 3863 RVA: 0x00042077 File Offset: 0x00040277
		// (set) Token: 0x06000F18 RID: 3864 RVA: 0x0004207F File Offset: 0x0004027F
		public bool GenerateInMemory { get; set; }

		/// <summary>Gets the assemblies referenced by the current project.</summary>
		/// <returns>A collection that contains the assembly names that are referenced by the source to compile.</returns>
		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x00042088 File Offset: 0x00040288
		public StringCollection ReferencedAssemblies
		{
			get
			{
				return this._assemblyNames;
			}
		}

		/// <summary>Gets or sets the name of the output assembly.</summary>
		/// <returns>The name of the output assembly.</returns>
		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x00042090 File Offset: 0x00040290
		// (set) Token: 0x06000F1B RID: 3867 RVA: 0x00042098 File Offset: 0x00040298
		public string OutputAssembly { get; set; }

		/// <summary>Gets or sets the collection that contains the temporary files.</summary>
		/// <returns>A collection that contains the temporary files.</returns>
		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x000420A4 File Offset: 0x000402A4
		// (set) Token: 0x06000F1D RID: 3869 RVA: 0x000420C9 File Offset: 0x000402C9
		public TempFileCollection TempFiles
		{
			get
			{
				TempFileCollection tempFileCollection;
				if ((tempFileCollection = this._tempFiles) == null)
				{
					tempFileCollection = (this._tempFiles = new TempFileCollection());
				}
				return tempFileCollection;
			}
			set
			{
				this._tempFiles = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to include debug information in the compiled executable.</summary>
		/// <returns>true if debug information should be generated; otherwise, false.</returns>
		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000F1E RID: 3870 RVA: 0x000420D2 File Offset: 0x000402D2
		// (set) Token: 0x06000F1F RID: 3871 RVA: 0x000420DA File Offset: 0x000402DA
		public bool IncludeDebugInformation { get; set; }

		/// <summary>Gets or sets a value indicating whether to treat warnings as errors.</summary>
		/// <returns>true if warnings should be treated as errors; otherwise, false.</returns>
		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000F20 RID: 3872 RVA: 0x000420E3 File Offset: 0x000402E3
		public bool TreatWarningsAsErrors { get; }

		/// <summary>Gets or sets the warning level at which the compiler aborts compilation.</summary>
		/// <returns>The warning level at which the compiler aborts compilation.</returns>
		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x000420EB File Offset: 0x000402EB
		// (set) Token: 0x06000F22 RID: 3874 RVA: 0x000420F3 File Offset: 0x000402F3
		public int WarningLevel { get; set; }

		/// <summary>Gets or sets optional command-line arguments to use when invoking the compiler.</summary>
		/// <returns>Any additional command-line arguments for the compiler.</returns>
		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x000420FC File Offset: 0x000402FC
		// (set) Token: 0x06000F24 RID: 3876 RVA: 0x00042104 File Offset: 0x00040304
		public string CompilerOptions { get; set; }

		/// <summary>Gets or sets the file name of a Win32 resource file to link into the compiled assembly.</summary>
		/// <returns>A Win32 resource file that will be linked into the compiled assembly.</returns>
		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000F25 RID: 3877 RVA: 0x0004210D File Offset: 0x0004030D
		public string Win32Resource { get; }

		/// <summary>Gets the .NET Framework resource files to include when compiling the assembly output.</summary>
		/// <returns>A collection that contains the file paths of .NET Framework resources to include in the generated assembly.</returns>
		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000F26 RID: 3878 RVA: 0x00042115 File Offset: 0x00040315
		public StringCollection EmbeddedResources
		{
			get
			{
				return this._embeddedResources;
			}
		}

		/// <summary>Gets the .NET Framework resource files that are referenced in the current source.</summary>
		/// <returns>A collection that contains the file paths of .NET Framework resources that are referenced by the source.</returns>
		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000F27 RID: 3879 RVA: 0x0004211D File Offset: 0x0004031D
		public StringCollection LinkedResources
		{
			get
			{
				return this._linkedResources;
			}
		}

		// Token: 0x04000A51 RID: 2641
		private Evidence _evidence;

		// Token: 0x04000A52 RID: 2642
		private readonly StringCollection _assemblyNames = new StringCollection();

		// Token: 0x04000A53 RID: 2643
		private readonly StringCollection _embeddedResources = new StringCollection();

		// Token: 0x04000A54 RID: 2644
		private readonly StringCollection _linkedResources = new StringCollection();

		// Token: 0x04000A55 RID: 2645
		private TempFileCollection _tempFiles;
	}
}
