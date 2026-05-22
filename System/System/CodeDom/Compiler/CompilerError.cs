using System;
using System.Globalization;

namespace System.CodeDom.Compiler
{
	/// <summary>Represents a compiler error or warning.</summary>
	// Token: 0x02000277 RID: 631
	[Serializable]
	public class CompilerError
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerError" /> class.</summary>
		// Token: 0x06000EFB RID: 3835 RVA: 0x00041D6C File Offset: 0x0003FF6C
		public CompilerError()
			: this(string.Empty, 0, 0, string.Empty, string.Empty)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerError" /> class using the specified file name, line, column, error number, and error text.</summary>
		/// <param name="fileName">The file name of the file that the compiler was compiling when it encountered the error. </param>
		/// <param name="line">The line of the source of the error. </param>
		/// <param name="column">The column of the source of the error. </param>
		/// <param name="errorNumber">The error number of the error. </param>
		/// <param name="errorText">The error message text. </param>
		// Token: 0x06000EFC RID: 3836 RVA: 0x00041D85 File Offset: 0x0003FF85
		public CompilerError(string fileName, int line, int column, string errorNumber, string errorText)
		{
			this.Line = line;
			this.Column = column;
			this.ErrorNumber = errorNumber;
			this.ErrorText = errorText;
			this.FileName = fileName;
		}

		/// <summary>Gets or sets the line number where the source of the error occurs.</summary>
		/// <returns>The line number of the source file where the compiler encountered the error.</returns>
		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000EFD RID: 3837 RVA: 0x00041DB2 File Offset: 0x0003FFB2
		// (set) Token: 0x06000EFE RID: 3838 RVA: 0x00041DBA File Offset: 0x0003FFBA
		public int Line { get; set; }

		/// <summary>Gets or sets the column number where the source of the error occurs.</summary>
		/// <returns>The column number of the source file where the compiler encountered the error.</returns>
		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000EFF RID: 3839 RVA: 0x00041DC3 File Offset: 0x0003FFC3
		// (set) Token: 0x06000F00 RID: 3840 RVA: 0x00041DCB File Offset: 0x0003FFCB
		public int Column { get; set; }

		/// <summary>Gets or sets the error number.</summary>
		/// <returns>The error number as a string.</returns>
		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000F01 RID: 3841 RVA: 0x00041DD4 File Offset: 0x0003FFD4
		// (set) Token: 0x06000F02 RID: 3842 RVA: 0x00041DDC File Offset: 0x0003FFDC
		public string ErrorNumber { get; set; }

		/// <summary>Gets or sets the text of the error message.</summary>
		/// <returns>The text of the error message.</returns>
		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000F03 RID: 3843 RVA: 0x00041DE5 File Offset: 0x0003FFE5
		// (set) Token: 0x06000F04 RID: 3844 RVA: 0x00041DED File Offset: 0x0003FFED
		public string ErrorText { get; set; }

		/// <summary>Gets or sets a value that indicates whether the error is a warning.</summary>
		/// <returns>true if the error is a warning; otherwise, false.</returns>
		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x00041DF6 File Offset: 0x0003FFF6
		// (set) Token: 0x06000F06 RID: 3846 RVA: 0x00041DFE File Offset: 0x0003FFFE
		public bool IsWarning { get; set; }

		/// <summary>Gets or sets the file name of the source file that contains the code which caused the error.</summary>
		/// <returns>The file name of the source file that contains the code which caused the error.</returns>
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x00041E07 File Offset: 0x00040007
		// (set) Token: 0x06000F08 RID: 3848 RVA: 0x00041E0F File Offset: 0x0004000F
		public string FileName { get; set; }

		/// <summary>Provides an implementation of Object's <see cref="M:System.Object.ToString" /> method.</summary>
		/// <returns>A string representation of the compiler error.</returns>
		// Token: 0x06000F09 RID: 3849 RVA: 0x00041E18 File Offset: 0x00040018
		public override string ToString()
		{
			if (this.FileName.Length <= 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0} {1}: {2}", this.WarningString, this.ErrorNumber, this.ErrorText);
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}({1},{2}) : {3} {4}: {5}", new object[] { this.FileName, this.Line, this.Column, this.WarningString, this.ErrorNumber, this.ErrorText });
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000F0A RID: 3850 RVA: 0x00041EAA File Offset: 0x000400AA
		private string WarningString
		{
			get
			{
				if (!this.IsWarning)
				{
					return "error";
				}
				return "warning";
			}
		}
	}
}
