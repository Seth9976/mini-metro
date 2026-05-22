using System;
using System.Runtime.CompilerServices;

namespace System.CodeDom
{
	/// <summary>Represents a namespace declaration.</summary>
	// Token: 0x0200024F RID: 591
	[Serializable]
	public class CodeNamespace : CodeObject
	{
		/// <summary>Gets the collection of types that the namespace contains.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeDeclarationCollection" /> that indicates the types contained in the namespace.</returns>
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x0003F7FF File Offset: 0x0003D9FF
		public CodeTypeDeclarationCollection Types
		{
			get
			{
				if ((this._populated & 4) == 0)
				{
					this._populated |= 4;
					EventHandler populateTypes = this.PopulateTypes;
					if (populateTypes != null)
					{
						populateTypes(this, EventArgs.Empty);
					}
				}
				return this._classes;
			}
		}

		/// <summary>Gets the collection of namespace import directives used by the namespace.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeNamespaceImportCollection" /> that indicates the namespace import directives used by the namespace.</returns>
		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x0003F836 File Offset: 0x0003DA36
		public CodeNamespaceImportCollection Imports
		{
			get
			{
				if ((this._populated & 1) == 0)
				{
					this._populated |= 1;
					EventHandler populateImports = this.PopulateImports;
					if (populateImports != null)
					{
						populateImports(this, EventArgs.Empty);
					}
				}
				return this._imports;
			}
		}

		/// <summary>Gets or sets the name of the namespace.</summary>
		/// <returns>The name of the namespace.</returns>
		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x0003F86D File Offset: 0x0003DA6D
		public string Name
		{
			get
			{
				return this._name ?? string.Empty;
			}
		}

		/// <summary>Gets the comments for the namespace.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeCommentStatementCollection" /> that indicates the comments for the namespace.</returns>
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0003F87E File Offset: 0x0003DA7E
		public CodeCommentStatementCollection Comments
		{
			get
			{
				if ((this._populated & 2) == 0)
				{
					this._populated |= 2;
					EventHandler populateComments = this.PopulateComments;
					if (populateComments != null)
					{
						populateComments(this, EventArgs.Empty);
					}
				}
				return this._comments;
			}
		}

		// Token: 0x040009EE RID: 2542
		private string _name;

		// Token: 0x040009EF RID: 2543
		private readonly CodeNamespaceImportCollection _imports = new CodeNamespaceImportCollection();

		// Token: 0x040009F0 RID: 2544
		private readonly CodeCommentStatementCollection _comments = new CodeCommentStatementCollection();

		// Token: 0x040009F1 RID: 2545
		private readonly CodeTypeDeclarationCollection _classes = new CodeTypeDeclarationCollection();

		// Token: 0x040009F2 RID: 2546
		private int _populated;

		// Token: 0x040009F3 RID: 2547
		[CompilerGenerated]
		private EventHandler PopulateComments;

		// Token: 0x040009F4 RID: 2548
		[CompilerGenerated]
		private EventHandler PopulateImports;

		// Token: 0x040009F5 RID: 2549
		[CompilerGenerated]
		private EventHandler PopulateTypes;
	}
}
