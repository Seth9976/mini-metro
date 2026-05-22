using System;
using System.Diagnostics.SymbolStore;

namespace System.Reflection.Emit
{
	// Token: 0x02000666 RID: 1638
	internal class SequencePointList
	{
		// Token: 0x060032D9 RID: 13017 RVA: 0x000BCAE0 File Offset: 0x000BACE0
		public SequencePointList(ISymbolDocumentWriter doc)
		{
			this.doc = doc;
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x060032DA RID: 13018 RVA: 0x000BCAEF File Offset: 0x000BACEF
		public ISymbolDocumentWriter Document
		{
			get
			{
				return this.doc;
			}
		}

		// Token: 0x060032DB RID: 13019 RVA: 0x000BCAF8 File Offset: 0x000BACF8
		public int[] GetOffsets()
		{
			int[] array = new int[this.count];
			for (int i = 0; i < this.count; i++)
			{
				array[i] = this.points[i].Offset;
			}
			return array;
		}

		// Token: 0x060032DC RID: 13020 RVA: 0x000BCB38 File Offset: 0x000BAD38
		public int[] GetLines()
		{
			int[] array = new int[this.count];
			for (int i = 0; i < this.count; i++)
			{
				array[i] = this.points[i].Line;
			}
			return array;
		}

		// Token: 0x060032DD RID: 13021 RVA: 0x000BCB78 File Offset: 0x000BAD78
		public int[] GetColumns()
		{
			int[] array = new int[this.count];
			for (int i = 0; i < this.count; i++)
			{
				array[i] = this.points[i].Col;
			}
			return array;
		}

		// Token: 0x060032DE RID: 13022 RVA: 0x000BCBB8 File Offset: 0x000BADB8
		public int[] GetEndLines()
		{
			int[] array = new int[this.count];
			for (int i = 0; i < this.count; i++)
			{
				array[i] = this.points[i].EndLine;
			}
			return array;
		}

		// Token: 0x060032DF RID: 13023 RVA: 0x000BCBF8 File Offset: 0x000BADF8
		public int[] GetEndColumns()
		{
			int[] array = new int[this.count];
			for (int i = 0; i < this.count; i++)
			{
				array[i] = this.points[i].EndCol;
			}
			return array;
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x060032E0 RID: 13024 RVA: 0x000BCC37 File Offset: 0x000BAE37
		public int StartLine
		{
			get
			{
				return this.points[0].Line;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x060032E1 RID: 13025 RVA: 0x000BCC4A File Offset: 0x000BAE4A
		public int EndLine
		{
			get
			{
				return this.points[this.count - 1].Line;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060032E2 RID: 13026 RVA: 0x000BCC64 File Offset: 0x000BAE64
		public int StartColumn
		{
			get
			{
				return this.points[0].Col;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x060032E3 RID: 13027 RVA: 0x000BCC77 File Offset: 0x000BAE77
		public int EndColumn
		{
			get
			{
				return this.points[this.count - 1].Col;
			}
		}

		// Token: 0x060032E4 RID: 13028 RVA: 0x000BCC94 File Offset: 0x000BAE94
		public void AddSequencePoint(int offset, int line, int col, int endLine, int endCol)
		{
			SequencePoint sequencePoint = default(SequencePoint);
			sequencePoint.Offset = offset;
			sequencePoint.Line = line;
			sequencePoint.Col = col;
			sequencePoint.EndLine = endLine;
			sequencePoint.EndCol = endCol;
			if (this.points == null)
			{
				this.points = new SequencePoint[10];
			}
			else if (this.count >= this.points.Length)
			{
				SequencePoint[] array = new SequencePoint[this.count + 10];
				Array.Copy(this.points, array, this.points.Length);
				this.points = array;
			}
			this.points[this.count] = sequencePoint;
			this.count++;
		}

		// Token: 0x04001A6A RID: 6762
		private ISymbolDocumentWriter doc;

		// Token: 0x04001A6B RID: 6763
		private SequencePoint[] points;

		// Token: 0x04001A6C RID: 6764
		private int count;

		// Token: 0x04001A6D RID: 6765
		private const int arrayGrow = 10;
	}
}
