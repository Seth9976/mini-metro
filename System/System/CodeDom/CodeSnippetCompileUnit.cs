using System;

namespace System.CodeDom
{
	/// <summary>Represents a literal code fragment that can be compiled.</summary>
	// Token: 0x0200025B RID: 603
	[Serializable]
	public class CodeSnippetCompileUnit : CodeCompileUnit
	{
		/// <summary>Gets or sets the line and file information about where the code is located in a source code document.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeLinePragma" /> that indicates the position of the code fragment.</returns>
		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x0003FC59 File Offset: 0x0003DE59
		public CodeLinePragma LinePragma { get; }
	}
}
