using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000308 RID: 776
	internal class TextSelectingManipulator
	{
		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x060015A3 RID: 5539 RVA: 0x0005CFC5 File Offset: 0x0005B1C5
		// (set) Token: 0x060015A4 RID: 5540 RVA: 0x0005CFD0 File Offset: 0x0005B1D0
		internal bool isClicking
		{
			get
			{
				return this.m_IsClicking;
			}
			set
			{
				bool flag = this.m_IsClicking == value;
				if (!flag)
				{
					this.m_IsClicking = value;
				}
			}
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x0005CFF4 File Offset: 0x0005B1F4
		public TextSelectingManipulator(TextElement textElement)
		{
			this.m_TextElement = textElement;
			this.m_SelectingUtilities = new TextSelectingUtilities(this.m_TextElement.uitkTextHandle);
			TextSelectingUtilities selectingUtilities = this.m_SelectingUtilities;
			selectingUtilities.OnCursorIndexChange = (Action)Delegate.Combine(selectingUtilities.OnCursorIndexChange, new Action(this.OnCursorIndexChange));
			TextSelectingUtilities selectingUtilities2 = this.m_SelectingUtilities;
			selectingUtilities2.OnSelectIndexChange = (Action)Delegate.Combine(selectingUtilities2.OnSelectIndexChange, new Action(this.OnSelectIndexChange));
			TextSelectingUtilities selectingUtilities3 = this.m_SelectingUtilities;
			selectingUtilities3.OnRevealCursorChange = (Action)Delegate.Combine(selectingUtilities3.OnRevealCursorChange, new Action(this.OnRevealCursor));
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x060015A6 RID: 5542 RVA: 0x0005D0AE File Offset: 0x0005B2AE
		// (set) Token: 0x060015A7 RID: 5543 RVA: 0x0005D0C2 File Offset: 0x0005B2C2
		internal int cursorIndex
		{
			get
			{
				TextSelectingUtilities selectingUtilities = this.m_SelectingUtilities;
				return (selectingUtilities != null) ? selectingUtilities.cursorIndex : (-1);
			}
			set
			{
				this.m_SelectingUtilities.cursorIndex = value;
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x060015A8 RID: 5544 RVA: 0x0005D0D1 File Offset: 0x0005B2D1
		// (set) Token: 0x060015A9 RID: 5545 RVA: 0x0005D0E5 File Offset: 0x0005B2E5
		internal int selectIndex
		{
			get
			{
				TextSelectingUtilities selectingUtilities = this.m_SelectingUtilities;
				return (selectingUtilities != null) ? selectingUtilities.selectIndex : (-1);
			}
			set
			{
				this.m_SelectingUtilities.selectIndex = value;
			}
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x0005D0F4 File Offset: 0x0005B2F4
		private void OnRevealCursor()
		{
			this.m_TextElement.IncrementVersion(VersionChangeType.Repaint);
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x0005D108 File Offset: 0x0005B308
		private void OnSelectIndexChange()
		{
			this.m_TextElement.IncrementVersion(VersionChangeType.Repaint);
			bool flag = this.HasSelection() && this.m_TextElement.focusController != null;
			if (flag)
			{
				this.m_TextElement.focusController.selectedTextElement = this.m_TextElement;
			}
			bool revealCursor = this.m_SelectingUtilities.revealCursor;
			if (revealCursor)
			{
				Action<bool> updateScrollOffset = this.m_TextElement.edition.UpdateScrollOffset;
				if (updateScrollOffset != null)
				{
					updateScrollOffset(false);
				}
			}
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x0005D188 File Offset: 0x0005B388
		private void OnCursorIndexChange()
		{
			this.m_TextElement.IncrementVersion(VersionChangeType.Repaint);
			bool flag = this.HasSelection() && this.m_TextElement.focusController != null;
			if (flag)
			{
				this.m_TextElement.focusController.selectedTextElement = this.m_TextElement;
			}
			bool revealCursor = this.m_SelectingUtilities.revealCursor;
			if (revealCursor)
			{
				Action<bool> updateScrollOffset = this.m_TextElement.edition.UpdateScrollOffset;
				if (updateScrollOffset != null)
				{
					updateScrollOffset(false);
				}
			}
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x0005D208 File Offset: 0x0005B408
		internal bool RevealCursor()
		{
			return this.m_SelectingUtilities.revealCursor;
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x0005D228 File Offset: 0x0005B428
		internal bool HasSelection()
		{
			return this.m_SelectingUtilities.hasSelection;
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x0005D248 File Offset: 0x0005B448
		internal bool HasFocus()
		{
			return this.m_TextElement.hasFocus;
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x0005D268 File Offset: 0x0005B468
		internal void ExecuteDefaultActionAtTarget(EventBase evt)
		{
			FocusEvent focusEvent = evt as FocusEvent;
			if (focusEvent == null)
			{
				BlurEvent blurEvent = evt as BlurEvent;
				if (blurEvent == null)
				{
					PointerDownEvent pointerDownEvent = evt as PointerDownEvent;
					if (pointerDownEvent == null)
					{
						KeyDownEvent keyDownEvent = evt as KeyDownEvent;
						if (keyDownEvent == null)
						{
							PointerMoveEvent pointerMoveEvent = evt as PointerMoveEvent;
							if (pointerMoveEvent == null)
							{
								PointerUpEvent pointerUpEvent = evt as PointerUpEvent;
								if (pointerUpEvent == null)
								{
									ValidateCommandEvent validateCommandEvent = evt as ValidateCommandEvent;
									if (validateCommandEvent == null)
									{
										ExecuteCommandEvent executeCommandEvent = evt as ExecuteCommandEvent;
										if (executeCommandEvent != null)
										{
											this.OnExecuteCommandEvent(executeCommandEvent);
										}
									}
									else
									{
										this.OnValidateCommandEvent(validateCommandEvent);
									}
								}
								else
								{
									this.OnPointerUpEvent(pointerUpEvent);
								}
							}
							else
							{
								this.OnPointerMoveEvent(pointerMoveEvent);
							}
						}
						else
						{
							this.OnKeyDown(keyDownEvent);
						}
					}
					else
					{
						this.OnPointerDownEvent(pointerDownEvent);
					}
				}
				else
				{
					this.OnBlurEvent(blurEvent);
				}
			}
			else
			{
				this.OnFocusEvent(focusEvent);
			}
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x0005D344 File Offset: 0x0005B544
		private void OnFocusEvent(FocusEvent evt)
		{
			this.selectAllOnMouseUp = false;
			bool flag = PointerDeviceState.GetPressedButtons(PointerId.mousePointerId) != 0 || (this.m_TextElement.panel.contextType == ContextType.Editor && Event.current == null);
			if (flag)
			{
				this.selectAllOnMouseUp = this.m_TextElement.selection.selectAllOnMouseUp;
			}
			this.m_SelectingUtilities.OnFocus(this.m_TextElement.selection.selectAllOnFocus);
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x0005D3BC File Offset: 0x0005B5BC
		private void OnBlurEvent(BlurEvent evt)
		{
			this.selectAllOnMouseUp = this.m_TextElement.selection.selectAllOnMouseUp;
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x0005D3D8 File Offset: 0x0005B5D8
		private void OnKeyDown(KeyDownEvent evt)
		{
			bool flag = !this.m_TextElement.hasFocus;
			if (!flag)
			{
				evt.GetEquivalentImguiEvent(this.m_ImguiEvent);
				bool flag2 = this.m_SelectingUtilities.HandleKeyEvent(this.m_ImguiEvent);
				if (flag2)
				{
					evt.StopPropagation();
				}
			}
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x0005D424 File Offset: 0x0005B624
		private void OnPointerDownEvent(PointerDownEvent evt)
		{
			Vector3 vector = evt.localPosition - this.m_TextElement.contentRect.min;
			bool flag = evt.button == 0;
			if (flag)
			{
				bool flag2 = evt.timestamp - this.m_LastMouseDownTimeStamp < (long)Event.GetDoubleClickTime();
				if (flag2)
				{
					this.m_ConsecutiveMouseDownCount++;
				}
				else
				{
					this.m_ConsecutiveMouseDownCount = 1;
				}
				bool flag3 = this.m_ConsecutiveMouseDownCount == 2 && this.m_TextElement.selection.doubleClickSelectsWord;
				if (flag3)
				{
					bool flag4 = this.cursorIndex == 0 && this.cursorIndex != this.selectIndex;
					if (flag4)
					{
						this.m_SelectingUtilities.MoveCursorToPosition_Internal(vector, evt.shiftKey);
					}
					this.m_SelectingUtilities.SelectCurrentWord();
					this.m_SelectingUtilities.MouseDragSelectsWholeWords(true);
					this.m_SelectingUtilities.DblClickSnap(TextEditor.DblClickSnapping.WORDS);
				}
				else
				{
					bool flag5 = this.m_ConsecutiveMouseDownCount == 3 && this.m_TextElement.selection.tripleClickSelectsLine;
					if (flag5)
					{
						this.m_SelectingUtilities.SelectCurrentParagraph();
						this.m_SelectingUtilities.MouseDragSelectsWholeWords(true);
						this.m_SelectingUtilities.DblClickSnap(TextEditor.DblClickSnapping.PARAGRAPHS);
					}
					else
					{
						this.m_SelectingUtilities.MoveCursorToPosition_Internal(vector, evt.shiftKey);
						Action<bool> updateScrollOffset = this.m_TextElement.edition.UpdateScrollOffset;
						if (updateScrollOffset != null)
						{
							updateScrollOffset(false);
						}
						this.m_SelectingUtilities.MouseDragSelectsWholeWords(false);
						this.m_SelectingUtilities.DblClickSnap(TextEditor.DblClickSnapping.WORDS);
					}
				}
				this.m_LastMouseDownTimeStamp = evt.timestamp;
				this.isClicking = true;
				this.m_TextElement.CapturePointer(evt.pointerId);
				this.m_ClickStartPosition = vector;
			}
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x0005D5F0 File Offset: 0x0005B7F0
		private void OnPointerMoveEvent(PointerMoveEvent evt)
		{
			bool flag = !this.isClicking;
			if (!flag)
			{
				Vector3 vector = evt.localPosition - this.m_TextElement.contentRect.min;
				this.m_Dragged = this.m_Dragged || this.MoveDistanceQualifiesForDrag(this.m_ClickStartPosition, vector);
				bool dragged = this.m_Dragged;
				if (dragged)
				{
					this.m_SelectingUtilities.SelectToPosition(vector);
					Action<bool> updateScrollOffset = this.m_TextElement.edition.UpdateScrollOffset;
					if (updateScrollOffset != null)
					{
						updateScrollOffset(false);
					}
					this.selectAllOnMouseUp = this.m_TextElement.selection.selectAllOnMouseUp && !this.m_SelectingUtilities.hasSelection;
				}
				evt.StopPropagation();
			}
		}

		// Token: 0x060015B6 RID: 5558 RVA: 0x0005D6C4 File Offset: 0x0005B8C4
		private void OnPointerUpEvent(PointerUpEvent evt)
		{
			bool flag = evt.button != 0 || !this.isClicking;
			if (!flag)
			{
				bool flag2 = this.selectAllOnMouseUp;
				if (flag2)
				{
					this.m_SelectingUtilities.SelectAll();
				}
				this.selectAllOnMouseUp = false;
				this.m_Dragged = false;
				this.isClicking = false;
				this.m_TextElement.ReleasePointer(evt.pointerId);
				evt.StopPropagation();
			}
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x0005D734 File Offset: 0x0005B934
		private void OnValidateCommandEvent(ValidateCommandEvent evt)
		{
			bool flag = !this.m_TextElement.hasFocus;
			if (!flag)
			{
				string commandName = evt.commandName;
				string text = commandName;
				if (!(text == "Cut") && !(text == "Paste") && !(text == "Delete") && !(text == "UndoRedoPerformed"))
				{
					if (!(text == "Copy"))
					{
						if (!(text == "SelectAll"))
						{
						}
					}
					else
					{
						bool flag2 = !this.m_SelectingUtilities.hasSelection;
						if (flag2)
						{
							return;
						}
					}
					evt.StopPropagation();
				}
			}
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x0005D7D0 File Offset: 0x0005B9D0
		private void OnExecuteCommandEvent(ExecuteCommandEvent evt)
		{
			bool flag = !this.m_TextElement.hasFocus;
			if (!flag)
			{
				string commandName = evt.commandName;
				string text = commandName;
				if (!(text == "OnLostFocus"))
				{
					if (!(text == "Copy"))
					{
						if (text == "SelectAll")
						{
							this.m_SelectingUtilities.SelectAll();
							evt.StopPropagation();
						}
					}
					else
					{
						this.m_SelectingUtilities.Copy();
						evt.StopPropagation();
					}
				}
				else
				{
					evt.StopPropagation();
				}
			}
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x0005D858 File Offset: 0x0005BA58
		private bool MoveDistanceQualifiesForDrag(Vector2 start, Vector2 current)
		{
			return (start - current).sqrMagnitude >= 16f;
		}

		// Token: 0x04000ADD RID: 2781
		internal TextSelectingUtilities m_SelectingUtilities;

		// Token: 0x04000ADE RID: 2782
		private bool selectAllOnMouseUp;

		// Token: 0x04000ADF RID: 2783
		private TextElement m_TextElement;

		// Token: 0x04000AE0 RID: 2784
		private Vector2 m_ClickStartPosition;

		// Token: 0x04000AE1 RID: 2785
		private bool m_Dragged;

		// Token: 0x04000AE2 RID: 2786
		private bool m_IsClicking;

		// Token: 0x04000AE3 RID: 2787
		private const int k_DragThresholdSqr = 16;

		// Token: 0x04000AE4 RID: 2788
		private int m_ConsecutiveMouseDownCount;

		// Token: 0x04000AE5 RID: 2789
		private long m_LastMouseDownTimeStamp = 0L;

		// Token: 0x04000AE6 RID: 2790
		private readonly Event m_ImguiEvent = new Event();
	}
}
