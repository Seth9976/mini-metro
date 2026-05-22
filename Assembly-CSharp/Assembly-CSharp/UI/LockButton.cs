using System;
using UnityEngine;

namespace UI
{
	// Token: 0x02000393 RID: 915
	public class LockButton : CircleButton
	{
		// Token: 0x06002589 RID: 9609 RVA: 0x000E6434 File Offset: 0x000E4634
		public LockButton(Theme theme, ButtonContext context)
			: base(theme, context, -1, -1, false, 1f, true)
		{
			base.AudioProfile = UIAudioProfile.Lock;
			this.unlockedIcon = GeoFactory.Instance.GetPadlockIcon(false, Vector2.zero, 1.8181818f, theme.UiGreyColor, Main.Instance.Scene.MenuDetailPartitionId, 1);
			this.lockedIcon = GeoFactory.Instance.GetPadlockIcon(true, Vector2.zero, 1.8181818f, theme.UiGreyColor, Main.Instance.Scene.MenuDetailPartitionId, 1);
			this.circleContainer.AddChild(this.unlockedIcon);
			this.circleContainer.alpha = 0;
			base.AlwaysListensForShortcutKey = true;
			this.HandleThemeChanged(theme);
			this.IsPinned = Profile.Instance.IsAssetPanelLocked;
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x0600258A RID: 9610 RVA: 0x000E6504 File Offset: 0x000E4704
		// (set) Token: 0x0600258B RID: 9611 RVA: 0x000E650C File Offset: 0x000E470C
		public bool IsPinned
		{
			get
			{
				return this.isLocked;
			}
			set
			{
				if (this.isLocked != value)
				{
					this.isLocked = value;
					if (this.isLocked)
					{
						this.unlockedIcon.RemoveFromContainer();
						this.circleContainer.AddChild(this.lockedIcon);
						base.ShortcutKey = KeyCode.None;
						if (this.alphaTween != null)
						{
							this.alphaTween.destroy();
						}
						this.circleContainer.alpha = 255;
						if (!base.IsEnabled)
						{
							this.alphaTween = Go.to(this.circleContainer, CircleButton.TWEEN_DURATION, new GoTweenConfig().intProp("alpha", 0, false).setEaseType(GoEaseType.SineInOut).setDelay(1f));
							return;
						}
					}
					else
					{
						this.lockedIcon.RemoveFromContainer();
						this.circleContainer.AddChild(this.unlockedIcon);
						base.ShortcutKey = KeyCode.UpArrow;
					}
				}
			}
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x000E65E4 File Offset: 0x000E47E4
		public override void HandleThemeChanged(Theme theme)
		{
			this.unlockedIcon.color = theme.UiGreyColor;
			this.lockedIcon.color = theme.UiGreyColor;
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x000E6612 File Offset: 0x000E4812
		public override string ToString()
		{
			return string.Format("[LockButton]", Array.Empty<object>());
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x0600258E RID: 9614 RVA: 0x0000F230 File Offset: 0x0000D430
		public override bool IsHighPriority
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600258F RID: 9615 RVA: 0x000E6624 File Offset: 0x000E4824
		protected override void UpdateRadius()
		{
			float num = 19f;
			if (!base.IsActive)
			{
				num = 0f;
			}
			else if (base.IsOver)
			{
				num = 21f;
			}
			base.Radius = num;
		}

		// Token: 0x06002590 RID: 9616 RVA: 0x000E665C File Offset: 0x000E485C
		protected override void HandleClick()
		{
			this.IsPinned = !this.IsPinned;
			Profile.Instance.IsAssetPanelLocked = this.IsPinned;
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(this.IsPinned ? UIEventType.LockPinned : UIEventType.LockUnpinned, this, null, -1f, GameScreen.None, false));
		}

		// Token: 0x06002591 RID: 9617 RVA: 0x000E66B4 File Offset: 0x000E48B4
		protected override void HandleEnabledChanged(bool isEnabled)
		{
			if (this.alphaTween != null)
			{
				this.alphaTween.destroy();
			}
			this.alphaTween = Go.to(this.circleContainer, CircleButton.TWEEN_DURATION, new GoTweenConfig().intProp("alpha", isEnabled ? 255 : 0, false).setEaseType(GoEaseType.SineInOut));
		}

		// Token: 0x0400194D RID: 6477
		private bool isLocked;

		// Token: 0x0400194E RID: 6478
		private FInstancedGeoSprite unlockedIcon;

		// Token: 0x0400194F RID: 6479
		private FInstancedGeoSprite lockedIcon;

		// Token: 0x04001950 RID: 6480
		private const float RADIUS = 19f;

		// Token: 0x04001951 RID: 6481
		private const float OVER_RADIUS = 21f;

		// Token: 0x04001952 RID: 6482
		private AbstractGoTween alphaTween;
	}
}
