using System;

namespace UnityEngine.UIElements.Internal
{
	// Token: 0x02000437 RID: 1079
	internal class ColumnResizer : PointerManipulator
	{
		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001CCC RID: 7372 RVA: 0x00087225 File Offset: 0x00085425
		// (set) Token: 0x06001CCD RID: 7373 RVA: 0x0008722D File Offset: 0x0008542D
		public ColumnLayout columnLayout { get; set; }

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001CCE RID: 7374 RVA: 0x00087236 File Offset: 0x00085436
		// (set) Token: 0x06001CCF RID: 7375 RVA: 0x0008723E File Offset: 0x0008543E
		public bool preview { get; set; }

		// Token: 0x06001CD0 RID: 7376 RVA: 0x00087248 File Offset: 0x00085448
		public ColumnResizer(Column column)
		{
			this.m_Column = column;
			base.activators.Add(new ManipulatorActivationFilter
			{
				button = MouseButton.LeftMouse
			});
			this.m_Active = false;
		}

		// Token: 0x06001CD1 RID: 7377 RVA: 0x0008728C File Offset: 0x0008548C
		protected override void RegisterCallbacksOnTarget()
		{
			base.target.RegisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(this.OnPointerDown), TrickleDown.NoTrickleDown);
			base.target.RegisterCallback<PointerMoveEvent>(new EventCallback<PointerMoveEvent>(this.OnPointerMove), TrickleDown.NoTrickleDown);
			base.target.RegisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(this.OnPointerUp), TrickleDown.NoTrickleDown);
			base.target.RegisterCallback<KeyDownEvent>(new EventCallback<KeyDownEvent>(this.OnKeyDown), TrickleDown.NoTrickleDown);
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x00087300 File Offset: 0x00085500
		protected override void UnregisterCallbacksFromTarget()
		{
			base.target.UnregisterCallback<KeyDownEvent>(new EventCallback<KeyDownEvent>(this.OnKeyDown), TrickleDown.NoTrickleDown);
			base.target.UnregisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(this.OnPointerDown), TrickleDown.NoTrickleDown);
			base.target.UnregisterCallback<PointerMoveEvent>(new EventCallback<PointerMoveEvent>(this.OnPointerMove), TrickleDown.NoTrickleDown);
			base.target.UnregisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(this.OnPointerUp), TrickleDown.NoTrickleDown);
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x00087374 File Offset: 0x00085574
		private void OnKeyDown(KeyDownEvent e)
		{
			bool flag = e.keyCode == KeyCode.Escape && this.m_Resizing && this.preview;
			if (flag)
			{
				this.EndDragResize(0f, true);
			}
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x000873B0 File Offset: 0x000855B0
		private void OnPointerDown(PointerDownEvent e)
		{
			bool active = this.m_Active;
			if (active)
			{
				e.StopImmediatePropagation();
			}
			else
			{
				bool flag = base.CanStartManipulation(e);
				if (flag)
				{
					VisualElement visualElement = e.currentTarget as VisualElement;
					this.m_Header = visualElement.GetFirstAncestorOfType<MultiColumnCollectionHeader>();
					this.preview = this.m_Column.collection.resizePreview;
					bool preview = this.preview;
					if (preview)
					{
						bool flag2 = this.m_PreviewElement == null;
						if (flag2)
						{
							this.m_PreviewElement = new MultiColumnHeaderColumnResizePreview();
						}
						ScrollView firstAncestorOfType = this.m_Header.GetFirstAncestorOfType<ScrollView>();
						VisualElement visualElement2 = ((firstAncestorOfType != null) ? firstAncestorOfType.parent : null) ?? this.m_Header.parent;
						visualElement2.hierarchy.Add(this.m_PreviewElement);
					}
					this.columnLayout = this.m_Header.columnLayout;
					this.m_Start = visualElement.ChangeCoordinatesTo(this.m_Header, e.localPosition);
					this.BeginDragResize(this.m_Start.x);
					this.m_Active = true;
					base.target.CaptureMouse();
					e.StopPropagation();
				}
			}
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x000874D4 File Offset: 0x000856D4
		private void OnPointerMove(PointerMoveEvent e)
		{
			bool flag = !this.m_Active || !base.target.HasPointerCapture(e.pointerId);
			if (!flag)
			{
				VisualElement visualElement = e.currentTarget as VisualElement;
				Vector2 vector = visualElement.ChangeCoordinatesTo(this.m_Header, e.localPosition);
				this.DragResize(vector.x);
				e.StopPropagation();
			}
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x00087540 File Offset: 0x00085740
		private void OnPointerUp(PointerUpEvent e)
		{
			bool flag = !this.m_Active || !base.target.HasPointerCapture(e.pointerId) || !base.CanStopManipulation(e);
			if (!flag)
			{
				VisualElement visualElement = e.currentTarget as VisualElement;
				Vector2 vector = visualElement.ChangeCoordinatesTo(this.m_Header, e.localPosition);
				this.EndDragResize(vector.x, false);
				this.m_Active = false;
				base.target.ReleasePointer(e.pointerId);
				e.StopPropagation();
			}
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x000875D0 File Offset: 0x000857D0
		private void BeginDragResize(float pos)
		{
			this.m_Resizing = true;
			ColumnLayout columnLayout = this.columnLayout;
			if (columnLayout != null)
			{
				columnLayout.BeginDragResize(this.m_Column, this.m_Start.x, this.preview);
			}
			bool preview = this.preview;
			if (preview)
			{
				this.UpdatePreviewPosition();
			}
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x00087624 File Offset: 0x00085824
		private void DragResize(float pos)
		{
			bool flag = !this.m_Resizing;
			if (!flag)
			{
				ColumnLayout columnLayout = this.columnLayout;
				if (columnLayout != null)
				{
					columnLayout.DragResize(this.m_Column, pos);
				}
				bool preview = this.preview;
				if (preview)
				{
					this.UpdatePreviewPosition();
				}
			}
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x0008766D File Offset: 0x0008586D
		private void UpdatePreviewPosition()
		{
			this.m_PreviewElement.style.left = this.columnLayout.GetDesiredPosition(this.m_Column) + this.columnLayout.GetDesiredWidth(this.m_Column);
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x000876AC File Offset: 0x000858AC
		private void EndDragResize(float pos, bool cancelled)
		{
			bool flag = !this.m_Resizing;
			if (!flag)
			{
				bool preview = this.preview;
				if (preview)
				{
					VisualElement previewElement = this.m_PreviewElement;
					if (previewElement != null)
					{
						previewElement.RemoveFromHierarchy();
					}
					this.m_PreviewElement = null;
				}
				ColumnLayout columnLayout = this.columnLayout;
				if (columnLayout != null)
				{
					columnLayout.EndDragResize(this.m_Column, cancelled);
				}
				this.m_Resizing = false;
			}
		}

		// Token: 0x04001045 RID: 4165
		private Vector2 m_Start;

		// Token: 0x04001046 RID: 4166
		protected bool m_Active;

		// Token: 0x04001047 RID: 4167
		private bool m_Resizing;

		// Token: 0x04001048 RID: 4168
		private MultiColumnCollectionHeader m_Header;

		// Token: 0x04001049 RID: 4169
		private Column m_Column;

		// Token: 0x0400104A RID: 4170
		private VisualElement m_PreviewElement;
	}
}
