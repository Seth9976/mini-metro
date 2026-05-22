using System;

namespace UI
{
	// Token: 0x02000395 RID: 917
	public class AnimButton : HitboxButton
	{
		// Token: 0x060025A5 RID: 9637 RVA: 0x000E76F3 File Offset: 0x000E58F3
		public AnimButton(ButtonContext context = null)
			: base(context)
		{
			this.unscaledContainer = new FContainer();
			this.AddChild(this.unscaledContainer);
		}

		// Token: 0x060025A6 RID: 9638 RVA: 0x000E7713 File Offset: 0x000E5913
		public void AddUnscaledChild(FNode unscaledChild)
		{
			this.unscaledContainer.AddChild(unscaledChild);
		}

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x060025A7 RID: 9639 RVA: 0x000E7721 File Offset: 0x000E5921
		// (set) Token: 0x060025A8 RID: 9640 RVA: 0x000E7729 File Offset: 0x000E5929
		public float ButtonScale
		{
			get
			{
				return base.scale;
			}
			set
			{
				base.scale = value;
				this.unscaledContainer.scale = 1f / value;
			}
		}

		// Token: 0x060025A9 RID: 9641 RVA: 0x000E7744 File Offset: 0x000E5944
		public override void CancelAnimation()
		{
			if (this.currentTween == null)
			{
				return;
			}
			this.currentTween.destroy();
			this.currentTween = null;
			if (this.phase == AnimButton.AnimationPhase.NONE)
			{
				this.ButtonScale = 1f;
			}
			else
			{
				this.ButtonScale = AnimButton.targetScales[(int)this.phase];
			}
			this.Alpha = AnimButton.targetAlphas[(int)this.phase];
		}

		// Token: 0x060025AA RID: 9642 RVA: 0x000E77A8 File Offset: 0x000E59A8
		public void Pulse()
		{
			float buttonScale = this.ButtonScale;
			GoTweenConfig goTweenConfig = new GoTweenConfig();
			goTweenConfig.floatProp("ButtonScale", this.ButtonScale * 1.2f, false);
			goTweenConfig.setEaseType(GoEaseType.BackOut);
			GoTweenConfig goTweenConfig2 = new GoTweenConfig();
			goTweenConfig2.floatProp("ButtonScale", buttonScale, false);
			goTweenConfig2.setEaseType(GoEaseType.ElasticOut);
			GoTweenFlow goTweenFlow = new GoTweenFlow();
			goTweenFlow.insert(0f, new GoTween(this, 0.25f, goTweenConfig, null));
			goTweenFlow.insert(0.25f, new GoTween(this, 0.5f, goTweenConfig2, null));
			goTweenFlow.play();
			this.currentTween = goTweenFlow;
		}

		// Token: 0x060025AB RID: 9643 RVA: 0x000E7846 File Offset: 0x000E5A46
		public override string ToString()
		{
			return "[UI.AnimButton]";
		}

		// Token: 0x060025AC RID: 9644 RVA: 0x000E7850 File Offset: 0x000E5A50
		public override void HandleOverButtonChanged(Button overButton)
		{
			if (overButton != null)
			{
				if (!this.minified)
				{
					this.StopAnim();
					this.minified = true;
					this.PlayOtherOverAnim();
				}
				return;
			}
			this.StopAnim();
			if (!this.context.AnyRadioButtonSelected())
			{
				this.minified = false;
				this.PlayNoneOverAnim();
				return;
			}
			if (base.IsSelected)
			{
				this.minified = false;
				this.PlayNoneOverAnim();
				return;
			}
			this.minified = true;
			this.PlayOtherOverAnim();
		}

		// Token: 0x060025AD RID: 9645 RVA: 0x000E78C0 File Offset: 0x000E5AC0
		public override void HandleSelectedButtonChanged(Button selectedButton)
		{
			if (selectedButton != this)
			{
				this.PlayOtherOverAnim();
			}
		}

		// Token: 0x060025AE RID: 9646 RVA: 0x000E78CC File Offset: 0x000E5ACC
		public override void HandleOverChanged(bool isOver)
		{
			if (isOver)
			{
				this.StopAnim();
				this.minified = false;
				if (base.IsPressed)
				{
					this.ButtonScale = 1f;
					this.Alpha = 255;
					return;
				}
				this.PlayOverAnim();
			}
		}

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x060025AF RID: 9647 RVA: 0x000E7903 File Offset: 0x000E5B03
		// (set) Token: 0x060025B0 RID: 9648 RVA: 0x000E790B File Offset: 0x000E5B0B
		public virtual int Alpha
		{
			get
			{
				return base.alpha;
			}
			set
			{
				base.alpha = value;
			}
		}

