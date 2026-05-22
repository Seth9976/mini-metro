using System;
using System.Diagnostics;

namespace UnityEngine.UIElements
{
	// Token: 0x02000043 RID: 67
	internal class ReusableTreeViewItem : ReusableCollectionItem
	{
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000ADB9 File Offset: 0x00008FB9
		public override VisualElement rootElement
		{
			get
			{
				return this.m_Container ?? base.bindableElement;
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000271 RID: 625 RVA: 0x0000ADCC File Offset: 0x00008FCC
		// (remove) Token: 0x06000272 RID: 626 RVA: 0x0000AE04 File Offset: 0x00009004
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<PointerUpEvent> onPointerUp;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000273 RID: 627 RVA: 0x0000AE3C File Offset: 0x0000903C
		// (remove) Token: 0x06000274 RID: 628 RVA: 0x0000AE74 File Offset: 0x00009074
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<ChangeEvent<bool>> onToggleValueChanged;

		// Token: 0x06000275 RID: 629 RVA: 0x0000AEA9 File Offset: 0x000090A9
		public ReusableTreeViewItem()
		{
			this.m_PointerUpCallback = new EventCallback<PointerUpEvent>(this.OnPointerUp);
			this.m_ToggleValueChangedCallback = new EventCallback<ChangeEvent<bool>>(this.OnToggleValueChanged);
			this.m_ToggleGeometryChangedCallback = new EventCallback<GeometryChangedEvent>(this.OnToggleGeometryChanged);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000AEEC File Offset: 0x000090EC
		public override void Init(VisualElement item)
		{
			base.Init(item);
			VisualElement visualElement = new VisualElement
			{
				name = BaseTreeView.itemUssClassName
			};
			visualElement.AddToClassList(BaseTreeView.itemUssClassName);
			this.InitExpandHierarchy(visualElement, item);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000AF2C File Offset: 0x0000912C
		protected void InitExpandHierarchy(VisualElement root, VisualElement item)
		{
			this.m_Container = root;
			this.m_Container.style.flexDirection = FlexDirection.Row;
			this.m_IndentElement = new VisualElement
			{
				name = BaseTreeView.itemIndentUssClassName,
				style = 
				{
					flexDirection = FlexDirection.Row
				}
			};
			this.m_Container.hierarchy.Add(this.m_IndentElement);
			this.m_Toggle = new Toggle
			{
				name = BaseTreeView.itemToggleUssClassName,
				userData = this
			};
			this.m_Toggle.AddToClassList(Foldout.toggleUssClassName);
			this.m_Toggle.AddToClassList(BaseTreeView.itemToggleUssClassName);
			this.m_Toggle.visualInput.AddToClassList(Foldout.inputUssClassName);
			this.m_Checkmark = this.m_Toggle.visualInput.Q(null, Toggle.checkmarkUssClassName);
			this.m_Checkmark.AddToClassList(Foldout.checkmarkUssClassName);
			this.m_Container.hierarchy.Add(this.m_Toggle);
			this.m_BindableContainer = new VisualElement
			{
				name = BaseTreeView.itemContentContainerUssClassName,
				style = 
				{
					flexGrow = 1f
				}
			};
			this.m_BindableContainer.AddToClassList(BaseTreeView.itemContentContainerUssClassName);
			this.m_Container.Add(this.m_BindableContainer);
			this.m_BindableContainer.Add(item);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000B098 File Offset: 0x00009298
		public override void PreAttachElement()
		{
			base.PreAttachElement();
			this.rootElement.AddToClassList(BaseTreeView.itemUssClassName);
			VisualElement container = this.m_Container;
			if (container != null)
			{
				container.RegisterCallback<PointerUpEvent>(this.m_PointerUpCallback, TrickleDown.NoTrickleDown);
			}
			Toggle toggle = this.m_Toggle;
			if (toggle != null)
			{
				toggle.visualInput.Q(null, Toggle.checkmarkUssClassName).RegisterCallback<GeometryChangedEvent>(this.m_ToggleGeometryChangedCallback, TrickleDown.NoTrickleDown);
			}
			Toggle toggle2 = this.m_Toggle;
			if (toggle2 != null)
			{
				toggle2.RegisterValueChangedCallback(this.m_ToggleValueChangedCallback);
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000B118 File Offset: 0x00009318
		public override void DetachElement()
		{
			base.DetachElement();
			this.rootElement.RemoveFromClassList(BaseTreeView.itemUssClassName);
			VisualElement container = this.m_Container;
			if (container != null)
			{
				container.UnregisterCallback<PointerUpEvent>(this.m_PointerUpCallback, TrickleDown.NoTrickleDown);
			}
			Toggle toggle = this.m_Toggle;
			if (toggle != null)
			{
				toggle.visualInput.Q(null, Toggle.checkmarkUssClassName).UnregisterCallback<GeometryChangedEvent>(this.m_ToggleGeometryChangedCallback, TrickleDown.NoTrickleDown);
			}
			Toggle toggle2 = this.m_Toggle;
			if (toggle2 != null)
			{
				toggle2.UnregisterValueChangedCallback(this.m_ToggleValueChangedCallback);
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000B198 File Offset: 0x00009398
		public void Indent(int depth)
		{
			bool flag = this.m_IndentElement == null;
			if (!flag)
			{
				this.m_Depth = depth;
				this.UpdateIndentLayout();
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000B1C3 File Offset: 0x000093C3
		public void SetExpandedWithoutNotify(bool expanded)
		{
			Toggle toggle = this.m_Toggle;
			if (toggle != null)
			{
				toggle.SetValueWithoutNotify(expanded);
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000B1DC File Offset: 0x000093DC
		public void SetToggleVisibility(bool visible)
		{
			bool flag = this.m_Toggle != null;
			if (flag)
			{
				this.m_Toggle.visible = visible;
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000B204 File Offset: 0x00009404
		private void OnToggleGeometryChanged(GeometryChangedEvent evt)
		{
			float num = this.m_Checkmark.resolvedStyle.width + this.m_Checkmark.resolvedStyle.marginLeft + this.m_Checkmark.resolvedStyle.marginRight;
			bool flag = Math.Abs(num - this.m_IndentWidth) < float.Epsilon;
			if (!flag)
			{
				this.m_IndentWidth = num;
				this.UpdateIndentLayout();
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000B270 File Offset: 0x00009470
		private void UpdateIndentLayout()
		{
			this.m_IndentElement.style.width = this.m_IndentWidth * (float)this.m_Depth;
			this.m_IndentElement.EnableInClassList(BaseTreeView.itemIndentUssClassName, this.m_Depth > 0);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000B2BC File Offset: 0x000094BC
		private void OnPointerUp(PointerUpEvent evt)
		{
			Action<PointerUpEvent> action = this.onPointerUp;
			if (action != null)
			{
				action(evt);
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000B2D2 File Offset: 0x000094D2
		private void OnToggleValueChanged(ChangeEvent<bool> evt)
		{
			Action<ChangeEvent<bool>> action = this.onToggleValueChanged;
			if (action != null)
			{
				action(evt);
			}
		}

		// Token: 0x040000E9 RID: 233
		private Toggle m_Toggle;

		// Token: 0x040000EA RID: 234
		private VisualElement m_Container;

		// Token: 0x040000EB RID: 235
		private VisualElement m_IndentElement;

		// Token: 0x040000EC RID: 236
		private VisualElement m_BindableContainer;

		// Token: 0x040000ED RID: 237
		private VisualElement m_Checkmark;

		// Token: 0x040000F0 RID: 240
		private int m_Depth;

		// Token: 0x040000F1 RID: 241
		private float m_IndentWidth;

		// Token: 0x040000F2 RID: 242
		private EventCallback<PointerUpEvent> m_PointerUpCallback;

		// Token: 0x040000F3 RID: 243
		private EventCallback<ChangeEvent<bool>> m_ToggleValueChangedCallback;

		// Token: 0x040000F4 RID: 244
		private EventCallback<GeometryChangedEvent> m_ToggleGeometryChangedCallback;
	}
}
