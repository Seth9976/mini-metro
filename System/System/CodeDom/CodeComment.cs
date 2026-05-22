using System;
using System.Runtime.CompilerServices;

namespace System.CodeDom
{
	/// <summary>Represents a comment.</summary>
	// Token: 0x02000232 RID: 562
	[Serializable]
	public class CodeComment : CodeObject
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeComment" /> class.</summary>
		// Token: 0x06000D84 RID: 3460 RVA: 0x0003F05A File Offset: 0x0003D25A
		public CodeComment()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeComment" /> class using the specified text and documentation comment flag.</summary>
		/// <param name="text">The contents of the comment. </param>
		/// <param name="docComment">true if the comment is a documentation comment; otherwise, false. </param>
		// Token: 0x06000D85 RID: 3461 RVA: 0x0003F062 File Offset: 0x0003D262
		public CodeComment(string text, bool docComment)
		{
			this.Text = text;
			this.DocComment = docComment;
		}

		/// <summary>Gets or sets a value that indicates whether the comment is a documentation comment.</summary>
		/// <returns>true if the comment is a documentation comment; otherwise, false.</returns>
		// Token: 0x170002B9 RID: 697
		// (set) Token: 0x06000D86 RID: 3462 RVA: 0x0003F078 File Offset: 0x0003D278
		public bool DocComment
		{
			[CompilerGenerated]
			set
			{
				this.<DocComment>k__BackingField = value;
			}
		}

		/// <summary>Gets or sets the text of the comment.</summary>
		/// <returns>A string containing the comment text.</returns>
		// Token: 0x170002BA RID: 698
		// (set) Token: 0x06000D87 RID: 3463 RVA: 0x0003F081 File Offset: 0x0003D281
		public string Text
		{
			set
			{
				this._text = value;
			}
		}

		// Token: 0x040009B1 RID: 2481
		private string _text;
	}
}
