using System;

namespace System.CodeDom
{
	/// <summary>Represents a statement consisting of a single comment.</summary>
	// Token: 0x02000233 RID: 563
	[Serializable]
	public class CodeCommentStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCommentStatement" /> class.</summary>
		// Token: 0x06000D88 RID: 3464 RVA: 0x0003EDC5 File Offset: 0x0003CFC5
		public CodeCommentStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCommentStatement" /> class using the specified text and documentation comment flag.</summary>
		/// <param name="text">The contents of the comment. </param>
		/// <param name="docComment">true if the comment is a documentation comment; otherwise, false. </param>
		// Token: 0x06000D89 RID: 3465 RVA: 0x0003F08A File Offset: 0x0003D28A
		public CodeCommentStatement(string text, bool docComment)
		{
			this.Comment = new CodeComment(text, docComment);
		}

		/// <summary>Gets or sets the contents of the comment.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeComment" /> that indicates the comment.</returns>
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x0003F09F File Offset: 0x0003D29F
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x0003F0A7 File Offset: 0x0003D2A7
		public CodeComment Comment { get; set; }
	}
}
