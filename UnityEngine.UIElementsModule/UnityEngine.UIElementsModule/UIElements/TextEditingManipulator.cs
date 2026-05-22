using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000307 RID: 775
	internal class TextEditingManipulator
	{
		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x0600159C RID: 5532 RVA: 0x0005CD80 File Offset: 0x0005AF80
		private bool touchScreenTextFieldChanged
		{
			get
			{
				bool touchScreenTextFieldInitialized = this.m_TouchScreenTextFieldInitialized;
				TextEditingUtilities textEditingUtilities = this.editingUtilities;
				bool? flag = ((textEditingUtilities != null) ? new bool?(textEditingUtilities.TouchScreenKeyboardShouldBeUsed()) : null);
				return !((touchScreenTextFieldInitialized == flag.GetValueOrDefault()) & (flag != null));
			}
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x0005CDC8 File Offset: 0x0005AFC8
		public TextEditingManipulator(TextElement textElement)
		{
			this.m_TextElement = textElement;
			this.editingUtilities = new TextEditingUtilities(textElement.selectingManipulator.m_SelectingUtilities, textElement.uitkTextHandle, textElement.text);
			this.InitTextEditorEventHandler();
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x0005CE14 File Offset: 0x0005B014
		private void InitTextEditorEventHandler()
		{
			TextEditingUtilities textEditingUtilities = this.editingUtilities;
			this.m_TouchScreenTextFieldInitialized = textEditingUtilities != null && textEditingUtilities.TouchScreenKeyboardShouldBeUsed();
			bool touchScreenTextFieldInitialized = this.m_TouchScreenTextFieldInitialized;
			if (touchScreenTextFieldInitialized)
			{
				this.editingEventHandler = new TouchScreenTextEditorEventHandler(this.m_TextElement, this.editingUtilities);
			}
			else
			{
				this.editingEventHandler = new KeyboardTextEditorEventHandler(this.m_TextElement, this.editingUtilities);
			}
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x0005CE78 File Offset: 0x0005B078
		internal void ExecuteDefaultActionAtTarget(EventBase evt)
		{
			bool isReadOnly = this.m_TextElement.edition.isReadOnly;
			if (!isReadOnly)
			{
				FocusInEvent focusInEvent = evt as FocusInEvent;
				if (focusInEvent == null)
				{
					FocusOutEvent focusOutEvent = evt as FocusOutEvent;
					if (focusOutEvent != null)
					{
						this.OnFocusOutEvent(focusOutEvent);
					}
				}
				else
				{
					this.OnFocusInEvent(focusInEvent);
				}
				TextEditorEventHandler textEditorEventHandler = this.editingEventHandler;
				if (textEditorEventHandler != null)
				{
					textEditorEventHandler.ExecuteDefaultActionAtTarget(evt);
				}
			}
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x0005CEE4 File Offset: 0x0005B0E4
		private void OnFocusInEvent(FocusInEvent _)
		{
			this.m_TextElement.edition.SaveValueAndText();
			this.m_TextElement.focusController.selectedTextElement = this.m_TextElement;
			bool touchScreenTextFieldChanged = this.touchScreenTextFieldChanged;
			if (touchScreenTextFieldChanged)
			{
				this.InitTextEditorEventHandler();
			}
			bool flag = this.m_HardwareKeyboardPoller == null;
			if (flag)
			{
				this.m_HardwareKeyboardPoller = this.m_TextElement.schedule.Execute(delegate
				{
					bool touchScreenTextFieldChanged2 = this.touchScreenTextFieldChanged;
					if (touchScreenTextFieldChanged2)
					{
						this.InitTextEditorEventHandler();
						this.m_TextElement.Blur();
					}
				}).Every(250L);
			}
			else
			{
				this.m_HardwareKeyboardPoller.Resume();
			}
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x0005CF77 File Offset: 0x0005B177
		private void OnFocusOutEvent(FocusOutEvent _)
		{
			IVisualElementScheduledItem hardwareKeyboardPoller = this.m_HardwareKeyboardPoller;
			if (hardwareKeyboardPoller != null)
			{
				hardwareKeyboardPoller.Pause();
			}
			this.editingUtilities.OnBlur();
		}

		// Token: 0x04000AD8 RID: 2776
		private TextElement m_TextElement;

		// Token: 0x04000AD9 RID: 2777
		internal TextEditorEventHandler editingEventHandler;

		// Token: 0x04000ADA RID: 2778
		internal TextEditingUtilities editingUtilities;

		// Token: 0x04000ADB RID: 2779
		private bool m_TouchScreenTextFieldInitialized;

		// Token: 0x04000ADC RID: 2780
		private IVisualElementScheduledItem m_HardwareKeyboardPoller = null;
	}
}
