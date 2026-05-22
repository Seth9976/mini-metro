using System;
using System.Collections.Specialized;
using System.Reflection;

namespace System.CodeDom.Compiler
{
	/// <summary>Represents the results of compilation that are returned from a compiler.</summary>
	// Token: 0x0200027B RID: 635
	[Serializable]
	public class CompilerResults
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerResults" /> class that uses the specified temporary files.</summary>
		/// <param name="tempFiles">A <see cref="T:System.CodeDom.Compiler.TempFileCollection" /> with which to manage and store references to intermediate files generated during compilation. </param>
		// Token: 0x06000F28 RID: 3880 RVA: 0x00042125 File Offset: 0x00040325
		public CompilerResults(TempFileCollection tempFiles)
		{
			this._tempFiles = tempFiles;
		}

		/// <summary>Gets or sets the compiled assembly.</summary>
		/// <returns>An <see cref="T:System.Reflection.Assembly" /> that indicates the compiled assembly.</returns>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000F29 RID: 3881 RVA: 0x0004214A File Offset: 0x0004034A
		// (set) Token: 0x06000F2A RID: 3882 RVA: 0x00042184 File Offset: 0x00040384
		public Assembly CompiledAssembly
		{
			get
			{
				if (this._compiledAssembly == null && this.PathToAssembly != null)
				{
					this._compiledAssembly = Assembly.Load(new AssemblyName
					{
						CodeBase = this.PathToAssembly
					});
				}
				return this._compiledAssembly;
			}
			set
			{
				this._compiledAssembly = value;
			}
		}

		/// <summary>Gets the collection of compiler errors and warnings.</summary>
		/// <returns>A <see cref="T:System.CodeDom.Compiler.CompilerErrorCollection" /> that indicates the errors and warnings resulting from compilation, if any.</returns>
		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000F2B RID: 3883 RVA: 0x0004218D File Offset: 0x0004038D
		public CompilerErrorCollection Errors
		{
			get
			{
				return this._errors;
			}
		}

		/// <summary>Gets the compiler output messages.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringCollection" /> that contains the output messages.</returns>
		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000F2C RID: 3884 RVA: 0x00042195 File Offset: 0x00040395
		public StringCollection Output
		{
			get
			{
				return this._output;
			}
		}

		/// <summary>Gets or sets the path of the compiled assembly.</summary>
		/// <returns>The path of the assembly, or null if the assembly was generated in memory.</returns>
		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x0004219D File Offset: 0x0004039D
		// (set) Token: 0x06000F2E RID: 3886 RVA: 0x000421A5 File Offset: 0x000403A5
		public string PathToAssembly { get; set; }

		/// <summary>Gets or sets the compiler's return value.</summary>
		/// <returns>The compiler's return value.</returns>
		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x000421AE File Offset: 0x000403AE
		// (set) Token: 0x06000F30 RID: 3888 RVA: 0x000421B6 File Offset: 0x000403B6
		public int NativeCompilerReturnValue { get; set; }

		// Token: 0x04000A5F RID: 2655
		private readonly CompilerErrorCollection _errors = new CompilerErrorCollection();

		// Token: 0x04000A60 RID: 2656
		private readonly StringCollection _output = new StringCollection();

		// Token: 0x04000A61 RID: 2657
		private Assembly _compiledAssembly;

		// Token: 0x04000A62 RID: 2658
		private TempFileCollection _tempFiles;
	}
}
