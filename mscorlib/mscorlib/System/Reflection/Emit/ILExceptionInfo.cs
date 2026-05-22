using System;

namespace System.Reflection.Emit
{
	// Token: 0x02000660 RID: 1632
	internal struct ILExceptionInfo
	{
		// Token: 0x0600328C RID: 12940 RVA: 0x000BA744 File Offset: 0x000B8944
		internal void AddCatch(Type extype, int offset)
		{
			this.End(offset);
			this.add_block(offset);
			int num = this.handlers.Length - 1;
			this.handlers[num].type = 0;
			this.handlers[num].start = offset;
			this.handlers[num].extype = extype;
		}

		// Token: 0x0600328D RID: 12941 RVA: 0x000BA7A0 File Offset: 0x000B89A0
		internal void AddFinally(int offset)
		{
			this.End(offset);
			this.add_block(offset);
			int num = this.handlers.Length - 1;
			this.handlers[num].type = 2;
			this.handlers[num].start = offset;
			this.handlers[num].extype = null;
		}

		// Token: 0x0600328E RID: 12942 RVA: 0x000BA7FC File Offset: 0x000B89FC
		internal void AddFault(int offset)
		{
			this.End(offset);
			this.add_block(offset);
			int num = this.handlers.Length - 1;
			this.handlers[num].type = 4;
			this.handlers[num].start = offset;
			this.handlers[num].extype = null;
		}

		// Token: 0x0600328F RID: 12943 RVA: 0x000BA858 File Offset: 0x000B8A58
		internal void AddFilter(int offset)
		{
			this.End(offset);
			this.add_block(offset);
			int num = this.handlers.Length - 1;
			this.handlers[num].type = -1;
			this.handlers[num].extype = null;
			this.handlers[num].filter_offset = offset;
		}

		// Token: 0x06003290 RID: 12944 RVA: 0x000BA8B4 File Offset: 0x000B8AB4
		internal void End(int offset)
		{
			if (this.handlers == null)
			{
				return;
			}
			int num = this.handlers.Length - 1;
			if (num >= 0)
			{
				this.handlers[num].len = offset - this.handlers[num].start;
			}
		}

		// Token: 0x06003291 RID: 12945 RVA: 0x000BA8FD File Offset: 0x000B8AFD
		internal int LastClauseType()
		{
			if (this.handlers != null)
			{
				return this.handlers[this.handlers.Length - 1].type;
			}
			return 0;
		}

		// Token: 0x06003292 RID: 12946 RVA: 0x000BA924 File Offset: 0x000B8B24
		internal void PatchFilterClause(int start)
		{
			if (this.handlers != null && this.handlers.Length != 0)
			{
				this.handlers[this.handlers.Length - 1].start = start;
				this.handlers[this.handlers.Length - 1].type = 1;
			}
		}

		// Token: 0x06003293 RID: 12947 RVA: 0x00002BF5 File Offset: 0x00000DF5
		internal void Debug(int b)
		{
		}

		// Token: 0x06003294 RID: 12948 RVA: 0x000BA978 File Offset: 0x000B8B78
		private void add_block(int offset)
		{
			if (this.handlers != null)
			{
				int num = this.handlers.Length;
				ILExceptionBlock[] array = new ILExceptionBlock[num + 1];
				Array.Copy(this.handlers, array, num);
				this.handlers = array;
				this.handlers[num].len = offset - this.handlers[num].start;
				return;
			}
			this.handlers = new ILExceptionBlock[1];
			this.len = offset - this.start;
		}

		// Token: 0x04001A4A RID: 6730
		internal ILExceptionBlock[] handlers;

		// Token: 0x04001A4B RID: 6731
		internal int start;

		// Token: 0x04001A4C RID: 6732
		internal int len;

		// Token: 0x04001A4D RID: 6733
		internal Label end;
	}
}
