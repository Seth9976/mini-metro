using System;

namespace System.Security.Util
{
	// Token: 0x0200031F RID: 799
	internal sealed class TokenizerStream
	{
		// Token: 0x06001C06 RID: 7174 RVA: 0x0006E8FA File Offset: 0x0006CAFA
		internal TokenizerStream()
		{
			this.m_countTokens = 0;
			this.m_headTokens = new TokenizerShortBlock();
			this.m_headStrings = new TokenizerStringBlock();
			this.Reset();
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x0006E928 File Offset: 0x0006CB28
		internal void AddToken(short token)
		{
			if (this.m_currentTokens.m_block.Length <= this.m_indexTokens)
			{
				this.m_currentTokens.m_next = new TokenizerShortBlock();
				this.m_currentTokens = this.m_currentTokens.m_next;
				this.m_indexTokens = 0;
			}
			this.m_countTokens++;
			short[] block = this.m_currentTokens.m_block;
			int indexTokens = this.m_indexTokens;
			this.m_indexTokens = indexTokens + 1;
			block[indexTokens] = token;
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x0006E9A0 File Offset: 0x0006CBA0
		internal void AddString(string str)
		{
			if (this.m_currentStrings.m_block.Length <= this.m_indexStrings)
			{
				this.m_currentStrings.m_next = new TokenizerStringBlock();
				this.m_currentStrings = this.m_currentStrings.m_next;
				this.m_indexStrings = 0;
			}
			string[] block = this.m_currentStrings.m_block;
			int indexStrings = this.m_indexStrings;
			this.m_indexStrings = indexStrings + 1;
			block[indexStrings] = str;
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x0006EA08 File Offset: 0x0006CC08
		internal void Reset()
		{
			this.m_lastTokens = null;
			this.m_currentTokens = this.m_headTokens;
			this.m_currentStrings = this.m_headStrings;
			this.m_indexTokens = 0;
			this.m_indexStrings = 0;
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x0006EA38 File Offset: 0x0006CC38
		internal short GetNextFullToken()
		{
			if (this.m_currentTokens.m_block.Length <= this.m_indexTokens)
			{
				this.m_lastTokens = this.m_currentTokens;
				this.m_currentTokens = this.m_currentTokens.m_next;
				this.m_indexTokens = 0;
			}
			short[] block = this.m_currentTokens.m_block;
			int indexTokens = this.m_indexTokens;
			this.m_indexTokens = indexTokens + 1;
			return block[indexTokens];
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x0006EA9B File Offset: 0x0006CC9B
		internal short GetNextToken()
		{
			return this.GetNextFullToken() & 255;
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x0006EAAC File Offset: 0x0006CCAC
		internal string GetNextString()
		{
			if (this.m_currentStrings.m_block.Length <= this.m_indexStrings)
			{
				this.m_currentStrings = this.m_currentStrings.m_next;
				this.m_indexStrings = 0;
			}
			string[] block = this.m_currentStrings.m_block;
			int indexStrings = this.m_indexStrings;
			this.m_indexStrings = indexStrings + 1;
			return block[indexStrings];
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x0006EB03 File Offset: 0x0006CD03
		internal void ThrowAwayNextString()
		{
			this.GetNextString();
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x0006EB0C File Offset: 0x0006CD0C
		internal void TagLastToken(short tag)
		{
			if (this.m_indexTokens == 0)
			{
				this.m_lastTokens.m_block[this.m_lastTokens.m_block.Length - 1] = (short)((ushort)this.m_lastTokens.m_block[this.m_lastTokens.m_block.Length - 1] | (ushort)tag);
				return;
			}
			this.m_currentTokens.m_block[this.m_indexTokens - 1] = (short)((ushort)this.m_currentTokens.m_block[this.m_indexTokens - 1] | (ushort)tag);
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x0006EB8A File Offset: 0x0006CD8A
		internal int GetTokenCount()
		{
			return this.m_countTokens;
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x0006EB94 File Offset: 0x0006CD94
		internal void GoToPosition(int position)
		{
			this.Reset();
			for (int i = 0; i < position; i++)
			{
				if (this.GetNextToken() == 3)
				{
					this.ThrowAwayNextString();
				}
			}
		}

		// Token: 0x04000DC9 RID: 3529
		private int m_countTokens;

		// Token: 0x04000DCA RID: 3530
		private TokenizerShortBlock m_headTokens;

		// Token: 0x04000DCB RID: 3531
		private TokenizerShortBlock m_lastTokens;

		// Token: 0x04000DCC RID: 3532
		private TokenizerShortBlock m_currentTokens;

		// Token: 0x04000DCD RID: 3533
		private int m_indexTokens;

		// Token: 0x04000DCE RID: 3534
		private TokenizerStringBlock m_headStrings;

		// Token: 0x04000DCF RID: 3535
		private TokenizerStringBlock m_currentStrings;

		// Token: 0x04000DD0 RID: 3536
		private int m_indexStrings;
	}
}
