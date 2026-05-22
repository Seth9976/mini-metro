using System;
using UnityEngine.TextCore.Text;

namespace UnityEngine.UIElements
{
	// Token: 0x0200030B RID: 779
	public class TextElement : BindableElement, INotifyValueChanged<string>, ITextEdition, IExperimentalFeatures, ITextSelection
	{
		// Token: 0x060015D7 RID: 5591 RVA: 0x0005EB70 File Offset: 0x0005CD70
		public TextElement()
		{
			base.requireMeasureFunction = true;
			base.tabIndex = -1;
			this.uitkTextHandle = new UITKTextHandle(this);
			base.AddToClassList(TextElement.ussClassName);
			base.generateVisualContent = (Action<MeshGenerationContext>)Delegate.Combine(base.generateVisualContent, new Action<MeshGenerationContext>(this.OnGenerateVisualContent));
			base.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnGeometryChanged), TrickleDown.NoTrickleDown);
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x060015D8 RID: 5592 RVA: 0x0005EC7F File Offset: 0x0005CE7F
		// (set) Token: 0x060015D9 RID: 5593 RVA: 0x0005EC87 File Offset: 0x0005CE87
		internal UITKTextHandle uitkTextHandle { get; set; }

		// Token: 0x060015DA RID: 5594 RVA: 0x0005EC90 File Offset: 0x0005CE90
		private void OnGeometryChanged(GeometryChangedEvent e)
		{
			this.UpdateVisibleText();
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x060015DB RID: 5595 RVA: 0x0005EC9A File Offset: 0x0005CE9A
		// (set) Token: 0x060015DC RID: 5596 RVA: 0x0005ECA2 File Offset: 0x0005CEA2
		public virtual string text
		{
			get
			{
				return ((INotifyValueChanged<string>)this).value;
			}
			set
			{
				((INotifyValueChanged<string>)this).value = value;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060015DD RID: 5597 RVA: 0x0005ECAC File Offset: 0x0005CEAC
		// (set) Token: 0x060015DE RID: 5598 RVA: 0x0005ECB4 File Offset: 0x0005CEB4
		public bool enableRichText
		{
			get
			{
				return this.m_EnableRichText;
			}
			set
			{
				bool flag = this.m_EnableRichText == value;
				if (!flag)
				{
					this.m_EnableRichText = value;
					base.MarkDirtyRepaint();
				}
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x060015DF RID: 5599 RVA: 0x0005ECDF File Offset: 0x0005CEDF
		// (set) Token: 0x060015E0 RID: 5600 RVA: 0x0005ECE8 File Offset: 0x0005CEE8
		public bool parseEscapeSequences
		{
			get
			{
				return this.m_ParseEscapeSequences;
			}
			set
			{
				bool flag = this.m_ParseEscapeSequences == value;
				if (!flag)
				{
					this.m_ParseEscapeSequences = value;
					base.MarkDirtyRepaint();
				}
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x060015E1 RID: 5601 RVA: 0x0005ED13 File Offset: 0x0005CF13
		// (set) Token: 0x060015E2 RID: 5602 RVA: 0x0005ED1C File Offset: 0x0005CF1C
		public bool displayTooltipWhenElided
		{
			get
			{
				return this.m_DisplayTooltipWhenElided;
			}
			set
			{
				bool flag = this.m_DisplayTooltipWhenElided != value;
				if (flag)
				{
					this.m_DisplayTooltipWhenElided = value;
					this.UpdateVisibleText();
					base.MarkDirtyRepaint();
				}
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x060015E3 RID: 5603 RVA: 0x0005ED51 File Offset: 0x0005CF51
		// (set) Token: 0x060015E4 RID: 5604 RVA: 0x0005ED59 File Offset: 0x0005CF59
		public bool isElided { get; private set; }

		// Token: 0x060015E5 RID: 5605 RVA: 0x0005ED64 File Offset: 0x0005CF64
		internal void OnGenerateVisualContent(MeshGenerationContext mgc)
		{
			this.UpdateVisibleText();
			mgc.Text(this);
			bool flag = this.ShouldElide() && this.uitkTextHandle.TextLibraryCanElide();
			if (flag)
			{
				this.isElided = this.uitkTextHandle.IsElided();
			}
			this.UpdateTooltip();
			bool flag2 = this.selection.HasSelection() && this.selectingManipulator.HasFocus();
			if (flag2)
			{
				this.DrawHighlighting(mgc);
			}
			else
			{
				bool flag3 = !this.edition.isReadOnly && this.selection.isSelectable && this.selectingManipulator.RevealCursor();
				if (flag3)
				{
					this.DrawCaret(mgc);
				}
			}
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x0005EE14 File Offset: 0x0005D014
		internal string ElideText(string drawText, string ellipsisText, float width, TextOverflowPosition textOverflowPosition)
		{
			float num = base.resolvedStyle.paddingRight;
			bool flag = float.IsNaN(num);
			if (flag)
			{
				num = 0f;
			}
			float num2 = Mathf.Clamp(num, 1f / base.scaledPixelsPerPoint, 1f);
			Vector2 vector = this.MeasureTextSize(drawText, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined);
			bool flag2 = vector.x <= width + num2 || string.IsNullOrEmpty(ellipsisText);
			string text;
			if (flag2)
			{
				text = drawText;
			}
			else
			{
				string text2 = ((drawText.Length > 1) ? ellipsisText : drawText);
				Vector2 vector2 = this.MeasureTextSize(text2, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined);
				bool flag3 = vector2.x >= width;
				if (flag3)
				{
					text = text2;
				}
				else
				{
					int num3 = drawText.Length - 1;
					int num4 = -1;
					string text3 = drawText;
					int i = ((textOverflowPosition == TextOverflowPosition.Start) ? 1 : 0);
					int num5 = ((textOverflowPosition == TextOverflowPosition.Start || textOverflowPosition == TextOverflowPosition.Middle) ? num3 : (num3 - 1));
					int num6 = (i + num5) / 2;
					while (i <= num5)
					{
						bool flag4 = textOverflowPosition == TextOverflowPosition.Start;
						if (flag4)
						{
							text3 = ellipsisText + drawText.Substring(num6, num3 - (num6 - 1));
						}
						else
						{
							bool flag5 = textOverflowPosition == TextOverflowPosition.End;
							if (flag5)
							{
								text3 = drawText.Substring(0, num6) + ellipsisText;
							}
							else
							{
								bool flag6 = textOverflowPosition == TextOverflowPosition.Middle;
								if (flag6)
								{
									text3 = ((num6 - 1 <= 0) ? "" : drawText.Substring(0, num6 - 1)) + ellipsisText + ((num3 - (num6 - 1) <= 0) ? "" : drawText.Substring(num3 - (num6 - 1)));
								}
							}
						}
						vector = this.MeasureTextSize(text3, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined);
						bool flag7 = Math.Abs(vector.x - width) < 1E-30f;
						if (flag7)
						{
							return text3;
						}
						bool flag8 = textOverflowPosition == TextOverflowPosition.Start;
						if (flag8)
						{
							bool flag9 = vector.x > width;
							if (flag9)
							{
								bool flag10 = num4 == num6 - 1;
								if (flag10)
								{
									return ellipsisText + drawText.Substring(num4, num3 - (num4 - 1));
								}
								i = num6 + 1;
							}
							else
							{
								num5 = num6 - 1;
								num4 = num6;
							}
						}
						else
						{
							bool flag11 = textOverflowPosition == TextOverflowPosition.End || textOverflowPosition == TextOverflowPosition.Middle;
							if (flag11)
							{
								bool flag12 = vector.x > width;
								if (flag12)
								{
									bool flag13 = num4 == num6 - 1;
									if (flag13)
									{
										bool flag14 = textOverflowPosition == TextOverflowPosition.End;
										if (flag14)
										{
											return drawText.Substring(0, num4) + ellipsisText;
										}
										return drawText.Substring(0, Mathf.Max(num4 - 1, 0)) + ellipsisText + drawText.Substring(num3 - Mathf.Max(num4 - 1, 0));
									}
									else
									{
										num5 = num6 - 1;
									}
								}
								else
								{
									i = num6 + 1;
									num4 = num6;
								}
							}
						}
						num6 = (i + num5) / 2;
					}
					text = text3;
				}
			}
			return text;
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x0005F0EC File Offset: 0x0005D2EC
		private void UpdateTooltip()
		{
			bool flag = this.displayTooltipWhenElided && this.isElided;
			bool flag2 = flag;
			if (flag2)
			{
				base.tooltip = this.text;
				this.m_WasElided = true;
			}
			else
			{
				bool wasElided = this.m_WasElided;
				if (wasElided)
				{
					base.tooltip = null;
					this.m_WasElided = false;
				}
			}
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x0005F144 File Offset: 0x0005D344
		private void UpdateVisibleText()
		{
			bool flag = this.ShouldElide();
			bool flag2 = flag && this.uitkTextHandle.TextLibraryCanElide();
			if (!flag2)
			{
				bool flag3 = flag;
				if (flag3)
				{
					this.elidedText = this.ElideText(this.text, TextElement.k_EllipsisText, base.contentRect.width, base.computedStyle.unityTextOverflowPosition);
					this.isElided = flag && this.elidedText != this.text;
				}
				else
				{
					this.isElided = false;
				}
			}
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x0005F1D4 File Offset: 0x0005D3D4
		private bool ShouldElide()
		{
			return base.computedStyle.textOverflow == TextOverflow.Ellipsis && base.computedStyle.overflow == OverflowInternal.Hidden;
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x060015EA RID: 5610 RVA: 0x0005F205 File Offset: 0x0005D405
		internal bool hasFocus
		{
			get
			{
				bool flag;
				if (base.elementPanel != null)
				{
					FocusController focusController = base.elementPanel.focusController;
					flag = ((focusController != null) ? focusController.GetLeafFocusedElement() : null) == this;
				}
				else
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x0005F22C File Offset: 0x0005D42C
		public Vector2 MeasureTextSize(string textToMeasure, float width, VisualElement.MeasureMode widthMode, float height, VisualElement.MeasureMode heightMode)
		{
			return TextUtilities.MeasureVisualElementTextSize(this, textToMeasure, width, widthMode, height, heightMode);
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x0005F24C File Offset: 0x0005D44C
		protected internal override Vector2 DoMeasure(float desiredWidth, VisualElement.MeasureMode widthMode, float desiredHeight, VisualElement.MeasureMode heightMode)
		{
			return this.MeasureTextSize(this.renderedText, desiredWidth, widthMode, desiredHeight, heightMode);
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x0005F26F File Offset: 0x0005D46F
		// (set) Token: 0x060015EE RID: 5614 RVA: 0x0005F280 File Offset: 0x0005D480
		string INotifyValueChanged<string>.value
		{
			get
			{
				return this.m_Text ?? string.Empty;
			}
			set
			{
				bool flag = this.m_Text != value;
				if (flag)
				{
					bool flag2 = base.panel != null;
					if (flag2)
					{
						using (ChangeEvent<string> pooled = ChangeEvent<string>.GetPooled(this.text, value))
						{
							pooled.target = this;
							((INotifyValueChanged<string>)this).SetValueWithoutNotify(value);
							this.SendEvent(pooled);
						}
					}
					else
					{
						((INotifyValueChanged<string>)this).SetValueWithoutNotify(value);
					}
				}
			}
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x0005F300 File Offset: 0x0005D500
		void INotifyValueChanged<string>.SetValueWithoutNotify(string newValue)
		{
			newValue = ((ITextEdition)this).CullString(newValue);
			bool flag = this.m_Text != newValue;
			if (flag)
			{
				this.renderedText = newValue;
				this.m_Text = newValue;
				base.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Repaint);
				bool flag2 = !string.IsNullOrEmpty(base.viewDataKey);
				if (flag2)
				{
					base.SaveViewData();
				}
			}
			bool flag3 = this.editingManipulator != null;
			if (flag3)
			{
				this.editingManipulator.editingUtilities.text = newValue;
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x060015F0 RID: 5616 RVA: 0x000298C5 File Offset: 0x00027AC5
		internal ITextEdition edition
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x060015F1 RID: 5617 RVA: 0x0005F37C File Offset: 0x0005D57C
		// (set) Token: 0x060015F2 RID: 5618 RVA: 0x0005F384 File Offset: 0x0005D584
		bool ITextEdition.multiline
		{
			get
			{
				return this.m_Multiline;
			}
			set
			{
				bool flag = value != this.m_Multiline;
				if (flag)
				{
					bool flag2 = !this.edition.isReadOnly;
					if (flag2)
					{
						this.editingManipulator.editingUtilities.multiline = value;
					}
					this.m_Multiline = value;
				}
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x060015F3 RID: 5619 RVA: 0x0005F3CE File Offset: 0x0005D5CE
		// (set) Token: 0x060015F4 RID: 5620 RVA: 0x0005F3D6 File Offset: 0x0005D5D6
		TouchScreenKeyboardType ITextEdition.keyboardType
		{
			get
			{
				return this.m_KeyboardType;
			}
			set
			{
				this.m_KeyboardType = value;
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x060015F5 RID: 5621 RVA: 0x0005F3E0 File Offset: 0x0005D5E0
		// (set) Token: 0x060015F6 RID: 5622 RVA: 0x0005F424 File Offset: 0x0005D624
		bool ITextEdition.hideMobileInput
		{
			get
			{
				RuntimePlatform platform = Application.platform;
				RuntimePlatform runtimePlatform = platform;
				if (runtimePlatform <= RuntimePlatform.Android)
				{
					if (runtimePlatform != RuntimePlatform.IPhonePlayer && runtimePlatform != RuntimePlatform.Android)
					{
						goto IL_0032;
					}
				}
				else if (runtimePlatform != RuntimePlatform.WebGLPlayer && runtimePlatform != RuntimePlatform.tvOS)
				{
					goto IL_0032;
				}
				return this.m_HideMobileInput;
				IL_0032:
				return true;
			}
			set
			{
				RuntimePlatform platform = Application.platform;
				RuntimePlatform runtimePlatform = platform;
				if (runtimePlatform <= RuntimePlatform.Android)
				{
					if (runtimePlatform != RuntimePlatform.IPhonePlayer && runtimePlatform != RuntimePlatform.Android)
					{
						goto IL_0032;
					}
				}
				else if (runtimePlatform != RuntimePlatform.WebGLPlayer && runtimePlatform != RuntimePlatform.tvOS)
				{
					goto IL_0032;
				}
				this.m_HideMobileInput = value;
				return;
				IL_0032:
				this.m_HideMobileInput = true;
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x060015F7 RID: 5623 RVA: 0x0005F46C File Offset: 0x0005D66C
		// (set) Token: 0x060015F8 RID: 5624 RVA: 0x0005F484 File Offset: 0x0005D684
		bool ITextEdition.isReadOnly
		{
			get
			{
				return this.m_IsReadOnly || !base.enabledInHierarchy;
			}
			set
			{
				bool flag = value == this.m_IsReadOnly;
				if (!flag)
				{
					this.editingManipulator = (value ? null : new TextEditingManipulator(this));
					this.m_IsReadOnly = value;
				}
			}
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x0005F4BC File Offset: 0x0005D6BC
		private void ProcessMenuCommand(string command)
		{
			using (ExecuteCommandEvent pooled = CommandEventBase<ExecuteCommandEvent>.GetPooled(command))
			{
				pooled.target = this;
				this.SendEvent(pooled);
			}
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x0005F500 File Offset: 0x0005D700
		private void Cut(DropdownMenuAction a)
		{
			this.ProcessMenuCommand("Cut");
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x0005F50F File Offset: 0x0005D70F
		private void Copy(DropdownMenuAction a)
		{
			this.ProcessMenuCommand("Copy");
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x0005F51E File Offset: 0x0005D71E
		private void Paste(DropdownMenuAction a)
		{
			this.ProcessMenuCommand("Paste");
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x0005F530 File Offset: 0x0005D730
		private void BuildContextualMenu(ContextualMenuPopulateEvent evt)
		{
			bool flag = ((evt != null) ? evt.target : null) is TextElement;
			if (flag)
			{
				bool flag2 = !this.edition.isReadOnly;
				if (flag2)
				{
					evt.menu.AppendAction("Cut", new Action<DropdownMenuAction>(this.Cut), new Func<DropdownMenuAction, DropdownMenuAction.Status>(this.CutActionStatus), null);
					evt.menu.AppendAction("Copy", new Action<DropdownMenuAction>(this.Copy), new Func<DropdownMenuAction, DropdownMenuAction.Status>(this.CopyActionStatus), null);
					evt.menu.AppendAction("Paste", new Action<DropdownMenuAction>(this.Paste), new Func<DropdownMenuAction, DropdownMenuAction.Status>(this.PasteActionStatus), null);
				}
				else
				{
					evt.menu.AppendAction("Copy", new Action<DropdownMenuAction>(this.Copy), new Func<DropdownMenuAction, DropdownMenuAction.Status>(this.CopyActionStatus), null);
				}
			}
		}

		// Token: 0x060015FE RID: 5630 RVA: 0x0005F61C File Offset: 0x0005D81C
		private DropdownMenuAction.Status CutActionStatus(DropdownMenuAction a)
		{
			return (base.enabledInHierarchy && this.selection.HasSelection() && !this.edition.isPassword) ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled;
		}

		// Token: 0x060015FF RID: 5631 RVA: 0x0005F654 File Offset: 0x0005D854
		private DropdownMenuAction.Status CopyActionStatus(DropdownMenuAction a)
		{
			return ((!base.enabledInHierarchy || this.selection.HasSelection()) && !this.edition.isPassword) ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled;
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x0005F68C File Offset: 0x0005D88C
		private DropdownMenuAction.Status PasteActionStatus(DropdownMenuAction a)
		{
			bool flag = this.editingManipulator.editingUtilities.CanPaste();
			return base.enabledInHierarchy ? (flag ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled) : DropdownMenuAction.Status.Hidden;
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x0005F6C4 File Offset: 0x0005D8C4
		[EventInterest(new Type[]
		{
			typeof(ContextualMenuPopulateEvent),
			typeof(FocusInEvent),
			typeof(FocusOutEvent),
			typeof(KeyDownEvent),
			typeof(KeyUpEvent),
			typeof(FocusEvent),
			typeof(BlurEvent),
			typeof(ValidateCommandEvent),
			typeof(ExecuteCommandEvent),
			typeof(PointerDownEvent),
			typeof(PointerUpEvent),
			typeof(PointerMoveEvent),
			typeof(NavigationMoveEvent),
			typeof(NavigationSubmitEvent),
			typeof(NavigationCancelEvent)
		})]
		protected override void ExecuteDefaultActionAtTarget(EventBase evt)
		{
			bool isSelectable = this.selection.isSelectable;
			if (isSelectable)
			{
				TextEditingManipulator textEditingManipulator = this.editingManipulator;
				bool flag = textEditingManipulator != null && textEditingManipulator.editingUtilities.TouchScreenKeyboardShouldBeUsed();
				bool flag2 = !flag || (flag && this.edition.hideMobileInput);
				if (flag2)
				{
					TextSelectingManipulator selectingManipulator = this.selectingManipulator;
					if (selectingManipulator != null)
					{
						selectingManipulator.ExecuteDefaultActionAtTarget(evt);
					}
				}
				bool flag3 = !this.edition.isReadOnly;
				if (flag3)
				{
					TextEditingManipulator textEditingManipulator2 = this.editingManipulator;
					if (textEditingManipulator2 != null)
					{
						textEditingManipulator2.ExecuteDefaultActionAtTarget(evt);
					}
				}
				BaseVisualElementPanel elementPanel = base.elementPanel;
				if (elementPanel != null)
				{
					ContextualMenuManager contextualMenuManager = elementPanel.contextualMenuManager;
					if (contextualMenuManager != null)
					{
						contextualMenuManager.DisplayMenuIfEventMatches(evt, this);
					}
				}
				long? num = ((evt != null) ? new long?(evt.eventTypeId) : null);
				long num2 = EventBase<ContextualMenuPopulateEvent>.TypeId();
				bool flag4 = (num.GetValueOrDefault() == num2) & (num != null);
				if (flag4)
				{
					ContextualMenuPopulateEvent contextualMenuPopulateEvent = evt as ContextualMenuPopulateEvent;
					int count = contextualMenuPopulateEvent.menu.MenuItems().Count;
					this.BuildContextualMenu(contextualMenuPopulateEvent);
					bool flag5 = count > 0 && contextualMenuPopulateEvent.menu.MenuItems().Count > count;
					if (flag5)
					{
						contextualMenuPopulateEvent.menu.InsertSeparator(null, count);
					}
				}
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06001602 RID: 5634 RVA: 0x0005F807 File Offset: 0x0005DA07
		// (set) Token: 0x06001603 RID: 5635 RVA: 0x0005F80F File Offset: 0x0005DA0F
		int ITextEdition.maxLength
		{
			get
			{
				return this.m_MaxLength;
			}
			set
			{
				this.m_MaxLength = value;
				this.text = this.edition.CullString(this.text);
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06001604 RID: 5636 RVA: 0x0005F831 File Offset: 0x0005DA31
		// (set) Token: 0x06001605 RID: 5637 RVA: 0x0005F839 File Offset: 0x0005DA39
		bool ITextEdition.isDelayed { get; set; }

		// Token: 0x06001606 RID: 5638 RVA: 0x0005F842 File Offset: 0x0005DA42
		void ITextEdition.SaveValueAndText()
		{
			this.m_OriginalText = this.text;
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x0005F851 File Offset: 0x0005DA51
		void ITextEdition.RestoreValueAndText()
		{
			this.text = this.m_OriginalText;
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06001608 RID: 5640 RVA: 0x0005F861 File Offset: 0x0005DA61
		// (set) Token: 0x06001609 RID: 5641 RVA: 0x0005F869 File Offset: 0x0005DA69
		Func<char, bool> ITextEdition.AcceptCharacter { get; set; }

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x0600160A RID: 5642 RVA: 0x0005F872 File Offset: 0x0005DA72
		// (set) Token: 0x0600160B RID: 5643 RVA: 0x0005F87A File Offset: 0x0005DA7A
		Action<bool> ITextEdition.UpdateScrollOffset { get; set; }

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x0600160C RID: 5644 RVA: 0x0005F883 File Offset: 0x0005DA83
		// (set) Token: 0x0600160D RID: 5645 RVA: 0x0005F88B File Offset: 0x0005DA8B
		Action ITextEdition.UpdateValueFromText { get; set; }

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x0600160E RID: 5646 RVA: 0x0005F894 File Offset: 0x0005DA94
		// (set) Token: 0x0600160F RID: 5647 RVA: 0x0005F89C File Offset: 0x0005DA9C
		Action ITextEdition.UpdateTextFromValue { get; set; }

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06001610 RID: 5648 RVA: 0x0005F8A5 File Offset: 0x0005DAA5
		// (set) Token: 0x06001611 RID: 5649 RVA: 0x0005F8AD File Offset: 0x0005DAAD
		Action ITextEdition.MoveFocusToCompositeRoot { get; set; }

		// Token: 0x06001612 RID: 5650 RVA: 0x0005F8B8 File Offset: 0x0005DAB8
		void ITextEdition.UpdateText(string value)
		{
			bool flag = this.m_TouchScreenKeyboard != null && this.m_TouchScreenKeyboard.text != value;
			if (flag)
			{
				this.m_TouchScreenKeyboard.text = value;
			}
			bool flag2 = this.text != value;
			if (flag2)
			{
				using (InputEvent pooled = InputEvent.GetPooled(this.text, value))
				{
					pooled.target = base.parent;
					((INotifyValueChanged<string>)this).SetValueWithoutNotify(value);
					VisualElement parent = base.parent;
					if (parent != null)
					{
						parent.SendEvent(pooled);
					}
				}
			}
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x0005F95C File Offset: 0x0005DB5C
		string ITextEdition.CullString(string s)
		{
			int maxLength = this.edition.maxLength;
			bool flag = maxLength >= 0 && s != null && s.Length > maxLength;
			string text;
			if (flag)
			{
				text = s.Substring(0, maxLength);
			}
			else
			{
				text = s;
			}
			return text;
		}

		// Token: 0x1700053E RID: 1342
		// (set) Token: 0x06001614 RID: 5652 RVA: 0x0005F9A0 File Offset: 0x0005DBA0
		char ITextEdition.maskChar
		{
			set
			{
				bool flag = this.m_MaskChar != value;
				if (flag)
				{
					this.m_MaskChar = value;
					bool isPassword = this.edition.isPassword;
					if (isPassword)
					{
						base.IncrementVersion(VersionChangeType.Repaint);
					}
				}
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06001615 RID: 5653 RVA: 0x0005F9E4 File Offset: 0x0005DBE4
		private char effectiveMaskChar
		{
			get
			{
				return this.edition.isPassword ? this.m_MaskChar : '\0';
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001616 RID: 5654 RVA: 0x0005F9FC File Offset: 0x0005DBFC
		// (set) Token: 0x06001617 RID: 5655 RVA: 0x0005FA04 File Offset: 0x0005DC04
		bool ITextEdition.isPassword
		{
			get
			{
				return this.m_IsPassword;
			}
			set
			{
				bool flag = this.m_IsPassword != value;
				if (flag)
				{
					this.m_IsPassword = value;
					base.IncrementVersion(VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06001618 RID: 5656 RVA: 0x0005FA37 File Offset: 0x0005DC37
		// (set) Token: 0x06001619 RID: 5657 RVA: 0x0005FA3F File Offset: 0x0005DC3F
		bool ITextEdition.autoCorrection
		{
			get
			{
				return this.m_AutoCorrection;
			}
			set
			{
				this.m_AutoCorrection = value;
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x0600161A RID: 5658 RVA: 0x0005FA48 File Offset: 0x0005DC48
		// (set) Token: 0x0600161B RID: 5659 RVA: 0x0005FAAB File Offset: 0x0005DCAB
		internal string renderedText
		{
			get
			{
				bool flag = this.effectiveMaskChar > '\0';
				string text;
				if (flag)
				{
					text = "".PadLeft(this.text.Length, this.effectiveMaskChar) + "\u200b";
				}
				else
				{
					text = (string.IsNullOrEmpty(this.m_RenderedText) ? "\u200b" : this.m_RenderedText);
				}
				return text;
			}
			set
			{
				this.m_RenderedText = value + "\u200b";
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x0600161C RID: 5660 RVA: 0x0005FABE File Offset: 0x0005DCBE
		internal string originalText
		{
			get
			{
				return this.m_OriginalText;
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x0600161D RID: 5661 RVA: 0x000298C5 File Offset: 0x00027AC5
		public ITextSelection selection
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x0600161E RID: 5662 RVA: 0x0005FAC6 File Offset: 0x0005DCC6
		// (set) Token: 0x0600161F RID: 5663 RVA: 0x0005FADC File Offset: 0x0005DCDC
		bool ITextSelection.isSelectable
		{
			get
			{
				return this.m_IsSelectable && base.focusable;
			}
			set
			{
				bool flag = value == this.m_IsSelectable;
				if (!flag)
				{
					base.focusable = value;
					this.m_IsSelectable = value;
				}
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06001620 RID: 5664 RVA: 0x0005FB08 File Offset: 0x0005DD08
		// (set) Token: 0x06001621 RID: 5665 RVA: 0x0005FB28 File Offset: 0x0005DD28
		int ITextSelection.cursorIndex
		{
			get
			{
				return this.selection.isSelectable ? this.selectingManipulator.cursorIndex : (-1);
			}
			set
			{
				bool isSelectable = this.selection.isSelectable;
				if (isSelectable)
				{
					this.selectingManipulator.cursorIndex = value;
				}
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06001622 RID: 5666 RVA: 0x0005FB52 File Offset: 0x0005DD52
		// (set) Token: 0x06001623 RID: 5667 RVA: 0x0005FB70 File Offset: 0x0005DD70
		int ITextSelection.selectIndex
		{
			get
			{
				return this.selection.isSelectable ? this.selectingManipulator.selectIndex : (-1);
			}
			set
			{
				bool isSelectable = this.selection.isSelectable;
				if (isSelectable)
				{
					this.selectingManipulator.selectIndex = value;
				}
			}
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x0005FB9C File Offset: 0x0005DD9C
		void ITextSelection.SelectAll()
		{
			bool isSelectable = this.selection.isSelectable;
			if (isSelectable)
			{
				this.selectingManipulator.m_SelectingUtilities.SelectAll();
			}
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x0005FBCC File Offset: 0x0005DDCC
		void ITextSelection.SelectNone()
		{
			bool isSelectable = this.selection.isSelectable;
			if (isSelectable)
			{
				this.selectingManipulator.m_SelectingUtilities.SelectNone();
			}
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x0005FBFC File Offset: 0x0005DDFC
		bool ITextSelection.HasSelection()
		{
			return this.selection.isSelectable && this.selectingManipulator.HasSelection();
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06001627 RID: 5671 RVA: 0x0005FC29 File Offset: 0x0005DE29
		bool ITextSelection.doubleClickSelectsWord { get; } = true;

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001628 RID: 5672 RVA: 0x0005FC31 File Offset: 0x0005DE31
		bool ITextSelection.tripleClickSelectsLine { get; } = true;

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001629 RID: 5673 RVA: 0x0005FC39 File Offset: 0x0005DE39
		// (set) Token: 0x0600162A RID: 5674 RVA: 0x0005FC41 File Offset: 0x0005DE41
		bool ITextSelection.selectAllOnFocus { get; set; } = false;

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x0600162B RID: 5675 RVA: 0x0005FC4A File Offset: 0x0005DE4A
		// (set) Token: 0x0600162C RID: 5676 RVA: 0x0005FC52 File Offset: 0x0005DE52
		bool ITextSelection.selectAllOnMouseUp { get; set; } = false;

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x0600162D RID: 5677 RVA: 0x0005FC5C File Offset: 0x0005DE5C
		Vector2 ITextSelection.cursorPosition
		{
			get
			{
				return this.uitkTextHandle.GetCursorPositionFromStringIndexUsingLineHeight(this.selection.cursorIndex, false, true) + base.contentRect.min;
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x0600162E RID: 5678 RVA: 0x0005FC94 File Offset: 0x0005DE94
		float ITextSelection.lineHeightAtCursorPosition
		{
			get
			{
				return this.uitkTextHandle.GetLineHeightFromCharacterIndex(this.selection.cursorIndex);
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x0600162F RID: 5679 RVA: 0x0005FCAC File Offset: 0x0005DEAC
		// (set) Token: 0x06001630 RID: 5680 RVA: 0x0005FCB4 File Offset: 0x0005DEB4
		Color ITextSelection.selectionColor
		{
			get
			{
				return this.m_SelectionColor;
			}
			set
			{
				bool flag = this.m_SelectionColor == value;
				if (!flag)
				{
					this.m_SelectionColor = value;
					base.MarkDirtyRepaint();
				}
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06001631 RID: 5681 RVA: 0x0005FCE2 File Offset: 0x0005DEE2
		// (set) Token: 0x06001632 RID: 5682 RVA: 0x0005FCEC File Offset: 0x0005DEEC
		Color ITextSelection.cursorColor
		{
			get
			{
				return this.m_CursorColor;
			}
			set
			{
				bool flag = this.m_CursorColor == value;
				if (!flag)
				{
					this.m_CursorColor = value;
					base.MarkDirtyRepaint();
				}
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06001633 RID: 5683 RVA: 0x0005FD1A File Offset: 0x0005DF1A
		float ITextSelection.cursorWidth
		{
			get
			{
				return this.m_CursorWidth;
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06001634 RID: 5684 RVA: 0x0005FD24 File Offset: 0x0005DF24
		internal TextSelectingManipulator selectingManipulator
		{
			get
			{
				TextSelectingManipulator textSelectingManipulator;
				if ((textSelectingManipulator = this.m_SelectingManipulator) == null)
				{
					textSelectingManipulator = (this.m_SelectingManipulator = new TextSelectingManipulator(this));
				}
				return textSelectingManipulator;
			}
		}

		// Token: 0x06001635 RID: 5685 RVA: 0x0005FD4C File Offset: 0x0005DF4C
		private void DrawHighlighting(MeshGenerationContext mgc)
		{
			Color color = ((base.panel.contextType == ContextType.Editor) ? UIElementsUtility.editorPlayModeTintColor : Color.white);
			int num = Math.Min(this.selection.cursorIndex, this.selection.selectIndex);
			int num2 = Math.Max(this.selection.cursorIndex, this.selection.selectIndex);
			Vector2 vector = this.uitkTextHandle.GetCursorPositionFromStringIndexUsingLineHeight(num, false, true);
			Vector2 vector2 = this.uitkTextHandle.GetCursorPositionFromStringIndexUsingLineHeight(num2, false, true);
			int lineNumber = this.uitkTextHandle.GetLineNumber(num);
			int lineNumber2 = this.uitkTextHandle.GetLineNumber(num2);
			float lineHeight = this.uitkTextHandle.GetLineHeight(lineNumber);
			Vector2 min = base.contentRect.min;
			bool flag = this.m_TouchScreenKeyboard != null && this.m_HideMobileInput;
			if (flag)
			{
				TextInfo textInfo = this.uitkTextHandle.textInfo;
				int num3 = ((this.selection.selectIndex < this.selection.cursorIndex) ? textInfo.textElementInfo[this.selection.selectIndex].index : textInfo.textElementInfo[this.selection.cursorIndex].index);
				int num4 = ((this.selection.selectIndex < this.selection.cursorIndex) ? (this.selection.cursorIndex - num3) : (this.selection.selectIndex - num3));
				this.m_TouchScreenKeyboard.selection = new RangeInt(num3, num4);
			}
			bool flag2 = lineNumber == lineNumber2;
			if (flag2)
			{
				vector += min;
				vector2 += min;
				mgc.Rectangle(new MeshGenerationContextUtils.RectangleParams
				{
					rect = new Rect(vector.x, vector.y - lineHeight, vector2.x - vector.x, lineHeight),
					color = this.selection.selectionColor,
					playmodeTintColor = color
				});
			}
			else
			{
				for (int i = lineNumber; i <= lineNumber2; i++)
				{
					bool flag3 = i == lineNumber;
					if (flag3)
					{
						int num5 = this.GetLastCharacterAt(i);
						vector2 = this.uitkTextHandle.GetCursorPositionFromStringIndexUsingLineHeight(num5, true, true);
					}
					else
					{
						bool flag4 = i == lineNumber2;
						if (flag4)
						{
							int num6 = this.uitkTextHandle.textInfo.lineInfo[i].firstCharacterIndex;
							vector = this.uitkTextHandle.GetCursorPositionFromStringIndexUsingLineHeight(num6, false, true);
							vector2 = this.uitkTextHandle.GetCursorPositionFromStringIndexUsingLineHeight(num2, true, true);
						}
						else
						{
							bool flag5 = i != lineNumber && i != lineNumber2;
							if (flag5)
							{
								int num6 = this.uitkTextHandle.textInfo.lineInfo[i].firstCharacterIndex;
								vector = this.uitkTextHandle.GetCursorPositionFromStringIndexUsingLineHeight(num6, false, true);
								int num5 = this.GetLastCharacterAt(i);
								vector2 = this.uitkTextHandle.GetCursorPositionFromStringIndexUsingLineHeight(num5, true, true);
							}
						}
					}
					vector += min;
					vector2 += min;
					mgc.Rectangle(new MeshGenerationContextUtils.RectangleParams
					{
						rect = new Rect(vector.x, vector.y - lineHeight, vector2.x - vector.x, lineHeight),
						color = this.selection.selectionColor,
						playmodeTintColor = color
					});
				}
			}
		}

		// Token: 0x06001636 RID: 5686 RVA: 0x000600C0 File Offset: 0x0005E2C0
		internal void DrawCaret(MeshGenerationContext mgc)
		{
			Color color = ((base.panel.contextType == ContextType.Editor) ? UIElementsUtility.editorPlayModeTintColor : Color.white);
			float characterHeightFromIndex = this.uitkTextHandle.GetCharacterHeightFromIndex(this.selection.cursorIndex);
			float num = AlignmentUtils.CeilToPixelGrid(this.selection.cursorWidth, base.scaledPixelsPerPoint, -0.02f);
			mgc.Rectangle(new MeshGenerationContextUtils.RectangleParams
			{
				rect = new Rect(this.selection.cursorPosition.x, this.selection.cursorPosition.y - characterHeightFromIndex, num, characterHeightFromIndex),
				color = this.selection.cursorColor,
				playmodeTintColor = color
			});
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x00060178 File Offset: 0x0005E378
		private int GetLastCharacterAt(int lineIndex)
		{
			int num = this.uitkTextHandle.textInfo.lineInfo[lineIndex].lastCharacterIndex;
			int firstCharacterIndex = this.uitkTextHandle.textInfo.lineInfo[lineIndex].firstCharacterIndex;
			TextElementInfo textElementInfo = this.uitkTextHandle.textInfo.textElementInfo[num];
			while (textElementInfo.character == '\n' || textElementInfo.character == '\r')
			{
				bool flag = num > firstCharacterIndex;
				if (!flag)
				{
					break;
				}
				num--;
				textElementInfo = this.uitkTextHandle.textInfo.textElementInfo[num];
			}
			return num;
		}

		// Token: 0x04000AEF RID: 2799
		public static readonly string ussClassName = "unity-text-element";

		// Token: 0x04000AF1 RID: 2801
		private string m_Text = string.Empty;

		// Token: 0x04000AF2 RID: 2802
		private bool m_EnableRichText = true;

		// Token: 0x04000AF3 RID: 2803
		private bool m_ParseEscapeSequences = true;

		// Token: 0x04000AF4 RID: 2804
		private bool m_DisplayTooltipWhenElided = true;

		// Token: 0x04000AF6 RID: 2806
		internal static readonly string k_EllipsisText = "...";

		// Token: 0x04000AF7 RID: 2807
		internal string elidedText;

		// Token: 0x04000AF8 RID: 2808
		private bool m_WasElided;

		// Token: 0x04000AF9 RID: 2809
		internal TextEditingManipulator editingManipulator;

		// Token: 0x04000AFA RID: 2810
		private bool m_Multiline;

		// Token: 0x04000AFB RID: 2811
		internal TouchScreenKeyboard m_TouchScreenKeyboard;

		// Token: 0x04000AFC RID: 2812
		internal TouchScreenKeyboardType m_KeyboardType = TouchScreenKeyboardType.Default;

		// Token: 0x04000AFD RID: 2813
		private bool m_HideMobileInput;

		// Token: 0x04000AFE RID: 2814
		private bool m_IsReadOnly = true;

		// Token: 0x04000AFF RID: 2815
		private int m_MaxLength = -1;

		// Token: 0x04000B06 RID: 2822
		private string m_RenderedText;

		// Token: 0x04000B07 RID: 2823
		private string m_OriginalText;

		// Token: 0x04000B08 RID: 2824
		private char m_MaskChar;

		// Token: 0x04000B09 RID: 2825
		private bool m_IsPassword;

		// Token: 0x04000B0A RID: 2826
		private bool m_AutoCorrection;

		// Token: 0x04000B0B RID: 2827
		private TextSelectingManipulator m_SelectingManipulator;

		// Token: 0x04000B0C RID: 2828
		private bool m_IsSelectable;

		// Token: 0x04000B11 RID: 2833
		private Color m_SelectionColor = new Color(0.239f, 0.502f, 0.875f, 0.65f);

		// Token: 0x04000B12 RID: 2834
		private Color m_CursorColor = new Color(0.706f, 0.706f, 0.706f, 1f);

		// Token: 0x04000B13 RID: 2835
		private float m_CursorWidth = 1f;

		// Token: 0x0200030C RID: 780
		public new class UxmlFactory : UxmlFactory<TextElement, TextElement.UxmlTraits>
		{
		}

		// Token: 0x0200030D RID: 781
		public new class UxmlTraits : BindableElement.UxmlTraits
		{
			// Token: 0x0600163A RID: 5690 RVA: 0x00060248 File Offset: 0x0005E448
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				TextElement textElement = (TextElement)ve;
				textElement.text = this.m_Text.GetValueFromBag(bag, cc);
				textElement.enableRichText = this.m_EnableRichText.GetValueFromBag(bag, cc);
				textElement.parseEscapeSequences = this.m_ParseEscapeSequences.GetValueFromBag(bag, cc);
				textElement.displayTooltipWhenElided = this.m_DisplayTooltipWhenElided.GetValueFromBag(bag, cc);
			}

			// Token: 0x04000B14 RID: 2836
			private UxmlStringAttributeDescription m_Text = new UxmlStringAttributeDescription
			{
				name = "text"
			};

			// Token: 0x04000B15 RID: 2837
			private UxmlBoolAttributeDescription m_EnableRichText = new UxmlBoolAttributeDescription
			{
				name = "enable-rich-text",
				defaultValue = true
			};

			// Token: 0x04000B16 RID: 2838
			private UxmlBoolAttributeDescription m_ParseEscapeSequences = new UxmlBoolAttributeDescription
			{
				name = "parse-escape-sequences",
				defaultValue = false
			};

			// Token: 0x04000B17 RID: 2839
			private UxmlBoolAttributeDescription m_DisplayTooltipWhenElided = new UxmlBoolAttributeDescription
			{
				name = "display-tooltip-when-elided"
			};
		}
	}
}
