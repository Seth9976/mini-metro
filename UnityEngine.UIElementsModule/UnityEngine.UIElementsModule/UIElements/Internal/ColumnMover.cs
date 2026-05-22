using System;
using System.Diagnostics;

namespace UnityEngine.UIElements.Internal
{
	// Token: 0x02000435 RID: 1077
	internal class ColumnMover : PointerManipulator
	{
		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001CA9 RID: 7337 RVA: 0x0008654D File Offset: 0x0008474D
		// (set) Token: 0x06001CAA RID: 7338 RVA: 0x00086555 File Offset: 0x00084755
		public ColumnLayout columnLayout { get; set; }

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001CAB RID: 7339 RVA: 0x0008655E File Offset: 0x0008475E
		// (set) Token: 0x06001CAC RID: 7340 RVA: 0x00086568 File Offset: 0x00084768
		public bool active
		{
			get
			{
				return this.m_Active;
			}
			set
			{
				bool flag = this.m_Active == value;
				if (!flag)
				{
					this.m_Active = value;
					Action<ColumnMover> action = this.activeChanged;
					if (action != null)
					{
						action(this);
					}
				}
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001CAD RID: 7341 RVA: 0x0008659F File Offset: 0x0008479F
		// (set) Token: 0x06001CAE RID: 7342 RVA: 0x000865A8 File Offset: 0x000847A8
		public bool moving
		{
			get
			{
				return this.m_Moving;
			}
			set
			{
				bool flag = this.m_Moving == value;
				if (!flag)
				{
					this.m_Moving = value;
					Action<ColumnMover> action = this.movingChanged;
					if (action != null)
					{
						action(this);
					}
				}
			}
		}

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x06001CAF RID: 7343 RVA: 0x000865E0 File Offset: 0x000847E0
		// (remove) Token: 0x06001CB0 RID: 7344 RVA: 0x00086618 File Offset: 0x00084818
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<ColumnMover> activeChanged;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06001CB1 RID: 7345 RVA: 0x00086650 File Offset: 0x00084850
		// (remove) Token: 0x06001CB2 RID: 7346 RVA: 0x00086688 File Offset: 0x00084888
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<ColumnMover> movingChanged;

		// Token: 0x06001CB3 RID: 7347 RVA: 0x000866C0 File Offset: 0x000848C0
		public ColumnMover()
		{
			base.activators.Add(new ManipulatorActivationFilter
			{
				button = MouseButton.LeftMouse
			});
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x000866F4 File Offset: 0x000848F4
		protected override void RegisterCallbacksOnTarget()
		{
			base.target.RegisterCallback<MouseDownEvent>(new EventCallback<MouseDownEvent>(this.OnMouseDown), TrickleDown.NoTrickleDown);
			base.target.RegisterCallback<MouseMoveEvent>(new EventCallback<MouseMoveEvent>(this.OnMouseMove), TrickleDown.NoTrickleDown);
			base.target.RegisterCallback<MouseUpEvent>(new EventCallback<MouseUpEvent>(this.OnMouseUp), TrickleDown.NoTrickleDown);
			base.target.RegisterCallback<MouseCaptureOutEvent>(new EventCallback<MouseCaptureOutEvent>(this.OnMouseCaptureOut), TrickleDown.NoTrickleDown);
			base.target.RegisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(this.OnPointerDown), TrickleDown.NoTrickleDown);
			base.target.RegisterCallback<PointerMoveEvent>(new EventCallback<PointerMoveEvent>(this.OnPointerMove), TrickleDown.NoTrickleDown);
			base.target.RegisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(this.OnPointerUp), TrickleDown.NoTrickleDown);
			base.target.RegisterCallback<PointerCancelEvent>(new EventCallback<PointerCancelEvent>(this.OnPointerCancel), TrickleDown.NoTrickleDown);
			base.target.RegisterCallback<PointerCaptureOutEvent>(new EventCallback<PointerCaptureOutEvent>(this.OnPointerCaptureOut), TrickleDown.NoTrickleDown);
			base.target.RegisterCallback<KeyDownEvent>(new EventCallback<KeyDownEvent>(this.OnKeyDown), TrickleDown.NoTrickleDown);
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x000867FC File Offset: 0x000849FC
		protected override void UnregisterCallbacksFromTarget()
		{
			base.target.UnregisterCallback<MouseDownEvent>(new EventCallback<MouseDownEvent>(this.OnMouseDown), TrickleDown.NoTrickleDown);
			base.target.UnregisterCallback<MouseMoveEvent>(new EventCallback<MouseMoveEvent>(this.OnMouseMove), TrickleDown.NoTrickleDown);
			base.target.UnregisterCallback<MouseUpEvent>(new EventCallback<MouseUpEvent>(this.OnMouseUp), TrickleDown.NoTrickleDown);
			base.target.UnregisterCallback<MouseCaptureOutEvent>(new EventCallback<MouseCaptureOutEvent>(this.OnMouseCaptureOut), TrickleDown.NoTrickleDown);
			base.target.UnregisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(this.OnPointerDown), TrickleDown.NoTrickleDown);
			base.target.UnregisterCallback<PointerMoveEvent>(new EventCallback<PointerMoveEvent>(this.OnPointerMove), TrickleDown.NoTrickleDown);
			base.target.UnregisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(this.OnPointerUp), TrickleDown.NoTrickleDown);
			base.target.UnregisterCallback<PointerCancelEvent>(new EventCallback<PointerCancelEvent>(this.OnPointerCancel), TrickleDown.NoTrickleDown);
			base.target.UnregisterCallback<PointerCaptureOutEvent>(new EventCallback<PointerCaptureOutEvent>(this.OnPointerCaptureOut), TrickleDown.NoTrickleDown);
			base.target.UnregisterCallback<KeyDownEvent>(new EventCallback<KeyDownEvent>(this.OnKeyDown), TrickleDown.NoTrickleDown);
		}

