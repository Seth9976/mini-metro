using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace System.IO.Enumeration
{
	// Token: 0x020007BF RID: 1983
	public class FileSystemEnumerable<TResult> : IEnumerable<TResult>, IEnumerable
	{
		// Token: 0x060040C0 RID: 16576 RVA: 0x000F5BD0 File Offset: 0x000F3DD0
		public FileSystemEnumerable(string directory, FileSystemEnumerable<TResult>.FindTransform transform, EnumerationOptions options = null)
		{
			if (directory == null)
			{
				throw new ArgumentNullException("directory");
			}
			this._directory = directory;
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			this._transform = transform;
			this._options = options ?? EnumerationOptions.Default;
			this._enumerator = new FileSystemEnumerable<TResult>.DelegateEnumerator(this);
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x060040C1 RID: 16577 RVA: 0x000F5C2B File Offset: 0x000F3E2B
		// (set) Token: 0x060040C2 RID: 16578 RVA: 0x000F5C33 File Offset: 0x000F3E33
		public FileSystemEnumerable<TResult>.FindPredicate ShouldIncludePredicate { get; set; }

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x060040C3 RID: 16579 RVA: 0x000F5C3C File Offset: 0x000F3E3C
		public FileSystemEnumerable<TResult>.FindPredicate ShouldRecursePredicate { get; }

		// Token: 0x060040C4 RID: 16580 RVA: 0x000F5C44 File Offset: 0x000F3E44
		public IEnumerator<TResult> GetEnumerator()
		{
			return Interlocked.Exchange<FileSystemEnumerable<TResult>.DelegateEnumerator>(ref this._enumerator, null) ?? new FileSystemEnumerable<TResult>.DelegateEnumerator(this);
		}

		// Token: 0x060040C5 RID: 16581 RVA: 0x000F5C5C File Offset: 0x000F3E5C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040021BE RID: 8638
		private FileSystemEnumerable<TResult>.DelegateEnumerator _enumerator;

		// Token: 0x040021BF RID: 8639
		private readonly FileSystemEnumerable<TResult>.FindTransform _transform;

		// Token: 0x040021C0 RID: 8640
		private readonly EnumerationOptions _options;

		// Token: 0x040021C1 RID: 8641
		private readonly string _directory;

		// Token: 0x020007C0 RID: 1984
		// (Invoke) Token: 0x060040C7 RID: 16583
		public delegate bool FindPredicate(ref FileSystemEntry entry);

		// Token: 0x020007C1 RID: 1985
		// (Invoke) Token: 0x060040C9 RID: 16585
		public delegate TResult FindTransform(ref FileSystemEntry entry);

		// Token: 0x020007C2 RID: 1986
		private sealed class DelegateEnumerator : FileSystemEnumerator<TResult>
		{
			// Token: 0x060040CA RID: 16586 RVA: 0x000F5C64 File Offset: 0x000F3E64
			public DelegateEnumerator(FileSystemEnumerable<TResult> enumerable)
				: base(enumerable._directory, enumerable._options)
			{
				this._enumerable = enumerable;
			}

			// Token: 0x060040CB RID: 16587 RVA: 0x000F5C7F File Offset: 0x000F3E7F
			protected override TResult TransformEntry(ref FileSystemEntry entry)
			{
				return this._enumerable._transform(ref entry);
			}

			// Token: 0x060040CC RID: 16588 RVA: 0x000F5C92 File Offset: 0x000F3E92
			protected override bool ShouldRecurseIntoEntry(ref FileSystemEntry entry)
			{
				FileSystemEnumerable<TResult>.FindPredicate shouldRecursePredicate = this._enumerable.ShouldRecursePredicate;
				return shouldRecursePredicate == null || shouldRecursePredicate(ref entry);
			}

			// Token: 0x060040CD RID: 16589 RVA: 0x000F5CAB File Offset: 0x000F3EAB
			protected override bool ShouldIncludeEntry(ref FileSystemEntry entry)
			{
				FileSystemEnumerable<TResult>.FindPredicate shouldIncludePredicate = this._enumerable.ShouldIncludePredicate;
				return shouldIncludePredicate == null || shouldIncludePredicate(ref entry);
			}

			// Token: 0x040021C4 RID: 8644
			private readonly FileSystemEnumerable<TResult> _enumerable;
		}
	}
}