		// Token: 0x060025B1 RID: 9649 RVA: 0x000E7914 File Offset: 0x000E5B14
		protected override void HandlePressedChanged(bool isPressed)
		{
			if (isPressed && base.IsOver)
			{
				this.StopAnim();
				this.minified = false;
				this.ButtonScale = 1f;
				this.Alpha = 255;
				this.PlayPressedAnim();
			}
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x000E794A File Offset: 0x000E5B4A
		protected override void HandleClick()
		{
			this.StopAnim();
			this.minified = false;
			this.ButtonScale = 1.3f;
			this.PlayClickAnim();
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x000E796C File Offset: 0x000E5B6C
		private void PlayOverAnim()
		{
			if (this.phase != AnimButton.AnimationPhase.OVER)
			{
				GoTweenChain goTweenChain = new GoTweenChain();
				goTweenChain.append(new GoTween(this, 0.1f, AnimButton.overAnimPrimary, null));
				goTweenChain.append(new GoTween(this, 0.333f, AnimButton.overAnimSecondary, null));
				goTweenChain.play();
				this.currentTween = goTweenChain;
				this.phase = AnimButton.AnimationPhase.OVER;
			}
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x000E79CC File Offset: 0x000E5BCC
		private void PlayOtherOverAnim()
		{
			if (this.phase != AnimButton.AnimationPhase.OTHER_OVER)
			{
				GoTweenChain goTweenChain = new GoTweenChain();
				if (Main.IsMobile)
				{
					goTweenChain.appendDelay(0.1f);
				}
				goTweenChain.append(new GoTween(this, 0.1f, AnimButton.otherOverAnimPrimary, null));
				goTweenChain.append(new GoTween(this, 0.333f, AnimButton.otherOverAnimSecondary, null));
				goTweenChain.play();
				this.currentTween = goTweenChain;
				this.phase = AnimButton.AnimationPhase.OTHER_OVER;
			}
		}

		// Token: 0x060025B5 RID: 9653 RVA: 0x000E7A40 File Offset: 0x000E5C40
		private void PlayNoneOverAnim()
		{
			AnimButton.AnimationPhase animationPhase = (base.IsSelected ? AnimButton.AnimationPhase.NONE_OVER_SELECTED : AnimButton.AnimationPhase.NONE_OVER);
			if (this.phase != animationPhase)
			{
				if (animationPhase == AnimButton.AnimationPhase.NONE_OVER)
				{
					this.currentTween = Go.to(this, 0.1f, AnimButton.noneOverAnim);
				}
				else
				{
					GoTweenChain goTweenChain = new GoTweenChain();
					if (base.scale < 1.2f)
					{
						goTweenChain.append(new GoTween(this, 0.1f, AnimButton.noneOverSelectedAnimUpPrimary, null));
						goTweenChain.append(new GoTween(this, 0.333f, AnimButton.noneOverSelectedAnimUpSecondary, null));
					}
					else
					{
						goTweenChain.append(new GoTween(this, 0.1f, AnimButton.noneOverSelectedAnimDownPrimary, null));
						goTweenChain.append(new GoTween(this, 0.333f, AnimButton.noneOverSelectedAnimDownSecondary, null));
					}
					goTweenChain.play();
					this.currentTween = goTweenChain;
				}
				this.phase = animationPhase;
			}
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x000E7B0E File Offset: 0x000E5D0E
		private void PlayPressedAnim()
		{
			if (this.phase != AnimButton.AnimationPhase.PRESSED)
			{
				this.currentTween = Go.to(this, 0.1f, AnimButton.pressedAnim);
				this.phase = AnimButton.AnimationPhase.PRESSED;
			}
		}

		// Token: 0x060025B7 RID: 9655 RVA: 0x000E7B36 File Offset: 0x000E5D36
		private void PlayClickAnim()
		{
			if (this.phase != AnimButton.AnimationPhase.CLICK)
			{
				this.currentTween = Go.to(this, 0.1f, AnimButton.clickAnim);
				this.phase = AnimButton.AnimationPhase.CLICK;
			}
		}

		// Token: 0x060025B8 RID: 9656 RVA: 0x000E7B5E File Offset: 0x000E5D5E
		private void StopAnim()
		{
			if (this.currentTween != null)
			{
				this.currentTween.destroy();
				this.currentTween = null;
				if (base.scale != AnimButton.targetScales[(int)this.phase])
				{
					this.phase = AnimButton.AnimationPhase.NONE;
				}
			}
		}

		// Token: 0x04001965 RID: 6501
		private AbstractGoTween currentTween;

		// Token: 0x04001966 RID: 6502
		private bool minified;

		// Token: 0x04001967 RID: 6503
		private AnimButton.AnimationPhase phase;

		// Token: 0x04001968 RID: 6504
		private FContainer unscaledContainer;

		// Token: 0x04001969 RID: 6505
		private static GoTweenConfig overAnimPrimary = new GoTweenConfig().floatProp("ButtonScale", 1.2f, false).intProp("Alpha", 255, false).setEaseType(GoEaseType.QuadIn);

		// Token: 0x0400196A RID: 6506
		private static GoTweenConfig overAnimSecondary = new GoTweenConfig().floatProp("ButtonScale", 1.25f, false).setEaseType(GoEaseType.QuadOut);

		// Token: 0x0400196B RID: 6507
		private static GoTweenConfig otherOverAnimPrimary = new GoTweenConfig().floatProp("ButtonScale", 0.9f, false).intProp("Alpha", 204, false).setEaseType(GoEaseType.QuadIn);

		// Token: 0x0400196C RID: 6508
		private static GoTweenConfig otherOverAnimSecondary = new GoTweenConfig().floatProp("ButtonScale", 0.85f, false).intProp("Alpha", 191, false).setEaseType(GoEaseType.QuadOut);

		// Token: 0x0400196D RID: 6509
		private static GoTweenConfig noneOverAnim = new GoTweenConfig().floatProp("ButtonScale", 1f, false).intProp("Alpha", 255, false).setEaseType(GoEaseType.QuadInOut);

		// Token: 0x0400196E RID: 6510
		private static GoTweenConfig noneOverSelectedAnimUpPrimary = new GoTweenConfig().floatProp("ButtonScale", 1.175f, false).intProp("Alpha", 255, false).setEaseType(GoEaseType.QuadIn);

		// Token: 0x0400196F RID: 6511
		private static GoTweenConfig noneOverSelectedAnimUpSecondary = new GoTweenConfig().floatProp("ButtonScale", 1.2f, false).setEaseType(GoEaseType.QuadOut);

		// Token: 0x04001970 RID: 6512
		private static GoTweenConfig noneOverSelectedAnimDownPrimary = new GoTweenConfig().floatProp("ButtonScale", 1.225f, false).intProp("Alpha", 255, false).setEaseType(GoEaseType.QuadIn);

		// Token: 0x04001971 RID: 6513
		private static GoTweenConfig noneOverSelectedAnimDownSecondary = new GoTweenConfig().floatProp("ButtonScale", 1.2f, false).setEaseType(GoEaseType.QuadOut);

		// Token: 0x04001972 RID: 6514
		private static GoTweenConfig pressedAnim = new GoTweenConfig().floatProp("ButtonScale", 1f, false).setEaseType(GoEaseType.QuadIn);

		// Token: 0x04001973 RID: 6515
		private static GoTweenConfig clickAnim = new GoTweenConfig().floatProp("ButtonScale", 1.25f, false).setEaseType(GoEaseType.QuadInOut);

		// Token: 0x04001974 RID: 6516
		private static float[] targetScales = new float[] { -1f, 1.25f, 0.85f, 1f, 1.2f, 1f, 1.25f };

		// Token: 0x04001975 RID: 6517
		private static int[] targetAlphas = new int[] { 255, 255, 191, 255, 255, 255, 255 };

		// Token: 0x04001976 RID: 6518
		public static float MaximumScale = 1.25f;

		// Token: 0x02000396 RID: 918
		private enum AnimationPhase
		{
			// Token: 0x04001978 RID: 6520
			NONE,
			// Token: 0x04001979 RID: 6521
			OVER,
			// Token: 0x0400197A RID: 6522
			OTHER_OVER,
			// Token: 0x0400197B RID: 6523
			NONE_OVER,
			// Token: 0x0400197C RID: 6524
			NONE_OVER_SELECTED,
			// Token: 0x0400197D RID: 6525
			PRESSED,
			// Token: 0x0400197E RID: 6526
			CLICK
		}
	}
}
