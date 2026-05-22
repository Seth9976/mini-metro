using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200009F RID: 159
	public class Foldout : BindableElement, INotifyValueChanged<bool>
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00014E16 File Offset: 0x00013016
		internal Toggle toggle
		{
			get
			{
				return this.m_Toggle;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x00014E1E File Offset: 0x0001301E
		public override VisualElement contentContainer
		{
			get
			{
				return this.m_Container;
			}
		}

		// Token: 0x170000CF RID: 207
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x00014E26 File Offset: 0x00013026
		public string text
		{
			set
			{
				this.m_Toggle.text = value;
				VisualElement visualElement = this.m_Toggle.visualInput.Q(null, Toggle.textUssClassName);
				if (visualElement != null)
				{
					visualElement.AddToClassList(Foldout.textUssClassName);
				}
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00014E5D File Offset: 0x0001305D
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x00014E68 File Offset: 0x00013068
		public bool value
		{
			get
			{
				return this.m_Value;
			}
			set
			{
				bool flag = this.m_Value == value;
				if (!flag)
				{
					using (ChangeEvent<bool> pooled = ChangeEvent<bool>.GetPooled(this.m_Value, value))
					{
						pooled.target = this;
						this.SetValueWithoutNotify(value);
						this.SendEvent(pooled);
						base.SaveViewData();
					}
				}
			}
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00014ED0 File Offset: 0x000130D0
		public void SetValueWithoutNotify(bool newValue)
		{
			this.m_Value = newValue;
			this.m_Toggle.SetValueWithoutNotify(this.m_Value);
			this.contentContainer.style.display = (newValue ? DisplayStyle.Flex : DisplayStyle.None);
			bool value = this.m_Value;
			if (value)
			{
				base.pseudoStates |= PseudoStates.Checked;
			}
			else
			{
				base.pseudoStates &= ~PseudoStates.Checked;
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00014F44 File Offset: 0x00013144
		internal override void OnViewDataReady()
		{
			base.OnViewDataReady();
			string fullHierarchicalViewDataKey = base.GetFullHierarchicalViewDataKey();
			base.OverwriteFromViewData(this, fullHierarchicalViewDataKey);
			this.SetValueWithoutNotify(this.m_Value);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00014F78 File Offset: 0x00013178
		private void Apply(KeyboardNavigationOperation op, EventBase sourceEvent)
		{
			bool flag = this.Apply(op);
			if (flag)
			{
				sourceEvent.StopPropagation();
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00014F9C File Offset: 0x0001319C
		private bool Apply(KeyboardNavigationOperation op)
		{
			bool flag;
			switch (op)
			{
			case KeyboardNavigationOperation.SelectAll:
			case KeyboardNavigationOperation.Cancel:
			case KeyboardNavigationOperation.Submit:
			case KeyboardNavigationOperation.Previous:
			case KeyboardNavigationOperation.Next:
			case KeyboardNavigationOperation.PageUp:
			case KeyboardNavigationOperation.PageDown:
			case KeyboardNavigationOperation.Begin:
			case KeyboardNavigationOperation.End:
				flag = false;
				break;
			case KeyboardNavigationOperation.MoveRight:
				this.SetValueWithoutNotify(true);
				flag = true;
				break;
			case KeyboardNavigationOperation.MoveLeft:
				this.SetValueWithoutNotify(false);
				flag = true;
				break;
			default:
				throw new ArgumentOutOfRangeException("op", op, null);
			}
			return flag;
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00015018 File Offset: 0x00013218
		public Foldout()
		{
			base.AddToClassList(Foldout.ussClassName);
			base.delegatesFocus = true;
			this.m_Container = new VisualElement
			{
				name = "unity-content"
			};
			this.m_Toggle.RegisterValueChangedCallback(delegate(ChangeEvent<bool> evt)
			{
				this.value = this.m_Toggle.value;
				evt.StopPropagation();
			});
			this.m_Toggle.AddToClassList(Foldout.toggleUssClassName);
			this.m_Toggle.visualInput.AddToClassList(Foldout.inputUssClassName);
			this.m_Toggle.visualInput.Q(null, Toggle.checkmarkUssClassName).AddToClassList(Foldout.checkmarkUssClassName);
			this.m_Toggle.AddManipulator(this.m_NavigationManipulator = new KeyboardNavigationManipulator(new Action<KeyboardNavigationOperation, EventBase>(this.Apply)));
			base.hierarchy.Add(this.m_Toggle);
			this.m_Container.AddToClassList(Foldout.contentUssClassName);
			base.hierarchy.Add(this.m_Container);
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.NoTrickleDown);
			this.SetValueWithoutNotify(true);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00015140 File Offset: 0x00013340
		private void OnAttachToPanel(AttachToPanelEvent evt)
		{
			for (int i = 0; i <= Foldout.ussFoldoutMaxDepth; i++)
			{
				base.RemoveFromClassList(Foldout.ussFoldoutDepthClassName + i.ToString());
			}
			base.RemoveFromClassList(Foldout.ussFoldoutDepthClassName + "max");
			this.m_Toggle.AssignInspectorStyleIfNecessary(Foldout.toggleInspectorUssClassName);
			int foldoutDepth = this.GetFoldoutDepth();
			bool flag = foldoutDepth > Foldout.ussFoldoutMaxDepth;
			if (flag)
			{
				base.AddToClassList(Foldout.ussFoldoutDepthClassName + "max");
			}
			else
			{
				base.AddToClassList(Foldout.ussFoldoutDepthClassName + foldoutDepth.ToString());
			}
		}

		// Token: 0x04000276 RID: 630
		private Toggle m_Toggle = new Toggle();

		// Token: 0x04000277 RID: 631
		private VisualElement m_Container;

		// Token: 0x04000278 RID: 632
		[SerializeField]
		private bool m_Value;

		// Token: 0x04000279 RID: 633
		public static readonly string ussClassName = "unity-foldout";

		// Token: 0x0400027A RID: 634
		public static readonly string toggleUssClassName = Foldout.ussClassName + "__toggle";

		// Token: 0x0400027B RID: 635
		public static readonly string contentUssClassName = Foldout.ussClassName + "__content";

		// Token: 0x0400027C RID: 636
		public static readonly string inputUssClassName = Foldout.ussClassName + "__input";

		// Token: 0x0400027D RID: 637
		public static readonly string checkmarkUssClassName = Foldout.ussClassName + "__checkmark";

		// Token: 0x0400027E RID: 638
		public static readonly string textUssClassName = Foldout.ussClassName + "__text";

		// Token: 0x0400027F RID: 639
		internal static readonly string toggleInspectorUssClassName = Foldout.toggleUssClassName + "--inspector";

		// Token: 0x04000280 RID: 640
		internal static readonly string ussFoldoutDepthClassName = Foldout.ussClassName + "--depth-";

		// Token: 0x04000281 RID: 641
		internal static readonly int ussFoldoutMaxDepth = 4;

		// Token: 0x04000282 RID: 642
		private KeyboardNavigationManipulator m_NavigationManipulator;

		// Token: 0x020000A0 RID: 160
		public new class UxmlFactory : UxmlFactory<Foldout, Foldout.UxmlTraits>
		{
		}

		// Token: 0x020000A1 RID: 161
		public new class UxmlTraits : BindableElement.UxmlTraits
		{
			// Token: 0x060004C2 RID: 1218 RVA: 0x000152C0 File Offset: 0x000134C0
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				Foldout foldout = ve as Foldout;
				bool flag = foldout != null;
				if (flag)
				{
					foldout.text = this.m_Text.GetValueFromBag(bag, cc);
					foldout.SetValueWithoutNotify(this.m_Value.GetValueFromBag(bag, cc));
				}
			}

			// Token: 0x04000283 RID: 643
			private UxmlStringAttributeDescription m_Text = new UxmlStringAttributeDescription
			{
				name = "text"
			};

			// Token: 0x04000284 RID: 644
			private UxmlBoolAttributeDescription m_Value = new UxmlBoolAttributeDescription
			{
				name = "value",
				defaultValue = true
			};
		}
	}
}
