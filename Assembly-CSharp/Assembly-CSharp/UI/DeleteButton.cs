using System;
using UnityEngine;

namespace UI
{
	// Token: 0x02000391 RID: 913
	public class DeleteButton : CircleButton
	{
		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06002579 RID: 9593 RVA: 0x000E61B8 File Offset: 0x000E43B8
		// (remove) Token: 0x0600257A RID: 9594 RVA: 0x000E61F0 File Offset: 0x000E43F0
		public event DeleteButton.SignalDragDelegate SignalDrag;

		// Token: 0x0600257B RID: 9595 RVA: 0x000E6228 File Offset: 0x000E4428
		public DeleteButton(Game game, ButtonContext context, float radius, float overRadius, Rect touchHitbox, bool isOverParent)
			: base(game.City.Theme, context, 1, isOverParent ? Main.Instance.Scene.MenuDetailPartitionId : Main.Instance.Scene.SubMenuGeoPartitionId, false, 1f, true)
		{
			base.AudioProfile = UIAudioProfile.MothballLine;
			base.ActiveRadius = radius;
			base.InactiveRadius = 0f;
			base.OverRadius = overRadius;
			base.SelectedRadius = overRadius;
			this.icon = GeoFactory.Instance.GetCross(1.5f, Constants.WHITE.GetColor(game.City.Theme), isOverParent ? Main.Instance.Scene.MenuDetailPartitionId : Main.Instance.Scene.SubMenuGeoPartitionId, 1);
			if (this.icon != null)
			{
				this.AddChild(this.icon);
				this.circleContainer.AddChild(this.icon);
			}
			this.touchHitbox = touchHitbox;
			this.HandleThemeChanged(game.City.Theme);
		}

		// Token: 0x0600257C RID: 9596 RVA: 0x000E632D File Offset: 0x000E452D
		public override void HandleThemeChanged(Theme theme)
		{
			this.Color = Constants.BLACK.GetColor(theme);
			if (this.icon != null)
			{
				this.icon.color = Constants.WHITE.GetColor(theme);
			}
		}

		// Token: 0x0600257D RID: 9597 RVA: 0x000E635E File Offset: 0x000E455E
		public override string ToString()
		{
			return string.Format("[DeleteButton]", Array.Empty<object>());
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x0600257E RID: 9598 RVA: 0x0000F230 File Offset: 0x0000D430
		public override bool IsHighPriority
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600257F RID: 9599 RVA: 0x000E636F File Offset: 0x000E456F
		public override bool HandleSingleTouchBegan(FTouch touch)
		{
			if (base.HandleSingleTouchBegan(touch))
			{
				this.touchOrigin = touch.position;
				this.wasTouchCancelled = false;
				this.HandleForceTouch(touch);
				return true;
			}
			return false;
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x000E6398 File Offset: 0x000E4598
		public override void HandleSingleTouchMoved(FTouch touch)
		{
			base.HandleSingleTouchMoved(touch);
			if (!this.wasTouchCancelled)
			{
				this.HandleForceTouch(touch);
				if (!this.wasTouchCancelled && (this.touchOrigin - touch.position).sqrMagnitude > DeleteButton.DragThreshold && this.SignalDrag != null)
				{
					this.SignalDrag(this, this.touchOrigin, touch);
				}
			}
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06002581 RID: 9601 RVA: 0x0000F230 File Offset: 0x0000D430
		public override int touchPriority
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x000E63FE File Offset: 0x000E45FE
		protected override Rect AdjustHitboxForTolerance(Rect hitbox)
		{
			return this.touchHitbox;
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x000E6406 File Offset: 0x000E4606
		private void HandleForceTouch(FTouch touch)
		{
			if (touch.IsForceful)
			{
				this.wasTouchCancelled = true;
				Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.CloseLine);
				base.Click();
			}
		}

		// Token: 0x04001947 RID: 6471
		private FInstancedGeoSprite icon;

		// Token: 0x04001948 RID: 6472
		private Rect touchHitbox;

		// Token: 0x04001949 RID: 6473
		private bool wasTouchCancelled;

		// Token: 0x0400194B RID: 6475
		private Vector2 touchOrigin;

		// Token: 0x0400194C RID: 6476
		private static float DragThreshold = 24f;

		// Token: 0x02000392 RID: 914
		// (Invoke) Token: 0x06002586 RID: 9606
		public delegate void SignalDragDelegate(DeleteButton button, Vector2 dragOrigin, FTouch touch);
	}
}
