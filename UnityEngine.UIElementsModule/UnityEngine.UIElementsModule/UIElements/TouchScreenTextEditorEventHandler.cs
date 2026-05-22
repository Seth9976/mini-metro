using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020000C3 RID: 195
	internal class TouchScreenTextEditorEventHandler : TextEditorEventHandler
	{
		// Token: 0x060005B5 RID: 1461 RVA: 0x00019F6B File Offset: 0x0001816B
		public TouchScreenTextEditorEventHandler(TextElement textElement, TextEditingUtilities editingUtilities)
			: base(textElement, editingUtilities)
		{
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00019F8C File Offset: 0x0001818C
		private void PollTouchScreenKeyboard()
		{
			this.m_TouchKeyboardAllowsInPlaceEditing = TouchScreenKeyboard.isInPlaceEditingAllowed;
			bool flag = TouchScreenKeyboard.isSupported && !this.m_TouchKeyboardAllowsInPlaceEditing;
			if (flag)
			{
				bool flag2 = this.m_TouchKeyboardPoller == null;
				if (flag2)
				{
					TextElement textElement = this.textElement;
					this.m_TouchKeyboardPoller = ((textElement != null) ? textElement.schedule.Execute(new Action(this.DoPollTouchScreenKeyboard)).Every(100L) : null);
				}
				else
				{
					this.m_TouchKeyboardPoller.Resume();
				}
			}
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0001A00C File Offset: 0x0001820C
		private void DoPollTouchScreenKeyboard()
		{
			bool flag = this.editingUtilities.TouchScreenKeyboardShouldBeUsed();
			if (flag)
			{
				bool flag2 = this.textElement.m_TouchScreenKeyboard == null;
				if (!flag2)
				{
					ITextEdition edition = this.textElement.edition;
					TouchScreenKeyboard touchScreenKeyboard = this.textElement.m_TouchScreenKeyboard;
					string text = touchScreenKeyboard.text;
					bool flag3 = touchScreenKeyboard.status > TouchScreenKeyboard.Status.Visible;
					if (flag3)
					{
						bool flag4 = touchScreenKeyboard.status == TouchScreenKeyboard.Status.Canceled;
						if (flag4)
						{
							edition.RestoreValueAndText();
						}
						else
						{
							text = touchScreenKeyboard.text;
							bool flag5 = this.editingUtilities.text != text;
							if (flag5)
							{
								edition.UpdateText(text);
								this.textElement.uitkTextHandle.Update();
							}
						}
						this.CloseTouchScreenKeyboard();
						bool flag6 = !edition.isDelayed;
						if (flag6)
						{
							Action updateValueFromText = edition.UpdateValueFromText;
							if (updateValueFromText != null)
							{
								updateValueFromText();
							}
						}
						Action updateTextFromValue = edition.UpdateTextFromValue;
						if (updateTextFromValue != null)
						{
							updateTextFromValue();
						}
						this.textElement.Blur();
					}
					else
					{
						bool flag7 = this.editingUtilities.text == text;
						if (!flag7)
						{
							bool hideMobileInput = edition.hideMobileInput;
							if (hideMobileInput)
							{
								bool flag8 = this.editingUtilities.text != text;
								if (flag8)
								{
									bool flag9 = false;
									this.editingUtilities.text = "";
									foreach (char c in text)
									{
										bool flag10 = !edition.AcceptCharacter(c);
										if (flag10)
										{
											return;
										}
										bool flag11 = c > '\0';
										if (flag11)
										{
											TextEditingUtilities editingUtilities = this.editingUtilities;
											editingUtilities.text += c.ToString();
											flag9 = true;
										}
									}
									bool flag12 = flag9;
									if (flag12)
									{
										this.UpdateStringPositionFromKeyboard();
									}
									edition.UpdateText(this.editingUtilities.text);
									this.textElement.uitkTextHandle.Update();
								}
								else
								{
									bool flag13 = !this.m_IsClicking && touchScreenKeyboard != null && touchScreenKeyboard.canGetSelection;
									if (flag13)
									{
										this.UpdateStringPositionFromKeyboard();
									}
								}
							}
							else
							{
								edition.UpdateText(text);
								this.textElement.uitkTextHandle.Update();
							}
							bool flag14 = !edition.isDelayed;
							if (flag14)
							{
								Action updateValueFromText2 = edition.UpdateValueFromText;
								if (updateValueFromText2 != null)
								{
									updateValueFromText2();
								}
							}
							Action updateTextFromValue2 = edition.UpdateTextFromValue;
							if (updateTextFromValue2 != null)
							{
								updateTextFromValue2();
							}
							Action<bool> updateScrollOffset = this.textElement.edition.UpdateScrollOffset;
							if (updateScrollOffset != null)
							{
								updateScrollOffset(false);
							}
						}
					}
				}
			}
			else
			{
				this.CloseTouchScreenKeyboard();
			}
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001A2B8 File Offset: 0x000184B8
		private void UpdateStringPositionFromKeyboard()
		{
			bool flag = this.textElement.m_TouchScreenKeyboard == null;
			if (!flag)
			{
				RangeInt selection = this.textElement.m_TouchScreenKeyboard.selection;
				int start = selection.start;
				int end = selection.end;
				bool flag2 = this.textElement.selection.selectIndex != start;
				if (flag2)
				{
					this.textElement.selection.selectIndex = start;
				}
				bool flag3 = this.textElement.selection.cursorIndex != end;
				if (flag3)
				{
					this.textElement.selection.cursorIndex = end;
				}
			}
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001A358 File Offset: 0x00018558
		private void CloseTouchScreenKeyboard()
		{
			bool flag = this.textElement.m_TouchScreenKeyboard != null;
			if (flag)
			{
				this.textElement.m_TouchScreenKeyboard.active = false;
				this.textElement.m_TouchScreenKeyboard = null;
				IVisualElementScheduledItem touchKeyboardPoller = this.m_TouchKeyboardPoller;
				if (touchKeyboardPoller != null)
				{
					touchKeyboardPoller.Pause();
				}
				TouchScreenKeyboard.hideInput = true;
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001A3B4 File Offset: 0x000185B4
		private void OpenTouchScreenKeyboard()
		{
			ITextEdition edition = this.textElement.edition;
			TouchScreenKeyboard.hideInput = edition.hideMobileInput;
			this.textElement.m_TouchScreenKeyboard = TouchScreenKeyboard.Open(this.textElement.text, edition.keyboardType, !edition.isPassword && edition.autoCorrection, edition.multiline, edition.isPassword);
			bool hideMobileInput = edition.hideMobileInput;
			if (hideMobileInput)
			{
				int selectIndex = this.textElement.selection.selectIndex;
				int cursorIndex = this.textElement.selection.cursorIndex;
				int num = ((selectIndex < cursorIndex) ? (cursorIndex - selectIndex) : (selectIndex - cursorIndex));
				int num2 = ((selectIndex < cursorIndex) ? selectIndex : cursorIndex);
				this.textElement.m_TouchScreenKeyboard.selection = new RangeInt(num2, num);
			}
			else
			{
				TouchScreenKeyboard touchScreenKeyboard = this.textElement.m_TouchScreenKeyboard;
				string text = this.textElement.m_TouchScreenKeyboard.text;
				touchScreenKeyboard.selection = new RangeInt((text != null) ? text.Length : 0, 0);
			}
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0001A4B0 File Offset: 0x000186B0
		public override void ExecuteDefaultActionAtTarget(EventBase evt)
		{
			base.ExecuteDefaultActionAtTarget(evt);
			bool flag = !this.editingUtilities.TouchScreenKeyboardShouldBeUsed() || this.textElement.edition.isReadOnly;
			if (!flag)
			{
				if (!(evt is PointerDownEvent))
				{
					PointerUpEvent pointerUpEvent = evt as PointerUpEvent;
					if (pointerUpEvent == null)
					{
						if (!(evt is FocusInEvent))
						{
							FocusOutEvent focusOutEvent = evt as FocusOutEvent;
							if (focusOutEvent != null)
							{
								this.OnFocusOutEvent(focusOutEvent);
							}
						}
						else
						{
							this.OnFocusInEvent();
						}
					}
					else
					{
						this.OnPointerUpEvent(pointerUpEvent);
					}
				}
				else
				{
					this.OnPointerDownEvent();
				}
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001A544 File Offset: 0x00018744
		private void OnPointerDownEvent()
		{
			this.m_IsClicking = true;
			bool flag = this.textElement.m_TouchScreenKeyboard != null && this.textElement.edition.hideMobileInput;
			if (flag)
			{
				int num = this.textElement.selection.cursorIndex;
				string text = this.textElement.m_TouchScreenKeyboard.text;
				int num2 = ((text != null) ? text.Length : 0);
				bool flag2 = num < 0;
				if (flag2)
				{
					num = 0;
				}
				bool flag3 = num > num2;
				if (flag3)
				{
					num = num2;
				}
				this.textElement.m_TouchScreenKeyboard.selection = new RangeInt(num, 0);
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001A5DB File Offset: 0x000187DB
		private void OnPointerUpEvent(PointerUpEvent evt)
		{
			this.m_IsClicking = false;
			evt.StopPropagation();
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001A5EC File Offset: 0x000187EC
		private void OnFocusInEvent()
		{
			bool flag = this.textElement.m_TouchScreenKeyboard != null;
			if (!flag)
			{
				this.OpenTouchScreenKeyboard();
				bool flag2 = this.textElement.m_TouchScreenKeyboard != null;
				if (flag2)
				{
					this.PollTouchScreenKeyboard();
				}
				this.textElement.edition.SaveValueAndText();
				Action<bool> updateScrollOffset = this.textElement.edition.UpdateScrollOffset;
				if (updateScrollOffset != null)
				{
					updateScrollOffset(false);
				}
			}
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0001A65C File Offset: 0x0001885C
		private void OnFocusOutEvent(FocusOutEvent evt)
		{
			TextElement textElement = (TextElement)evt.target;
			TextElement textElement2 = textElement.focusController.m_LastPendingFocusedElement as TextElement;
			bool flag = textElement2 == textElement || textElement2 == null || textElement2.edition.keyboardType != textElement.edition.keyboardType || textElement2.edition.multiline != textElement.edition.multiline || textElement2.edition.hideMobileInput != textElement.edition.hideMobileInput;
			if (flag)
			{
				this.CloseTouchScreenKeyboard();
			}
			else
			{
				this.textElement.m_TouchScreenKeyboard = null;
				IVisualElementScheduledItem touchKeyboardPoller = this.m_TouchKeyboardPoller;
				if (touchKeyboardPoller != null)
				{
					touchKeyboardPoller.Pause();
				}
			}
		}

		// Token: 0x04000314 RID: 788
		private IVisualElementScheduledItem m_TouchKeyboardPoller = null;

		// Token: 0x04000315 RID: 789
		private bool m_TouchKeyboardAllowsInPlaceEditing = false;

		// Token: 0x04000316 RID: 790
		private bool m_IsClicking = false;
	}
}
