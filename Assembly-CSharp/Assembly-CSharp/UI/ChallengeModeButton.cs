using System;
using UnityEngine;

namespace UI
{
	// Token: 0x02000390 RID: 912
	public class ChallengeModeButton : CircleButton
	{
		// Token: 0x06002571 RID: 9585 RVA: 0x000E5F48 File Offset: 0x000E4148
		public ChallengeModeButton(Theme theme, ButtonContext context)
			: base(theme, context, 0, -1, false, 1f, true)
		{
			base.AudioProfile = UIAudioProfile.Button;
			this.challengeIcon = new Icon(theme, Icon.Type.ACHIEVEMENT, Constants.WHITE, false, -1f, 0);
			this.challengeIcon.Transform = this.circleContainer;
			this.challengeIcon.PartitionId = Main.Instance.Scene.MenuDetailPartitionId;
			if (this.challengeIcon.Size <= 0f)
			{
				this.challengeIcon.Size = 2.2f;
			}
			this.circleContainer.AddChild(this.challengeIcon);
			this.circleContainer.AddChild(this.challengeIcon);
			this.circleContainer.alpha = 255;
			base.AlwaysListensForShortcutKey = true;
			this.HandleThemeChanged(theme);
			base.SetPosition(ChallengeModeButton.ChallengeModeButtonScale * 23f, 0f);
			base.IsActive = true;
			this.UpdateAchievementState(AchievementHelperSystem.BreachState.NotInBreach);
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x000E6041 File Offset: 0x000E4241
		public virtual void UpdateAchievementState(AchievementHelperSystem.BreachState breachState)
		{
			this.currentBreachState = breachState;
			this.UpdateAchievementCircleColor();
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x000E6050 File Offset: 0x000E4250
		private void UpdateAchievementCircleColor()
		{
			Color32 color = Constants.WHITE.GetColor(this.theme);
			bool isColorblindModeOn = Profile.Instance.IsColorblindModeOn;
			switch (this.currentBreachState)
			{
			case AchievementHelperSystem.BreachState.NotInBreach:
				if (isColorblindModeOn)
				{
					color = Constants.ACHIEVEMENT_GREEN.GetColor(this.theme);
				}
				else
				{
					color = Constants.ACHIEVEMENT_COLORBLIND_GREEN.GetColor(this.theme);
				}
				break;
			case AchievementHelperSystem.BreachState.PausedInBreach:
				if (isColorblindModeOn)
				{
					color = Constants.ACHIEVEMENT_COLORBLIND_YELLOW.GetColor(this.theme);
				}
				else
				{
					color = Constants.ACHIEVEMENT_YELLOW.GetColor(this.theme);
				}
				break;
			case AchievementHelperSystem.BreachState.Abandoned:
				if (isColorblindModeOn)
				{
					color = Constants.COLORBLIND_ERROR_RED.GetColor(this.theme);
				}
				else
				{
					color = Constants.ERROR_RED.GetColor(this.theme);
				}
				break;
			case AchievementHelperSystem.BreachState.None:
				color = Constants.ACHIEVEMENT_BLUE.GetColor(this.theme);
				break;
			}
			this.Color = color;
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x000E612E File Offset: 0x000E432E
		public override void HandleThemeChanged(Theme theme)
		{
			base.HandleThemeChanged(theme);
			this.challengeIcon.HandleThemeChanged(theme);
			this.UpdateAchievementCircleColor();
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x000E6149 File Offset: 0x000E4349
		public override string ToString()
		{
			return string.Format("[ChallengeModeButton]", Array.Empty<object>());
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06002576 RID: 9590 RVA: 0x0000F230 File Offset: 0x0000D430
		public override bool IsHighPriority
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x000E615C File Offset: 0x000E435C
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

		// Token: 0x04001941 RID: 6465
		private static DeviceVariable<float> ChallengeModeButtonScale = new DeviceVariable<float>(new float[] { 2.4f, 3.6f });

		// Token: 0x04001942 RID: 6466
		private Icon challengeIcon;

		// Token: 0x04001943 RID: 6467
		private const float RADIUS = 19f;

		// Token: 0x04001944 RID: 6468
		private const float OVER_RADIUS = 21f;

		// Token: 0x04001945 RID: 6469
		private const float BACK_BUTTON_OFFSET = 23f;

		// Token: 0x04001946 RID: 6470
		private AchievementHelperSystem.BreachState currentBreachState;
	}
}
