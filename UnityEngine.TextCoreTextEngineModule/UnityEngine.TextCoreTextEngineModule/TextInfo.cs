using System;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000035 RID: 53
	internal class TextInfo
	{
		// Token: 0x0600017A RID: 378 RVA: 0x00020038 File Offset: 0x0001E238
		public TextInfo()
		{
			this.textElementInfo = new TextElementInfo[4];
			this.wordInfo = new WordInfo[1];
			this.lineInfo = new LineInfo[1];
			this.pageInfo = new PageInfo[1];
			this.linkInfo = new LinkInfo[0];
			this.meshInfo = new MeshInfo[1];
			this.materialCount = 0;
			this.isDirty = true;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000200AC File Offset: 0x0001E2AC
		internal void Clear()
		{
			this.characterCount = 0;
			this.spaceCount = 0;
			this.wordCount = 0;
			this.linkCount = 0;
			this.lineCount = 0;
			this.pageCount = 0;
			this.spriteCount = 0;
			this.hasMultipleColors = false;
			for (int i = 0; i < this.meshInfo.Length; i++)
			{
				this.meshInfo[i].vertexCount = 0;
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00020120 File Offset: 0x0001E320
		internal void ClearMeshInfo(bool updateMesh)
		{
			for (int i = 0; i < this.meshInfo.Length; i++)
			{
				this.meshInfo[i].Clear(updateMesh);
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00020158 File Offset: 0x0001E358
		internal void ClearLineInfo()
		{
			bool flag = this.lineInfo == null;
			if (flag)
			{
				this.lineInfo = new LineInfo[1];
			}
			for (int i = 0; i < this.lineInfo.Length; i++)
			{
				this.lineInfo[i].characterCount = 0;
				this.lineInfo[i].spaceCount = 0;
				this.lineInfo[i].wordCount = 0;
				this.lineInfo[i].controlCharacterCount = 0;
				this.lineInfo[i].ascender = TextInfo.s_InfinityVectorNegative.x;
				this.lineInfo[i].baseline = 0f;
				this.lineInfo[i].descender = TextInfo.s_InfinityVectorPositive.x;
				this.lineInfo[i].maxAdvance = 0f;
				this.lineInfo[i].marginLeft = 0f;
				this.lineInfo[i].marginRight = 0f;
				this.lineInfo[i].lineExtents.min = TextInfo.s_InfinityVectorPositive;
				this.lineInfo[i].lineExtents.max = TextInfo.s_InfinityVectorNegative;
				this.lineInfo[i].width = 0f;
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000202C0 File Offset: 0x0001E4C0
		internal void ClearPageInfo()
		{
			bool flag = this.pageInfo == null;
			if (flag)
			{
				this.pageInfo = new PageInfo[2];
			}
			int num = this.pageInfo.Length;
			for (int i = 0; i < num; i++)
			{
				this.pageInfo[i].firstCharacterIndex = 0;
				this.pageInfo[i].lastCharacterIndex = 0;
				this.pageInfo[i].ascender = -32767f;
				this.pageInfo[i].baseLine = 0f;
				this.pageInfo[i].descender = 32767f;
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00020368 File Offset: 0x0001E568
		internal static void Resize<T>(ref T[] array, int size)
		{
			int num = ((size > 1024) ? (size + 256) : Mathf.NextPowerOfTwo(size));
			Array.Resize<T>(ref array, num);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00020398 File Offset: 0x0001E598
		internal static void Resize<T>(ref T[] array, int size, bool isBlockAllocated)
		{
			if (isBlockAllocated)
			{
				size = ((size > 1024) ? (size + 256) : Mathf.NextPowerOfTwo(size));
			}
			bool flag = size == array.Length;
			if (!flag)
			{
				Array.Resize<T>(ref array, size);
			}
		}

		// Token: 0x04000266 RID: 614
		private static Vector2 s_InfinityVectorPositive = new Vector2(32767f, 32767f);

		// Token: 0x04000267 RID: 615
		private static Vector2 s_InfinityVectorNegative = new Vector2(-32767f, -32767f);

		// Token: 0x04000268 RID: 616
		public int characterCount;

		// Token: 0x04000269 RID: 617
		public int spriteCount;

		// Token: 0x0400026A RID: 618
		public int spaceCount;

		// Token: 0x0400026B RID: 619
		public int wordCount;

		// Token: 0x0400026C RID: 620
		public int linkCount;

		// Token: 0x0400026D RID: 621
		public int lineCount;

		// Token: 0x0400026E RID: 622
		public int pageCount;

		// Token: 0x0400026F RID: 623
		public int materialCount;

		// Token: 0x04000270 RID: 624
		public TextElementInfo[] textElementInfo;

		// Token: 0x04000271 RID: 625
		public WordInfo[] wordInfo;

		// Token: 0x04000272 RID: 626
		public LinkInfo[] linkInfo;

		// Token: 0x04000273 RID: 627
		public LineInfo[] lineInfo;

		// Token: 0x04000274 RID: 628
		public PageInfo[] pageInfo;

		// Token: 0x04000275 RID: 629
		public MeshInfo[] meshInfo;

		// Token: 0x04000276 RID: 630
		public bool isDirty;

		// Token: 0x04000277 RID: 631
		public bool hasMultipleColors = false;
	}
}
