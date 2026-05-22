using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020000BA RID: 186
	internal class KeyboardTextEditorEventHandler : TextEditorEventHandler
	{
		// Token: 0x06000555 RID: 1365 RVA: 0x00017EA1 File Offset: 0x000160A1
		public KeyboardTextEditorEventHandler(TextElement textElement, TextEditingUtilities editingUtilities)
			: base(textElement, editingUtilities)
		{
			editingUtilities.multiline = textElement.edition.multiline;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00017ECC File Offset: 0x000160CC
		public override void ExecuteDefaultActionAtTarget(EventBase evt)
		{
			base.ExecuteDefaultActionAtTarget(evt);
			FocusEvent focusEvent = evt as FocusEvent;
			if (focusEvent == null)
			{
				BlurEvent blurEvent = evt as BlurEvent;
				if (blurEvent == null)
				{
					KeyDownEvent keyDownEvent = evt as KeyDownEvent;
					if (keyDownEvent == null)
					{
						ValidateCommandEvent validateCommandEvent = evt as ValidateCommandEvent;
						if (validateCommandEvent == null)
						{
							ExecuteCommandEvent executeCommandEvent = evt as ExecuteCommandEvent;
							if (executeCommandEvent == null)
							{
								NavigationMoveEvent navigationMoveEvent = evt as NavigationMoveEvent;
								if (navigationMoveEvent == null)
								{
									NavigationSubmitEvent navigationSubmitEvent = evt as NavigationSubmitEvent;
									if (navigationSubmitEvent == null)
									{
										NavigationCancelEvent navigationCancelEvent = evt as NavigationCancelEvent;
										if (navigationCancelEvent != null)
										{
											this.OnNavigationEvent<NavigationCancelEvent>(navigationCancelEvent);
										}
									}
									else
									{
										this.OnNavigationEvent<NavigationSubmitEvent>(navigationSubmitEvent);
									}
								}
								else
								{
									this.OnNavigationEvent<NavigationMoveEvent>(navigationMoveEvent);
								}
							}
							else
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
						this.OnKeyDown(keyDownEvent);
					}
				}
				else
				{
					this.OnBlur(blurEvent);
				}
			}
			else
			{
				this.OnFocus(focusEvent);
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00017FAF File Offset: 0x000161AF
		private void OnFocus(FocusEvent _)
		{
			GUIUtility.imeCompositionMode = IMECompositionMode.On;
			this.textElement.edition.SaveValueAndText();
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00017FCA File Offset: 0x000161CA
		private void OnBlur(BlurEvent _)
		{
			GUIUtility.imeCompositionMode = IMECompositionMode.Auto;
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00017FD4 File Offset: 0x000161D4
		private void OnKeyDown(KeyDownEvent evt)
		{
			bool flag = !this.textElement.hasFocus;
			if (!flag)
			{
				this.m_Changed = false;
				evt.GetEquivalentImguiEvent(this.m_ImguiEvent);
				bool flag2 = this.editingUtilities.HandleKeyEvent(this.m_ImguiEvent);
				if (flag2)
				{
					bool flag3 = this.textElement.text != this.editingUtilities.text;
					if (flag3)
					{
						this.m_Changed = true;
					}
					evt.StopPropagation();
				}
				else
				{
					char c = evt.character;
					bool flag4 = evt.actionKey && (!evt.altKey || c == '\0');
					if (flag4)
					{
						return;
					}
					bool flag5 = c == '\t' && evt.keyCode == KeyCode.None && evt.modifiers == EventModifiers.None;
					if (flag5)
					{
						return;
					}
					bool flag6 = evt.keyCode == KeyCode.Tab || (evt.keyCode == KeyCode.Tab && evt.character == '\t' && evt.modifiers == EventModifiers.Shift);
					if (flag6)
					{
						bool flag7 = !this.textElement.edition.multiline || evt.shiftKey;
						if (flag7)
						{
							bool flag8 = evt.ShouldSendNavigationMoveEvent();
							if (flag8)
							{
								this.textElement.focusController.FocusNextInDirection(evt.shiftKey ? VisualElementFocusChangeDirection.left : VisualElementFocusChangeDirection.right);
								evt.StopPropagation();
							}
							return;
						}
						bool flag9 = !evt.ShouldSendNavigationMoveEvent();
						if (flag9)
						{
							return;
						}
					}
					bool flag10 = !this.textElement.edition.multiline && (evt.keyCode == KeyCode.KeypadEnter || evt.keyCode == KeyCode.Return);
					if (flag10)
					{
						Action updateValueFromText = this.textElement.edition.UpdateValueFromText;
						if (updateValueFromText != null)
						{
							updateValueFromText();
						}
					}
					evt.StopPropagation();
					bool flag11 = (this.textElement.edition.multiline ? (c == '\n' && evt.shiftKey) : ((c == '\n' || c == '\r' || c == '\n') && !evt.altKey));
					if (flag11)
					{
						Action moveFocusToCompositeRoot = this.textElement.edition.MoveFocusToCompositeRoot;
						if (moveFocusToCompositeRoot != null)
						{
							moveFocusToCompositeRoot();
						}
						return;
					}
					bool flag12 = evt.keyCode == KeyCode.Escape;
					if (flag12)
					{
						this.textElement.edition.RestoreValueAndText();
						Action updateValueFromText2 = this.textElement.edition.UpdateValueFromText;
						if (updateValueFromText2 != null)
						{
							updateValueFromText2();
						}
						Action moveFocusToCompositeRoot2 = this.textElement.edition.MoveFocusToCompositeRoot;
						if (moveFocusToCompositeRoot2 != null)
						{
							moveFocusToCompositeRoot2();
						}
					}
					bool flag13 = evt.keyCode == KeyCode.Tab;
					if (flag13)
					{
						c = '\t';
					}
					bool flag14 = !this.textElement.edition.AcceptCharacter(c);
					if (flag14)
					{
						return;
					}
					bool flag15 = c >= ' ' || evt.keyCode == KeyCode.Tab || (this.textElement.edition.multiline && !evt.altKey && (c == '\n' || c == '\r' || c == '\n'));
					if (flag15)
					{
						this.editingUtilities.Insert(c);
						this.m_Changed = true;
					}
					else
					{
						bool isCompositionActive = this.editingUtilities.isCompositionActive;
						bool flag16 = this.editingUtilities.UpdateImeState() || isCompositionActive != this.editingUtilities.isCompositionActive;
						if (flag16)
						{
							this.m_Changed = true;
						}
					}
				}
				bool changed = this.m_Changed;
				if (changed)
				{
					this.UpdateLabel();
				}
				Action<bool> updateScrollOffset = this.textElement.edition.UpdateScrollOffset;
				if (updateScrollOffset != null)
				{
					updateScrollOffset(evt.keyCode == KeyCode.Backspace);
				}
			}
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00018378 File Offset: 0x00016578
		private void UpdateLabel()
		{
			string text = this.editingUtilities.text;
			bool flag = this.editingUtilities.UpdateImeState();
			bool flag2 = flag && this.editingUtilities.ShouldUpdateImeWindowPosition();
			if (flag2)
			{
				this.editingUtilities.SetImeWindowPosition(new Vector2(this.textElement.worldBound.x, this.textElement.worldBound.y));
			}
			string text2 = this.editingUtilities.GeneratePreviewString(this.textElement.enableRichText);
			this.textElement.edition.UpdateText(text2);
			bool flag3 = !this.textElement.edition.isDelayed;
			if (flag3)
			{
				Action updateValueFromText = this.textElement.edition.UpdateValueFromText;
				if (updateValueFromText != null)
				{
					updateValueFromText();
				}
			}
			bool flag4 = flag;
			if (flag4)
			{
				this.editingUtilities.text = text;
				this.editingUtilities.EnableCursorPreviewState();
			}
			this.textElement.uitkTextHandle.Update();
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00018480 File Offset: 0x00016680
		private void OnValidateCommandEvent(ValidateCommandEvent evt)
		{
			bool flag = !this.textElement.hasFocus;
			if (!flag)
			{
				string commandName = evt.commandName;
				string text = commandName;
				if (!(text == "Copy") && !(text == "SelectAll"))
				{
					if (!(text == "Cut"))
					{
						if (!(text == "Paste"))
						{
							if (!(text == "Delete"))
							{
								if (!(text == "UndoRedoPerformed"))
								{
								}
							}
						}
						else
						{
							bool flag2 = !this.editingUtilities.CanPaste();
							if (flag2)
							{
								return;
							}
						}
					}
					else
					{
						bool flag3 = !this.textElement.selection.HasSelection();
						if (flag3)
						{
							return;
						}
					}
					evt.StopPropagation();
				}
			}
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00018540 File Offset: 0x00016740
		private void OnExecuteCommandEvent(ExecuteCommandEvent evt)
		{
			bool flag = !this.textElement.hasFocus;
			if (!flag)
			{
				this.m_Changed = false;
				bool flag2 = false;
				string text = this.editingUtilities.text;
				string commandName = evt.commandName;
				string text2 = commandName;
				if (!(text2 == "OnLostFocus"))
				{
					if (!(text2 == "Cut"))
					{
						if (!(text2 == "Paste"))
						{
							if (text2 == "Delete")
							{
								this.editingUtilities.Cut();
								flag2 = true;
								evt.StopPropagation();
							}
						}
						else
						{
							this.editingUtilities.Paste();
							flag2 = true;
							evt.StopPropagation();
						}
					}
					else
					{
						this.editingUtilities.Cut();
						flag2 = true;
						evt.StopPropagation();
					}
					bool flag3 = flag2;
					if (flag3)
					{
						bool flag4 = text != this.editingUtilities.text;
						if (flag4)
						{
							this.m_Changed = true;
						}
						evt.StopPropagation();
					}
					bool changed = this.m_Changed;
					if (changed)
					{
						this.UpdateLabel();
					}
					Action<bool> updateScrollOffset = this.textElement.edition.UpdateScrollOffset;
					if (updateScrollOffset != null)
					{
						updateScrollOffset(false);
					}
				}
				else
				{
					evt.StopPropagation();
				}
			}
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001866C File Offset: 0x0001686C
		private void OnNavigationEvent<TEvent>(NavigationEventBase<TEvent> evt) where TEvent : NavigationEventBase<TEvent>, new()
		{
			bool flag = evt.deviceType == NavigationDeviceType.Keyboard || evt.deviceType == NavigationDeviceType.Unknown;
			if (flag)
			{
				evt.StopPropagation();
				evt.PreventDefault();
			}
		}

		// Token: 0x040002E4 RID: 740
		private readonly Event m_ImguiEvent = new Event();

		// Token: 0x040002E5 RID: 741
		internal bool m_Changed;
	}
}
