using System;

namespace Mono.Globalization.Unicode
{
	// Token: 0x02000051 RID: 81
	internal class CodePointIndexer
	{
		// Token: 0x060000CD RID: 205 RVA: 0x00003A2C File Offset: 0x00001C2C
		public CodePointIndexer(int[] starts, int[] ends, int defaultIndex, int defaultCP)
		{
			this.defaultIndex = defaultIndex;
			this.defaultCP = defaultCP;
			this.ranges = new CodePointIndexer.TableRange[starts.Length];
			for (int i = 0; i < this.ranges.Length; i++)
			{
				this.ranges[i] = new CodePointIndexer.TableRange(starts[i], ends[i], (i == 0) ? 0 : (this.ranges[i - 1].IndexStart + this.ranges[i - 1].Count));
			}
			for (int j = 0; j < this.ranges.Length; j++)
			{
				this.TotalCount += this.ranges[j].Count;
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00003AE4 File Offset: 0x00001CE4
		public int ToIndex(int cp)
		{
			for (int i = 0; i < this.ranges.Length; i++)
			{
				if (cp < this.ranges[i].Start)
				{
					return this.defaultIndex;
				}
				if (cp < this.ranges[i].End)
				{
					return cp - this.ranges[i].Start + this.ranges[i].IndexStart;
				}
			}
			return this.defaultIndex;
		}

		// Token: 0x0400013E RID: 318
		private readonly CodePointIndexer.TableRange[] ranges;

		// Token: 0x0400013F RID: 319
		public readonly int TotalCount;

		// Token: 0x04000140 RID: 320
		private int defaultIndex;

		// Token: 0x04000141 RID: 321
		private int defaultCP;

		// Token: 0x02000052 RID: 82
		[Serializable]
		internal struct TableRange
		{
			// Token: 0x060000CF RID: 207 RVA: 0x00003B5F File Offset: 0x00001D5F
			public TableRange(int start, int end, int indexStart)
			{
				this.Start = start;
				this.End = end;
				this.Count = this.End - this.Start;
				this.IndexStart = indexStart;
				this.IndexEnd = this.IndexStart + this.Count;
			}

			// Token: 0x04000142 RID: 322
			public readonly int Start;

			// Token: 0x04000143 RID: 323
			public readonly int End;

			// Token: 0x04000144 RID: 324
			public readonly int Count;

			// Token: 0x04000145 RID: 325
			public readonly int IndexStart;

			// Token: 0x04000146 RID: 326
			public readonly int IndexEnd;
		}
	}
}