		// Token: 0x06001CB6 RID: 7350 RVA: 0x00086904 File Offset: 0x00084B04
		protected void OnMouseDown(MouseDownEvent evt)
		{
			bool flag = base.CanStartManipulation(evt);
			if (flag)
			{
				this.ProcessDownEvent(evt, evt.localMousePosition, PointerId.mousePointerId);
			}
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x00086930 File Offset: 0x00084B30
		protected void OnMouseMove(MouseMoveEvent evt)
		{
			bool active = this.active;
			if (active)
			{
				this.ProcessMoveEvent(evt, evt.localMousePosition);
			}
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x00086958 File Offset: 0x00084B58
		protected void OnMouseUp(MouseUpEvent evt)
		{
			bool flag = this.active && base.CanStopManipulation(evt);
			if (flag)
			{
				this.ProcessUpEvent(evt, evt.localMousePosition, PointerId.mousePointerId);
			}
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x00086990 File Offset: 0x00084B90
		private void OnMouseCaptureOut(MouseCaptureOutEvent evt)
		{
			bool active = this.active;
			if (active)
			{
				this.ProcessCancelEvent(evt, PointerId.mousePointerId);
			}
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x000869B8 File Offset: 0x00084BB8
		private void OnPointerDown(PointerDownEvent evt)
		{
			bool flag = !base.CanStartManipulation(evt);
			if (!flag)
			{
				bool flag2 = evt.pointerId != PointerId.mousePointerId;
				if (flag2)
				{
					this.ProcessDownEvent(evt, evt.localPosition, evt.pointerId);
					base.target.panel.PreventCompatibilityMouseEvents(evt.pointerId);
				}
				else
				{
					evt.StopImmediatePropagation();
				}
			}
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x00086A28 File Offset: 0x00084C28
		private void OnPointerMove(PointerMoveEvent evt)
		{
			bool flag = !this.active;
			if (!flag)
			{
				bool flag2 = evt.pointerId != PointerId.mousePointerId;
				if (flag2)
				{
					this.ProcessMoveEvent(evt, evt.localPosition);
					base.target.panel.PreventCompatibilityMouseEvents(evt.pointerId);
				}
				else
				{
					evt.StopPropagation();
				}
			}
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x00086A90 File Offset: 0x00084C90
		private void OnPointerUp(PointerUpEvent evt)
		{
			bool flag = !this.active || !base.CanStopManipulation(evt);
			if (!flag)
			{
				bool flag2 = evt.pointerId != PointerId.mousePointerId;
				if (flag2)
				{
					this.ProcessUpEvent(evt, evt.localPosition, evt.pointerId);
					base.target.panel.PreventCompatibilityMouseEvents(evt.pointerId);
				}
				else
				{
					evt.StopPropagation();
				}
			}
		}

		// Token: 0x06001CBD RID: 7357 RVA: 0x00086B0C File Offset: 0x00084D0C
		private void OnPointerCancel(PointerCancelEvent evt)
		{
			bool flag = !this.active || !base.CanStopManipulation(evt);
			if (!flag)
			{
				bool flag2 = ColumnMover.IsNotMouseEvent(evt.pointerId);
				if (flag2)
				{
					this.ProcessCancelEvent(evt, evt.pointerId);
				}
			}
		}

		// Token: 0x06001CBE RID: 7358 RVA: 0x00086B54 File Offset: 0x00084D54
		private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
		{
			bool flag = !this.active;
			if (!flag)
			{
				bool flag2 = ColumnMover.IsNotMouseEvent(evt.pointerId);
				if (flag2)
				{
					this.ProcessCancelEvent(evt, evt.pointerId);
				}
			}
		}

		// Token: 0x06001CBF RID: 7359 RVA: 0x00086B90 File Offset: 0x00084D90
		private static bool IsNotMouseEvent(int pointerId)
		{
			return pointerId != PointerId.mousePointerId;
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x00086BB0 File Offset: 0x00084DB0
		protected void ProcessCancelEvent(EventBase evt, int pointerId)
		{
			this.active = false;
			base.target.ReleasePointer(pointerId);
			bool flag = !(evt is IPointerEvent);
			if (flag)
			{
				base.target.panel.ProcessPointerCapture(pointerId);
			}
			bool moving = this.moving;
			if (moving)
			{
				this.EndDragMove(true);
			}
			evt.StopPropagation();
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x00086C10 File Offset: 0x00084E10
		private void OnKeyDown(KeyDownEvent e)
		{
			bool flag = e.keyCode == KeyCode.Escape && this.moving;
			if (flag)
			{
				this.EndDragMove(true);
			}
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x00086C40 File Offset: 0x00084E40
		private void ProcessDownEvent(EventBase evt, Vector2 localPosition, int pointerId)
		{
			bool active = this.active;
			if (active)
			{
				evt.StopImmediatePropagation();
			}
			else
			{
				base.target.CapturePointer(pointerId);
				bool flag = !(evt is IPointerEvent);
				if (flag)
				{
					base.target.panel.ProcessPointerCapture(pointerId);
				}
				VisualElement visualElement = evt.currentTarget as VisualElement;
				MultiColumnCollectionHeader firstAncestorOfType = visualElement.GetFirstAncestorOfType<MultiColumnCollectionHeader>();
				bool flag2 = !firstAncestorOfType.columns.reorderable;
				if (!flag2)
				{
					this.m_Header = firstAncestorOfType;
					Vector2 vector = visualElement.ChangeCoordinatesTo(this.m_Header, localPosition);
					this.columnLayout = this.m_Header.columnLayout;
					this.m_Cancelled = false;
					this.m_StartPos = vector.x;
					this.active = true;
					evt.StopPropagation();
				}
			}
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x00086D08 File Offset: 0x00084F08
		private void ProcessMoveEvent(EventBase e, Vector2 localPosition)
		{
			bool cancelled = this.m_Cancelled;
			if (!cancelled)
			{
				VisualElement visualElement = e.currentTarget as VisualElement;
				Vector2 vector = visualElement.ChangeCoordinatesTo(this.m_Header, localPosition);
				bool flag = !this.moving && Mathf.Abs(this.m_StartPos - vector.x) > 5f;
				if (flag)
				{
					this.BeginDragMove(this.m_StartPos);
				}
				bool moving = this.moving;
				if (moving)
				{
					this.DragMove(vector.x);
				}
				e.StopPropagation();
			}
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x00086D98 File Offset: 0x00084F98
		private void ProcessUpEvent(EventBase evt, Vector2 localPosition, int pointerId)
		{
			this.active = false;
			base.target.ReleasePointer(pointerId);
			bool flag = !(evt is IPointerEvent);
			if (flag)
			{
				base.target.panel.ProcessPointerCapture(pointerId);
			}
			bool flag2 = this.moving || this.m_Cancelled;
			this.EndDragMove(false);
			bool flag3 = flag2;
			if (flag3)
			{
				evt.StopImmediatePropagation();
			}
			else
			{
				evt.StopPropagation();
			}
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x00086E0C File Offset: 0x0008500C
		private void BeginDragMove(float pos)
		{
			float num = 0f;
			Columns columns = this.columnLayout.columns;
			foreach (Column column in columns.visibleList)
			{
				num += this.columnLayout.GetDesiredWidth(column);
				bool flag = this.m_ColumnToMove == null;
				if (flag)
				{
					bool flag2 = num > pos;
					if (flag2)
					{
						this.m_ColumnToMove = column;
					}
				}
			}
			this.moving = true;
			this.m_LastPos = pos;
			this.m_PreviewElement = new MultiColumnHeaderColumnMovePreview();
			this.m_LocationPreviewElement = new MultiColumnHeaderColumnMoveLocationPreview();
			this.m_Header.hierarchy.Add(this.m_PreviewElement);
			ScrollView firstAncestorOfType = this.m_Header.GetFirstAncestorOfType<ScrollView>();
			VisualElement visualElement = ((firstAncestorOfType != null) ? firstAncestorOfType.parent : null) ?? this.m_Header;
			visualElement.hierarchy.Add(this.m_LocationPreviewElement);
			this.m_ColumnToMovePos = this.columnLayout.GetDesiredPosition(this.m_ColumnToMove);
			this.m_ColumnToMoveWidth = this.columnLayout.GetDesiredWidth(this.m_ColumnToMove);
			this.UpdateMoveLocation();
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x00086F4C File Offset: 0x0008514C
		internal void DragMove(float pos)
		{
			this.m_LastPos = pos;
			this.UpdateMoveLocation();
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x00086F60 File Offset: 0x00085160
		private void UpdatePreviewPosition()
		{
			this.m_PreviewElement.style.left = this.m_ColumnToMovePos + this.m_LastPos - this.m_StartPos;
			this.m_PreviewElement.style.width = this.m_ColumnToMoveWidth;
			bool flag = this.m_DestinationColumn != null;
			if (flag)
			{
				this.m_LocationPreviewElement.style.left = this.columnLayout.GetDesiredPosition(this.m_DestinationColumn) + ((!this.m_MoveBeforeDestination) ? this.columnLayout.GetDesiredWidth(this.m_DestinationColumn) : 0f);
			}
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x0008700C File Offset: 0x0008520C
		private void UpdateMoveLocation()
		{
			float num = 0f;
			this.m_DestinationColumn = null;
			this.m_MoveBeforeDestination = false;
			foreach (Column column in this.columnLayout.columns.visibleList)
			{
				this.m_DestinationColumn = column;
				float desiredWidth = this.columnLayout.GetDesiredWidth(this.m_DestinationColumn);
				float num2 = num + desiredWidth / 2f;
				num += desiredWidth;
				bool flag = num > this.m_LastPos;
				if (flag)
				{
					this.m_MoveBeforeDestination = this.m_LastPos < num2;
					break;
				}
			}
			this.UpdatePreviewPosition();
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x000870C8 File Offset: 0x000852C8
		private void EndDragMove(bool cancelled)
		{
			bool flag = !this.moving || this.m_Cancelled;
			if (!flag)
			{
				this.m_Cancelled = cancelled;
				bool flag2 = !cancelled;
				if (flag2)
				{
					int num = this.m_DestinationColumn.displayIndex;
					bool flag3 = !this.m_MoveBeforeDestination;
					if (flag3)
					{
						num++;
					}
					bool flag4 = this.m_ColumnToMove.displayIndex < num;
					if (flag4)
					{
						num--;
					}
					bool flag5 = this.m_ColumnToMove.displayIndex != num;
					if (flag5)
					{
						this.columnLayout.columns.ReorderDisplay(this.m_ColumnToMove.displayIndex, num);
					}
				}
				VisualElement previewElement = this.m_PreviewElement;
				if (previewElement != null)
				{
					previewElement.RemoveFromHierarchy();
				}
				this.m_PreviewElement = null;
				MultiColumnHeaderColumnMoveLocationPreview locationPreviewElement = this.m_LocationPreviewElement;
				if (locationPreviewElement != null)
				{
					locationPreviewElement.RemoveFromHierarchy();
				}
				this.m_LocationPreviewElement = null;
				this.m_ColumnToMove = null;
				this.moving = false;
			}
		}

		// Token: 0x04001033 RID: 4147
		private float m_StartPos;

		// Token: 0x04001034 RID: 4148
		private float m_LastPos;

		// Token: 0x04001035 RID: 4149
		private bool m_Active;

		// Token: 0x04001036 RID: 4150
		private bool m_Moving;

		// Token: 0x04001037 RID: 4151
		private bool m_Cancelled;

		// Token: 0x04001038 RID: 4152
		private MultiColumnCollectionHeader m_Header;

		// Token: 0x04001039 RID: 4153
		private VisualElement m_PreviewElement;

		// Token: 0x0400103A RID: 4154
		private MultiColumnHeaderColumnMoveLocationPreview m_LocationPreviewElement;

		// Token: 0x0400103B RID: 4155
		private Column m_ColumnToMove;

		// Token: 0x0400103C RID: 4156
		private float m_ColumnToMovePos;

		// Token: 0x0400103D RID: 4157
		private float m_ColumnToMoveWidth;

		// Token: 0x0400103E RID: 4158
		private Column m_DestinationColumn;

		// Token: 0x0400103F RID: 4159
		private bool m_MoveBeforeDestination;
	}
}
