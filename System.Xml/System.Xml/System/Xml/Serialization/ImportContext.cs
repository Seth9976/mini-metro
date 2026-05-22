using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Xml.Serialization
{
	/// <summary>Describes the context in which a set of schema is bound to .NET Framework code entities.</summary>
	// Token: 0x02000102 RID: 258
	public class ImportContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.ImportContext" /> class for the given code identifiers, with the given type-sharing option.</summary>
		/// <param name="identifiers">The code entities to which the context applies.</param>
		/// <param name="shareTypes">A <see cref="T:System.Boolean" /> value that determines whether custom types are shared among schema.</param>
		// Token: 0x06000D89 RID: 3465 RVA: 0x0003CF5F File Offset: 0x0003B15F
		public ImportContext(CodeIdentifiers identifiers, bool shareTypes)
		{
			this.typeIdentifiers = identifiers;
			this.shareTypes = shareTypes;
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0003CF75 File Offset: 0x0003B175
		internal ImportContext()
			: this(null, false)
		{
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000D8B RID: 3467 RVA: 0x0003CF7F File Offset: 0x0003B17F
		internal SchemaObjectCache Cache
		{
			get
			{
				if (this.cache == null)
				{
					this.cache = new SchemaObjectCache();
				}
				return this.cache;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x0003CF9A File Offset: 0x0003B19A
		internal Hashtable Elements
		{
			get
			{
				if (this.elements == null)
				{
					this.elements = new Hashtable();
				}
				return this.elements;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000D8D RID: 3469 RVA: 0x0003CFB5 File Offset: 0x0003B1B5
		internal Hashtable Mappings
		{
			get
			{
				if (this.mappings == null)
				{
					this.mappings = new Hashtable();
				}
				return this.mappings;
			}
		}

		/// <summary>Gets a set of code entities to which the context applies.</summary>
		/// <returns>A <see cref="T:System.Xml.Serialization.CodeIdentifiers" /> that specifies the code entities to which the context applies.</returns>
		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x0003CFD0 File Offset: 0x0003B1D0
		public CodeIdentifiers TypeIdentifiers
		{
			get
			{
				if (this.typeIdentifiers == null)
				{
					this.typeIdentifiers = new CodeIdentifiers();
				}
				return this.typeIdentifiers;
			}
		}

		/// <summary>Gets a value that determines whether custom types are shared.</summary>
		/// <returns>true, if custom types are shared among schema; otherwise, false.</returns>
		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x0003CFEB File Offset: 0x0003B1EB
		public bool ShareTypes
		{
			get
			{
				return this.shareTypes;
			}
		}

		/// <summary>Gets a collection of warnings that are generated when importing the code entity descriptions.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringCollection" /> that contains warnings that were generated when importing the code entity descriptions.</returns>
		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x0003CFF3 File Offset: 0x0003B1F3
		public StringCollection Warnings
		{
			get
			{
				return this.Cache.Warnings;
			}
		}

		// Token: 0x040005BD RID: 1469
		private bool shareTypes;

		// Token: 0x040005BE RID: 1470
		private SchemaObjectCache cache;

		// Token: 0x040005BF RID: 1471
		private Hashtable mappings;

		// Token: 0x040005C0 RID: 1472
		private Hashtable elements;

		// Token: 0x040005C1 RID: 1473
		private CodeIdentifiers typeIdentifiers;
	}
}
