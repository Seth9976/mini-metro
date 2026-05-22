using System;
using System.Collections.Generic;
using UnityEngine.TextCore.Text;

namespace UnityEngine
{
	// Token: 0x02000026 RID: 38
	internal class TextSelectingUtilities
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00008701 File Offset: 0x00006901
		public bool hasSelection
		{
			get
			{
				return this.cursorIndex != this.selectIndex;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00008714 File Offset: 0x00006914
		// (set) Token: 0x0600017E RID: 382 RVA: 0x0000871C File Offset: 0x0000691C
		public bool revealCursor
		{
			get
			{
				return this.m_RevealCursor;
			}
			set
			{
				bool flag = this.m_RevealCursor != value;
				if (flag)
				{
					this.m_RevealCursor = value;
					Action onRevealCursorChange = this.OnRevealCursorChange;
					if (onRevealCursorChange != null)
					{
						onRevealCursorChange();
					}
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00008755 File Offset: 0x00006955
		private int m_CharacterCount
		{
			get
			{
				return this.m_TextHandle.textInfo.characterCount;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00008768 File Offset: 0x00006968
		private int characterCount
		{
			get
			{
				return (this.m_CharacterCount > 0 && this.m_TextHandle.textInfo.textElementInfo[this.m_CharacterCount - 1].character == '\u200b') ? (this.m_CharacterCount - 1) : this.m_CharacterCount;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000181 RID: 385 RVA: 0x000087B7 File Offset: 0x000069B7
		private TextElementInfo[] m_TextElementInfos
		{
			get
			{
				return this.m_TextHandle.textInfo.textElementInfo;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000182 RID: 386 RVA: 0x000087C9 File Offset: 0x000069C9
		// (set) Token: 0x06000183 RID: 387 RVA: 0x000087D8 File Offset: 0x000069D8
		public int cursorIndex
		{
			get
			{
				return this.EnsureValidCodePointIndex(this.m_CursorIndex);
			}
			set
			{
				bool flag = this.m_CursorIndex != value;
				if (flag)
				{
					this.SetCursorIndexWithoutNotify(value);
					Action onCursorIndexChange = this.OnCursorIndexChange;
					if (onCursorIndexChange != null)
					{
						onCursorIndexChange();
					}
				}
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00008812 File Offset: 0x00006A12
		internal void SetCursorIndexWithoutNotify(int index)
		{
			this.m_CursorIndex = index;
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000185 RID: 389 RVA: 0x0000881C File Offset: 0x00006A1C
		// (set) Token: 0x06000186 RID: 390 RVA: 0x0000882C File Offset: 0x00006A2C
		public int selectIndex
		{
			get
			{
				return this.EnsureValidCodePointIndex(this.m_SelectIndex);
			}
			set
			{
				bool flag = this.m_SelectIndex != value;
				if (flag)
				{
					this.SetSelectIndexWithoutNotify(value);
					Action onSelectIndexChange = this.OnSelectIndexChange;
					if (onSelectIndexChange != null)
					{
						onSelectIndexChange();
					}
				}
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00008866 File Offset: 0x00006A66
		internal void SetSelectIndexWithoutNotify(int index)
		{
			this.m_SelectIndex = index;
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00008870 File Offset: 0x00006A70
		public string selectedText
		{
			get
			{
				bool flag = this.cursorIndex == this.selectIndex;
				string text;
				if (flag)
				{
					text = "";
				}
				else
				{
					bool flag2 = this.cursorIndex < this.selectIndex;
					if (flag2)
					{
						text = this.m_TextHandle.Substring(this.cursorIndex, this.selectIndex - this.cursorIndex);
					}
					else
					{
						text = this.m_TextHandle.Substring(this.selectIndex, this.cursorIndex - this.selectIndex);
					}
				}
				return text;
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x000088F0 File Offset: 0x00006AF0
		public TextSelectingUtilities(TextHandle textHandle)
		{
			this.m_TextHandle = textHandle;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000894C File Offset: 0x00006B4C
		internal bool HandleKeyEvent(Event e)
		{
			this.InitKeyActions();
			EventModifiers modifiers = e.modifiers;
			e.modifiers &= ~EventModifiers.CapsLock;
			bool flag = TextSelectingUtilities.s_KeySelectOps.ContainsKey(e);
			bool flag2;
			if (flag)
			{
				TextSelectOp textSelectOp = TextSelectingUtilities.s_KeySelectOps[e];
				this.PerformOperation(textSelectOp);
				e.modifiers = modifiers;
				flag2 = true;
			}
			else
			{
				e.modifiers = modifiers;
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000089B8 File Offset: 0x00006BB8
		private bool PerformOperation(TextSelectOp operation)
		{
			switch (operation)
			{
			case TextSelectOp.SelectLeft:
				this.SelectLeft();
				return false;
			case TextSelectOp.SelectRight:
				this.SelectRight();
				return false;
			case TextSelectOp.SelectUp:
				this.SelectUp();
				return false;
			case TextSelectOp.SelectDown:
				this.SelectDown();
				return false;
			case TextSelectOp.SelectTextStart:
				this.SelectTextStart();
				return false;
			case TextSelectOp.SelectTextEnd:
				this.SelectTextEnd();
				return false;
			case TextSelectOp.ExpandSelectGraphicalLineStart:
				this.ExpandSelectGraphicalLineStart();
				return false;
			case TextSelectOp.ExpandSelectGraphicalLineEnd:
				this.ExpandSelectGraphicalLineEnd();
				return false;
			case TextSelectOp.SelectGraphicalLineStart:
				this.SelectGraphicalLineStart();
				return false;
			case TextSelectOp.SelectGraphicalLineEnd:
				this.SelectGraphicalLineEnd();
				return false;
			case TextSelectOp.SelectWordLeft:
				this.SelectWordLeft();
				return false;
			case TextSelectOp.SelectWordRight:
				this.SelectWordRight();
				return false;
			case TextSelectOp.SelectToEndOfPreviousWord:
				this.SelectToEndOfPreviousWord();
				return false;
			case TextSelectOp.SelectToStartOfNextWord:
				this.SelectToStartOfNextWord();
				return false;
			case TextSelectOp.SelectParagraphBackward:
				this.SelectParagraphBackward();
				return false;
			case TextSelectOp.SelectParagraphForward:
				this.SelectParagraphForward();
				return false;
			case TextSelectOp.Copy:
				this.Copy();
				return false;
			case TextSelectOp.SelectAll:
				this.SelectAll();
				return false;
			case TextSelectOp.SelectNone:
				this.SelectNone();
				return false;
			}
			Debug.Log("Unimplemented: " + operation.ToString());
			return false;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00008B10 File Offset: 0x00006D10
		private static void MapKey(string key, TextSelectOp action)
		{
			TextSelectingUtilities.s_KeySelectOps[Event.KeyboardEvent(key)] = action;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00008B28 File Offset: 0x00006D28
		private void InitKeyActions()
		{
			bool flag = TextSelectingUtilities.s_KeySelectOps != null;
			if (!flag)
			{
				TextSelectingUtilities.s_KeySelectOps = new Dictionary<Event, TextSelectOp>();
				TextSelectingUtilities.MapKey("#left", TextSelectOp.SelectLeft);
				TextSelectingUtilities.MapKey("#right", TextSelectOp.SelectRight);
				TextSelectingUtilities.MapKey("#up", TextSelectOp.SelectUp);
				TextSelectingUtilities.MapKey("#down", TextSelectOp.SelectDown);
				bool flag2 = SystemInfo.operatingSystemFamily == OperatingSystemFamily.MacOSX;
				if (flag2)
				{
					TextSelectingUtilities.MapKey("#home", TextSelectOp.SelectTextStart);
					TextSelectingUtilities.MapKey("#end", TextSelectOp.SelectTextEnd);
					TextSelectingUtilities.MapKey("#^left", TextSelectOp.ExpandSelectGraphicalLineStart);
					TextSelectingUtilities.MapKey("#^right", TextSelectOp.ExpandSelectGraphicalLineEnd);
					TextSelectingUtilities.MapKey("#^up", TextSelectOp.SelectParagraphBackward);
					TextSelectingUtilities.MapKey("#^down", TextSelectOp.SelectParagraphForward);
					TextSelectingUtilities.MapKey("#&left", TextSelectOp.SelectWordLeft);
					TextSelectingUtilities.MapKey("#&right", TextSelectOp.SelectWordRight);
					TextSelectingUtilities.MapKey("#&up", TextSelectOp.SelectParagraphBackward);
					TextSelectingUtilities.MapKey("#&down", TextSelectOp.SelectParagraphForward);
					TextSelectingUtilities.MapKey("#%left", TextSelectOp.ExpandSelectGraphicalLineStart);
					TextSelectingUtilities.MapKey("#%right", TextSelectOp.ExpandSelectGraphicalLineEnd);
					TextSelectingUtilities.MapKey("#%up", TextSelectOp.SelectTextStart);
					TextSelectingUtilities.MapKey("#%down", TextSelectOp.SelectTextEnd);
					TextSelectingUtilities.MapKey("%a", TextSelectOp.SelectAll);
					TextSelectingUtilities.MapKey("%c", TextSelectOp.Copy);
				}
				else
				{
					TextSelectingUtilities.MapKey("#^left", TextSelectOp.SelectToEndOfPreviousWord);
					TextSelectingUtilities.MapKey("#^right", TextSelectOp.SelectToStartOfNextWord);
					TextSelectingUtilities.MapKey("#^up", TextSelectOp.SelectParagraphBackward);
					TextSelectingUtilities.MapKey("#^down", TextSelectOp.SelectParagraphForward);
					TextSelectingUtilities.MapKey("#home", TextSelectOp.SelectGraphicalLineStart);
					TextSelectingUtilities.MapKey("#end", TextSelectOp.SelectGraphicalLineEnd);
					TextSelectingUtilities.MapKey("^a", TextSelectOp.SelectAll);
					TextSelectingUtilities.MapKey("^c", TextSelectOp.Copy);
					TextSelectingUtilities.MapKey("^insert", TextSelectOp.Copy);
				}
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00008CD5 File Offset: 0x00006ED5
		public void ClearCursorPos()
		{
			this.hasHorizontalCursorPos = false;
			this.iAltCursorPos = -1;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00008CE8 File Offset: 0x00006EE8
		public void OnFocus(bool selectAll = true)
		{
			if (selectAll)
			{
				this.SelectAll();
			}
			this.revealCursor = true;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00008D0A File Offset: 0x00006F0A
		public void SelectAll()
		{
			this.cursorIndex = 0;
			this.selectIndex = int.MaxValue;
			this.ClearCursorPos();
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00008D28 File Offset: 0x00006F28
		public void SelectNone()
		{
			this.selectIndex = this.cursorIndex;
			this.ClearCursorPos();
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00008D40 File Offset: 0x00006F40
		public void SelectLeft()
		{
			bool bJustSelected = this.m_bJustSelected;
			if (bJustSelected)
			{
				bool flag = this.cursorIndex > this.selectIndex;
				if (flag)
				{
					int cursorIndex = this.cursorIndex;
					this.cursorIndex = this.selectIndex;
					this.selectIndex = cursorIndex;
				}
			}
			this.m_bJustSelected = false;
			this.cursorIndex = this.PreviousCodePointIndex(this.cursorIndex);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00008DA4 File Offset: 0x00006FA4
		public void SelectRight()
		{
			bool bJustSelected = this.m_bJustSelected;
			if (bJustSelected)
			{
				bool flag = this.cursorIndex < this.selectIndex;
				if (flag)
				{
					int cursorIndex = this.cursorIndex;
					this.cursorIndex = this.selectIndex;
					this.selectIndex = cursorIndex;
				}
			}
			this.m_bJustSelected = false;
			this.cursorIndex = this.NextCodePointIndex(this.cursorIndex);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00008E06 File Offset: 0x00007006
		public void SelectUp()
		{
			this.cursorIndex = this.m_TextHandle.LineUpCharacterPosition(this.cursorIndex);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00008E21 File Offset: 0x00007021
		public void SelectDown()
		{
			this.cursorIndex = this.m_TextHandle.LineDownCharacterPosition(this.cursorIndex);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00008E3C File Offset: 0x0000703C
		public void SelectTextEnd()
		{
			this.cursorIndex = this.characterCount;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00008E4C File Offset: 0x0000704C
		public void SelectTextStart()
		{
			this.cursorIndex = 0;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00008E57 File Offset: 0x00007057
		public void SelectToStartOfNextWord()
		{
			this.ClearCursorPos();
			this.cursorIndex = this.FindStartOfNextWord(this.cursorIndex);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00008E74 File Offset: 0x00007074
		public void SelectToEndOfPreviousWord()
		{
			this.ClearCursorPos();
			this.cursorIndex = this.FindEndOfPreviousWord(this.cursorIndex);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00008E94 File Offset: 0x00007094
		public void SelectWordRight()
		{
			this.ClearCursorPos();
			int selectIndex = this.selectIndex;
			bool flag = this.cursorIndex < this.selectIndex;
			if (flag)
			{
				this.selectIndex = this.cursorIndex;
				this.MoveWordRight();
				this.selectIndex = selectIndex;
				this.cursorIndex = ((this.cursorIndex < this.selectIndex) ? this.cursorIndex : this.selectIndex);
			}
			else
			{
				this.selectIndex = this.cursorIndex;
				this.MoveWordRight();
				this.selectIndex = selectIndex;
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00008F20 File Offset: 0x00007120
		public void SelectWordLeft()
		{
			this.ClearCursorPos();
			int selectIndex = this.selectIndex;
			bool flag = this.cursorIndex > this.selectIndex;
			if (flag)
			{
				this.selectIndex = this.cursorIndex;
				this.MoveWordLeft();
				this.selectIndex = selectIndex;
				this.cursorIndex = ((this.cursorIndex > this.selectIndex) ? this.cursorIndex : this.selectIndex);
			}
			else
			{
				this.selectIndex = this.cursorIndex;
				this.MoveWordLeft();
				this.selectIndex = selectIndex;
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00008FAC File Offset: 0x000071AC
		public void SelectGraphicalLineStart()
		{
			this.ClearCursorPos();
			this.cursorIndex = this.GetGraphicalLineStart(this.cursorIndex);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00008FC9 File Offset: 0x000071C9
		public void SelectGraphicalLineEnd()
		{
			this.ClearCursorPos();
			this.cursorIndex = this.GetGraphicalLineEnd(this.cursorIndex);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00008FE8 File Offset: 0x000071E8
		public void SelectParagraphForward()
		{
			this.ClearCursorPos();
			bool flag = this.cursorIndex < this.selectIndex;
			bool flag2 = this.cursorIndex < this.characterCount;
			if (flag2)
			{
				this.cursorIndex = this.IndexOfEndOfLine(this.cursorIndex + 1);
				bool flag3 = flag && this.cursorIndex > this.selectIndex;
				if (flag3)
				{
					this.cursorIndex = this.selectIndex;
				}
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000905C File Offset: 0x0000725C
		public void SelectParagraphBackward()
		{
			this.ClearCursorPos();
			bool flag = this.cursorIndex > this.selectIndex;
			bool flag2 = this.cursorIndex > 1;
			if (flag2)
			{
				this.cursorIndex = this.m_TextHandle.LastIndexOf('\n', this.cursorIndex - 2) + 1;
				bool flag3 = flag && this.cursorIndex < this.selectIndex;
				if (flag3)
				{
					this.cursorIndex = this.selectIndex;
				}
			}
			else
			{
				this.selectIndex = (this.cursorIndex = 0);
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000090E8 File Offset: 0x000072E8
		public void SelectCurrentWord()
		{
			int cursorIndex = this.cursorIndex;
			bool flag = this.cursorIndex < this.selectIndex;
			if (flag)
			{
				this.cursorIndex = this.FindEndOfClassification(cursorIndex, TextSelectingUtilities.Direction.Backward);
				this.selectIndex = this.FindEndOfClassification(cursorIndex, TextSelectingUtilities.Direction.Forward);
			}
			else
			{
				this.cursorIndex = this.FindEndOfClassification(cursorIndex, TextSelectingUtilities.Direction.Forward);
				this.selectIndex = this.FindEndOfClassification(cursorIndex, TextSelectingUtilities.Direction.Backward);
			}
			this.ClearCursorPos();
			this.m_bJustSelected = true;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00009160 File Offset: 0x00007360
		public void SelectCurrentParagraph()
		{
			this.ClearCursorPos();
			int characterCount = this.characterCount;
			bool flag = this.cursorIndex < characterCount;
			if (flag)
			{
				this.cursorIndex = this.IndexOfEndOfLine(this.cursorIndex);
			}
			bool flag2 = this.selectIndex != 0;
			if (flag2)
			{
				this.selectIndex = this.m_TextHandle.LastIndexOf('\n', this.selectIndex - 1) + 1;
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x000091C8 File Offset: 0x000073C8
		public void MoveRight()
		{
			this.ClearCursorPos();
			bool flag = this.selectIndex == this.cursorIndex;
			if (flag)
			{
				this.cursorIndex = this.NextCodePointIndex(this.cursorIndex);
				this.selectIndex = this.cursorIndex;
			}
			else
			{
				bool flag2 = this.selectIndex > this.cursorIndex;
				if (flag2)
				{
					this.cursorIndex = this.selectIndex;
				}
				else
				{
					this.selectIndex = this.cursorIndex;
				}
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00009244 File Offset: 0x00007444
		public void MoveLeft()
		{
			bool flag = this.selectIndex == this.cursorIndex;
			if (flag)
			{
				this.cursorIndex = this.PreviousCodePointIndex(this.cursorIndex);
				this.selectIndex = this.cursorIndex;
			}
			else
			{
				bool flag2 = this.selectIndex > this.cursorIndex;
				if (flag2)
				{
					this.selectIndex = this.cursorIndex;
				}
				else
				{
					this.cursorIndex = this.selectIndex;
				}
			}
			this.ClearCursorPos();
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000092C0 File Offset: 0x000074C0
		public void MoveUp()
		{
			bool flag = this.selectIndex < this.cursorIndex;
			if (flag)
			{
				this.selectIndex = this.cursorIndex;
			}
			else
			{
				this.cursorIndex = this.selectIndex;
			}
			this.cursorIndex = (this.selectIndex = this.m_TextHandle.LineUpCharacterPosition(this.cursorIndex));
			bool flag2 = this.cursorIndex <= 0;
			if (flag2)
			{
				this.ClearCursorPos();
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00009338 File Offset: 0x00007538
		public void MoveDown()
		{
			bool flag = this.selectIndex > this.cursorIndex;
			if (flag)
			{
				this.selectIndex = this.cursorIndex;
			}
			else
			{
				this.cursorIndex = this.selectIndex;
			}
			this.cursorIndex = (this.selectIndex = this.m_TextHandle.LineDownCharacterPosition(this.cursorIndex));
			bool flag2 = this.cursorIndex == this.characterCount;
			if (flag2)
			{
				this.ClearCursorPos();
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000093B0 File Offset: 0x000075B0
		public void MoveLineStart()
		{
			int num = ((this.selectIndex < this.cursorIndex) ? this.selectIndex : this.cursorIndex);
			int num2 = num;
			while (num2-- != 0)
			{
				bool flag = this.m_TextElementInfos[num2].character == '\n';
				if (flag)
				{
					this.selectIndex = (this.cursorIndex = num2 + 1);
					return;
				}
			}
			this.selectIndex = (this.cursorIndex = 0);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00009430 File Offset: 0x00007630
		public void MoveLineEnd()
		{
			int num = ((this.selectIndex > this.cursorIndex) ? this.selectIndex : this.cursorIndex);
			int i = num;
			int characterCount = this.characterCount;
			while (i < characterCount)
			{
				bool flag = this.m_TextElementInfos[i].character == '\n';
				if (flag)
				{
					this.selectIndex = (this.cursorIndex = i);
					return;
				}
				i++;
			}
			this.selectIndex = (this.cursorIndex = characterCount);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000094BC File Offset: 0x000076BC
		public void MoveGraphicalLineStart()
		{
			this.cursorIndex = (this.selectIndex = this.GetGraphicalLineStart((this.cursorIndex < this.selectIndex) ? this.cursorIndex : this.selectIndex));
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00009500 File Offset: 0x00007700
		public void MoveGraphicalLineEnd()
		{
			this.cursorIndex = (this.selectIndex = this.GetGraphicalLineEnd((this.cursorIndex > this.selectIndex) ? this.cursorIndex : this.selectIndex));
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00009544 File Offset: 0x00007744
		public void MoveTextStart()
		{
			this.selectIndex = (this.cursorIndex = 0);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00009564 File Offset: 0x00007764
		public void MoveTextEnd()
		{
			this.selectIndex = (this.cursorIndex = this.characterCount);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000958C File Offset: 0x0000778C
		public void MoveParagraphForward()
		{
			this.cursorIndex = ((this.cursorIndex > this.selectIndex) ? this.cursorIndex : this.selectIndex);
			bool flag = this.cursorIndex < this.characterCount;
			if (flag)
			{
				this.selectIndex = (this.cursorIndex = this.IndexOfEndOfLine(this.cursorIndex + 1));
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000095F0 File Offset: 0x000077F0
		public void MoveParagraphBackward()
		{
			this.cursorIndex = ((this.cursorIndex < this.selectIndex) ? this.cursorIndex : this.selectIndex);
			bool flag = this.cursorIndex > 1;
			if (flag)
			{
				this.selectIndex = (this.cursorIndex = this.m_TextHandle.LastIndexOf('\n', this.cursorIndex - 2) + 1);
			}
			else
			{
				this.selectIndex = (this.cursorIndex = 0);
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000966C File Offset: 0x0000786C
		public void MoveWordRight()
		{
			this.cursorIndex = ((this.cursorIndex > this.selectIndex) ? this.cursorIndex : this.selectIndex);
			this.cursorIndex = (this.selectIndex = this.FindNextSeperator(this.cursorIndex));
			this.ClearCursorPos();
		}

		// Token: 0x060001AF RID: 431 RVA: 0x000096C4 File Offset: 0x000078C4
		public void MoveToStartOfNextWord()
		{
			this.ClearCursorPos();
			bool flag = this.cursorIndex != this.selectIndex;
			if (flag)
			{
				this.MoveRight();
			}
			else
			{
				this.cursorIndex = (this.selectIndex = this.FindStartOfNextWord(this.cursorIndex));
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00009718 File Offset: 0x00007918
		public void MoveToEndOfPreviousWord()
		{
			this.ClearCursorPos();
			bool flag = this.cursorIndex != this.selectIndex;
			if (flag)
			{
				this.MoveLeft();
			}
			else
			{
				this.cursorIndex = (this.selectIndex = this.FindEndOfPreviousWord(this.cursorIndex));
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000976C File Offset: 0x0000796C
		public void MoveWordLeft()
		{
			this.cursorIndex = ((this.cursorIndex < this.selectIndex) ? this.cursorIndex : this.selectIndex);
			this.cursorIndex = this.FindPrevSeperator(this.cursorIndex);
			this.selectIndex = this.cursorIndex;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000097C0 File Offset: 0x000079C0
		public void MouseDragSelectsWholeWords(bool on)
		{
			this.m_MouseDragSelectsWholeWords = on;
			this.m_DblClickInitPosStart = ((this.cursorIndex < this.selectIndex) ? this.cursorIndex : this.selectIndex);
			this.m_DblClickInitPosEnd = ((this.cursorIndex < this.selectIndex) ? this.selectIndex : this.cursorIndex);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000981C File Offset: 0x00007A1C
		public void ExpandSelectGraphicalLineStart()
		{
			this.ClearCursorPos();
			bool flag = this.cursorIndex < this.selectIndex;
			if (flag)
			{
				this.cursorIndex = this.GetGraphicalLineStart(this.cursorIndex);
			}
			else
			{
				int cursorIndex = this.cursorIndex;
				this.cursorIndex = this.GetGraphicalLineStart(this.selectIndex);
				this.selectIndex = cursorIndex;
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000987C File Offset: 0x00007A7C
		public void ExpandSelectGraphicalLineEnd()
		{
			this.ClearCursorPos();
			bool flag = this.cursorIndex > this.selectIndex;
			if (flag)
			{
				this.cursorIndex = this.GetGraphicalLineEnd(this.cursorIndex);
			}
			else
			{
				int cursorIndex = this.cursorIndex;
				this.cursorIndex = this.GetGraphicalLineEnd(this.selectIndex);
				this.selectIndex = cursorIndex;
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x000098DC File Offset: 0x00007ADC
		public void DblClickSnap(TextEditor.DblClickSnapping snapping)
		{
			this.dblClickSnap = snapping;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000098E8 File Offset: 0x00007AE8
		protected internal void MoveCursorToPosition_Internal(Vector2 cursorPosition, bool shift)
		{
			this.selectIndex = this.m_TextHandle.GetCursorIndexFromPosition(cursorPosition, true);
			bool flag = !shift;
			if (flag)
			{
				this.cursorIndex = this.selectIndex;
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00009924 File Offset: 0x00007B24
		public void SelectToPosition(Vector2 cursorPosition)
		{
			bool flag = this.characterCount == 0;
			if (!flag)
			{
				bool flag2 = !this.m_MouseDragSelectsWholeWords;
				if (flag2)
				{
					this.cursorIndex = this.m_TextHandle.GetCursorIndexFromPosition(cursorPosition, true);
				}
				else
				{
					int num = this.m_TextHandle.GetCursorIndexFromPosition(cursorPosition, true);
					num = this.EnsureValidCodePointIndex(num);
					bool flag3 = this.dblClickSnap == TextEditor.DblClickSnapping.WORDS;
					if (flag3)
					{
						bool flag4 = num <= this.m_DblClickInitPosStart;
						if (flag4)
						{
							this.cursorIndex = this.FindEndOfClassification(num, TextSelectingUtilities.Direction.Backward);
							this.selectIndex = this.FindEndOfClassification(this.m_DblClickInitPosEnd - 1, TextSelectingUtilities.Direction.Forward);
						}
						else
						{
							bool flag5 = num >= this.m_DblClickInitPosEnd;
							if (flag5)
							{
								this.cursorIndex = this.FindEndOfClassification(num - 1, TextSelectingUtilities.Direction.Forward);
								this.selectIndex = this.FindEndOfClassification(this.m_DblClickInitPosStart + 1, TextSelectingUtilities.Direction.Backward);
							}
							else
							{
								this.cursorIndex = this.m_DblClickInitPosStart;
								this.selectIndex = this.m_DblClickInitPosEnd;
							}
						}
					}
					else
					{
						bool flag6 = num <= this.m_DblClickInitPosStart;
						if (flag6)
						{
							bool flag7 = num > 0;
							if (flag7)
							{
								this.cursorIndex = this.m_TextHandle.LastIndexOf('\n', Mathf.Max(0, num - 1)) + 1;
							}
							else
							{
								this.cursorIndex = 0;
							}
							this.selectIndex = this.m_TextHandle.LastIndexOf('\n', Mathf.Min(this.characterCount - 1, this.m_DblClickInitPosEnd + 1));
						}
						else
						{
							bool flag8 = num >= this.m_DblClickInitPosEnd;
							if (flag8)
							{
								bool flag9 = num < this.characterCount;
								if (flag9)
								{
									this.cursorIndex = this.IndexOfEndOfLine(num);
								}
								else
								{
									this.cursorIndex = this.characterCount;
								}
								this.selectIndex = this.m_TextHandle.LastIndexOf('\n', Mathf.Max(0, this.m_DblClickInitPosEnd - 2)) + 1;
							}
							else
							{
								this.cursorIndex = this.m_DblClickInitPosStart;
								this.selectIndex = this.m_DblClickInitPosEnd;
							}
						}
					}
				}
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00009B28 File Offset: 0x00007D28
		private int FindNextSeperator(int startPos)
		{
			int characterCount = this.characterCount;
			while (startPos < characterCount && this.ClassifyChar(startPos) > TextSelectingUtilities.CharacterType.LetterLike)
			{
				startPos = this.NextCodePointIndex(startPos);
			}
			while (startPos < characterCount && this.ClassifyChar(startPos) == TextSelectingUtilities.CharacterType.LetterLike)
			{
				startPos = this.NextCodePointIndex(startPos);
			}
			return startPos;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00009B84 File Offset: 0x00007D84
		private int FindPrevSeperator(int startPos)
		{
			startPos = this.PreviousCodePointIndex(startPos);
			while (startPos > 0 && this.ClassifyChar(startPos) > TextSelectingUtilities.CharacterType.LetterLike)
			{
				startPos = this.PreviousCodePointIndex(startPos);
			}
			bool flag = startPos == 0;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				while (startPos > 0 && this.ClassifyChar(startPos) == TextSelectingUtilities.CharacterType.LetterLike)
				{
					startPos = this.PreviousCodePointIndex(startPos);
				}
				bool flag2 = this.ClassifyChar(startPos) == TextSelectingUtilities.CharacterType.LetterLike;
				if (flag2)
				{
					num = startPos;
				}
				else
				{
					num = this.NextCodePointIndex(startPos);
				}
			}
			return num;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00009C08 File Offset: 0x00007E08
		public int FindStartOfNextWord(int p)
		{
			int characterCount = this.characterCount;
			bool flag = p == characterCount;
			int num;
			if (flag)
			{
				num = p;
			}
			else
			{
				TextSelectingUtilities.CharacterType characterType = this.ClassifyChar(p);
				bool flag2 = characterType != TextSelectingUtilities.CharacterType.WhiteSpace;
				if (flag2)
				{
					p = this.NextCodePointIndex(p);
					while (p < characterCount && this.ClassifyChar(p) == characterType)
					{
						p = this.NextCodePointIndex(p);
					}
				}
				else
				{
					bool flag3 = this.m_TextElementInfos[p].character == '\t' || this.m_TextElementInfos[p].character == '\n';
					if (flag3)
					{
						return this.NextCodePointIndex(p);
					}
				}
				bool flag4 = p == characterCount;
				if (flag4)
				{
					num = p;
				}
				else
				{
					bool flag5 = this.m_TextElementInfos[p].character == ' ';
					if (flag5)
					{
						while (p < characterCount && this.ClassifyChar(p) == TextSelectingUtilities.CharacterType.WhiteSpace)
						{
							p = this.NextCodePointIndex(p);
						}
					}
					else
					{
						bool flag6 = this.m_TextElementInfos[p].character == '\t' || this.m_TextElementInfos[p].character == '\n';
						if (flag6)
						{
							return p;
						}
					}
					num = p;
				}
			}
			return num;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00009D40 File Offset: 0x00007F40
		public int FindEndOfPreviousWord(int p)
		{
			bool flag = p == 0;
			int num;
			if (flag)
			{
				num = p;
			}
			else
			{
				p = this.PreviousCodePointIndex(p);
				while (p > 0 && this.m_TextElementInfos[p].character == ' ')
				{
					p = this.PreviousCodePointIndex(p);
				}
				TextSelectingUtilities.CharacterType characterType = this.ClassifyChar(p);
				bool flag2 = characterType != TextSelectingUtilities.CharacterType.WhiteSpace;
				if (flag2)
				{
					while (p > 0 && this.ClassifyChar(this.PreviousCodePointIndex(p)) == characterType)
					{
						p = this.PreviousCodePointIndex(p);
					}
				}
				num = p;
			}
			return num;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00009DD4 File Offset: 0x00007FD4
		private int FindEndOfClassification(int p, TextSelectingUtilities.Direction dir)
		{
			bool flag = this.characterCount == 0;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				bool flag2 = p == this.characterCount;
				if (flag2)
				{
					p = this.PreviousCodePointIndex(p);
				}
				TextSelectingUtilities.CharacterType characterType = this.ClassifyChar(p);
				bool flag3 = characterType == TextSelectingUtilities.CharacterType.NewLine;
				if (flag3)
				{
					num = p;
				}
				else
				{
					for (;;)
					{
						if (dir != TextSelectingUtilities.Direction.Forward)
						{
							if (dir == TextSelectingUtilities.Direction.Backward)
							{
								p = this.PreviousCodePointIndex(p);
								bool flag4 = p == 0;
								if (flag4)
								{
									break;
								}
							}
						}
						else
						{
							p = this.NextCodePointIndex(p);
							bool flag5 = p == this.characterCount;
							if (flag5)
							{
								goto Block_8;
							}
						}
						if (this.ClassifyChar(p) != characterType)
						{
							goto Block_9;
						}
					}
					return (this.ClassifyChar(0) == characterType) ? 0 : this.NextCodePointIndex(0);
					Block_8:
					return this.characterCount;
					Block_9:
					bool flag6 = dir == TextSelectingUtilities.Direction.Forward;
					if (flag6)
					{
						num = p;
					}
					else
					{
						num = this.NextCodePointIndex(p);
					}
				}
			}
			return num;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00009EB4 File Offset: 0x000080B4
		private int ClampTextIndex(int index)
		{
			return Mathf.Clamp(index, 0, this.characterCount);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00009ED4 File Offset: 0x000080D4
		internal int EnsureValidCodePointIndex(int index)
		{
			index = this.ClampTextIndex(index);
			bool flag = !this.IsValidCodePointIndex(index);
			if (flag)
			{
				index = this.NextCodePointIndex(index);
			}
			return index;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00009F08 File Offset: 0x00008108
		private bool IsValidCodePointIndex(int index)
		{
			bool flag = index < 0 || index > this.characterCount;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = index == 0 || index == this.characterCount;
				flag2 = flag3 || !char.IsLowSurrogate(this.m_TextElementInfos[index].character);
			}
			return flag2;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00009F64 File Offset: 0x00008164
		private int IndexOfEndOfLine(int startIndex)
		{
			int num = this.m_TextHandle.IndexOf('\n', startIndex);
			return (num != -1) ? num : this.characterCount;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00009F94 File Offset: 0x00008194
		public int PreviousCodePointIndex(int index)
		{
			bool flag = index > 0;
			if (flag)
			{
				index--;
			}
			while (index > 0 && char.IsLowSurrogate(this.m_TextElementInfos[index].character))
			{
				index--;
			}
			return index;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00009FDC File Offset: 0x000081DC
		public int NextCodePointIndex(int index)
		{
			bool flag = index < this.characterCount;
			if (flag)
			{
				index++;
			}
			while (index < this.characterCount && char.IsLowSurrogate(this.m_TextElementInfos[index].character))
			{
				index++;
			}
			return index;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000A030 File Offset: 0x00008230
		private int GetGraphicalLineStart(int p)
		{
			Vector2 cursorPositionFromStringIndexUsingLineHeight = this.m_TextHandle.GetCursorPositionFromStringIndexUsingLineHeight(p, false, true);
			cursorPositionFromStringIndexUsingLineHeight.y -= 1f / GUIUtility.pixelsPerPoint;
			cursorPositionFromStringIndexUsingLineHeight.x = 0f;
			return this.m_TextHandle.GetCursorIndexFromPosition(cursorPositionFromStringIndexUsingLineHeight, true);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000A080 File Offset: 0x00008280
		private int GetGraphicalLineEnd(int p)
		{
			Vector2 cursorPositionFromStringIndexUsingLineHeight = this.m_TextHandle.GetCursorPositionFromStringIndexUsingLineHeight(p, false, true);
			cursorPositionFromStringIndexUsingLineHeight.y -= 1f / GUIUtility.pixelsPerPoint;
			cursorPositionFromStringIndexUsingLineHeight.x += 5000f;
			return this.m_TextHandle.GetCursorIndexFromPosition(cursorPositionFromStringIndexUsingLineHeight, true);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000A0D4 File Offset: 0x000082D4
		public void Copy()
		{
			bool flag = this.selectIndex == this.cursorIndex;
			if (!flag)
			{
				GUIUtility.systemCopyBuffer = this.selectedText;
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000A104 File Offset: 0x00008304
		private TextSelectingUtilities.CharacterType ClassifyChar(int index)
		{
			char character = this.m_TextElementInfos[index].character;
			bool flag = character == '\n';
			TextSelectingUtilities.CharacterType characterType;
			if (flag)
			{
				characterType = TextSelectingUtilities.CharacterType.NewLine;
			}
			else
			{
				bool flag2 = char.IsWhiteSpace(character);
				if (flag2)
				{
					characterType = TextSelectingUtilities.CharacterType.WhiteSpace;
				}
				else
				{
					bool flag3 = char.IsLetterOrDigit(character) || this.m_TextElementInfos[index].character == '\'';
					if (flag3)
					{
						characterType = TextSelectingUtilities.CharacterType.LetterLike;
					}
					else
					{
						characterType = TextSelectingUtilities.CharacterType.Symbol;
					}
				}
			}
			return characterType;
		}

		// Token: 0x04000131 RID: 305
		public TextEditor.DblClickSnapping dblClickSnap = TextEditor.DblClickSnapping.WORDS;

		// Token: 0x04000132 RID: 306
		public int iAltCursorPos = -1;

		// Token: 0x04000133 RID: 307
		public bool hasHorizontalCursorPos = false;

		// Token: 0x04000134 RID: 308
		private bool m_bJustSelected = false;

		// Token: 0x04000135 RID: 309
		private bool m_MouseDragSelectsWholeWords = false;

		// Token: 0x04000136 RID: 310
		private int m_DblClickInitPosStart = 0;

		// Token: 0x04000137 RID: 311
		private int m_DblClickInitPosEnd = 0;

		// Token: 0x04000138 RID: 312
		private TextHandle m_TextHandle;

		// Token: 0x04000139 RID: 313
		private const int kMoveDownHeight = 5;

		// Token: 0x0400013A RID: 314
		private const char kNewLineChar = '\n';

		// Token: 0x0400013B RID: 315
		private bool m_RevealCursor;

		// Token: 0x0400013C RID: 316
		private int m_CursorIndex = 0;

		// Token: 0x0400013D RID: 317
		internal int m_SelectIndex = 0;

		// Token: 0x0400013E RID: 318
		private static Dictionary<Event, TextSelectOp> s_KeySelectOps;

		// Token: 0x0400013F RID: 319
		internal Action OnCursorIndexChange;

		// Token: 0x04000140 RID: 320
		internal Action OnSelectIndexChange;

		// Token: 0x04000141 RID: 321
		internal Action OnRevealCursorChange;

		// Token: 0x02000027 RID: 39
		private enum CharacterType
		{
			// Token: 0x04000143 RID: 323
			LetterLike,
			// Token: 0x04000144 RID: 324
			Symbol,
			// Token: 0x04000145 RID: 325
			Symbol2,
			// Token: 0x04000146 RID: 326
			WhiteSpace,
			// Token: 0x04000147 RID: 327
			NewLine
		}

		// Token: 0x02000028 RID: 40
		private enum Direction
		{
			// Token: 0x04000149 RID: 329
			Forward,
			// Token: 0x0400014A RID: 330
			Backward
		}
	}
}
