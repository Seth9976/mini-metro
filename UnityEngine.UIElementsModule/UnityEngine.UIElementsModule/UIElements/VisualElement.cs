using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Unity.Profiling;
using UnityEngine.Assertions;
using UnityEngine.UIElements.Experimental;
using UnityEngine.UIElements.StyleSheets;
using UnityEngine.UIElements.UIR;
using UnityEngine.Yoga;

namespace UnityEngine.UIElements
{
	// Token: 0x02000285 RID: 645
	public class VisualElement : Focusable, IResolvedStyle, IStylePropertyAnimations, ITransform, ITransitionAnimations, IExperimentalFeatures, IVisualElementScheduler
	{
		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06001179 RID: 4473 RVA: 0x000298C5 File Offset: 0x00027AC5
		public IResolvedStyle resolvedStyle
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x0600117A RID: 4474 RVA: 0x0004D05A File Offset: 0x0004B25A
		Color IResolvedStyle.backgroundColor
		{
			get
			{
				return this.computedStyle.backgroundColor;
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x0004D067 File Offset: 0x0004B267
		Color IResolvedStyle.borderBottomColor
		{
			get
			{
				return this.computedStyle.borderBottomColor;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x0600117C RID: 4476 RVA: 0x0004D074 File Offset: 0x0004B274
		float IResolvedStyle.borderBottomLeftRadius
		{
			get
			{
				return this.computedStyle.borderBottomLeftRadius.value;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x0004D094 File Offset: 0x0004B294
		float IResolvedStyle.borderBottomRightRadius
		{
			get
			{
				return this.computedStyle.borderBottomRightRadius.value;
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x0600117E RID: 4478 RVA: 0x0004D0B4 File Offset: 0x0004B2B4
		float IResolvedStyle.borderBottomWidth
		{
			get
			{
				return this.yogaNode.LayoutBorderBottom;
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x0004D0C1 File Offset: 0x0004B2C1
		Color IResolvedStyle.borderLeftColor
		{
			get
			{
				return this.computedStyle.borderLeftColor;
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001180 RID: 4480 RVA: 0x0004D0CE File Offset: 0x0004B2CE
		float IResolvedStyle.borderLeftWidth
		{
			get
			{
				return this.yogaNode.LayoutBorderLeft;
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x0004D0DB File Offset: 0x0004B2DB
		Color IResolvedStyle.borderRightColor
		{
			get
			{
				return this.computedStyle.borderRightColor;
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06001182 RID: 4482 RVA: 0x0004D0E8 File Offset: 0x0004B2E8
		float IResolvedStyle.borderRightWidth
		{
			get
			{
				return this.yogaNode.LayoutBorderRight;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x0004D0F5 File Offset: 0x0004B2F5
		Color IResolvedStyle.borderTopColor
		{
			get
			{
				return this.computedStyle.borderTopColor;
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x0004D104 File Offset: 0x0004B304
		float IResolvedStyle.borderTopLeftRadius
		{
			get
			{
				return this.computedStyle.borderTopLeftRadius.value;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x0004D124 File Offset: 0x0004B324
		float IResolvedStyle.borderTopRightRadius
		{
			get
			{
				return this.computedStyle.borderTopRightRadius.value;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06001186 RID: 4486 RVA: 0x0004D144 File Offset: 0x0004B344
		float IResolvedStyle.borderTopWidth
		{
			get
			{
				return this.yogaNode.LayoutBorderTop;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x0004D151 File Offset: 0x0004B351
		float IResolvedStyle.bottom
		{
			get
			{
				return this.yogaNode.LayoutBottom;
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001188 RID: 4488 RVA: 0x0004D15E File Offset: 0x0004B35E
		Color IResolvedStyle.color
		{
			get
			{
				return this.computedStyle.color;
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x0004D16B File Offset: 0x0004B36B
		DisplayStyle IResolvedStyle.display
		{
			get
			{
				return this.computedStyle.display;
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x0600118A RID: 4490 RVA: 0x0004D178 File Offset: 0x0004B378
		FlexDirection IResolvedStyle.flexDirection
		{
			get
			{
				return this.computedStyle.flexDirection;
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x0004D185 File Offset: 0x0004B385
		float IResolvedStyle.flexGrow
		{
			get
			{
				return this.computedStyle.flexGrow;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x0600118C RID: 4492 RVA: 0x0004D192 File Offset: 0x0004B392
		float IResolvedStyle.flexShrink
		{
			get
			{
				return this.computedStyle.flexShrink;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x0004D19F File Offset: 0x0004B39F
		float IResolvedStyle.height
		{
			get
			{
				return this.yogaNode.LayoutHeight;
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x0600118E RID: 4494 RVA: 0x0004D1AC File Offset: 0x0004B3AC
		float IResolvedStyle.left
		{
			get
			{
				return this.yogaNode.LayoutX;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x0004D1B9 File Offset: 0x0004B3B9
		float IResolvedStyle.marginBottom
		{
			get
			{
				return this.yogaNode.LayoutMarginBottom;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001190 RID: 4496 RVA: 0x0004D1C6 File Offset: 0x0004B3C6
		float IResolvedStyle.marginLeft
		{
			get
			{
				return this.yogaNode.LayoutMarginLeft;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x0004D1D3 File Offset: 0x0004B3D3
		float IResolvedStyle.marginRight
		{
			get
			{
				return this.yogaNode.LayoutMarginRight;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x0004D1E0 File Offset: 0x0004B3E0
		float IResolvedStyle.marginTop
		{
			get
			{
				return this.yogaNode.LayoutMarginTop;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x0004D1ED File Offset: 0x0004B3ED
		StyleFloat IResolvedStyle.minHeight
		{
			get
			{
				return this.ResolveLengthValue(this.computedStyle.minHeight, false);
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001194 RID: 4500 RVA: 0x0004D201 File Offset: 0x0004B401
		StyleFloat IResolvedStyle.minWidth
		{
			get
			{
				return this.ResolveLengthValue(this.computedStyle.minWidth, true);
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001195 RID: 4501 RVA: 0x0004D215 File Offset: 0x0004B415
		float IResolvedStyle.opacity
		{
			get
			{
				return this.computedStyle.opacity;
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x0004D222 File Offset: 0x0004B422
		float IResolvedStyle.paddingBottom
		{
			get
			{
				return this.yogaNode.LayoutPaddingBottom;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001197 RID: 4503 RVA: 0x0004D22F File Offset: 0x0004B42F
		float IResolvedStyle.paddingLeft
		{
			get
			{
				return this.yogaNode.LayoutPaddingLeft;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x0004D23C File Offset: 0x0004B43C
		float IResolvedStyle.paddingRight
		{
			get
			{
				return this.yogaNode.LayoutPaddingRight;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x0004D249 File Offset: 0x0004B449
		float IResolvedStyle.paddingTop
		{
			get
			{
				return this.yogaNode.LayoutPaddingTop;
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x0004D256 File Offset: 0x0004B456
		float IResolvedStyle.right
		{
			get
			{
				return this.yogaNode.LayoutRight;
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x0004D263 File Offset: 0x0004B463
		Scale IResolvedStyle.scale
		{
			get
			{
				return this.computedStyle.scale;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x0600119C RID: 4508 RVA: 0x0004D270 File Offset: 0x0004B470
		float IResolvedStyle.top
		{
			get
			{
				return this.yogaNode.LayoutY;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x0600119D RID: 4509 RVA: 0x0004D27D File Offset: 0x0004B47D
		Vector3 IResolvedStyle.transformOrigin
		{
			get
			{
				return this.ResolveTransformOrigin();
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x0600119E RID: 4510 RVA: 0x0004D285 File Offset: 0x0004B485
		Vector3 IResolvedStyle.translate
		{
			get
			{
				return this.ResolveTranslate();
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x0600119F RID: 4511 RVA: 0x0004D28D File Offset: 0x0004B48D
		Color IResolvedStyle.unityBackgroundImageTintColor
		{
			get
			{
				return this.computedStyle.unityBackgroundImageTintColor;
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x060011A0 RID: 4512 RVA: 0x0004D29A File Offset: 0x0004B49A
		int IResolvedStyle.unitySliceLeft
		{
			get
			{
				return this.computedStyle.unitySliceLeft;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x060011A1 RID: 4513 RVA: 0x0004D2A7 File Offset: 0x0004B4A7
		int IResolvedStyle.unitySliceRight
		{
			get
			{
				return this.computedStyle.unitySliceRight;
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x060011A2 RID: 4514 RVA: 0x0004D2B4 File Offset: 0x0004B4B4
		float IResolvedStyle.unitySliceScale
		{
			get
			{
				return this.computedStyle.unitySliceScale;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x060011A3 RID: 4515 RVA: 0x0004D2C1 File Offset: 0x0004B4C1
		Color IResolvedStyle.unityTextOutlineColor
		{
			get
			{
				return this.computedStyle.unityTextOutlineColor;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x060011A4 RID: 4516 RVA: 0x0004D2CE File Offset: 0x0004B4CE
		float IResolvedStyle.unityTextOutlineWidth
		{
			get
			{
				return this.computedStyle.unityTextOutlineWidth;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x060011A5 RID: 4517 RVA: 0x0004D2DB File Offset: 0x0004B4DB
		Visibility IResolvedStyle.visibility
		{
			get
			{
				return this.computedStyle.visibility;
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x060011A6 RID: 4518 RVA: 0x0004D2E8 File Offset: 0x0004B4E8
		float IResolvedStyle.width
		{
			get
			{
				return this.yogaNode.LayoutWidth;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x060011A7 RID: 4519 RVA: 0x0004D2F5 File Offset: 0x0004B4F5
		internal bool hasRunningAnimations
		{
			get
			{
				return this.styleAnimation.runningAnimationCount > 0;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060011A8 RID: 4520 RVA: 0x0004D305 File Offset: 0x0004B505
		internal bool hasCompletedAnimations
		{
			get
			{
				return this.styleAnimation.completedAnimationCount > 0;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x060011A9 RID: 4521 RVA: 0x0004D315 File Offset: 0x0004B515
		// (set) Token: 0x060011AA RID: 4522 RVA: 0x0004D31D File Offset: 0x0004B51D
		int IStylePropertyAnimations.runningAnimationCount { get; set; }

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x060011AB RID: 4523 RVA: 0x0004D326 File Offset: 0x0004B526
		// (set) Token: 0x060011AC RID: 4524 RVA: 0x0004D32E File Offset: 0x0004B52E
		int IStylePropertyAnimations.completedAnimationCount { get; set; }

		// Token: 0x060011AD RID: 4525 RVA: 0x0004D338 File Offset: 0x0004B538
		private IStylePropertyAnimationSystem GetStylePropertyAnimationSystem()
		{
			BaseVisualElementPanel elementPanel = this.elementPanel;
			return (elementPanel != null) ? elementPanel.styleAnimationSystem : null;
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x060011AE RID: 4526 RVA: 0x000298C5 File Offset: 0x00027AC5
		internal IStylePropertyAnimations styleAnimation
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x0004D35C File Offset: 0x0004B55C
		bool IStylePropertyAnimations.Start(StylePropertyId id, float from, float to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x0004D384 File Offset: 0x0004B584
		bool IStylePropertyAnimations.Start(StylePropertyId id, int from, int to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x0004D3AC File Offset: 0x0004B5AC
		bool IStylePropertyAnimations.Start(StylePropertyId id, Length from, Length to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x0004D3D4 File Offset: 0x0004B5D4
		bool IStylePropertyAnimations.Start(StylePropertyId id, Color from, Color to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x0004D3FC File Offset: 0x0004B5FC
		bool IStylePropertyAnimations.StartEnum(StylePropertyId id, int from, int to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x0004D424 File Offset: 0x0004B624
		bool IStylePropertyAnimations.Start(StylePropertyId id, Background from, Background to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x0004D44C File Offset: 0x0004B64C
		bool IStylePropertyAnimations.Start(StylePropertyId id, FontDefinition from, FontDefinition to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x0004D474 File Offset: 0x0004B674
		bool IStylePropertyAnimations.Start(StylePropertyId id, Font from, Font to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x0004D49C File Offset: 0x0004B69C
		bool IStylePropertyAnimations.Start(StylePropertyId id, TextShadow from, TextShadow to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x0004D4C4 File Offset: 0x0004B6C4
		bool IStylePropertyAnimations.Start(StylePropertyId id, Scale from, Scale to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x0004D4EC File Offset: 0x0004B6EC
		bool IStylePropertyAnimations.Start(StylePropertyId id, Translate from, Translate to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0004D514 File Offset: 0x0004B714
		bool IStylePropertyAnimations.Start(StylePropertyId id, Rotate from, Rotate to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x0004D53C File Offset: 0x0004B73C
		bool IStylePropertyAnimations.Start(StylePropertyId id, TransformOrigin from, TransformOrigin to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x0004D564 File Offset: 0x0004B764
		bool IStylePropertyAnimations.Start(StylePropertyId id, BackgroundPosition from, BackgroundPosition to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x0004D58C File Offset: 0x0004B78C
		bool IStylePropertyAnimations.Start(StylePropertyId id, BackgroundRepeat from, BackgroundRepeat to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x0004D5B4 File Offset: 0x0004B7B4
		bool IStylePropertyAnimations.Start(StylePropertyId id, BackgroundSize from, BackgroundSize to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			return this.GetStylePropertyAnimationSystem().StartTransition(this, id, from, to, durationMs, delayMs, easingCurve);
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x0004D5DB File Offset: 0x0004B7DB
		void IStylePropertyAnimations.CancelAnimation(StylePropertyId id)
		{
			IStylePropertyAnimationSystem stylePropertyAnimationSystem = this.GetStylePropertyAnimationSystem();
			if (stylePropertyAnimationSystem != null)
			{
				stylePropertyAnimationSystem.CancelAnimation(this, id);
			}
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x0004D5F4 File Offset: 0x0004B7F4
		void IStylePropertyAnimations.CancelAllAnimations()
		{
			bool flag = this.hasRunningAnimations || this.hasCompletedAnimations;
			if (flag)
			{
				IStylePropertyAnimationSystem stylePropertyAnimationSystem = this.GetStylePropertyAnimationSystem();
				if (stylePropertyAnimationSystem != null)
				{
					stylePropertyAnimationSystem.CancelAllAnimations(this);
				}
			}
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x0004D62A File Offset: 0x0004B82A
		void IStylePropertyAnimations.UpdateAnimation(StylePropertyId id)
		{
			this.GetStylePropertyAnimationSystem().UpdateAnimation(this, id);
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x0004D63C File Offset: 0x0004B83C
		void IStylePropertyAnimations.GetAllAnimations(List<StylePropertyId> outPropertyIds)
		{
			bool flag = this.hasRunningAnimations || this.hasCompletedAnimations;
			if (flag)
			{
				this.GetStylePropertyAnimationSystem().GetAllAnimations(this, outPropertyIds);
			}
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x0004D670 File Offset: 0x0004B870
		internal bool TryConvertLengthUnits(StylePropertyId id, ref Length from, ref Length to, int subPropertyIndex = 0)
		{
			bool flag = from.IsAuto() || from.IsNone() || to.IsAuto() || to.IsNone();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = float.IsNaN(from.value) || float.IsNaN(to.value);
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = from.unit == to.unit;
					if (flag4)
					{
						flag2 = true;
					}
					else
					{
						bool flag5 = to.unit == LengthUnit.Pixel;
						if (flag5)
						{
							bool flag6 = Mathf.Approximately(from.value, 0f);
							if (flag6)
							{
								from = new Length(0f, LengthUnit.Pixel);
								return true;
							}
							float? parentSizeForLengthConversion = this.GetParentSizeForLengthConversion(id, subPropertyIndex);
							bool flag7 = parentSizeForLengthConversion == null || parentSizeForLengthConversion.Value < 0f;
							if (flag7)
							{
								return false;
							}
							from = new Length(from.value * parentSizeForLengthConversion.Value / 100f, LengthUnit.Pixel);
						}
						else
						{
							Assert.AreEqual<LengthUnit>(LengthUnit.Percent, to.unit);
							float? parentSizeForLengthConversion2 = this.GetParentSizeForLengthConversion(id, subPropertyIndex);
							bool flag8 = parentSizeForLengthConversion2 == null || parentSizeForLengthConversion2.Value <= 0f;
							if (flag8)
							{
								return false;
							}
							from = new Length(from.value * 100f / parentSizeForLengthConversion2.Value, LengthUnit.Percent);
						}
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x0004D7E8 File Offset: 0x0004B9E8
		internal bool TryConvertTransformOriginUnits(ref TransformOrigin from, ref TransformOrigin to)
		{
			Length x = from.x;
			Length y = from.y;
			Length x2 = to.x;
			Length y2 = to.y;
			bool flag = !this.TryConvertLengthUnits(StylePropertyId.TransformOrigin, ref x, ref x2, 0);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !this.TryConvertLengthUnits(StylePropertyId.TransformOrigin, ref y, ref y2, 1);
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					from.x = x;
					from.y = y;
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x0004D868 File Offset: 0x0004BA68
		internal bool TryConvertTranslateUnits(ref Translate from, ref Translate to)
		{
			Length x = from.x;
			Length y = from.y;
			Length x2 = to.x;
			Length y2 = to.y;
			bool flag = !this.TryConvertLengthUnits(StylePropertyId.Translate, ref x, ref x2, 0);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !this.TryConvertLengthUnits(StylePropertyId.Translate, ref y, ref y2, 1);
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					from.x = x;
					from.y = y;
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x0004D8E8 File Offset: 0x0004BAE8
		internal bool TryConvertBackgroundSizeUnits(ref BackgroundSize from, ref BackgroundSize to)
		{
			Length x = from.x;
			Length y = from.y;
			Length x2 = to.x;
			Length y2 = to.y;
			bool flag = !this.TryConvertLengthUnits(StylePropertyId.BackgroundSize, ref x, ref x2, 0);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !this.TryConvertLengthUnits(StylePropertyId.BackgroundSize, ref y, ref y2, 1);
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					from.x = x;
					from.y = y;
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x0004D968 File Offset: 0x0004BB68
		private float? GetParentSizeForLengthConversion(StylePropertyId id, int subPropertyIndex = 0)
		{
			if (id <= StylePropertyId.WordSpacing)
			{
				if (id - StylePropertyId.FontSize <= 1 || id == StylePropertyId.UnityParagraphSpacing || id == StylePropertyId.WordSpacing)
				{
					return null;
				}
			}
			else if (id <= StylePropertyId.Translate)
			{
				switch (id)
				{
				case StylePropertyId.Bottom:
				case StylePropertyId.Height:
				case StylePropertyId.MaxHeight:
				case StylePropertyId.MinHeight:
				case StylePropertyId.Top:
				{
					VisualElement parent = this.hierarchy.parent;
					return (parent != null) ? new float?(parent.resolvedStyle.height) : null;
				}
				case StylePropertyId.Display:
				case StylePropertyId.FlexDirection:
				case StylePropertyId.FlexGrow:
				case StylePropertyId.FlexShrink:
				case StylePropertyId.FlexWrap:
				case StylePropertyId.JustifyContent:
				case StylePropertyId.Position:
					break;
				case StylePropertyId.FlexBasis:
				{
					bool flag = this.hierarchy.parent == null;
					if (flag)
					{
						return null;
					}
					FlexDirection flexDirection = this.hierarchy.parent.resolvedStyle.flexDirection;
					FlexDirection flexDirection2 = flexDirection;
					if (flexDirection2 > FlexDirection.ColumnReverse)
					{
						return new float?(this.hierarchy.parent.resolvedStyle.width);
					}
					return new float?(this.hierarchy.parent.resolvedStyle.height);
				}
				case StylePropertyId.Left:
				case StylePropertyId.MarginBottom:
				case StylePropertyId.MarginLeft:
				case StylePropertyId.MarginRight:
				case StylePropertyId.MarginTop:
				case StylePropertyId.MaxWidth:
				case StylePropertyId.MinWidth:
				case StylePropertyId.PaddingBottom:
				case StylePropertyId.PaddingLeft:
				case StylePropertyId.PaddingRight:
				case StylePropertyId.PaddingTop:
				case StylePropertyId.Right:
				case StylePropertyId.Width:
				{
					VisualElement parent2 = this.hierarchy.parent;
					return (parent2 != null) ? new float?(parent2.resolvedStyle.width) : null;
				}
				default:
					if (id - StylePropertyId.TransformOrigin <= 1)
					{
						return new float?((subPropertyIndex == 0) ? this.resolvedStyle.width : this.resolvedStyle.height);
					}
					break;
				}
			}
			else if (id - StylePropertyId.BorderBottomLeftRadius <= 1 || id - StylePropertyId.BorderTopLeftRadius <= 1)
			{
				return new float?(this.resolvedStyle.width);
			}
			return null;
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x0004DBAA File Offset: 0x0004BDAA
		// (set) Token: 0x060011C9 RID: 4553 RVA: 0x0004DBC0 File Offset: 0x0004BDC0
		internal bool isCompositeRoot
		{
			get
			{
				return (this.m_Flags & VisualElementFlags.CompositeRoot) == VisualElementFlags.CompositeRoot;
			}
			set
			{
				this.m_Flags = (value ? (this.m_Flags | VisualElementFlags.CompositeRoot) : (this.m_Flags & ~VisualElementFlags.CompositeRoot));
				if (value)
				{
					this.SetAsNextParentWithEventCallback();
				}
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x0004DBFD File Offset: 0x0004BDFD
		// (set) Token: 0x060011CB RID: 4555 RVA: 0x0004DC12 File Offset: 0x0004BE12
		internal bool isHierarchyDisplayed
		{
			get
			{
				return (this.m_Flags & VisualElementFlags.HierarchyDisplayed) == VisualElementFlags.HierarchyDisplayed;
			}
			set
			{
				this.m_Flags = (value ? (this.m_Flags | VisualElementFlags.HierarchyDisplayed) : (this.m_Flags & ~VisualElementFlags.HierarchyDisplayed));
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x060011CC RID: 4556 RVA: 0x0004DC37 File Offset: 0x0004BE37
		// (set) Token: 0x060011CD RID: 4557 RVA: 0x0004DC40 File Offset: 0x0004BE40
		public string viewDataKey
		{
			get
			{
				return this.m_ViewDataKey;
			}
			set
			{
				bool flag = this.m_ViewDataKey != value;
				if (flag)
				{
					this.m_ViewDataKey = value;
					bool flag2 = !string.IsNullOrEmpty(value);
					if (flag2)
					{
						this.IncrementVersion(VersionChangeType.ViewData);
					}
				}
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x060011CE RID: 4558 RVA: 0x0004DC7C File Offset: 0x0004BE7C
		// (set) Token: 0x060011CF RID: 4559 RVA: 0x0004DC91 File Offset: 0x0004BE91
		internal bool enableViewDataPersistence
		{
			get
			{
				return (this.m_Flags & VisualElementFlags.EnableViewDataPersistence) == VisualElementFlags.EnableViewDataPersistence;
			}
			private set
			{
				this.m_Flags = (value ? (this.m_Flags | VisualElementFlags.EnableViewDataPersistence) : (this.m_Flags & ~VisualElementFlags.EnableViewDataPersistence));
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x060011D0 RID: 4560 RVA: 0x0004DCB8 File Offset: 0x0004BEB8
		// (set) Token: 0x060011D1 RID: 4561 RVA: 0x0004DCD9 File Offset: 0x0004BED9
		public object userData
		{
			get
			{
				object obj;
				this.TryGetPropertyInternal(VisualElement.userDataPropertyKey, out obj);
				return obj;
			}
			set
			{
				this.SetPropertyInternal(VisualElement.userDataPropertyKey, value);
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x060011D2 RID: 4562 RVA: 0x0004DCEC File Offset: 0x0004BEEC
		public override bool canGrabFocus
		{
			get
			{
				bool flag = false;
				for (VisualElement visualElement = this.hierarchy.parent; visualElement != null; visualElement = visualElement.parent)
				{
					bool isCompositeRoot = visualElement.isCompositeRoot;
					if (isCompositeRoot)
					{
						flag |= !visualElement.canGrabFocus;
						break;
					}
				}
				return !flag && this.visible && this.resolvedStyle.display != DisplayStyle.None && this.enabledInHierarchy && base.canGrabFocus;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x0004DD6C File Offset: 0x0004BF6C
		public override FocusController focusController
		{
			get
			{
				IPanel panel = this.panel;
				return (panel != null) ? panel.focusController : null;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x060011D4 RID: 4564 RVA: 0x0004DD90 File Offset: 0x0004BF90
		// (set) Token: 0x060011D5 RID: 4565 RVA: 0x0004DDE0 File Offset: 0x0004BFE0
		public UsageHints usageHints
		{
			get
			{
				return (((this.renderHints & RenderHints.GroupTransform) != RenderHints.None) ? UsageHints.GroupTransform : UsageHints.None) | (((this.renderHints & RenderHints.BoneTransform) != RenderHints.None) ? UsageHints.DynamicTransform : UsageHints.None) | (((this.renderHints & RenderHints.MaskContainer) != RenderHints.None) ? UsageHints.MaskContainer : UsageHints.None) | (((this.renderHints & RenderHints.DynamicColor) != RenderHints.None) ? UsageHints.DynamicColor : UsageHints.None);
			}
			set
			{
				bool flag = (value & UsageHints.GroupTransform) > UsageHints.None;
				if (flag)
				{
					this.renderHints |= RenderHints.GroupTransform;
				}
				else
				{
					this.renderHints &= ~RenderHints.GroupTransform;
				}
				bool flag2 = (value & UsageHints.DynamicTransform) > UsageHints.None;
				if (flag2)
				{
					this.renderHints |= RenderHints.BoneTransform;
				}
				else
				{
					this.renderHints &= ~RenderHints.BoneTransform;
				}
				bool flag3 = (value & UsageHints.MaskContainer) > UsageHints.None;
				if (flag3)
				{
					this.renderHints |= RenderHints.MaskContainer;
				}
				else
				{
					this.renderHints &= ~RenderHints.MaskContainer;
				}
				bool flag4 = (value & UsageHints.DynamicColor) > UsageHints.None;
				if (flag4)
				{
					this.renderHints |= RenderHints.DynamicColor;
				}
				else
				{
					this.renderHints &= ~RenderHints.DynamicColor;
				}
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x060011D6 RID: 4566 RVA: 0x0004DE9C File Offset: 0x0004C09C
		// (set) Token: 0x060011D7 RID: 4567 RVA: 0x0004DEB4 File Offset: 0x0004C0B4
		internal RenderHints renderHints
		{
			get
			{
				return this.m_RenderHints;
			}
			set
			{
				RenderHints renderHints = this.m_RenderHints & ~(RenderHints.DirtyGroupTransform | RenderHints.DirtyBoneTransform | RenderHints.DirtyClipWithScissors | RenderHints.DirtyMaskContainer | RenderHints.DirtyDynamicColor);
				RenderHints renderHints2 = value & ~(RenderHints.DirtyGroupTransform | RenderHints.DirtyBoneTransform | RenderHints.DirtyClipWithScissors | RenderHints.DirtyMaskContainer | RenderHints.DirtyDynamicColor);
				RenderHints renderHints3 = renderHints ^ renderHints2;
				bool flag = renderHints3 > RenderHints.None;
				if (flag)
				{
					RenderHints renderHints4 = this.m_RenderHints & RenderHints.DirtyAll;
					RenderHints renderHints5 = renderHints3 << 5;
					this.m_RenderHints = renderHints2 | renderHints4 | renderHints5;
					this.IncrementVersion(VersionChangeType.RenderHints);
				}
			}
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x0004DF11 File Offset: 0x0004C111
		internal void MarkRenderHintsClean()
		{
			this.m_RenderHints &= ~(RenderHints.DirtyGroupTransform | RenderHints.DirtyBoneTransform | RenderHints.DirtyClipWithScissors | RenderHints.DirtyMaskContainer | RenderHints.DirtyDynamicColor);
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x060011D9 RID: 4569 RVA: 0x0004DF28 File Offset: 0x0004C128
		public ITransform transform
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x060011DA RID: 4570 RVA: 0x0004DF3C File Offset: 0x0004C13C
		// (set) Token: 0x060011DB RID: 4571 RVA: 0x0004DF59 File Offset: 0x0004C159
		Vector3 ITransform.position
		{
			get
			{
				return this.resolvedStyle.translate;
			}
			set
			{
				this.style.translate = new Translate(value.x, value.y, value.z);
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x060011DC RID: 4572 RVA: 0x0004DF90 File Offset: 0x0004C190
		Vector3 ITransform.scale
		{
			get
			{
				return this.resolvedStyle.scale.value;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x060011DD RID: 4573 RVA: 0x0004DFB5 File Offset: 0x0004C1B5
		// (set) Token: 0x060011DE RID: 4574 RVA: 0x0004DFC4 File Offset: 0x0004C1C4
		internal bool isLayoutManual
		{
			get
			{
				return (this.m_Flags & VisualElementFlags.LayoutManual) == VisualElementFlags.LayoutManual;
			}
			private set
			{
				this.m_Flags = (value ? (this.m_Flags | VisualElementFlags.LayoutManual) : (this.m_Flags & ~VisualElementFlags.LayoutManual));
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x060011DF RID: 4575 RVA: 0x0004DFE3 File Offset: 0x0004C1E3
		internal float scaledPixelsPerPoint
		{
			get
			{
				BaseVisualElementPanel elementPanel = this.elementPanel;
				return (elementPanel != null) ? elementPanel.scaledPixelsPerPoint : GUIUtility.pixelsPerPoint;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x060011E0 RID: 4576 RVA: 0x0004DFFC File Offset: 0x0004C1FC
		// (set) Token: 0x060011E1 RID: 4577 RVA: 0x0004E07C File Offset: 0x0004C27C
		public Rect layout
		{
			get
			{
				Rect layout = this.m_Layout;
				bool flag = this.yogaNode != null && !this.isLayoutManual;
				if (flag)
				{
					layout.x = this.yogaNode.LayoutX;
					layout.y = this.yogaNode.LayoutY;
					layout.width = this.yogaNode.LayoutWidth;
					layout.height = this.yogaNode.LayoutHeight;
				}
				return layout;
			}
			internal set
			{
				bool flag = this.yogaNode == null;
				if (flag)
				{
					this.yogaNode = new YogaNode(null);
				}
				bool flag2 = this.isLayoutManual && this.m_Layout == value;
				if (!flag2)
				{
					Rect layout = this.layout;
					VersionChangeType versionChangeType = (VersionChangeType)0;
					bool flag3 = !Mathf.Approximately(layout.x, value.x) || !Mathf.Approximately(layout.y, value.y);
					if (flag3)
					{
						versionChangeType |= VersionChangeType.Transform;
					}
					bool flag4 = !Mathf.Approximately(layout.width, value.width) || !Mathf.Approximately(layout.height, value.height);
					if (flag4)
					{
						versionChangeType |= VersionChangeType.Size;
					}
					this.m_Layout = value;
					this.isLayoutManual = true;
					IStyle style = this.style;
					style.position = Position.Absolute;
					style.marginLeft = 0f;
					style.marginRight = 0f;
					style.marginBottom = 0f;
					style.marginTop = 0f;
					style.left = value.x;
					style.top = value.y;
					style.right = float.NaN;
					style.bottom = float.NaN;
					style.width = value.width;
					style.height = value.height;
					bool flag5 = versionChangeType > (VersionChangeType)0;
					if (flag5)
					{
						this.IncrementVersion(versionChangeType);
					}
				}
			}
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x0004E230 File Offset: 0x0004C430
		internal void ClearManualLayout()
		{
			this.isLayoutManual = false;
			IStyle style = this.style;
			style.position = StyleKeyword.Null;
			style.marginLeft = StyleKeyword.Null;
			style.marginRight = StyleKeyword.Null;
			style.marginBottom = StyleKeyword.Null;
			style.marginTop = StyleKeyword.Null;
			style.left = StyleKeyword.Null;
			style.top = StyleKeyword.Null;
			style.right = StyleKeyword.Null;
			style.bottom = StyleKeyword.Null;
			style.width = StyleKeyword.Null;
			style.height = StyleKeyword.Null;
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x060011E3 RID: 4579 RVA: 0x0004E2DC File Offset: 0x0004C4DC
		public Rect contentRect
		{
			get
			{
				Spacing spacing = new Spacing(this.resolvedStyle.paddingLeft, this.resolvedStyle.paddingTop, this.resolvedStyle.paddingRight, this.resolvedStyle.paddingBottom);
				return this.paddingRect - spacing;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x060011E4 RID: 4580 RVA: 0x0004E330 File Offset: 0x0004C530
		protected Rect paddingRect
		{
			get
			{
				Spacing spacing = new Spacing(this.resolvedStyle.borderLeftWidth, this.resolvedStyle.borderTopWidth, this.resolvedStyle.borderRightWidth, this.resolvedStyle.borderBottomWidth);
				return this.rect - spacing;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x0004E381 File Offset: 0x0004C581
		// (set) Token: 0x060011E6 RID: 4582 RVA: 0x0004E38E File Offset: 0x0004C58E
		internal bool isBoundingBoxDirty
		{
			get
			{
				return (this.m_Flags & VisualElementFlags.BoundingBoxDirty) == VisualElementFlags.BoundingBoxDirty;
			}
			set
			{
				this.m_Flags = (value ? (this.m_Flags | VisualElementFlags.BoundingBoxDirty) : (this.m_Flags & ~VisualElementFlags.BoundingBoxDirty));
			}
		}

		// Token: 0x1700047E RID: 1150
		// (set) Token: 0x060011E7 RID: 4583 RVA: 0x0004E3AC File Offset: 0x0004C5AC
		internal bool isWorldBoundingBoxDirty
		{
			set
			{
				this.m_Flags = (value ? (this.m_Flags | VisualElementFlags.WorldBoundingBoxDirty) : (this.m_Flags & ~VisualElementFlags.WorldBoundingBoxDirty));
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x060011E8 RID: 4584 RVA: 0x0004E3CB File Offset: 0x0004C5CB
		internal bool isWorldBoundingBoxOrDependenciesDirty
		{
			get
			{
				return (this.m_Flags & (VisualElementFlags.WorldTransformDirty | VisualElementFlags.BoundingBoxDirty | VisualElementFlags.WorldBoundingBoxDirty)) > (VisualElementFlags)0;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x0004E3DC File Offset: 0x0004C5DC
		internal Rect boundingBox
		{
			get
			{
				bool isBoundingBoxDirty = this.isBoundingBoxDirty;
				if (isBoundingBoxDirty)
				{
					this.UpdateBoundingBox();
					this.isBoundingBoxDirty = false;
				}
				return this.m_BoundingBox;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x060011EA RID: 4586 RVA: 0x0004E410 File Offset: 0x0004C610
		internal Rect worldBoundingBox
		{
			get
			{
				bool isWorldBoundingBoxOrDependenciesDirty = this.isWorldBoundingBoxOrDependenciesDirty;
				if (isWorldBoundingBoxOrDependenciesDirty)
				{
					this.UpdateWorldBoundingBox();
					this.isWorldBoundingBoxDirty = false;
				}
				return this.m_WorldBoundingBox;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x060011EB RID: 4587 RVA: 0x0004E444 File Offset: 0x0004C644
		private Rect boundingBoxInParentSpace
		{
			get
			{
				Rect boundingBox = this.boundingBox;
				this.TransformAlignedRectToParentSpace(ref boundingBox);
				return boundingBox;
			}
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x0004E468 File Offset: 0x0004C668
		internal void UpdateBoundingBox()
		{
			bool flag = float.IsNaN(this.rect.x) || float.IsNaN(this.rect.y) || float.IsNaN(this.rect.width) || float.IsNaN(this.rect.height);
			if (flag)
			{
				this.m_BoundingBox = Rect.zero;
			}
			else
			{
				this.m_BoundingBox = this.rect;
				bool flag2 = !this.ShouldClip();
				if (flag2)
				{
					int count = this.m_Children.Count;
					for (int i = 0; i < count; i++)
					{
						Rect boundingBoxInParentSpace = this.m_Children[i].boundingBoxInParentSpace;
						this.m_BoundingBox.xMin = Math.Min(this.m_BoundingBox.xMin, boundingBoxInParentSpace.xMin);
						this.m_BoundingBox.xMax = Math.Max(this.m_BoundingBox.xMax, boundingBoxInParentSpace.xMax);
						this.m_BoundingBox.yMin = Math.Min(this.m_BoundingBox.yMin, boundingBoxInParentSpace.yMin);
						this.m_BoundingBox.yMax = Math.Max(this.m_BoundingBox.yMax, boundingBoxInParentSpace.yMax);
					}
				}
			}
			this.isWorldBoundingBoxDirty = true;
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x0004E5D3 File Offset: 0x0004C7D3
		internal void UpdateWorldBoundingBox()
		{
			this.m_WorldBoundingBox = this.boundingBox;
			VisualElement.TransformAlignedRect(this.worldTransformRef, ref this.m_WorldBoundingBox);
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x060011EE RID: 4590 RVA: 0x0004E5F4 File Offset: 0x0004C7F4
		public Rect worldBound
		{
			get
			{
				Rect rect = this.rect;
				VisualElement.TransformAlignedRect(this.worldTransformRef, ref rect);
				return rect;
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x060011EF RID: 4591 RVA: 0x0004E61C File Offset: 0x0004C81C
		public Rect localBound
		{
			get
			{
				Rect rect = this.rect;
				this.TransformAlignedRectToParentSpace(ref rect);
				return rect;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x060011F0 RID: 4592 RVA: 0x0004E640 File Offset: 0x0004C840
		internal Rect rect
		{
			get
			{
				Rect layout = this.layout;
				return new Rect(0f, 0f, layout.width, layout.height);
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x060011F1 RID: 4593 RVA: 0x0004E676 File Offset: 0x0004C876
		// (set) Token: 0x060011F2 RID: 4594 RVA: 0x0004E683 File Offset: 0x0004C883
		internal bool isWorldTransformDirty
		{
			get
			{
				return (this.m_Flags & VisualElementFlags.WorldTransformDirty) == VisualElementFlags.WorldTransformDirty;
			}
			set
			{
				this.m_Flags = (value ? (this.m_Flags | VisualElementFlags.WorldTransformDirty) : (this.m_Flags & ~VisualElementFlags.WorldTransformDirty));
			}
		}

		// Token: 0x17000487 RID: 1159
		// (set) Token: 0x060011F3 RID: 4595 RVA: 0x0004E6A1 File Offset: 0x0004C8A1
		internal bool isWorldTransformInverseDirty
		{
			set
			{
				this.m_Flags = (value ? (this.m_Flags | VisualElementFlags.WorldTransformInverseDirty) : (this.m_Flags & ~VisualElementFlags.WorldTransformInverseDirty));
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x060011F4 RID: 4596 RVA: 0x0004E6BF File Offset: 0x0004C8BF
		internal bool isWorldTransformInverseOrDependenciesDirty
		{
			get
			{
				return (this.m_Flags & (VisualElementFlags.WorldTransformDirty | VisualElementFlags.WorldTransformInverseDirty)) > (VisualElementFlags)0;
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x060011F5 RID: 4597 RVA: 0x0004E6CC File Offset: 0x0004C8CC
		public Matrix4x4 worldTransform
		{
			get
			{
				bool isWorldTransformDirty = this.isWorldTransformDirty;
				if (isWorldTransformDirty)
				{
					this.UpdateWorldTransform();
				}
				return this.m_WorldTransformCache;
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x060011F6 RID: 4598 RVA: 0x0004E6F8 File Offset: 0x0004C8F8
		internal ref Matrix4x4 worldTransformRef
		{
			get
			{
				bool isWorldTransformDirty = this.isWorldTransformDirty;
				if (isWorldTransformDirty)
				{
					this.UpdateWorldTransform();
				}
				return ref this.m_WorldTransformCache;
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x0004E724 File Offset: 0x0004C924
		internal ref Matrix4x4 worldTransformInverse
		{
			get
			{
				bool isWorldTransformInverseOrDependenciesDirty = this.isWorldTransformInverseOrDependenciesDirty;
				if (isWorldTransformInverseOrDependenciesDirty)
				{
					this.UpdateWorldTransformInverse();
				}
				return ref this.m_WorldTransformInverseCache;
			}
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x0004E750 File Offset: 0x0004C950
		internal void UpdateWorldTransform()
		{
			bool flag = this.elementPanel != null && !this.elementPanel.duringLayoutPhase;
			if (flag)
			{
				this.isWorldTransformDirty = false;
			}
			bool flag2 = this.hierarchy.parent != null;
			if (flag2)
			{
				bool hasDefaultRotationAndScale = this.hasDefaultRotationAndScale;
				if (hasDefaultRotationAndScale)
				{
					VisualElement.TranslateMatrix34(this.hierarchy.parent.worldTransformRef, this.positionWithLayout, out this.m_WorldTransformCache);
				}
				else
				{
					Matrix4x4 matrix4x;
					this.GetPivotedMatrixWithLayout(out matrix4x);
					VisualElement.MultiplyMatrix34(this.hierarchy.parent.worldTransformRef, ref matrix4x, out this.m_WorldTransformCache);
				}
			}
			else
			{
				this.GetPivotedMatrixWithLayout(out this.m_WorldTransformCache);
			}
			this.isWorldTransformInverseDirty = true;
			this.isWorldBoundingBoxDirty = true;
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x0004E81C File Offset: 0x0004CA1C
		internal void UpdateWorldTransformInverse()
		{
			Matrix4x4.Inverse3DAffine(this.worldTransform, ref this.m_WorldTransformInverseCache);
			this.isWorldTransformInverseDirty = false;
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x060011FA RID: 4602 RVA: 0x0004E839 File Offset: 0x0004CA39
		// (set) Token: 0x060011FB RID: 4603 RVA: 0x0004E846 File Offset: 0x0004CA46
		internal bool isWorldClipDirty
		{
			get
			{
				return (this.m_Flags & VisualElementFlags.WorldClipDirty) == VisualElementFlags.WorldClipDirty;
			}
			set
			{
				this.m_Flags = (value ? (this.m_Flags | VisualElementFlags.WorldClipDirty) : (this.m_Flags & ~VisualElementFlags.WorldClipDirty));
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x060011FC RID: 4604 RVA: 0x0004E864 File Offset: 0x0004CA64
		internal Rect worldClip
		{
			get
			{
				bool isWorldClipDirty = this.isWorldClipDirty;
				if (isWorldClipDirty)
				{
					this.UpdateWorldClip();
					this.isWorldClipDirty = false;
				}
				return this.m_WorldClip;
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x060011FD RID: 4605 RVA: 0x0004E898 File Offset: 0x0004CA98
		internal Rect worldClipMinusGroup
		{
			get
			{
				bool isWorldClipDirty = this.isWorldClipDirty;
				if (isWorldClipDirty)
				{
					this.UpdateWorldClip();
					this.isWorldClipDirty = false;
				}
				return this.m_WorldClipMinusGroup;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060011FE RID: 4606 RVA: 0x0004E8CC File Offset: 0x0004CACC
		internal bool worldClipIsInfinite
		{
			get
			{
				bool isWorldClipDirty = this.isWorldClipDirty;
				if (isWorldClipDirty)
				{
					this.UpdateWorldClip();
					this.isWorldClipDirty = false;
				}
				return this.m_WorldClipIsInfinite;
			}
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x0004E900 File Offset: 0x0004CB00
		internal void EnsureWorldTransformAndClipUpToDate()
		{
			bool isWorldTransformDirty = this.isWorldTransformDirty;
			if (isWorldTransformDirty)
			{
				this.UpdateWorldTransform();
			}
			bool isWorldClipDirty = this.isWorldClipDirty;
			if (isWorldClipDirty)
			{
				this.UpdateWorldClip();
				this.isWorldClipDirty = false;
			}
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x0004E93C File Offset: 0x0004CB3C
		private void UpdateWorldClip()
		{
			bool flag = this.hierarchy.parent != null;
			if (flag)
			{
				this.m_WorldClip = this.hierarchy.parent.worldClip;
				bool flag2 = this.hierarchy.parent.worldClipIsInfinite;
				bool flag3 = this.hierarchy.parent != this.renderChainData.groupTransformAncestor;
				if (flag3)
				{
					this.m_WorldClipMinusGroup = this.hierarchy.parent.worldClipMinusGroup;
				}
				else
				{
					flag2 = true;
					this.m_WorldClipMinusGroup = VisualElement.s_InfiniteRect;
				}
				bool flag4 = this.ShouldClip();
				if (flag4)
				{
					Rect rect = this.SubstractBorderPadding(this.worldBound);
					this.m_WorldClip = this.CombineClipRects(rect, this.m_WorldClip);
					this.m_WorldClipMinusGroup = (flag2 ? rect : this.CombineClipRects(rect, this.m_WorldClipMinusGroup));
					this.m_WorldClipIsInfinite = false;
				}
				else
				{
					this.m_WorldClipIsInfinite = flag2;
				}
			}
			else
			{
				this.m_WorldClipMinusGroup = (this.m_WorldClip = ((this.panel != null) ? this.panel.visualTree.rect : VisualElement.s_InfiniteRect));
				this.m_WorldClipIsInfinite = true;
			}
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x0004EA78 File Offset: 0x0004CC78
		private Rect CombineClipRects(Rect rect, Rect parentRect)
		{
			float num = Mathf.Max(rect.xMin, parentRect.xMin);
			float num2 = Mathf.Min(rect.xMax, parentRect.xMax);
			float num3 = Mathf.Max(rect.yMin, parentRect.yMin);
			float num4 = Mathf.Min(rect.yMax, parentRect.yMax);
			float num5 = Mathf.Max(num2 - num, 0f);
			float num6 = Mathf.Max(num4 - num3, 0f);
			return new Rect(num, num3, num5, num6);
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x0004EB08 File Offset: 0x0004CD08
		private Rect SubstractBorderPadding(Rect worldRect)
		{
			float m = this.worldTransform.m00;
			float m2 = this.worldTransform.m11;
			worldRect.x += this.resolvedStyle.borderLeftWidth * m;
			worldRect.y += this.resolvedStyle.borderTopWidth * m2;
			worldRect.width -= (this.resolvedStyle.borderLeftWidth + this.resolvedStyle.borderRightWidth) * m;
			worldRect.height -= (this.resolvedStyle.borderTopWidth + this.resolvedStyle.borderBottomWidth) * m2;
			bool flag = this.computedStyle.unityOverflowClipBox == OverflowClipBox.ContentBox;
			if (flag)
			{
				worldRect.x += this.resolvedStyle.paddingLeft * m;
				worldRect.y += this.resolvedStyle.paddingTop * m2;
				worldRect.width -= (this.resolvedStyle.paddingLeft + this.resolvedStyle.paddingRight) * m;
				worldRect.height -= (this.resolvedStyle.paddingTop + this.resolvedStyle.paddingBottom) * m2;
			}
			return worldRect;
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x0004EC5C File Offset: 0x0004CE5C
		internal static Rect ComputeAAAlignedBound(Rect position, Matrix4x4 mat)
		{
			Rect rect = position;
			Vector3 vector = mat.MultiplyPoint3x4(new Vector3(rect.x, rect.y, 0f));
			Vector3 vector2 = mat.MultiplyPoint3x4(new Vector3(rect.x + rect.width, rect.y, 0f));
			Vector3 vector3 = mat.MultiplyPoint3x4(new Vector3(rect.x, rect.y + rect.height, 0f));
			Vector3 vector4 = mat.MultiplyPoint3x4(new Vector3(rect.x + rect.width, rect.y + rect.height, 0f));
			return Rect.MinMaxRect(Mathf.Min(vector.x, Mathf.Min(vector2.x, Mathf.Min(vector3.x, vector4.x))), Mathf.Min(vector.y, Mathf.Min(vector2.y, Mathf.Min(vector3.y, vector4.y))), Mathf.Max(vector.x, Mathf.Max(vector2.x, Mathf.Max(vector3.x, vector4.x))), Mathf.Max(vector.y, Mathf.Max(vector2.y, Mathf.Max(vector3.y, vector4.y))));
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06001204 RID: 4612 RVA: 0x0004EDB8 File Offset: 0x0004CFB8
		// (set) Token: 0x06001205 RID: 4613 RVA: 0x0004EDD0 File Offset: 0x0004CFD0
		internal PseudoStates pseudoStates
		{
			get
			{
				return this.m_PseudoStates;
			}
			set
			{
				PseudoStates pseudoStates = this.m_PseudoStates ^ value;
				bool flag = pseudoStates > (PseudoStates)0;
				if (flag)
				{
					bool flag2 = (value & PseudoStates.Root) == PseudoStates.Root;
					if (flag2)
					{
						this.isRootVisualContainer = true;
					}
					bool flag3 = pseudoStates != PseudoStates.Root;
					if (flag3)
					{
						PseudoStates pseudoStates2 = pseudoStates & value;
						PseudoStates pseudoStates3 = pseudoStates & this.m_PseudoStates;
						bool flag4 = (this.triggerPseudoMask & pseudoStates2) != (PseudoStates)0 || (this.dependencyPseudoMask & pseudoStates3) > (PseudoStates)0;
						if (flag4)
						{
							this.IncrementVersion(VersionChangeType.StyleSheet);
						}
					}
					this.m_PseudoStates = value;
				}
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06001206 RID: 4614 RVA: 0x0004EE5D File Offset: 0x0004D05D
		// (set) Token: 0x06001207 RID: 4615 RVA: 0x0004EE65 File Offset: 0x0004D065
		internal int containedPointerIds { get; private set; }

		// Token: 0x06001208 RID: 4616 RVA: 0x0004EE70 File Offset: 0x0004D070
		private void UpdateHoverPseudoState()
		{
			bool flag = this.containedPointerIds == 0 || this.panel == null;
			if (flag)
			{
				this.pseudoStates &= ~PseudoStates.Hover;
			}
			else
			{
				bool flag2 = false;
				for (int i = 0; i < PointerId.maxPointers; i++)
				{
					bool flag3 = (this.containedPointerIds & (1 << i)) != 0;
					if (flag3)
					{
						IEventHandler capturingElement = this.panel.GetCapturingElement(i);
						bool flag4 = VisualElement.IsPartOfCapturedChain(this, in capturingElement);
						if (flag4)
						{
							flag2 = true;
							break;
						}
					}
				}
				bool flag5 = flag2;
				if (flag5)
				{
					this.pseudoStates |= PseudoStates.Hover;
				}
				else
				{
					this.pseudoStates &= ~PseudoStates.Hover;
				}
			}
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x0004EF24 File Offset: 0x0004D124
		private static bool IsPartOfCapturedChain(VisualElement self, in IEventHandler capturingElement)
		{
			bool flag = self == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = capturingElement == null;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = capturingElement == self;
					flag2 = flag4 || self.Contains(capturingElement as VisualElement);
				}
			}
			return flag2;
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x0004EF69 File Offset: 0x0004D169
		// (set) Token: 0x0600120B RID: 4619 RVA: 0x0004EF74 File Offset: 0x0004D174
		public PickingMode pickingMode
		{
			get
			{
				return this.m_PickingMode;
			}
			set
			{
				bool flag = this.m_PickingMode == value;
				if (!flag)
				{
					this.m_PickingMode = value;
					this.IncrementVersion(VersionChangeType.Picking);
				}
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x0600120C RID: 4620 RVA: 0x0004EFA4 File Offset: 0x0004D1A4
		// (set) Token: 0x0600120D RID: 4621 RVA: 0x0004EFBC File Offset: 0x0004D1BC
		public string name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				bool flag = this.m_Name == value;
				if (!flag)
				{
					this.m_Name = value;
					this.IncrementVersion(VersionChangeType.StyleSheet);
				}
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x0600120E RID: 4622 RVA: 0x0004EFEC File Offset: 0x0004D1EC
		internal List<string> classList
		{
			get
			{
				bool flag = this.m_ClassList == VisualElement.s_EmptyClassList;
				if (flag)
				{
					this.m_ClassList = ObjectListPool<string>.Get();
				}
				return this.m_ClassList;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x0600120F RID: 4623 RVA: 0x0004F022 File Offset: 0x0004D222
		internal string fullTypeName
		{
			get
			{
				return this.typeData.fullTypeName;
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06001210 RID: 4624 RVA: 0x0004F02F File Offset: 0x0004D22F
		internal string typeName
		{
			get
			{
				return this.typeData.typeName;
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06001211 RID: 4625 RVA: 0x0004F03C File Offset: 0x0004D23C
		// (set) Token: 0x06001212 RID: 4626 RVA: 0x0004F044 File Offset: 0x0004D244
		internal YogaNode yogaNode { get; private set; }

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x0004F04D File Offset: 0x0004D24D
		internal ref ComputedStyle computedStyle
		{
			get
			{
				return ref this.m_Style;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001214 RID: 4628 RVA: 0x0004F055 File Offset: 0x0004D255
		internal bool hasInlineStyle
		{
			get
			{
				return this.inlineStyleAccess != null;
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06001215 RID: 4629 RVA: 0x0004F060 File Offset: 0x0004D260
		// (set) Token: 0x06001216 RID: 4630 RVA: 0x0004F075 File Offset: 0x0004D275
		internal bool styleInitialized
		{
			get
			{
				return (this.m_Flags & VisualElementFlags.StyleInitialized) == VisualElementFlags.StyleInitialized;
			}
			set
			{
				this.m_Flags = (value ? (this.m_Flags | VisualElementFlags.StyleInitialized) : (this.m_Flags & ~VisualElementFlags.StyleInitialized));
			}
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x0004F09C File Offset: 0x0004D29C
		private void ChangeIMGUIContainerCount(int delta)
		{
			for (VisualElement visualElement = this; visualElement != null; visualElement = visualElement.hierarchy.parent)
			{
				visualElement.imguiContainerDescendantCount += delta;
			}
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x0004F0D8 File Offset: 0x0004D2D8
		public VisualElement()
		{
			UIElementsRuntimeUtilityNative.VisualElementCreation();
			this.m_Children = VisualElement.s_EmptyList;
			this.controlid = (VisualElement.s_NextId += 1U);
			this.hierarchy = new VisualElement.Hierarchy(this);
			this.m_ClassList = VisualElement.s_EmptyClassList;
			this.m_Flags = VisualElementFlags.Init;
			this.SetEnabled(true);
			base.focusable = false;
			this.name = string.Empty;
			this.yogaNode = new YogaNode(null);
			this.renderHints = RenderHints.None;
			EventInterestReflectionUtils.GetDefaultEventInterests(base.GetType(), out this.m_DefaultActionEventCategories, out this.m_DefaultActionAtTargetEventCategories);
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x0004F1F0 File Offset: 0x0004D3F0
		[EventInterest(new Type[]
		{
			typeof(MouseOverEvent),
			typeof(MouseOutEvent),
			typeof(MouseCaptureOutEvent),
			typeof(PointerEnterEvent),
			typeof(PointerLeaveEvent),
			typeof(PointerCaptureEvent),
			typeof(PointerCaptureOutEvent),
			typeof(BlurEvent),
			typeof(FocusEvent),
			typeof(TooltipEvent)
		})]
		protected override void ExecuteDefaultAction(EventBase evt)
		{
			base.ExecuteDefaultAction(evt);
			bool flag = evt == null;
			if (!flag)
			{
				bool flag2 = evt.eventTypeId == EventBase<MouseOverEvent>.TypeId() || evt.eventTypeId == EventBase<MouseOutEvent>.TypeId() || evt.eventTypeId == EventBase<MouseCaptureOutEvent>.TypeId();
				if (flag2)
				{
					this.UpdateCursorStyle(evt.eventTypeId);
				}
				else
				{
					bool flag3 = evt.eventTypeId == EventBase<PointerEnterEvent>.TypeId();
					if (flag3)
					{
						this.containedPointerIds |= 1 << ((IPointerEvent)evt).pointerId;
						this.UpdateHoverPseudoState();
					}
					else
					{
						bool flag4 = evt.eventTypeId == EventBase<PointerLeaveEvent>.TypeId();
						if (flag4)
						{
							this.containedPointerIds &= ~(1 << ((IPointerEvent)evt).pointerId);
							this.UpdateHoverPseudoState();
						}
						else
						{
							bool flag5 = evt.eventTypeId == EventBase<PointerCaptureEvent>.TypeId() || evt.eventTypeId == EventBase<PointerCaptureOutEvent>.TypeId();
							if (flag5)
							{
								for (VisualElement visualElement = this; visualElement != null; visualElement = visualElement.parent)
								{
									visualElement.UpdateHoverPseudoState();
								}
								BaseVisualElementPanel elementPanel = this.elementPanel;
								VisualElement visualElement2 = ((elementPanel != null) ? elementPanel.GetTopElementUnderPointer(((IPointerCaptureEventInternal)evt).pointerId) : null);
								VisualElement visualElement3 = visualElement2;
								while (visualElement3 != null && visualElement3 != this)
								{
									visualElement3.UpdateHoverPseudoState();
									visualElement3 = visualElement3.parent;
								}
							}
							else
							{
								bool flag6 = evt.eventTypeId == EventBase<BlurEvent>.TypeId();
								if (flag6)
								{
									this.pseudoStates &= ~PseudoStates.Focus;
								}
								else
								{
									bool flag7 = evt.eventTypeId == EventBase<FocusEvent>.TypeId();
									if (flag7)
									{
										this.pseudoStates |= PseudoStates.Focus;
									}
									else
									{
										bool flag8 = evt.eventTypeId == EventBase<TooltipEvent>.TypeId();
										if (flag8)
										{
											this.SetTooltip((TooltipEvent)evt);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x0004F3D8 File Offset: 0x0004D5D8
		internal virtual Rect GetTooltipRect()
		{
			return this.worldBound;
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x0004F3F0 File Offset: 0x0004D5F0
		private void SetTooltip(TooltipEvent e)
		{
			VisualElement visualElement = e.currentTarget as VisualElement;
			bool flag = visualElement != null && !string.IsNullOrEmpty(visualElement.tooltip);
			if (flag)
			{
				e.rect = visualElement.GetTooltipRect();
				e.tooltip = visualElement.tooltip;
				e.StopImmediatePropagation();
			}
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x0004F448 File Offset: 0x0004D648
		public sealed override void Focus()
		{
			bool flag = !this.canGrabFocus && this.hierarchy.parent != null;
			if (flag)
			{
				this.hierarchy.parent.Focus();
			}
			else
			{
				base.Focus();
			}
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x0004F498 File Offset: 0x0004D698
		internal void SetPanel(BaseVisualElementPanel p)
		{
			bool flag = this.panel == p;
			if (!flag)
			{
				List<VisualElement> list = VisualElementListPool.Get(0);
				try
				{
					list.Add(this);
					this.GatherAllChildren(list);
					EventDispatcherGate? eventDispatcherGate = null;
					bool flag2 = ((p != null) ? p.dispatcher : null) != null;
					if (flag2)
					{
						eventDispatcherGate = new EventDispatcherGate?(new EventDispatcherGate(p.dispatcher));
					}
					EventDispatcherGate? eventDispatcherGate2 = null;
					IPanel panel = this.panel;
					bool flag3 = ((panel != null) ? panel.dispatcher : null) != null && this.panel.dispatcher != ((p != null) ? p.dispatcher : null);
					if (flag3)
					{
						eventDispatcherGate2 = new EventDispatcherGate?(new EventDispatcherGate(this.panel.dispatcher));
					}
					BaseVisualElementPanel elementPanel = this.elementPanel;
					uint num = ((elementPanel != null) ? elementPanel.hierarchyVersion : 0U);
					EventDispatcherGate? eventDispatcherGate3 = eventDispatcherGate;
					try
					{
						EventDispatcherGate? eventDispatcherGate4 = eventDispatcherGate2;
						try
						{
							IPanel panel2 = this.panel;
							if (panel2 != null)
							{
								EventDispatcher dispatcher = panel2.dispatcher;
								if (dispatcher != null)
								{
									dispatcher.m_ClickDetector.Cleanup(list);
								}
							}
							foreach (VisualElement visualElement in list)
							{
								visualElement.WillChangePanel(p);
							}
							uint num2 = ((elementPanel != null) ? elementPanel.hierarchyVersion : 0U);
							bool flag4 = num != num2;
							if (flag4)
							{
								list.Clear();
								list.Add(this);
								this.GatherAllChildren(list);
							}
							VisualElementFlags visualElementFlags = ((p != null) ? VisualElementFlags.NeedsAttachToPanelEvent : ((VisualElementFlags)0));
							foreach (VisualElement visualElement2 in list)
							{
								visualElement2.elementPanel = p;
								visualElement2.m_Flags |= visualElementFlags;
								visualElement2.m_CachedNextParentWithEventCallback = null;
							}
							foreach (VisualElement visualElement3 in list)
							{
								visualElement3.HasChangedPanel(elementPanel);
							}
						}
						finally
						{
							if (eventDispatcherGate4 != null)
							{
								((IDisposable)eventDispatcherGate4.GetValueOrDefault()).Dispose();
							}
						}
					}
					finally
					{
						if (eventDispatcherGate3 != null)
						{
							((IDisposable)eventDispatcherGate3.GetValueOrDefault()).Dispose();
						}
					}
				}
				finally
				{
					VisualElementListPool.Release(list);
				}
			}
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x0004F790 File Offset: 0x0004D990
		private void WillChangePanel(BaseVisualElementPanel destinationPanel)
		{
			bool flag = this.panel != null;
			if (flag)
			{
				this.UnregisterRunningAnimations();
				bool flag2 = (this.m_Flags & VisualElementFlags.NeedsAttachToPanelEvent) == (VisualElementFlags)0;
				if (flag2)
				{
					bool flag3 = this.HasEventCallbacksOrDefaultActions(EventBase<DetachFromPanelEvent>.EventCategory);
					if (flag3)
					{
						using (DetachFromPanelEvent pooled = PanelChangedEventBase<DetachFromPanelEvent>.GetPooled(this.panel, destinationPanel))
						{
							pooled.target = this;
							base.HandleEventAtTargetAndDefaultPhase(pooled);
						}
					}
				}
				this.UnregisterRunningAnimations();
			}
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x0004F820 File Offset: 0x0004DA20
		private void HasChangedPanel(BaseVisualElementPanel prevPanel)
		{
			bool flag = this.panel != null;
			if (flag)
			{
				this.yogaNode.Config = this.elementPanel.yogaConfig;
				this.RegisterRunningAnimations();
				this.pseudoStates &= ~(PseudoStates.Active | PseudoStates.Hover | PseudoStates.Focus);
				bool flag2 = (this.m_Flags & VisualElementFlags.NeedsAttachToPanelEvent) == VisualElementFlags.NeedsAttachToPanelEvent;
				if (flag2)
				{
					bool flag3 = this.HasEventCallbacksOrDefaultActions(EventBase<AttachToPanelEvent>.EventCategory);
					if (flag3)
					{
						using (AttachToPanelEvent pooled = PanelChangedEventBase<AttachToPanelEvent>.GetPooled(prevPanel, this.panel))
						{
							pooled.target = this;
							base.HandleEventAtTargetAndDefaultPhase(pooled);
						}
					}
					this.m_Flags &= ~VisualElementFlags.NeedsAttachToPanelEvent;
				}
			}
			else
			{
				this.yogaNode.Config = YogaConfig.Default;
			}
			this.styleInitialized = false;
			this.IncrementVersion(VersionChangeType.Layout | VersionChangeType.StyleSheet | VersionChangeType.Transform);
			bool flag4 = !string.IsNullOrEmpty(this.viewDataKey);
			if (flag4)
			{
				this.IncrementVersion(VersionChangeType.ViewData);
			}
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x0004F92C File Offset: 0x0004DB2C
		public sealed override void SendEvent(EventBase e)
		{
			BaseVisualElementPanel elementPanel = this.elementPanel;
			if (elementPanel != null)
			{
				elementPanel.SendEvent(e, DispatchMode.Default);
			}
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x0004F943 File Offset: 0x0004DB43
		internal sealed override void SendEvent(EventBase e, DispatchMode dispatchMode)
		{
			BaseVisualElementPanel elementPanel = this.elementPanel;
			if (elementPanel != null)
			{
				elementPanel.SendEvent(e, dispatchMode);
			}
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x0004F95A File Offset: 0x0004DB5A
		internal void IncrementVersion(VersionChangeType changeType)
		{
			BaseVisualElementPanel elementPanel = this.elementPanel;
			if (elementPanel != null)
			{
				elementPanel.OnVersionChanged(this, changeType);
			}
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x0004F971 File Offset: 0x0004DB71
		internal void InvokeHierarchyChanged(HierarchyChangeType changeType)
		{
			BaseVisualElementPanel elementPanel = this.elementPanel;
			if (elementPanel != null)
			{
				elementPanel.InvokeHierarchyChanged(this, changeType);
			}
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x0004F988 File Offset: 0x0004DB88
		private bool SetEnabledFromHierarchyPrivate(bool state)
		{
			bool enabledInHierarchy = this.enabledInHierarchy;
			bool flag = false;
			if (state)
			{
				bool isParentEnabledInHierarchy = this.isParentEnabledInHierarchy;
				if (isParentEnabledInHierarchy)
				{
					bool enabledSelf = this.enabledSelf;
					if (enabledSelf)
					{
						this.RemoveFromClassList(VisualElement.disabledUssClassName);
					}
					else
					{
						flag = true;
						this.AddToClassList(VisualElement.disabledUssClassName);
					}
				}
				else
				{
					flag = true;
					this.RemoveFromClassList(VisualElement.disabledUssClassName);
				}
			}
			else
			{
				flag = true;
				this.EnableInClassList(VisualElement.disabledUssClassName, this.isParentEnabledInHierarchy);
			}
			bool flag2 = flag;
			if (flag2)
			{
				bool flag3 = this.focusController != null && this.focusController.IsFocused(this);
				if (flag3)
				{
					EventDispatcherGate? eventDispatcherGate = null;
					IPanel panel = this.panel;
					bool flag4 = ((panel != null) ? panel.dispatcher : null) != null;
					if (flag4)
					{
						eventDispatcherGate = new EventDispatcherGate?(new EventDispatcherGate(this.panel.dispatcher));
					}
					EventDispatcherGate? eventDispatcherGate2 = eventDispatcherGate;
					try
					{
						base.BlurImmediately();
					}
					finally
					{
						if (eventDispatcherGate2 != null)
						{
							((IDisposable)eventDispatcherGate2.GetValueOrDefault()).Dispose();
						}
					}
				}
				this.pseudoStates |= PseudoStates.Disabled;
			}
			else
			{
				this.pseudoStates &= ~PseudoStates.Disabled;
			}
			return enabledInHierarchy != this.enabledInHierarchy;
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06001225 RID: 4645 RVA: 0x0004FAE8 File Offset: 0x0004DCE8
		private bool isParentEnabledInHierarchy
		{
			get
			{
				return this.hierarchy.parent == null || this.hierarchy.parent.enabledInHierarchy;
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06001226 RID: 4646 RVA: 0x0004FB20 File Offset: 0x0004DD20
		public bool enabledInHierarchy
		{
			get
			{
				return (this.pseudoStates & PseudoStates.Disabled) != PseudoStates.Disabled;
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06001227 RID: 4647 RVA: 0x0004FB42 File Offset: 0x0004DD42
		// (set) Token: 0x06001228 RID: 4648 RVA: 0x0004FB4A File Offset: 0x0004DD4A
		public bool enabledSelf { get; private set; }

		// Token: 0x06001229 RID: 4649 RVA: 0x0004FB54 File Offset: 0x0004DD54
		public void SetEnabled(bool value)
		{
			bool flag = this.enabledSelf == value;
			if (!flag)
			{
				this.enabledSelf = value;
				this.PropagateEnabledToChildren(value);
			}
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x0004FB84 File Offset: 0x0004DD84
		private void PropagateEnabledToChildren(bool value)
		{
			bool flag = this.SetEnabledFromHierarchyPrivate(value);
			if (flag)
			{
				int count = this.m_Children.Count;
				for (int i = 0; i < count; i++)
				{
					this.m_Children[i].PropagateEnabledToChildren(value);
				}
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x0600122B RID: 4651 RVA: 0x0004FBD0 File Offset: 0x0004DDD0
		public LanguageDirection languageDirection
		{
			get
			{
				return this.m_LanguageDirection;
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x0600122C RID: 4652 RVA: 0x0004FBD8 File Offset: 0x0004DDD8
		// (set) Token: 0x0600122D RID: 4653 RVA: 0x0004FBE0 File Offset: 0x0004DDE0
		internal LanguageDirection localLanguageDirection
		{
			get
			{
				return this.m_LocalLanguageDirection;
			}
			set
			{
				bool flag = this.m_LocalLanguageDirection == value;
				if (!flag)
				{
					this.m_LocalLanguageDirection = value;
					this.IncrementVersion(VersionChangeType.Layout);
					int count = this.m_Children.Count;
					for (int i = 0; i < count; i++)
					{
						bool flag2 = this.m_Children[i].languageDirection == LanguageDirection.Inherit;
						if (flag2)
						{
							this.m_Children[i].localLanguageDirection = this.m_LocalLanguageDirection;
						}
					}
				}
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x0600122E RID: 4654 RVA: 0x0004FC5C File Offset: 0x0004DE5C
		// (set) Token: 0x0600122F RID: 4655 RVA: 0x0004FC7C File Offset: 0x0004DE7C
		public bool visible
		{
			get
			{
				return this.resolvedStyle.visibility == Visibility.Visible;
			}
			set
			{
				this.style.visibility = (value ? Visibility.Visible : Visibility.Hidden);
			}
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x0004FC97 File Offset: 0x0004DE97
		public void MarkDirtyRepaint()
		{
			this.IncrementVersion(VersionChangeType.Repaint);
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06001231 RID: 4657 RVA: 0x0004FCA6 File Offset: 0x0004DEA6
		// (set) Token: 0x06001232 RID: 4658 RVA: 0x0004FCAE File Offset: 0x0004DEAE
		public Action<MeshGenerationContext> generateVisualContent { get; set; }

		// Token: 0x06001233 RID: 4659 RVA: 0x0004FCB8 File Offset: 0x0004DEB8
		internal void InvokeGenerateVisualContent(MeshGenerationContext mgc)
		{
			bool flag = this.generateVisualContent != null;
			if (flag)
			{
				try
				{
					using (VisualElement.k_GenerateVisualContentMarker.Auto())
					{
						this.generateVisualContent(mgc);
					}
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
				}
			}
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x0004FD30 File Offset: 0x0004DF30
		internal void GetFullHierarchicalViewDataKey(StringBuilder key)
		{
			bool flag = this.parent != null;
			if (flag)
			{
				this.parent.GetFullHierarchicalViewDataKey(key);
			}
			bool flag2 = !string.IsNullOrEmpty(this.viewDataKey);
			if (flag2)
			{
				key.Append("__");
				key.Append(this.viewDataKey);
			}
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x0004FD88 File Offset: 0x0004DF88
		internal string GetFullHierarchicalViewDataKey()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.GetFullHierarchicalViewDataKey(stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x0004FDB0 File Offset: 0x0004DFB0
		internal T GetOrCreateViewData<T>(object existing, string key) where T : class, new()
		{
			Debug.Assert(this.elementPanel != null, "VisualElement.elementPanel is null! Cannot load persistent data.");
			ISerializableJsonDictionary serializableJsonDictionary = ((this.elementPanel == null || this.elementPanel.getViewDataDictionary == null) ? null : this.elementPanel.getViewDataDictionary());
			bool flag = serializableJsonDictionary == null || string.IsNullOrEmpty(this.viewDataKey) || !this.enableViewDataPersistence;
			T t;
			if (flag)
			{
				bool flag2 = existing != null;
				if (flag2)
				{
					t = existing as T;
				}
				else
				{
					t = new T();
				}
			}
			else
			{
				string text = "__";
				Type typeFromHandle = typeof(T);
				string text2 = key + text + ((typeFromHandle != null) ? typeFromHandle.ToString() : null);
				bool flag3 = !serializableJsonDictionary.ContainsKey(text2);
				if (flag3)
				{
					serializableJsonDictionary.Set<T>(text2, new T());
				}
				t = serializableJsonDictionary.Get<T>(text2);
			}
			return t;
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x0004FE88 File Offset: 0x0004E088
		internal void OverwriteFromViewData(object obj, string key)
		{
			bool flag = obj == null;
			if (flag)
			{
				throw new ArgumentNullException("obj");
			}
			Debug.Assert(this.elementPanel != null, "VisualElement.elementPanel is null! Cannot load view data.");
			ISerializableJsonDictionary serializableJsonDictionary = ((this.elementPanel == null || this.elementPanel.getViewDataDictionary == null) ? null : this.elementPanel.getViewDataDictionary());
			bool flag2 = serializableJsonDictionary == null || string.IsNullOrEmpty(this.viewDataKey) || !this.enableViewDataPersistence;
			if (!flag2)
			{
				string text = "__";
				Type type = obj.GetType();
				string text2 = key + text + ((type != null) ? type.ToString() : null);
				bool flag3 = !serializableJsonDictionary.ContainsKey(text2);
				if (flag3)
				{
					serializableJsonDictionary.Set<object>(text2, obj);
				}
				else
				{
					serializableJsonDictionary.Overwrite(obj, text2);
				}
			}
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x0004FF50 File Offset: 0x0004E150
		internal void SaveViewData()
		{
			bool flag = this.elementPanel != null && this.elementPanel.saveViewData != null && !string.IsNullOrEmpty(this.viewDataKey) && this.enableViewDataPersistence;
			if (flag)
			{
				this.elementPanel.saveViewData();
			}
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x0004FFA0 File Offset: 0x0004E1A0
		internal bool IsViewDataPersitenceSupportedOnChildren(bool existingState)
		{
			bool flag = existingState;
			bool flag2 = string.IsNullOrEmpty(this.viewDataKey) && this != this.contentContainer;
			if (flag2)
			{
				flag = false;
			}
			bool flag3 = this.parent != null && this == this.parent.contentContainer;
			if (flag3)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x0004FFF6 File Offset: 0x0004E1F6
		internal void OnViewDataReady(bool enablePersistence)
		{
			this.enableViewDataPersistence = enablePersistence;
			this.OnViewDataReady();
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x00002F4A File Offset: 0x0000114A
		internal virtual void OnViewDataReady()
		{
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x00050008 File Offset: 0x0004E208
		public virtual bool ContainsPoint(Vector2 localPoint)
		{
			return this.rect.Contains(localPoint);
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x00050029 File Offset: 0x0004E229
		// (set) Token: 0x0600123E RID: 4670 RVA: 0x00050040 File Offset: 0x0004E240
		internal bool requireMeasureFunction
		{
			get
			{
				return (this.m_Flags & VisualElementFlags.RequireMeasureFunction) == VisualElementFlags.RequireMeasureFunction;
			}
			set
			{
				this.m_Flags = (value ? (this.m_Flags | VisualElementFlags.RequireMeasureFunction) : (this.m_Flags & ~VisualElementFlags.RequireMeasureFunction));
				bool flag = value && !this.yogaNode.IsMeasureDefined;
				if (flag)
				{
					this.AssignMeasureFunction();
				}
				else
				{
					bool flag2 = !value && this.yogaNode.IsMeasureDefined;
					if (flag2)
					{
						this.RemoveMeasureFunction();
					}
				}
			}
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x000500B2 File Offset: 0x0004E2B2
		private void AssignMeasureFunction()
		{
			this.yogaNode.SetMeasureFunction((YogaNode node, float f, YogaMeasureMode mode, float f1, YogaMeasureMode heightMode) => this.Measure(node, f, mode, f1, heightMode));
		}

		// Token: 0x06001240 RID: 4672 RVA: 0x000500CD File Offset: 0x0004E2CD
		private void RemoveMeasureFunction()
		{
			this.yogaNode.SetMeasureFunction(null);
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x000500E0 File Offset: 0x0004E2E0
		protected internal virtual Vector2 DoMeasure(float desiredWidth, VisualElement.MeasureMode widthMode, float desiredHeight, VisualElement.MeasureMode heightMode)
		{
			return new Vector2(float.NaN, float.NaN);
		}

		// Token: 0x06001242 RID: 4674 RVA: 0x00050104 File Offset: 0x0004E304
		internal YogaSize Measure(YogaNode node, float width, YogaMeasureMode widthMode, float height, YogaMeasureMode heightMode)
		{
			Debug.Assert(node == this.yogaNode, "YogaNode instance mismatch");
			Vector2 vector = this.DoMeasure(width, (VisualElement.MeasureMode)widthMode, height, (VisualElement.MeasureMode)heightMode);
			float scaledPixelsPerPoint = this.scaledPixelsPerPoint;
			return MeasureOutput.Make(AlignmentUtils.RoundToPixelGrid(vector.x, scaledPixelsPerPoint, 0.02f), AlignmentUtils.RoundToPixelGrid(vector.y, scaledPixelsPerPoint, 0.02f));
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x00050168 File Offset: 0x0004E368
		private void FinalizeLayout()
		{
			bool flag = this.hasInlineStyle || this.hasRunningAnimations;
			if (flag)
			{
				this.computedStyle.SyncWithLayout(this.yogaNode);
			}
			else
			{
				this.yogaNode.CopyStyle(this.computedStyle.yogaNode);
			}
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x000501BC File Offset: 0x0004E3BC
		internal void SetInlineRule(StyleSheet sheet, StyleRule rule)
		{
			bool flag = this.inlineStyleAccess == null;
			if (flag)
			{
				this.inlineStyleAccess = new InlineStyleAccess(this);
			}
			this.inlineStyleAccess.SetInlineRule(sheet, rule);
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x000501F4 File Offset: 0x0004E3F4
		internal void SetComputedStyle(ref ComputedStyle newStyle)
		{
			bool flag = this.m_Style.matchingRulesHash == newStyle.matchingRulesHash;
			if (!flag)
			{
				VersionChangeType versionChangeType = ComputedStyle.CompareChanges(ref this.m_Style, ref newStyle);
				this.m_Style.CopyFrom(ref newStyle);
				this.FinalizeLayout();
				BaseVisualElementPanel elementPanel = this.elementPanel;
				bool flag2 = ((elementPanel != null) ? elementPanel.GetTopElementUnderPointer(PointerId.mousePointerId) : null) == this;
				if (flag2)
				{
					this.elementPanel.cursorManager.SetCursor(this.m_Style.cursor);
				}
				this.IncrementVersion(versionChangeType);
			}
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x00050280 File Offset: 0x0004E480
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				base.GetType().Name,
				" ",
				this.name,
				" ",
				this.layout.ToString(),
				" world rect: ",
				this.worldBound.ToString()
			});
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x000502FC File Offset: 0x0004E4FC
		internal List<string> GetClassesForIteration()
		{
			return this.m_ClassList;
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x00050314 File Offset: 0x0004E514
		public void AddToClassList(string className)
		{
			bool flag = string.IsNullOrEmpty(className);
			if (!flag)
			{
				bool flag2 = this.m_ClassList == VisualElement.s_EmptyClassList;
				if (flag2)
				{
					this.m_ClassList = ObjectListPool<string>.Get();
				}
				else
				{
					bool flag3 = this.m_ClassList.Contains(className);
					if (flag3)
					{
						return;
					}
					bool flag4 = this.m_ClassList.Capacity == this.m_ClassList.Count;
					if (flag4)
					{
						this.m_ClassList.Capacity++;
					}
				}
				this.m_ClassList.Add(className);
				this.IncrementVersion(VersionChangeType.StyleSheet);
			}
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x000503AC File Offset: 0x0004E5AC
		public void RemoveFromClassList(string className)
		{
			bool flag = this.m_ClassList.Remove(className);
			if (flag)
			{
				bool flag2 = this.m_ClassList.Count == 0;
				if (flag2)
				{
					ObjectListPool<string>.Release(this.m_ClassList);
					this.m_ClassList = VisualElement.s_EmptyClassList;
				}
				this.IncrementVersion(VersionChangeType.StyleSheet);
			}
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x00050400 File Offset: 0x0004E600
		public void EnableInClassList(string className, bool enable)
		{
			if (enable)
			{
				this.AddToClassList(className);
			}
			else
			{
				this.RemoveFromClassList(className);
			}
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x00050428 File Offset: 0x0004E628
		public bool ClassListContains(string cls)
		{
			for (int i = 0; i < this.m_ClassList.Count; i++)
			{
				bool flag = this.m_ClassList[i].Equals(cls, StringComparison.Ordinal);
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x00050474 File Offset: 0x0004E674
		internal object GetProperty(PropertyName key)
		{
			VisualElement.CheckUserKeyArgument(key);
			object obj;
			this.TryGetPropertyInternal(key, out obj);
			return obj;
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x00050498 File Offset: 0x0004E698
		internal void SetProperty(PropertyName key, object value)
		{
			VisualElement.CheckUserKeyArgument(key);
			this.SetPropertyInternal(key, value);
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x000504AC File Offset: 0x0004E6AC
		internal bool HasProperty(PropertyName key)
		{
			VisualElement.CheckUserKeyArgument(key);
			object obj;
			return this.TryGetPropertyInternal(key, out obj);
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x000504D0 File Offset: 0x0004E6D0
		private bool TryGetPropertyInternal(PropertyName key, out object value)
		{
			value = null;
			bool flag = this.m_PropertyBag != null;
			if (flag)
			{
				for (int i = 0; i < this.m_PropertyBag.Count; i++)
				{
					bool flag2 = this.m_PropertyBag[i].Key == key;
					if (flag2)
					{
						value = this.m_PropertyBag[i].Value;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x00050550 File Offset: 0x0004E750
		private static void CheckUserKeyArgument(PropertyName key)
		{
			bool flag = PropertyName.IsNullOrEmpty(key);
			if (flag)
			{
				throw new ArgumentNullException("key");
			}
			bool flag2 = key == VisualElement.userDataPropertyKey;
			if (flag2)
			{
				throw new InvalidOperationException(string.Format("The {0} key is reserved by the system", VisualElement.userDataPropertyKey));
			}
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x0005059C File Offset: 0x0004E79C
		private void SetPropertyInternal(PropertyName key, object value)
		{
			KeyValuePair<PropertyName, object> keyValuePair = new KeyValuePair<PropertyName, object>(key, value);
			bool flag = this.m_PropertyBag == null;
			if (flag)
			{
				this.m_PropertyBag = new List<KeyValuePair<PropertyName, object>>(1);
				this.m_PropertyBag.Add(keyValuePair);
			}
			else
			{
				for (int i = 0; i < this.m_PropertyBag.Count; i++)
				{
					bool flag2 = this.m_PropertyBag[i].Key == key;
					if (flag2)
					{
						this.m_PropertyBag[i] = keyValuePair;
						return;
					}
				}
				bool flag3 = this.m_PropertyBag.Capacity == this.m_PropertyBag.Count;
				if (flag3)
				{
					this.m_PropertyBag.Capacity++;
				}
				this.m_PropertyBag.Add(keyValuePair);
			}
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x00050674 File Offset: 0x0004E874
		private void UpdateCursorStyle(long eventType)
		{
			bool flag = this.elementPanel == null;
			if (!flag)
			{
				bool flag2 = eventType == EventBase<MouseCaptureOutEvent>.TypeId();
				if (flag2)
				{
					VisualElement topElementUnderPointer = this.elementPanel.GetTopElementUnderPointer(PointerId.mousePointerId);
					bool flag3 = topElementUnderPointer != null;
					if (flag3)
					{
						this.elementPanel.cursorManager.SetCursor(topElementUnderPointer.computedStyle.cursor);
					}
					else
					{
						this.elementPanel.cursorManager.ResetCursor();
					}
				}
				else
				{
					IEventHandler capturingElement = this.elementPanel.GetCapturingElement(PointerId.mousePointerId);
					bool flag4 = capturingElement != null && capturingElement != this;
					if (!flag4)
					{
						bool flag5 = eventType == EventBase<MouseOverEvent>.TypeId() && this.elementPanel.GetTopElementUnderPointer(PointerId.mousePointerId) == this;
						if (flag5)
						{
							this.elementPanel.cursorManager.SetCursor(this.computedStyle.cursor);
						}
						else
						{
							bool flag6 = eventType == EventBase<MouseOutEvent>.TypeId() && capturingElement == null;
							if (flag6)
							{
								this.elementPanel.cursorManager.ResetCursor();
							}
						}
					}
				}
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x00050788 File Offset: 0x0004E988
		internal VisualElement.RenderTargetMode subRenderTargetMode
		{
			get
			{
				return this.m_SubRenderTargetMode;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x000507A0 File Offset: 0x0004E9A0
		internal Material defaultMaterial
		{
			get
			{
				return this.m_defaultMaterial;
			}
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x000507B8 File Offset: 0x0004E9B8
		private VisualElementAnimationSystem GetAnimationSystem()
		{
			bool flag = this.elementPanel != null;
			VisualElementAnimationSystem visualElementAnimationSystem;
			if (flag)
			{
				visualElementAnimationSystem = this.elementPanel.GetUpdater(VisualTreeUpdatePhase.Animation) as VisualElementAnimationSystem;
			}
			else
			{
				visualElementAnimationSystem = null;
			}
			return visualElementAnimationSystem;
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x000507F0 File Offset: 0x0004E9F0
		internal void RegisterAnimation(IValueAnimationUpdate anim)
		{
			bool flag = this.m_RunningAnimations == null;
			if (flag)
			{
				this.m_RunningAnimations = new List<IValueAnimationUpdate>();
			}
			this.m_RunningAnimations.Add(anim);
			VisualElementAnimationSystem animationSystem = this.GetAnimationSystem();
			bool flag2 = animationSystem != null;
			if (flag2)
			{
				animationSystem.RegisterAnimation(anim);
			}
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x00050840 File Offset: 0x0004EA40
		internal void UnregisterAnimation(IValueAnimationUpdate anim)
		{
			bool flag = this.m_RunningAnimations != null;
			if (flag)
			{
				this.m_RunningAnimations.Remove(anim);
			}
			VisualElementAnimationSystem animationSystem = this.GetAnimationSystem();
			bool flag2 = animationSystem != null;
			if (flag2)
			{
				animationSystem.UnregisterAnimation(anim);
			}
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x00050884 File Offset: 0x0004EA84
		private void UnregisterRunningAnimations()
		{
			bool flag = this.m_RunningAnimations != null && this.m_RunningAnimations.Count > 0;
			if (flag)
			{
				VisualElementAnimationSystem animationSystem = this.GetAnimationSystem();
				bool flag2 = animationSystem != null;
				if (flag2)
				{
					animationSystem.UnregisterAnimations(this.m_RunningAnimations);
				}
			}
			this.styleAnimation.CancelAllAnimations();
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x000508DC File Offset: 0x0004EADC
		private void RegisterRunningAnimations()
		{
			bool flag = this.m_RunningAnimations != null && this.m_RunningAnimations.Count > 0;
			if (flag)
			{
				VisualElementAnimationSystem animationSystem = this.GetAnimationSystem();
				bool flag2 = animationSystem != null;
				if (flag2)
				{
					animationSystem.RegisterAnimations(this.m_RunningAnimations);
				}
			}
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x00050928 File Offset: 0x0004EB28
		private static ValueAnimation<T> StartAnimation<T>(ValueAnimation<T> anim, Func<VisualElement, T> fromValueGetter, T to, int durationMs, Action<VisualElement, T> onValueChanged)
		{
			anim.initialValue = fromValueGetter;
			anim.to = to;
			anim.durationMs = durationMs;
			anim.valueUpdated = onValueChanged;
			anim.Start();
			return anim;
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x00050964 File Offset: 0x0004EB64
		private static void AssignStyleValues(VisualElement ve, StyleValues src)
		{
			IStyle style = ve.style;
			bool flag = src.m_StyleValues != null;
			if (flag)
			{
				foreach (StyleValue styleValue in src.m_StyleValues.m_Values)
				{
					StylePropertyId id = styleValue.id;
					StylePropertyId stylePropertyId = id;
					if (stylePropertyId <= StylePropertyId.Width)
					{
						if (stylePropertyId <= StylePropertyId.Color)
						{
							if (stylePropertyId != StylePropertyId.Unknown)
							{
								if (stylePropertyId == StylePropertyId.Color)
								{
									style.color = styleValue.color;
								}
							}
						}
						else if (stylePropertyId != StylePropertyId.FontSize)
						{
							switch (stylePropertyId)
							{
							case StylePropertyId.BorderBottomWidth:
								style.borderBottomWidth = styleValue.number;
								break;
							case StylePropertyId.BorderLeftWidth:
								style.borderLeftWidth = styleValue.number;
								break;
							case StylePropertyId.BorderRightWidth:
								style.borderRightWidth = styleValue.number;
								break;
							case StylePropertyId.BorderTopWidth:
								style.borderTopWidth = styleValue.number;
								break;
							case StylePropertyId.Bottom:
								style.bottom = styleValue.number;
								break;
							case StylePropertyId.FlexGrow:
								style.flexGrow = styleValue.number;
								break;
							case StylePropertyId.FlexShrink:
								style.flexShrink = styleValue.number;
								break;
							case StylePropertyId.Height:
								style.height = styleValue.number;
								break;
							case StylePropertyId.Left:
								style.left = styleValue.number;
								break;
							case StylePropertyId.MarginBottom:
								style.marginBottom = styleValue.number;
								break;
							case StylePropertyId.MarginLeft:
								style.marginLeft = styleValue.number;
								break;
							case StylePropertyId.MarginRight:
								style.marginRight = styleValue.number;
								break;
							case StylePropertyId.MarginTop:
								style.marginTop = styleValue.number;
								break;
							case StylePropertyId.PaddingBottom:
								style.paddingBottom = styleValue.number;
								break;
							case StylePropertyId.PaddingLeft:
								style.paddingLeft = styleValue.number;
								break;
							case StylePropertyId.PaddingRight:
								style.paddingRight = styleValue.number;
								break;
							case StylePropertyId.PaddingTop:
								style.paddingTop = styleValue.number;
								break;
							case StylePropertyId.Right:
								style.right = styleValue.number;
								break;
							case StylePropertyId.Top:
								style.top = styleValue.number;
								break;
							case StylePropertyId.Width:
								style.width = styleValue.number;
								break;
							}
						}
						else
						{
							style.fontSize = styleValue.number;
						}
					}
					else if (stylePropertyId <= StylePropertyId.BorderColor)
					{
						if (stylePropertyId != StylePropertyId.UnityBackgroundImageTintColor)
						{
							if (stylePropertyId == StylePropertyId.BorderColor)
							{
								style.borderLeftColor = styleValue.color;
								style.borderTopColor = styleValue.color;
								style.borderRightColor = styleValue.color;
								style.borderBottomColor = styleValue.color;
							}
						}
						else
						{
							style.unityBackgroundImageTintColor = styleValue.color;
						}
					}
					else if (stylePropertyId != StylePropertyId.BackgroundColor)
					{
						switch (stylePropertyId)
						{
						case StylePropertyId.BorderBottomLeftRadius:
							style.borderBottomLeftRadius = styleValue.number;
							break;
						case StylePropertyId.BorderBottomRightRadius:
							style.borderBottomRightRadius = styleValue.number;
							break;
						case StylePropertyId.BorderTopLeftRadius:
							style.borderTopLeftRadius = styleValue.number;
							break;
						case StylePropertyId.BorderTopRightRadius:
							style.borderTopRightRadius = styleValue.number;
							break;
						case StylePropertyId.Opacity:
							style.opacity = styleValue.number;
							break;
						}
					}
					else
					{
						style.backgroundColor = styleValue.color;
					}
				}
			}
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00050E04 File Offset: 0x0004F004
		private StyleValues ReadCurrentValues(VisualElement ve, StyleValues targetValuesToRead)
		{
			StyleValues styleValues = default(StyleValues);
			IResolvedStyle resolvedStyle = ve.resolvedStyle;
			bool flag = targetValuesToRead.m_StyleValues != null;
			if (flag)
			{
				foreach (StyleValue styleValue in targetValuesToRead.m_StyleValues.m_Values)
				{
					StylePropertyId id = styleValue.id;
					StylePropertyId stylePropertyId = id;
					if (stylePropertyId <= StylePropertyId.Width)
					{
						if (stylePropertyId != StylePropertyId.Unknown)
						{
							if (stylePropertyId != StylePropertyId.Color)
							{
								switch (stylePropertyId)
								{
								case StylePropertyId.BorderBottomWidth:
									styleValues.borderBottomWidth = resolvedStyle.borderBottomWidth;
									break;
								case StylePropertyId.BorderLeftWidth:
									styleValues.borderLeftWidth = resolvedStyle.borderLeftWidth;
									break;
								case StylePropertyId.BorderRightWidth:
									styleValues.borderRightWidth = resolvedStyle.borderRightWidth;
									break;
								case StylePropertyId.BorderTopWidth:
									styleValues.borderTopWidth = resolvedStyle.borderTopWidth;
									break;
								case StylePropertyId.Bottom:
									styleValues.bottom = resolvedStyle.bottom;
									break;
								case StylePropertyId.FlexGrow:
									styleValues.flexGrow = resolvedStyle.flexGrow;
									break;
								case StylePropertyId.FlexShrink:
									styleValues.flexShrink = resolvedStyle.flexShrink;
									break;
								case StylePropertyId.Height:
									styleValues.height = resolvedStyle.height;
									break;
								case StylePropertyId.Left:
									styleValues.left = resolvedStyle.left;
									break;
								case StylePropertyId.MarginBottom:
									styleValues.marginBottom = resolvedStyle.marginBottom;
									break;
								case StylePropertyId.MarginLeft:
									styleValues.marginLeft = resolvedStyle.marginLeft;
									break;
								case StylePropertyId.MarginRight:
									styleValues.marginRight = resolvedStyle.marginRight;
									break;
								case StylePropertyId.MarginTop:
									styleValues.marginTop = resolvedStyle.marginTop;
									break;
								case StylePropertyId.PaddingBottom:
									styleValues.paddingBottom = resolvedStyle.paddingBottom;
									break;
								case StylePropertyId.PaddingLeft:
									styleValues.paddingLeft = resolvedStyle.paddingLeft;
									break;
								case StylePropertyId.PaddingRight:
									styleValues.paddingRight = resolvedStyle.paddingRight;
									break;
								case StylePropertyId.PaddingTop:
									styleValues.paddingTop = resolvedStyle.paddingTop;
									break;
								case StylePropertyId.Right:
									styleValues.right = resolvedStyle.right;
									break;
								case StylePropertyId.Top:
									styleValues.top = resolvedStyle.top;
									break;
								case StylePropertyId.Width:
									styleValues.width = resolvedStyle.width;
									break;
								}
							}
							else
							{
								styleValues.color = resolvedStyle.color;
							}
						}
					}
					else if (stylePropertyId <= StylePropertyId.BorderColor)
					{
						if (stylePropertyId != StylePropertyId.UnityBackgroundImageTintColor)
						{
							if (stylePropertyId == StylePropertyId.BorderColor)
							{
								styleValues.borderColor = resolvedStyle.borderLeftColor;
							}
						}
						else
						{
							styleValues.unityBackgroundImageTintColor = resolvedStyle.unityBackgroundImageTintColor;
						}
					}
					else if (stylePropertyId != StylePropertyId.BackgroundColor)
					{
						switch (stylePropertyId)
						{
						case StylePropertyId.BorderBottomLeftRadius:
							styleValues.borderBottomLeftRadius = resolvedStyle.borderBottomLeftRadius;
							break;
						case StylePropertyId.BorderBottomRightRadius:
							styleValues.borderBottomRightRadius = resolvedStyle.borderBottomRightRadius;
							break;
						case StylePropertyId.BorderTopLeftRadius:
							styleValues.borderTopLeftRadius = resolvedStyle.borderTopLeftRadius;
							break;
						case StylePropertyId.BorderTopRightRadius:
							styleValues.borderTopRightRadius = resolvedStyle.borderTopRightRadius;
							break;
						case StylePropertyId.Opacity:
							styleValues.opacity = resolvedStyle.opacity;
							break;
						}
					}
					else
					{
						styleValues.backgroundColor = resolvedStyle.backgroundColor;
					}
				}
			}
			return styleValues;
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x000511D0 File Offset: 0x0004F3D0
		ValueAnimation<StyleValues> ITransitionAnimations.Start(StyleValues to, int durationMs)
		{
			bool flag = to.m_StyleValues == null;
			if (flag)
			{
				to.Values();
			}
			return this.Start((VisualElement e) => this.ReadCurrentValues(e, to), to, durationMs);
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x00051230 File Offset: 0x0004F430
		private ValueAnimation<StyleValues> Start(Func<VisualElement, StyleValues> fromValueGetter, StyleValues to, int durationMs)
		{
			return VisualElement.StartAnimation<StyleValues>(ValueAnimation<StyleValues>.Create(this, new Func<StyleValues, StyleValues, float, StyleValues>(Lerp.Interpolate)), fromValueGetter, to, durationMs, new Action<VisualElement, StyleValues>(VisualElement.AssignStyleValues));
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x00051268 File Offset: 0x0004F468
		private void DirtyNextParentWithEventCallback()
		{
			bool flag = this.m_CachedNextParentWithEventCallback != null && this.m_NextParentCachedVersion == this.m_CachedNextParentWithEventCallback.m_NextParentRequiredVersion;
			if (flag)
			{
				this.m_CachedNextParentWithEventCallback.m_NextParentRequiredVersion = (VisualElement.s_NextParentVersion += 1U);
			}
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x000512B4 File Offset: 0x0004F4B4
		private void SetAsNextParentWithEventCallback()
		{
			bool flag = this.m_NextParentRequiredVersion > 0U;
			if (!flag)
			{
				this.m_NextParentRequiredVersion = (VisualElement.s_NextParentVersion += 1U);
				bool flag2 = this.m_CachedNextParentWithEventCallback != null && this.m_NextParentCachedVersion == this.m_CachedNextParentWithEventCallback.m_NextParentRequiredVersion;
				if (flag2)
				{
					this.m_CachedNextParentWithEventCallback.m_NextParentRequiredVersion = (VisualElement.s_NextParentVersion += 1U);
				}
			}
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x00051320 File Offset: 0x0004F520
		internal bool GetCachedNextParentWithEventCallback(out VisualElement nextParent)
		{
			nextParent = this.m_CachedNextParentWithEventCallback;
			return nextParent != null && nextParent.m_NextParentRequiredVersion == this.m_NextParentCachedVersion;
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x00051350 File Offset: 0x0004F550
		internal VisualElement nextParentWithEventCallback
		{
			get
			{
				VisualElement visualElement;
				bool cachedNextParentWithEventCallback = this.GetCachedNextParentWithEventCallback(out visualElement);
				VisualElement visualElement2;
				if (cachedNextParentWithEventCallback)
				{
					visualElement2 = visualElement;
				}
				else
				{
					for (VisualElement visualElement3 = this.hierarchy.parent; visualElement3 != null; visualElement3 = visualElement3.hierarchy.parent)
					{
						bool flag = visualElement3.m_NextParentRequiredVersion > 0U;
						if (flag)
						{
							this.PropagateCachedNextParentWithEventCallback(visualElement3, visualElement3);
							return visualElement3;
						}
						VisualElement visualElement4;
						bool cachedNextParentWithEventCallback2 = visualElement3.GetCachedNextParentWithEventCallback(out visualElement4);
						if (cachedNextParentWithEventCallback2)
						{
							this.PropagateCachedNextParentWithEventCallback(visualElement4, visualElement3);
							return visualElement4;
						}
					}
					this.m_CachedNextParentWithEventCallback = null;
					visualElement2 = null;
				}
				return visualElement2;
			}
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x000513E4 File Offset: 0x0004F5E4
		private void PropagateCachedNextParentWithEventCallback(VisualElement nextParent, VisualElement stopParent)
		{
			for (VisualElement visualElement = this; visualElement != stopParent; visualElement = visualElement.hierarchy.parent)
			{
				visualElement.m_CachedNextParentWithEventCallback = nextParent;
				visualElement.m_NextParentCachedVersion = nextParent.m_NextParentRequiredVersion;
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x00051425 File Offset: 0x0004F625
		// (set) Token: 0x06001265 RID: 4709 RVA: 0x00051430 File Offset: 0x0004F630
		internal int eventCallbackCategories
		{
			get
			{
				return this.m_EventCallbackCategories;
			}
			set
			{
				bool flag = this.m_EventCallbackCategories != value;
				if (flag)
				{
					int num = this.m_EventCallbackCategories ^ value;
					bool flag2 = (num & -2769) != 0;
					if (flag2)
					{
						this.SetAsNextParentWithEventCallback();
						this.IncrementVersion(VersionChangeType.EventCallbackCategories);
					}
					else
					{
						this.m_CachedEventCallbackParentCategories |= value;
					}
					this.m_EventCallbackCategories = value;
				}
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06001266 RID: 4710 RVA: 0x00051498 File Offset: 0x0004F698
		internal int eventCallbackParentCategories
		{
			get
			{
				bool flag = this.elementPanel == null;
				int num;
				if (flag)
				{
					num = -1;
				}
				else
				{
					bool isEventCallbackParentCategoriesDirty = this.isEventCallbackParentCategoriesDirty;
					if (isEventCallbackParentCategoriesDirty)
					{
						this.UpdateCallbackParentCategories();
						this.isEventCallbackParentCategoriesDirty = false;
					}
					num = this.m_CachedEventCallbackParentCategories;
				}
				return num;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06001267 RID: 4711 RVA: 0x000514DC File Offset: 0x0004F6DC
		// (set) Token: 0x06001268 RID: 4712 RVA: 0x000514EB File Offset: 0x0004F6EB
		internal bool isEventCallbackParentCategoriesDirty
		{
			get
			{
				return (this.m_Flags & VisualElementFlags.EventCallbackParentCategoriesDirty) == VisualElementFlags.EventCallbackParentCategoriesDirty;
			}
			set
			{
				this.m_Flags = (value ? (this.m_Flags | VisualElementFlags.EventCallbackParentCategoriesDirty) : (this.m_Flags & ~VisualElementFlags.EventCallbackParentCategoriesDirty));
			}
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x0005150C File Offset: 0x0004F70C
		private void UpdateCallbackParentCategories()
		{
			this.m_CachedEventCallbackParentCategories = this.m_EventCallbackCategories;
			bool isCompositeRoot = this.isCompositeRoot;
			if (isCompositeRoot)
			{
				this.m_CachedEventCallbackParentCategories |= this.m_DefaultActionEventCategories;
			}
			VisualElement nextParentWithEventCallback = this.nextParentWithEventCallback;
			bool flag = nextParentWithEventCallback == null;
			if (!flag)
			{
				this.m_CachedEventCallbackParentCategories |= nextParentWithEventCallback.eventCallbackParentCategories;
				bool flag2 = this.hierarchy.parent != null;
				if (flag2)
				{
					for (VisualElement visualElement = this.hierarchy.parent; visualElement != nextParentWithEventCallback; visualElement = visualElement.hierarchy.parent)
					{
						visualElement.m_CachedEventCallbackParentCategories = this.m_CachedEventCallbackParentCategories;
						visualElement.isEventCallbackParentCategoriesDirty = false;
					}
				}
			}
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x000515CA File Offset: 0x0004F7CA
		internal bool HasEventCallbacks(EventCategory eventCategory)
		{
			return (this.eventCallbackCategories & (1 << (int)eventCategory)) != 0;
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x000515DC File Offset: 0x0004F7DC
		internal bool HasParentEventCallbacksOrDefaultActions(EventCategory eventCategory)
		{
			return ((this.m_DefaultActionEventCategories | this.m_DefaultActionAtTargetEventCategories | this.eventCallbackParentCategories) & (1 << (int)eventCategory)) != 0;
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x000515FC File Offset: 0x0004F7FC
		internal bool HasEventCallbacksOrDefaultActions(EventCategory eventCategory)
		{
			return ((this.m_DefaultActionEventCategories | this.m_DefaultActionAtTargetEventCategories | this.eventCallbackCategories) & (1 << (int)eventCategory)) != 0;
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x0005161C File Offset: 0x0004F81C
		internal bool HasParentEventCallbacksOrDefaultActionAtTarget(EventCategory eventCategory)
		{
			return ((this.m_DefaultActionAtTargetEventCategories | this.eventCallbackParentCategories) & (1 << (int)eventCategory)) != 0;
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x00051635 File Offset: 0x0004F835
		internal bool HasEventCallbacksOrDefaultActionAtTarget(EventCategory eventCategory)
		{
			return ((this.m_DefaultActionAtTargetEventCategories | this.eventCallbackCategories) & (1 << (int)eventCategory)) != 0;
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x0005164E File Offset: 0x0004F84E
		internal bool HasDefaultAction(EventCategory eventCategory)
		{
			return (this.m_DefaultActionEventCategories & (1 << (int)eventCategory)) != 0;
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x00051660 File Offset: 0x0004F860
		public IExperimentalFeatures experimental
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x00051674 File Offset: 0x0004F874
		ITransitionAnimations IExperimentalFeatures.animation
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06001272 RID: 4722 RVA: 0x00051687 File Offset: 0x0004F887
		// (set) Token: 0x06001273 RID: 4723 RVA: 0x0005168F File Offset: 0x0004F88F
		public VisualElement.Hierarchy hierarchy { get; private set; }

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06001274 RID: 4724 RVA: 0x00051698 File Offset: 0x0004F898
		// (set) Token: 0x06001275 RID: 4725 RVA: 0x000516A0 File Offset: 0x0004F8A0
		internal bool isRootVisualContainer { get; set; }

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06001276 RID: 4726 RVA: 0x000516A9 File Offset: 0x0004F8A9
		// (set) Token: 0x06001277 RID: 4727 RVA: 0x000516BE File Offset: 0x0004F8BE
		internal bool disableClipping
		{
			get
			{
				return (this.m_Flags & VisualElementFlags.DisableClipping) == VisualElementFlags.DisableClipping;
			}
			set
			{
				this.m_Flags = (value ? (this.m_Flags | VisualElementFlags.DisableClipping) : (this.m_Flags & ~VisualElementFlags.DisableClipping));
			}
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x000516E4 File Offset: 0x0004F8E4
		internal bool ShouldClip()
		{
			return this.computedStyle.overflow != OverflowInternal.Visible && !this.disableClipping;
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x00051710 File Offset: 0x0004F910
		public VisualElement parent
		{
			get
			{
				return this.m_LogicalParent;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x0600127A RID: 4730 RVA: 0x00051728 File Offset: 0x0004F928
		// (set) Token: 0x0600127B RID: 4731 RVA: 0x00051730 File Offset: 0x0004F930
		internal BaseVisualElementPanel elementPanel { get; private set; }

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x0600127C RID: 4732 RVA: 0x0005173C File Offset: 0x0004F93C
		public IPanel panel
		{
			get
			{
				return this.elementPanel;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x0600127D RID: 4733 RVA: 0x00051754 File Offset: 0x0004F954
		public virtual VisualElement contentContainer
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (set) Token: 0x0600127E RID: 4734 RVA: 0x00051767 File Offset: 0x0004F967
		internal VisualTreeAsset visualTreeAssetSource
		{
			set
			{
				this.m_VisualTreeAssetSource = value;
			}
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x00051770 File Offset: 0x0004F970
		public void Add(VisualElement child)
		{
			bool flag = child == null;
			if (!flag)
			{
				VisualElement contentContainer = this.contentContainer;
				bool flag2 = contentContainer == null;
				if (flag2)
				{
					throw new InvalidOperationException("You can't add directly to this VisualElement. Use hierarchy.Add() if you know what you're doing.");
				}
				bool flag3 = contentContainer == this;
				if (flag3)
				{
					this.hierarchy.Add(child);
				}
				else if (contentContainer != null)
				{
					contentContainer.Add(child);
				}
				child.m_LogicalParent = this;
			}
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x000517D8 File Offset: 0x0004F9D8
		public void Insert(int index, VisualElement element)
		{
			bool flag = element == null;
			if (!flag)
			{
				bool flag2 = this.contentContainer == this;
				if (flag2)
				{
					this.hierarchy.Insert(index, element);
				}
				else
				{
					VisualElement contentContainer = this.contentContainer;
					if (contentContainer != null)
					{
						contentContainer.Insert(index, element);
					}
				}
				element.m_LogicalParent = this;
			}
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x00051830 File Offset: 0x0004FA30
		public void Clear()
		{
			bool flag = this.contentContainer == this;
			if (flag)
			{
				this.hierarchy.Clear();
			}
			else
			{
				VisualElement contentContainer = this.contentContainer;
				if (contentContainer != null)
				{
					contentContainer.Clear();
				}
			}
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x00051874 File Offset: 0x0004FA74
		public VisualElement ElementAt(int index)
		{
			return this[index];
		}

		// Token: 0x170004B3 RID: 1203
		public VisualElement this[int key]
		{
			get
			{
				bool flag = this.contentContainer == this;
				VisualElement visualElement;
				if (flag)
				{
					visualElement = this.hierarchy[key];
				}
				else
				{
					VisualElement contentContainer = this.contentContainer;
					visualElement = ((contentContainer != null) ? contentContainer[key] : null);
				}
				return visualElement;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06001284 RID: 4740 RVA: 0x000518D8 File Offset: 0x0004FAD8
		public int childCount
		{
			get
			{
				bool flag = this.contentContainer == this;
				int num;
				if (flag)
				{
					num = this.hierarchy.childCount;
				}
				else
				{
					VisualElement contentContainer = this.contentContainer;
					num = ((contentContainer != null) ? contentContainer.childCount : 0);
				}
				return num;
			}
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x0005191C File Offset: 0x0004FB1C
		public int IndexOf(VisualElement element)
		{
			bool flag = this.contentContainer == this;
			int num;
			if (flag)
			{
				num = this.hierarchy.IndexOf(element);
			}
			else
			{
				VisualElement contentContainer = this.contentContainer;
				num = ((contentContainer != null) ? contentContainer.IndexOf(element) : (-1));
			}
			return num;
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00051964 File Offset: 0x0004FB64
		internal VisualElement ElementAtTreePath(List<int> childIndexes)
		{
			VisualElement visualElement = this;
			foreach (int num in childIndexes)
			{
				bool flag = num >= 0 && num < visualElement.hierarchy.childCount;
				if (!flag)
				{
					return null;
				}
				visualElement = visualElement.hierarchy[num];
			}
			return visualElement;
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x000519F4 File Offset: 0x0004FBF4
		internal bool FindElementInTree(VisualElement element, List<int> outChildIndexes)
		{
			VisualElement visualElement = element;
			for (VisualElement visualElement2 = visualElement.hierarchy.parent; visualElement2 != null; visualElement2 = visualElement2.hierarchy.parent)
			{
				outChildIndexes.Insert(0, visualElement2.hierarchy.IndexOf(visualElement));
				bool flag = visualElement2 == this;
				if (flag)
				{
					return true;
				}
				visualElement = visualElement2;
			}
			outChildIndexes.Clear();
			return false;
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x00051A68 File Offset: 0x0004FC68
		public IEnumerable<VisualElement> Children()
		{
			bool flag = this.contentContainer == this;
			IEnumerable<VisualElement> enumerable;
			if (flag)
			{
				enumerable = this.hierarchy.Children();
			}
			else
			{
				VisualElement contentContainer = this.contentContainer;
				enumerable = ((contentContainer != null) ? contentContainer.Children() : null) ?? VisualElement.s_EmptyList;
			}
			return enumerable;
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x00051AB4 File Offset: 0x0004FCB4
		public void BringToFront()
		{
			bool flag = this.hierarchy.parent == null;
			if (!flag)
			{
				this.hierarchy.parent.hierarchy.BringToFront(this);
			}
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x00051AF8 File Offset: 0x0004FCF8
		public void SendToBack()
		{
			bool flag = this.hierarchy.parent == null;
			if (!flag)
			{
				this.hierarchy.parent.hierarchy.SendToBack(this);
			}
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x00051B3C File Offset: 0x0004FD3C
		public void PlaceBehind(VisualElement sibling)
		{
			bool flag = sibling == null;
			if (flag)
			{
				throw new ArgumentNullException("sibling");
			}
			bool flag2 = this.hierarchy.parent == null || sibling.hierarchy.parent != this.hierarchy.parent;
			if (flag2)
			{
				throw new ArgumentException("VisualElements are not siblings");
			}
			this.hierarchy.parent.hierarchy.PlaceBehind(this, sibling);
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x00051BC0 File Offset: 0x0004FDC0
		public void RemoveFromHierarchy()
		{
			bool flag = this.hierarchy.parent != null;
			if (flag)
			{
				this.hierarchy.parent.hierarchy.Remove(this);
			}
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00051C04 File Offset: 0x0004FE04
		public T GetFirstOfType<T>() where T : class
		{
			T t = this as T;
			bool flag = t != null;
			T t2;
			if (flag)
			{
				t2 = t;
			}
			else
			{
				t2 = this.GetFirstAncestorOfType<T>();
			}
			return t2;
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00051C3C File Offset: 0x0004FE3C
		public T GetFirstAncestorOfType<T>() where T : class
		{
			for (VisualElement visualElement = this.hierarchy.parent; visualElement != null; visualElement = visualElement.hierarchy.parent)
			{
				T t = visualElement as T;
				bool flag = t != null;
				if (flag)
				{
					return t;
				}
			}
			return default(T);
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x00051CA8 File Offset: 0x0004FEA8
		internal VisualElement GetFirstAncestorWhere(Predicate<VisualElement> predicate)
		{
			for (VisualElement visualElement = this.hierarchy.parent; visualElement != null; visualElement = visualElement.hierarchy.parent)
			{
				bool flag = predicate(visualElement);
				if (flag)
				{
					return visualElement;
				}
			}
			return null;
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x00051CF8 File Offset: 0x0004FEF8
		public bool Contains(VisualElement child)
		{
			while (child != null)
			{
				bool flag = child.hierarchy.parent == this;
				if (flag)
				{
					return true;
				}
				child = child.hierarchy.parent;
			}
			return false;
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x00051D44 File Offset: 0x0004FF44
		private void GatherAllChildren(List<VisualElement> elements)
		{
			bool flag = this.m_Children.Count > 0;
			if (flag)
			{
				int i = elements.Count;
				elements.AddRange(this.m_Children);
				while (i < elements.Count)
				{
					VisualElement visualElement = elements[i];
					elements.AddRange(visualElement.m_Children);
					i++;
				}
			}
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x00051DA4 File Offset: 0x0004FFA4
		public VisualElement FindCommonAncestor(VisualElement other)
		{
			bool flag = other == null;
			if (flag)
			{
				throw new ArgumentNullException("other");
			}
			bool flag2 = this.panel != other.panel;
			VisualElement visualElement;
			if (flag2)
			{
				visualElement = null;
			}
			else
			{
				VisualElement visualElement2 = this;
				int i = 0;
				while (visualElement2 != null)
				{
					i++;
					visualElement2 = visualElement2.hierarchy.parent;
				}
				VisualElement visualElement3 = other;
				int j = 0;
				while (visualElement3 != null)
				{
					j++;
					visualElement3 = visualElement3.hierarchy.parent;
				}
				visualElement2 = this;
				visualElement3 = other;
				while (i > j)
				{
					i--;
					visualElement2 = visualElement2.hierarchy.parent;
				}
				while (j > i)
				{
					j--;
					visualElement3 = visualElement3.hierarchy.parent;
				}
				while (visualElement2 != visualElement3)
				{
					visualElement2 = visualElement2.hierarchy.parent;
					visualElement3 = visualElement3.hierarchy.parent;
				}
				visualElement = visualElement2;
			}
			return visualElement;
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x00051EB4 File Offset: 0x000500B4
		internal VisualElement GetRoot()
		{
			bool flag = this.panel != null;
			VisualElement visualElement;
			if (flag)
			{
				visualElement = this.panel.visualTree;
			}
			else
			{
				VisualElement visualElement2 = this;
				while (visualElement2.m_PhysicalParent != null)
				{
					visualElement2 = visualElement2.m_PhysicalParent;
				}
				visualElement = visualElement2;
			}
			return visualElement;
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x00051F00 File Offset: 0x00050100
		internal VisualElement GetRootVisualContainer()
		{
			VisualElement visualElement = null;
			for (VisualElement visualElement2 = this; visualElement2 != null; visualElement2 = visualElement2.hierarchy.parent)
			{
				bool isRootVisualContainer = visualElement2.isRootVisualContainer;
				if (isRootVisualContainer)
				{
					visualElement = visualElement2;
				}
			}
			return visualElement;
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x00051F44 File Offset: 0x00050144
		internal VisualElement GetNextElementDepthFirst()
		{
			bool flag = this.m_Children.Count > 0;
			VisualElement visualElement;
			if (flag)
			{
				visualElement = this.m_Children[0];
			}
			else
			{
				VisualElement visualElement2 = this.m_PhysicalParent;
				VisualElement visualElement3 = this;
				while (visualElement2 != null)
				{
					int i;
					for (i = 0; i < visualElement2.m_Children.Count; i++)
					{
						bool flag2 = visualElement2.m_Children[i] == visualElement3;
						if (flag2)
						{
							break;
						}
					}
					bool flag3 = i < visualElement2.m_Children.Count - 1;
					if (flag3)
					{
						return visualElement2.m_Children[i + 1];
					}
					visualElement3 = visualElement2;
					visualElement2 = visualElement2.m_PhysicalParent;
				}
				visualElement = null;
			}
			return visualElement;
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x00052004 File Offset: 0x00050204
		internal VisualElement GetPreviousElementDepthFirst()
		{
			bool flag = this.m_PhysicalParent != null;
			VisualElement visualElement2;
			if (flag)
			{
				int i;
				for (i = 0; i < this.m_PhysicalParent.m_Children.Count; i++)
				{
					bool flag2 = this.m_PhysicalParent.m_Children[i] == this;
					if (flag2)
					{
						break;
					}
				}
				bool flag3 = i > 0;
				if (flag3)
				{
					VisualElement visualElement = this.m_PhysicalParent.m_Children[i - 1];
					while (visualElement.m_Children.Count > 0)
					{
						visualElement = visualElement.m_Children[visualElement.m_Children.Count - 1];
					}
					visualElement2 = visualElement;
				}
				else
				{
					visualElement2 = this.m_PhysicalParent;
				}
			}
			else
			{
				visualElement2 = null;
			}
			return visualElement2;
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x000520CC File Offset: 0x000502CC
		internal VisualElement RetargetElement(VisualElement retargetAgainst)
		{
			bool flag = retargetAgainst == null;
			VisualElement visualElement;
			if (flag)
			{
				visualElement = this;
			}
			else
			{
				VisualElement visualElement2 = retargetAgainst.m_PhysicalParent ?? retargetAgainst;
				while (visualElement2.m_PhysicalParent != null && !visualElement2.isCompositeRoot)
				{
					visualElement2 = visualElement2.m_PhysicalParent;
				}
				VisualElement visualElement3 = this;
				VisualElement visualElement4 = this.m_PhysicalParent;
				while (visualElement4 != null)
				{
					visualElement4 = visualElement4.m_PhysicalParent;
					bool flag2 = visualElement4 == visualElement2;
					if (flag2)
					{
						return visualElement3;
					}
					bool flag3 = visualElement4 != null && visualElement4.isCompositeRoot;
					if (flag3)
					{
						visualElement3 = visualElement4;
					}
				}
				visualElement = this;
			}
			return visualElement;
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001298 RID: 4760 RVA: 0x00052164 File Offset: 0x00050364
		private Vector3 positionWithLayout
		{
			get
			{
				return this.ResolveTranslate() + this.layout.min;
			}
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x00052194 File Offset: 0x00050394
		internal void GetPivotedMatrixWithLayout(out Matrix4x4 result)
		{
			Vector3 vector = this.ResolveTransformOrigin();
			result = Matrix4x4.TRS(this.positionWithLayout + vector, this.ResolveRotation(), this.ResolveScale());
			VisualElement.TranslateMatrix34InPlace(ref result, -vector);
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x000521DC File Offset: 0x000503DC
		internal bool hasDefaultRotationAndScale
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.computedStyle.rotate.angle.value == 0f && this.computedStyle.scale.value == Vector3.one;
			}
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x00052230 File Offset: 0x00050430
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static float Min(float a, float b, float c, float d)
		{
			return Mathf.Min(Mathf.Min(a, b), Mathf.Min(c, d));
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x00052258 File Offset: 0x00050458
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static float Max(float a, float b, float c, float d)
		{
			return Mathf.Max(Mathf.Max(a, b), Mathf.Max(c, d));
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x00052280 File Offset: 0x00050480
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void TransformAlignedRectToParentSpace(ref Rect rect)
		{
			bool hasDefaultRotationAndScale = this.hasDefaultRotationAndScale;
			if (hasDefaultRotationAndScale)
			{
				rect.position += this.positionWithLayout;
			}
			else
			{
				Matrix4x4 matrix4x;
				this.GetPivotedMatrixWithLayout(out matrix4x);
				rect = VisualElement.CalculateConservativeRect(ref matrix4x, rect);
			}
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x000522D8 File Offset: 0x000504D8
		internal static Rect CalculateConservativeRect(ref Matrix4x4 matrix, Rect rect)
		{
			bool flag = float.IsNaN(rect.height) | float.IsNaN(rect.width) | float.IsNaN(rect.x) | float.IsNaN(rect.y);
			Rect rect2;
			if (flag)
			{
				rect = new Rect(VisualElement.MultiplyMatrix44Point2(ref matrix, rect.position), VisualElement.MultiplyVector2(ref matrix, rect.size));
				VisualElement.OrderMinMaxRect(ref rect);
				rect2 = rect;
			}
			else
			{
				Vector2 vector = new Vector2(rect.xMin, rect.yMin);
				Vector2 vector2 = new Vector2(rect.xMax, rect.yMax);
				Vector2 vector3 = new Vector2(rect.xMax, rect.yMin);
				Vector2 vector4 = new Vector2(rect.xMin, rect.yMax);
				Vector3 vector5 = matrix.MultiplyPoint3x4(vector);
				Vector3 vector6 = matrix.MultiplyPoint3x4(vector2);
				Vector3 vector7 = matrix.MultiplyPoint3x4(vector3);
				Vector3 vector8 = matrix.MultiplyPoint3x4(vector4);
				Vector2 vector9 = new Vector2(VisualElement.Min(vector5.x, vector6.x, vector7.x, vector8.x), VisualElement.Min(vector5.y, vector6.y, vector7.y, vector8.y));
				Vector2 vector10 = new Vector2(VisualElement.Max(vector5.x, vector6.x, vector7.x, vector8.x), VisualElement.Max(vector5.y, vector6.y, vector7.y, vector8.y));
				rect2 = new Rect(vector9.x, vector9.y, vector10.x - vector9.x, vector10.y - vector9.y);
			}
			return rect2;
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x000524A6 File Offset: 0x000506A6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static void TransformAlignedRect(ref Matrix4x4 matrix, ref Rect rect)
		{
			rect = VisualElement.CalculateConservativeRect(ref matrix, rect);
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x000524BC File Offset: 0x000506BC
		internal static void OrderMinMaxRect(ref Rect rect)
		{
			bool flag = rect.width < 0f;
			if (flag)
			{
				rect.x += rect.width;
				rect.width = -rect.width;
			}
			bool flag2 = rect.height < 0f;
			if (flag2)
			{
				rect.y += rect.height;
				rect.height = -rect.height;
			}
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x00052534 File Offset: 0x00050734
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static Vector2 MultiplyMatrix44Point2(ref Matrix4x4 lhs, Vector2 point)
		{
			Vector2 vector;
			vector.x = lhs.m00 * point.x + lhs.m01 * point.y + lhs.m03;
			vector.y = lhs.m10 * point.x + lhs.m11 * point.y + lhs.m13;
			return vector;
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x0005259C File Offset: 0x0005079C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static Vector2 MultiplyVector2(ref Matrix4x4 lhs, Vector2 vector)
		{
			Vector2 vector2;
			vector2.x = lhs.m00 * vector.x + lhs.m01 * vector.y;
			vector2.y = lhs.m10 * vector.x + lhs.m11 * vector.y;
			return vector2;
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x000525F4 File Offset: 0x000507F4
		internal static void MultiplyMatrix34(ref Matrix4x4 lhs, ref Matrix4x4 rhs, out Matrix4x4 res)
		{
			res.m00 = lhs.m00 * rhs.m00 + lhs.m01 * rhs.m10 + lhs.m02 * rhs.m20;
			res.m01 = lhs.m00 * rhs.m01 + lhs.m01 * rhs.m11 + lhs.m02 * rhs.m21;
			res.m02 = lhs.m00 * rhs.m02 + lhs.m01 * rhs.m12 + lhs.m02 * rhs.m22;
			res.m03 = lhs.m00 * rhs.m03 + lhs.m01 * rhs.m13 + lhs.m02 * rhs.m23 + lhs.m03;
			res.m10 = lhs.m10 * rhs.m00 + lhs.m11 * rhs.m10 + lhs.m12 * rhs.m20;
			res.m11 = lhs.m10 * rhs.m01 + lhs.m11 * rhs.m11 + lhs.m12 * rhs.m21;
			res.m12 = lhs.m10 * rhs.m02 + lhs.m11 * rhs.m12 + lhs.m12 * rhs.m22;
			res.m13 = lhs.m10 * rhs.m03 + lhs.m11 * rhs.m13 + lhs.m12 * rhs.m23 + lhs.m13;
			res.m20 = lhs.m20 * rhs.m00 + lhs.m21 * rhs.m10 + lhs.m22 * rhs.m20;
			res.m21 = lhs.m20 * rhs.m01 + lhs.m21 * rhs.m11 + lhs.m22 * rhs.m21;
			res.m22 = lhs.m20 * rhs.m02 + lhs.m21 * rhs.m12 + lhs.m22 * rhs.m22;
			res.m23 = lhs.m20 * rhs.m03 + lhs.m21 * rhs.m13 + lhs.m22 * rhs.m23 + lhs.m23;
			res.m30 = 0f;
			res.m31 = 0f;
			res.m32 = 0f;
			res.m33 = 1f;
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00052877 File Offset: 0x00050A77
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void TranslateMatrix34(ref Matrix4x4 lhs, Vector3 rhs, out Matrix4x4 res)
		{
			res = lhs;
			VisualElement.TranslateMatrix34InPlace(ref res, rhs);
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00052890 File Offset: 0x00050A90
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void TranslateMatrix34InPlace(ref Matrix4x4 lhs, Vector3 rhs)
		{
			lhs.m03 += lhs.m00 * rhs.x + lhs.m01 * rhs.y + lhs.m02 * rhs.z;
			lhs.m13 += lhs.m10 * rhs.x + lhs.m11 * rhs.y + lhs.m12 * rhs.z;
			lhs.m23 += lhs.m20 * rhs.x + lhs.m21 * rhs.y + lhs.m22 * rhs.z;
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060012A6 RID: 4774 RVA: 0x00052938 File Offset: 0x00050B38
		public IVisualElementScheduler schedule
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x0005294C File Offset: 0x00050B4C
		IVisualElementScheduledItem IVisualElementScheduler.Execute(Action<TimerState> timerUpdateEvent)
		{
			VisualElement.TimerStateScheduledItem timerStateScheduledItem = new VisualElement.TimerStateScheduledItem(this, timerUpdateEvent)
			{
				timerUpdateStopCondition = ScheduledItem.OnceCondition
			};
			timerStateScheduledItem.Resume();
			return timerStateScheduledItem;
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x0005297C File Offset: 0x00050B7C
		IVisualElementScheduledItem IVisualElementScheduler.Execute(Action updateEvent)
		{
			VisualElement.SimpleScheduledItem simpleScheduledItem = new VisualElement.SimpleScheduledItem(this, updateEvent)
			{
				timerUpdateStopCondition = ScheduledItem.OnceCondition
			};
			simpleScheduledItem.Resume();
			return simpleScheduledItem;
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060012A9 RID: 4777 RVA: 0x000529AC File Offset: 0x00050BAC
		public IStyle style
		{
			get
			{
				bool flag = this.inlineStyleAccess == null;
				if (flag)
				{
					this.inlineStyleAccess = new InlineStyleAccess(this);
				}
				return this.inlineStyleAccess;
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060012AA RID: 4778 RVA: 0x000529E0 File Offset: 0x00050BE0
		public ICustomStyle customStyle
		{
			get
			{
				VisualElement.s_CustomStyleAccess.SetContext(this.computedStyle.customProperties, this.computedStyle.dpiScaling);
				return VisualElement.s_CustomStyleAccess;
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060012AB RID: 4779 RVA: 0x00052A18 File Offset: 0x00050C18
		public VisualElementStyleSheetSet styleSheets
		{
			get
			{
				return new VisualElementStyleSheetSet(this);
			}
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x00052A20 File Offset: 0x00050C20
		internal void AddStyleSheetPath(string sheetPath)
		{
			StyleSheet styleSheet = Panel.LoadResource(sheetPath, typeof(StyleSheet), this.scaledPixelsPerPoint) as StyleSheet;
			bool flag = styleSheet == null;
			if (flag)
			{
				bool flag2 = !VisualElement.s_InternalStyleSheetPath.IsMatch(sheetPath);
				if (flag2)
				{
					Debug.LogWarning(string.Format("Style sheet not found for path \"{0}\"", sheetPath));
				}
			}
			else
			{
				this.styleSheets.Add(styleSheet);
			}
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x00052A90 File Offset: 0x00050C90
		private StyleFloat ResolveLengthValue(Length length, bool isRow)
		{
			bool flag = length.IsAuto();
			StyleFloat styleFloat;
			if (flag)
			{
				styleFloat = new StyleFloat(StyleKeyword.Auto);
			}
			else
			{
				bool flag2 = length.IsNone();
				if (flag2)
				{
					styleFloat = new StyleFloat(StyleKeyword.None);
				}
				else
				{
					bool flag3 = length.unit != LengthUnit.Percent;
					if (flag3)
					{
						styleFloat = new StyleFloat(length.value);
					}
					else
					{
						VisualElement parent = this.hierarchy.parent;
						bool flag4 = parent == null;
						if (flag4)
						{
							styleFloat = 0f;
						}
						else
						{
							float num = (isRow ? parent.resolvedStyle.width : parent.resolvedStyle.height);
							styleFloat = length.value * num / 100f;
						}
					}
				}
			}
			return styleFloat;
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00052B48 File Offset: 0x00050D48
		private Vector3 ResolveTranslate()
		{
			Translate translate = this.computedStyle.translate;
			Length x = translate.x;
			bool flag = x.unit == LengthUnit.Percent;
			float num;
			if (flag)
			{
				float width = this.resolvedStyle.width;
				num = (float.IsNaN(width) ? 0f : (width * x.value / 100f));
			}
			else
			{
				num = x.value;
				num = (float.IsNaN(num) ? 0f : num);
			}
			Length y = translate.y;
			bool flag2 = y.unit == LengthUnit.Percent;
			float num2;
			if (flag2)
			{
				float height = this.resolvedStyle.height;
				num2 = (float.IsNaN(height) ? 0f : (height * y.value / 100f));
			}
			else
			{
				num2 = y.value;
				num2 = (float.IsNaN(num2) ? 0f : num2);
			}
			float num3 = translate.z;
			num3 = (float.IsNaN(num3) ? 0f : num3);
			return new Vector3(num, num2, num3);
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x00052C5C File Offset: 0x00050E5C
		private Vector3 ResolveTransformOrigin()
		{
			TransformOrigin transformOrigin = this.computedStyle.transformOrigin;
			Length x = transformOrigin.x;
			bool flag = x.IsNone();
			float num;
			if (flag)
			{
				float width = this.resolvedStyle.width;
				num = (float.IsNaN(width) ? 0f : (width / 2f));
			}
			else
			{
				bool flag2 = x.unit == LengthUnit.Percent;
				if (flag2)
				{
					float width2 = this.resolvedStyle.width;
					num = (float.IsNaN(width2) ? 0f : (width2 * x.value / 100f));
				}
				else
				{
					num = x.value;
				}
			}
			Length y = transformOrigin.y;
			bool flag3 = y.IsNone();
			float num2;
			if (flag3)
			{
				float height = this.resolvedStyle.height;
				num2 = (float.IsNaN(height) ? 0f : (height / 2f));
			}
			else
			{
				bool flag4 = y.unit == LengthUnit.Percent;
				if (flag4)
				{
					float height2 = this.resolvedStyle.height;
					num2 = (float.IsNaN(height2) ? 0f : (height2 * y.value / 100f));
				}
				else
				{
					num2 = y.value;
				}
			}
			float z = transformOrigin.z;
			return new Vector3(num, num2, z);
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x00052DB4 File Offset: 0x00050FB4
		private Quaternion ResolveRotation()
		{
			Rotate rotate = this.computedStyle.rotate;
			Vector3 axis = rotate.axis;
			bool flag = float.IsNaN(rotate.angle.value) || float.IsNaN(axis.x) || float.IsNaN(axis.y) || float.IsNaN(axis.z);
			if (flag)
			{
				rotate = Rotate.Initial();
			}
			return rotate.ToQuaternion();
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x00052E2C File Offset: 0x0005102C
		private Vector3 ResolveScale()
		{
			Vector3 value = this.computedStyle.scale.value;
			return (float.IsNaN(value.x) || float.IsNaN(value.y) || float.IsNaN(value.z)) ? Vector3.one : value;
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060012B2 RID: 4786 RVA: 0x00052E84 File Offset: 0x00051084
		// (set) Token: 0x060012B3 RID: 4787 RVA: 0x00052EB4 File Offset: 0x000510B4
		public string tooltip
		{
			get
			{
				string text = this.GetProperty(VisualElement.tooltipPropertyKey) as string;
				return text ?? string.Empty;
			}
			set
			{
				bool flag = !this.HasProperty(VisualElement.tooltipPropertyKey);
				if (flag)
				{
					bool flag2 = string.IsNullOrEmpty(value);
					if (flag2)
					{
						return;
					}
					base.RegisterCallback<TooltipEvent>(new EventCallback<TooltipEvent>(this.SetTooltip), TrickleDown.NoTrickleDown);
				}
				this.SetProperty(VisualElement.tooltipPropertyKey, value);
			}
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x00052F04 File Offset: 0x00051104
		internal static VisualElement.TypeData GetOrCreateTypeData(Type t)
		{
			VisualElement.TypeData typeData;
			bool flag = !VisualElement.s_TypeData.TryGetValue(t, out typeData);
			if (flag)
			{
				typeData = new VisualElement.TypeData(t);
				VisualElement.s_TypeData.Add(t, typeData);
			}
			return typeData;
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060012B5 RID: 4789 RVA: 0x00052F44 File Offset: 0x00051144
		private VisualElement.TypeData typeData
		{
			get
			{
				bool flag = this.m_TypeData == null;
				if (flag)
				{
					Type type = base.GetType();
					bool flag2 = !VisualElement.s_TypeData.TryGetValue(type, out this.m_TypeData);
					if (flag2)
					{
						this.m_TypeData = new VisualElement.TypeData(type);
						VisualElement.s_TypeData.Add(type, this.m_TypeData);
					}
				}
				return this.m_TypeData;
			}
		}

		// Token: 0x040008CA RID: 2250
		private static uint s_NextId;

		// Token: 0x040008CB RID: 2251
		private static List<string> s_EmptyClassList = new List<string>(0);

		// Token: 0x040008CC RID: 2252
		internal static readonly PropertyName userDataPropertyKey = new PropertyName("--unity-user-data");

		// Token: 0x040008CD RID: 2253
		public static readonly string disabledUssClassName = "unity-disabled";

		// Token: 0x040008CE RID: 2254
		private string m_Name;

		// Token: 0x040008CF RID: 2255
		private List<string> m_ClassList;

		// Token: 0x040008D0 RID: 2256
		private List<KeyValuePair<PropertyName, object>> m_PropertyBag;

		// Token: 0x040008D1 RID: 2257
		internal VisualElementFlags m_Flags;

		// Token: 0x040008D2 RID: 2258
		private string m_ViewDataKey;

		// Token: 0x040008D3 RID: 2259
		private RenderHints m_RenderHints;

		// Token: 0x040008D4 RID: 2260
		internal Rect lastLayout;

		// Token: 0x040008D5 RID: 2261
		internal Rect lastPseudoPadding;

		// Token: 0x040008D6 RID: 2262
		internal RenderChainVEData renderChainData;

		// Token: 0x040008D7 RID: 2263
		private Rect m_Layout;

		// Token: 0x040008D8 RID: 2264
		private Rect m_BoundingBox;

		// Token: 0x040008D9 RID: 2265
		private const VisualElementFlags worldBoundingBoxDirtyDependencies = VisualElementFlags.WorldTransformDirty | VisualElementFlags.BoundingBoxDirty | VisualElementFlags.WorldBoundingBoxDirty;

		// Token: 0x040008DA RID: 2266
		private Rect m_WorldBoundingBox;

		// Token: 0x040008DB RID: 2267
		private const VisualElementFlags worldTransformInverseDirtyDependencies = VisualElementFlags.WorldTransformDirty | VisualElementFlags.WorldTransformInverseDirty;

		// Token: 0x040008DC RID: 2268
		private Matrix4x4 m_WorldTransformCache = Matrix4x4.identity;

		// Token: 0x040008DD RID: 2269
		private Matrix4x4 m_WorldTransformInverseCache = Matrix4x4.identity;

		// Token: 0x040008DE RID: 2270
		private Rect m_WorldClip = Rect.zero;

		// Token: 0x040008DF RID: 2271
		private Rect m_WorldClipMinusGroup = Rect.zero;

		// Token: 0x040008E0 RID: 2272
		private bool m_WorldClipIsInfinite = false;

		// Token: 0x040008E1 RID: 2273
		internal static readonly Rect s_InfiniteRect = new Rect(-10000f, -10000f, 40000f, 40000f);

		// Token: 0x040008E2 RID: 2274
		internal PseudoStates triggerPseudoMask;

		// Token: 0x040008E3 RID: 2275
		internal PseudoStates dependencyPseudoMask;

		// Token: 0x040008E4 RID: 2276
		private PseudoStates m_PseudoStates;

		// Token: 0x040008E6 RID: 2278
		private PickingMode m_PickingMode;

		// Token: 0x040008E8 RID: 2280
		internal ComputedStyle m_Style = InitialStyle.Acquire();

		// Token: 0x040008E9 RID: 2281
		internal StyleVariableContext variableContext = StyleVariableContext.none;

		// Token: 0x040008EA RID: 2282
		internal int inheritedStylesHash = 0;

		// Token: 0x040008EB RID: 2283
		internal readonly uint controlid;

		// Token: 0x040008EC RID: 2284
		internal int imguiContainerDescendantCount = 0;

		// Token: 0x040008EE RID: 2286
		private LanguageDirection m_LanguageDirection;

		// Token: 0x040008EF RID: 2287
		private LanguageDirection m_LocalLanguageDirection;

		// Token: 0x040008F1 RID: 2289
		private static readonly ProfilerMarker k_GenerateVisualContentMarker = new ProfilerMarker("GenerateVisualContent");

		// Token: 0x040008F2 RID: 2290
		private VisualElement.RenderTargetMode m_SubRenderTargetMode = VisualElement.RenderTargetMode.None;

		// Token: 0x040008F3 RID: 2291
		private static Material s_runtimeMaterial;

		// Token: 0x040008F4 RID: 2292
		private Material m_defaultMaterial;

		// Token: 0x040008F5 RID: 2293
		private List<IValueAnimationUpdate> m_RunningAnimations;

		// Token: 0x040008F6 RID: 2294
		private static uint s_NextParentVersion;

		// Token: 0x040008F7 RID: 2295
		private uint m_NextParentCachedVersion;

		// Token: 0x040008F8 RID: 2296
		private uint m_NextParentRequiredVersion;

		// Token: 0x040008F9 RID: 2297
		private VisualElement m_CachedNextParentWithEventCallback;

		// Token: 0x040008FA RID: 2298
		private int m_EventCallbackCategories = 0;

		// Token: 0x040008FB RID: 2299
		private int m_CachedEventCallbackParentCategories = 0;

		// Token: 0x040008FC RID: 2300
		private readonly int m_DefaultActionEventCategories;

		// Token: 0x040008FD RID: 2301
		private readonly int m_DefaultActionAtTargetEventCategories;

		// Token: 0x040008FE RID: 2302
		internal const string k_RootVisualContainerName = "rootVisualContainer";

		// Token: 0x04000902 RID: 2306
		private VisualElement m_PhysicalParent;

		// Token: 0x04000903 RID: 2307
		private VisualElement m_LogicalParent;

		// Token: 0x04000904 RID: 2308
		private static readonly List<VisualElement> s_EmptyList = new List<VisualElement>();

		// Token: 0x04000905 RID: 2309
		private List<VisualElement> m_Children;

		// Token: 0x04000907 RID: 2311
		private VisualTreeAsset m_VisualTreeAssetSource = null;

		// Token: 0x04000908 RID: 2312
		internal static VisualElement.CustomStyleAccess s_CustomStyleAccess = new VisualElement.CustomStyleAccess();

		// Token: 0x04000909 RID: 2313
		internal InlineStyleAccess inlineStyleAccess;

		// Token: 0x0400090A RID: 2314
		internal List<StyleSheet> styleSheetList;

		// Token: 0x0400090B RID: 2315
		private static readonly Regex s_InternalStyleSheetPath = new Regex("^instanceId:[-0-9]+$", RegexOptions.Compiled);

		// Token: 0x0400090C RID: 2316
		internal static readonly PropertyName tooltipPropertyKey = new PropertyName("--unity-tooltip");

		// Token: 0x0400090D RID: 2317
		private static readonly Dictionary<Type, VisualElement.TypeData> s_TypeData = new Dictionary<Type, VisualElement.TypeData>();

		// Token: 0x0400090E RID: 2318
		private VisualElement.TypeData m_TypeData;

		// Token: 0x02000286 RID: 646
		public class UxmlFactory : UxmlFactory<VisualElement, VisualElement.UxmlTraits>
		{
		}

		// Token: 0x02000287 RID: 647
		public class UxmlTraits : UnityEngine.UIElements.UxmlTraits
		{
			// Token: 0x170004BD RID: 1213
			// (get) Token: 0x060012B9 RID: 4793 RVA: 0x0005305F File Offset: 0x0005125F
			protected UxmlIntAttributeDescription focusIndex { get; } = new UxmlIntAttributeDescription
			{
				name = null,
				obsoleteNames = new string[] { "focus-index", "focusIndex" },
				defaultValue = -1
			};

			// Token: 0x170004BE RID: 1214
			// (get) Token: 0x060012BA RID: 4794 RVA: 0x00053067 File Offset: 0x00051267
			protected UxmlBoolAttributeDescription focusable { get; } = new UxmlBoolAttributeDescription
			{
				name = "focusable",
				defaultValue = false
			};

			// Token: 0x060012BB RID: 4795 RVA: 0x00053070 File Offset: 0x00051270
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				bool flag = ve == null;
				if (flag)
				{
					throw new ArgumentNullException("ve");
				}
				ve.name = this.m_Name.GetValueFromBag(bag, cc);
				ve.viewDataKey = this.m_ViewDataKey.GetValueFromBag(bag, cc);
				ve.pickingMode = this.m_PickingMode.GetValueFromBag(bag, cc);
				ve.usageHints = this.m_UsageHints.GetValueFromBag(bag, cc);
				ve.tooltip = this.m_Tooltip.GetValueFromBag(bag, cc);
				int num = 0;
				bool flag2 = this.focusIndex.TryGetValueFromBag(bag, cc, ref num);
				if (flag2)
				{
					ve.tabIndex = ((num >= 0) ? num : 0);
					ve.focusable = num >= 0;
				}
				ve.tabIndex = this.m_TabIndex.GetValueFromBag(bag, cc);
				ve.focusable = this.focusable.GetValueFromBag(bag, cc);
			}

			// Token: 0x0400090F RID: 2319
			protected UxmlStringAttributeDescription m_Name = new UxmlStringAttributeDescription
			{
				name = "name"
			};

			// Token: 0x04000910 RID: 2320
			private UxmlStringAttributeDescription m_ViewDataKey = new UxmlStringAttributeDescription
			{
				name = "view-data-key"
			};

			// Token: 0x04000911 RID: 2321
			protected UxmlEnumAttributeDescription<PickingMode> m_PickingMode = new UxmlEnumAttributeDescription<PickingMode>
			{
				name = "picking-mode",
				obsoleteNames = new string[] { "pickingMode" }
			};

			// Token: 0x04000912 RID: 2322
			private UxmlStringAttributeDescription m_Tooltip = new UxmlStringAttributeDescription
			{
				name = "tooltip"
			};

			// Token: 0x04000913 RID: 2323
			private UxmlEnumAttributeDescription<UsageHints> m_UsageHints = new UxmlEnumAttributeDescription<UsageHints>
			{
				name = "usage-hints"
			};

			// Token: 0x04000915 RID: 2325
			private UxmlIntAttributeDescription m_TabIndex = new UxmlIntAttributeDescription
			{
				name = "tabindex",
				defaultValue = 0
			};

			// Token: 0x04000917 RID: 2327
			private UxmlStringAttributeDescription m_Class = new UxmlStringAttributeDescription
			{
				name = "class"
			};

			// Token: 0x04000918 RID: 2328
			private UxmlStringAttributeDescription m_ContentContainer = new UxmlStringAttributeDescription
			{
				name = "content-container",
				obsoleteNames = new string[] { "contentContainer" }
			};

			// Token: 0x04000919 RID: 2329
			private UxmlStringAttributeDescription m_Style = new UxmlStringAttributeDescription
			{
				name = "style"
			};
		}

		// Token: 0x02000288 RID: 648
		public enum MeasureMode
		{
			// Token: 0x0400091B RID: 2331
			Undefined,
			// Token: 0x0400091C RID: 2332
			Exactly,
			// Token: 0x0400091D RID: 2333
			AtMost
		}

		// Token: 0x02000289 RID: 649
		internal enum RenderTargetMode
		{
			// Token: 0x0400091F RID: 2335
			None,
			// Token: 0x04000920 RID: 2336
			NoColorConversion,
			// Token: 0x04000921 RID: 2337
			LinearToGamma,
			// Token: 0x04000922 RID: 2338
			GammaToLinear
		}

		// Token: 0x0200028A RID: 650
		public struct Hierarchy
		{
			// Token: 0x170004BF RID: 1215
			// (get) Token: 0x060012BD RID: 4797 RVA: 0x000532D0 File Offset: 0x000514D0
			public VisualElement parent
			{
				get
				{
					return this.m_Owner.m_PhysicalParent;
				}
			}

			// Token: 0x170004C0 RID: 1216
			// (get) Token: 0x060012BE RID: 4798 RVA: 0x000532ED File Offset: 0x000514ED
			internal List<VisualElement> children
			{
				get
				{
					return this.m_Owner.m_Children;
				}
			}

			// Token: 0x060012BF RID: 4799 RVA: 0x000532FA File Offset: 0x000514FA
			internal Hierarchy(VisualElement element)
			{
				this.m_Owner = element;
			}

			// Token: 0x060012C0 RID: 4800 RVA: 0x00053304 File Offset: 0x00051504
			public void Add(VisualElement child)
			{
				bool flag = child == null;
				if (flag)
				{
					throw new ArgumentException("Cannot add null child");
				}
				this.Insert(this.childCount, child);
			}

			// Token: 0x060012C1 RID: 4801 RVA: 0x00053334 File Offset: 0x00051534
			public void Insert(int index, VisualElement child)
			{
				bool flag = child == null;
				if (flag)
				{
					throw new ArgumentException("Cannot insert null child");
				}
				bool flag2 = index > this.childCount;
				if (flag2)
				{
					throw new ArgumentOutOfRangeException("Index out of range: " + index.ToString());
				}
				bool flag3 = child == this.m_Owner;
				if (flag3)
				{
					throw new ArgumentException("Cannot insert element as its own child");
				}
				bool flag4 = this.m_Owner.elementPanel != null && this.m_Owner.elementPanel.duringLayoutPhase;
				if (flag4)
				{
					throw new InvalidOperationException("Cannot modify VisualElement hierarchy during layout calculation");
				}
				child.RemoveFromHierarchy();
				bool flag5 = this.m_Owner.m_Children == VisualElement.s_EmptyList;
				if (flag5)
				{
					this.m_Owner.m_Children = VisualElementListPool.Get(0);
				}
				bool isMeasureDefined = this.m_Owner.yogaNode.IsMeasureDefined;
				if (isMeasureDefined)
				{
					this.m_Owner.RemoveMeasureFunction();
				}
				this.PutChildAtIndex(child, index);
				int num = child.imguiContainerDescendantCount + (child.isIMGUIContainer ? 1 : 0);
				bool flag6 = num > 0;
				if (flag6)
				{
					this.m_Owner.ChangeIMGUIContainerCount(num);
				}
				child.hierarchy.SetParent(this.m_Owner);
				child.PropagateEnabledToChildren(this.m_Owner.enabledInHierarchy);
				bool flag7 = child.languageDirection == LanguageDirection.Inherit;
				if (flag7)
				{
					child.localLanguageDirection = this.m_Owner.localLanguageDirection;
				}
				child.InvokeHierarchyChanged(HierarchyChangeType.Add);
				child.IncrementVersion(VersionChangeType.Hierarchy);
				this.m_Owner.IncrementVersion(VersionChangeType.Hierarchy);
			}

			// Token: 0x060012C2 RID: 4802 RVA: 0x000534B4 File Offset: 0x000516B4
			public void Remove(VisualElement child)
			{
				bool flag = child == null;
				if (flag)
				{
					throw new ArgumentException("Cannot remove null child");
				}
				bool flag2 = child.hierarchy.parent != this.m_Owner;
				if (flag2)
				{
					throw new ArgumentException("This VisualElement is not my child");
				}
				int num = this.m_Owner.m_Children.IndexOf(child);
				this.RemoveAt(num);
			}

			// Token: 0x060012C3 RID: 4803 RVA: 0x00053518 File Offset: 0x00051718
			public void RemoveAt(int index)
			{
				bool flag = this.m_Owner.elementPanel != null && this.m_Owner.elementPanel.duringLayoutPhase;
				if (flag)
				{
					throw new InvalidOperationException("Cannot modify VisualElement hierarchy during layout calculation");
				}
				bool flag2 = index < 0 || index >= this.childCount;
				if (flag2)
				{
					throw new ArgumentOutOfRangeException("Index out of range: " + index.ToString());
				}
				VisualElement visualElement = this.m_Owner.m_Children[index];
				visualElement.InvokeHierarchyChanged(HierarchyChangeType.Remove);
				this.RemoveChildAtIndex(index);
				int num = visualElement.imguiContainerDescendantCount + (visualElement.isIMGUIContainer ? 1 : 0);
				bool flag3 = num > 0;
				if (flag3)
				{
					this.m_Owner.ChangeIMGUIContainerCount(-num);
				}
				visualElement.hierarchy.SetParent(null);
				bool flag4 = this.childCount == 0;
				if (flag4)
				{
					this.ReleaseChildList();
					bool requireMeasureFunction = this.m_Owner.requireMeasureFunction;
					if (requireMeasureFunction)
					{
						this.m_Owner.AssignMeasureFunction();
					}
				}
				BaseVisualElementPanel elementPanel = this.m_Owner.elementPanel;
				if (elementPanel != null)
				{
					elementPanel.OnVersionChanged(visualElement, VersionChangeType.Hierarchy);
				}
				this.m_Owner.IncrementVersion(VersionChangeType.Hierarchy);
			}

			// Token: 0x060012C4 RID: 4804 RVA: 0x00053640 File Offset: 0x00051840
			public void Clear()
			{
				bool flag = this.m_Owner.elementPanel != null && this.m_Owner.elementPanel.duringLayoutPhase;
				if (flag)
				{
					throw new InvalidOperationException("Cannot modify VisualElement hierarchy during layout calculation");
				}
				bool flag2 = this.childCount > 0;
				if (flag2)
				{
					List<VisualElement> list = VisualElementListPool.Copy(this.m_Owner.m_Children);
					this.ReleaseChildList();
					this.m_Owner.yogaNode.Clear();
					bool requireMeasureFunction = this.m_Owner.requireMeasureFunction;
					if (requireMeasureFunction)
					{
						this.m_Owner.AssignMeasureFunction();
					}
					foreach (VisualElement visualElement in list)
					{
						visualElement.InvokeHierarchyChanged(HierarchyChangeType.Remove);
						visualElement.hierarchy.SetParent(null);
						visualElement.m_LogicalParent = null;
						BaseVisualElementPanel elementPanel = this.m_Owner.elementPanel;
						if (elementPanel != null)
						{
							elementPanel.OnVersionChanged(visualElement, VersionChangeType.Hierarchy);
						}
					}
					bool flag3 = this.m_Owner.imguiContainerDescendantCount > 0;
					if (flag3)
					{
						int num = this.m_Owner.imguiContainerDescendantCount;
						bool isIMGUIContainer = this.m_Owner.isIMGUIContainer;
						if (isIMGUIContainer)
						{
							num--;
						}
						this.m_Owner.ChangeIMGUIContainerCount(-num);
					}
					VisualElementListPool.Release(list);
					this.m_Owner.IncrementVersion(VersionChangeType.Hierarchy);
				}
			}

			// Token: 0x060012C5 RID: 4805 RVA: 0x000537B0 File Offset: 0x000519B0
			internal void BringToFront(VisualElement child)
			{
				bool flag = this.childCount > 1;
				if (flag)
				{
					int num = this.m_Owner.m_Children.IndexOf(child);
					bool flag2 = num >= 0 && num < this.childCount - 1;
					if (flag2)
					{
						this.MoveChildElement(child, num, this.childCount);
					}
				}
			}

			// Token: 0x060012C6 RID: 4806 RVA: 0x00053808 File Offset: 0x00051A08
			internal void SendToBack(VisualElement child)
			{
				bool flag = this.childCount > 1;
				if (flag)
				{
					int num = this.m_Owner.m_Children.IndexOf(child);
					bool flag2 = num > 0;
					if (flag2)
					{
						this.MoveChildElement(child, num, 0);
					}
				}
			}

			// Token: 0x060012C7 RID: 4807 RVA: 0x0005384C File Offset: 0x00051A4C
			internal void PlaceBehind(VisualElement child, VisualElement over)
			{
				bool flag = this.childCount > 0;
				if (flag)
				{
					int num = this.m_Owner.m_Children.IndexOf(child);
					bool flag2 = num < 0;
					if (!flag2)
					{
						int num2 = this.m_Owner.m_Children.IndexOf(over);
						bool flag3 = num2 > 0 && num < num2;
						if (flag3)
						{
							num2--;
						}
						this.MoveChildElement(child, num, num2);
					}
				}
			}

			// Token: 0x060012C8 RID: 4808 RVA: 0x000538B8 File Offset: 0x00051AB8
			private void MoveChildElement(VisualElement child, int currentIndex, int nextIndex)
			{
				bool flag = this.m_Owner.elementPanel != null && this.m_Owner.elementPanel.duringLayoutPhase;
				if (flag)
				{
					throw new InvalidOperationException("Cannot modify VisualElement hierarchy during layout calculation");
				}
				child.InvokeHierarchyChanged(HierarchyChangeType.Remove);
				this.RemoveChildAtIndex(currentIndex);
				this.PutChildAtIndex(child, nextIndex);
				child.InvokeHierarchyChanged(HierarchyChangeType.Add);
				this.m_Owner.IncrementVersion(VersionChangeType.Hierarchy);
			}

			// Token: 0x170004C1 RID: 1217
			// (get) Token: 0x060012C9 RID: 4809 RVA: 0x00053924 File Offset: 0x00051B24
			public int childCount
			{
				get
				{
					return this.m_Owner.m_Children.Count;
				}
			}

			// Token: 0x170004C2 RID: 1218
			public VisualElement this[int key]
			{
				get
				{
					return this.m_Owner.m_Children[key];
				}
			}

			// Token: 0x060012CB RID: 4811 RVA: 0x0005396C File Offset: 0x00051B6C
			public int IndexOf(VisualElement element)
			{
				return this.m_Owner.m_Children.IndexOf(element);
			}

			// Token: 0x060012CC RID: 4812 RVA: 0x00053990 File Offset: 0x00051B90
			public VisualElement ElementAt(int index)
			{
				return this[index];
			}

			// Token: 0x060012CD RID: 4813 RVA: 0x000539AC File Offset: 0x00051BAC
			public IEnumerable<VisualElement> Children()
			{
				return this.m_Owner.m_Children;
			}

			// Token: 0x060012CE RID: 4814 RVA: 0x000539C9 File Offset: 0x00051BC9
			private void SetParent(VisualElement value)
			{
				this.m_Owner.m_PhysicalParent = value;
				this.m_Owner.m_LogicalParent = value;
				this.m_Owner.DirtyNextParentWithEventCallback();
				this.m_Owner.SetPanel((value != null) ? value.elementPanel : null);
			}

			// Token: 0x060012CF RID: 4815 RVA: 0x00053A08 File Offset: 0x00051C08
			private void PutChildAtIndex(VisualElement child, int index)
			{
				bool flag = index >= this.childCount;
				if (flag)
				{
					this.m_Owner.m_Children.Add(child);
					this.m_Owner.yogaNode.Insert(this.m_Owner.yogaNode.Count, child.yogaNode);
				}
				else
				{
					this.m_Owner.m_Children.Insert(index, child);
					this.m_Owner.yogaNode.Insert(index, child.yogaNode);
				}
			}

			// Token: 0x060012D0 RID: 4816 RVA: 0x00053A90 File Offset: 0x00051C90
			private void RemoveChildAtIndex(int index)
			{
				this.m_Owner.m_Children.RemoveAt(index);
				this.m_Owner.yogaNode.RemoveAt(index);
			}

			// Token: 0x060012D1 RID: 4817 RVA: 0x00053AB8 File Offset: 0x00051CB8
			private void ReleaseChildList()
			{
				bool flag = this.m_Owner.m_Children != VisualElement.s_EmptyList;
				if (flag)
				{
					List<VisualElement> children = this.m_Owner.m_Children;
					this.m_Owner.m_Children = VisualElement.s_EmptyList;
					VisualElementListPool.Release(children);
				}
			}

			// Token: 0x060012D2 RID: 4818 RVA: 0x00053B04 File Offset: 0x00051D04
			public bool Equals(VisualElement.Hierarchy other)
			{
				return other == this;
			}

			// Token: 0x060012D3 RID: 4819 RVA: 0x00053B24 File Offset: 0x00051D24
			public override bool Equals(object obj)
			{
				bool flag = obj == null;
				return !flag && obj is VisualElement.Hierarchy && this.Equals((VisualElement.Hierarchy)obj);
			}

			// Token: 0x060012D4 RID: 4820 RVA: 0x00053B5C File Offset: 0x00051D5C
			public override int GetHashCode()
			{
				return (this.m_Owner != null) ? this.m_Owner.GetHashCode() : 0;
			}

			// Token: 0x060012D5 RID: 4821 RVA: 0x00053B84 File Offset: 0x00051D84
			public static bool operator ==(VisualElement.Hierarchy x, VisualElement.Hierarchy y)
			{
				return x.m_Owner == y.m_Owner;
			}

			// Token: 0x04000923 RID: 2339
			private const string k_InvalidHierarchyChangeMsg = "Cannot modify VisualElement hierarchy during layout calculation";

			// Token: 0x04000924 RID: 2340
			private readonly VisualElement m_Owner;
		}

		// Token: 0x0200028B RID: 651
		private abstract class BaseVisualElementScheduledItem : ScheduledItem, IVisualElementScheduledItem, IVisualElementPanelActivatable
		{
			// Token: 0x170004C3 RID: 1219
			// (get) Token: 0x060012D6 RID: 4822 RVA: 0x00053BA4 File Offset: 0x00051DA4
			// (set) Token: 0x060012D7 RID: 4823 RVA: 0x00053BAC File Offset: 0x00051DAC
			public VisualElement element { get; private set; }

			// Token: 0x170004C4 RID: 1220
			// (get) Token: 0x060012D8 RID: 4824 RVA: 0x00053BB8 File Offset: 0x00051DB8
			public bool isActive
			{
				get
				{
					return this.m_Activator.isActive;
				}
			}

			// Token: 0x060012D9 RID: 4825 RVA: 0x00053BD5 File Offset: 0x00051DD5
			protected BaseVisualElementScheduledItem(VisualElement handler)
			{
				this.element = handler;
				this.m_Activator = new VisualElementPanelActivator(this);
			}

			// Token: 0x060012DA RID: 4826 RVA: 0x00053BFC File Offset: 0x00051DFC
			public IVisualElementScheduledItem StartingIn(long delayMs)
			{
				base.delayMs = delayMs;
				return this;
			}

			// Token: 0x060012DB RID: 4827 RVA: 0x00053C18 File Offset: 0x00051E18
			public IVisualElementScheduledItem Every(long intervalMs)
			{
				base.intervalMs = intervalMs;
				bool flag = this.timerUpdateStopCondition == ScheduledItem.OnceCondition;
				if (flag)
				{
					this.timerUpdateStopCondition = ScheduledItem.ForeverCondition;
				}
				return this;
			}

			// Token: 0x060012DC RID: 4828 RVA: 0x00053C54 File Offset: 0x00051E54
			internal override void OnItemUnscheduled()
			{
				base.OnItemUnscheduled();
				this.isScheduled = false;
				bool flag = !this.m_Activator.isDetaching;
				if (flag)
				{
					this.m_Activator.SetActive(false);
				}
			}

			// Token: 0x060012DD RID: 4829 RVA: 0x00053C91 File Offset: 0x00051E91
			public void Resume()
			{
				this.m_Activator.SetActive(true);
			}

			// Token: 0x060012DE RID: 4830 RVA: 0x00053CA1 File Offset: 0x00051EA1
			public void Pause()
			{
				this.m_Activator.SetActive(false);
			}

			// Token: 0x060012DF RID: 4831 RVA: 0x00053CB4 File Offset: 0x00051EB4
			public void ExecuteLater(long delayMs)
			{
				bool flag = !this.isScheduled;
				if (flag)
				{
					this.Resume();
				}
				base.ResetStartTime();
				this.StartingIn(delayMs);
			}

			// Token: 0x060012E0 RID: 4832 RVA: 0x00053CE8 File Offset: 0x00051EE8
			public void OnPanelActivate()
			{
				bool flag = !this.isScheduled;
				if (flag)
				{
					this.isScheduled = true;
					base.ResetStartTime();
					this.element.elementPanel.scheduler.Schedule(this);
				}
			}

			// Token: 0x060012E1 RID: 4833 RVA: 0x00053D2C File Offset: 0x00051F2C
			public void OnPanelDeactivate()
			{
				bool flag = this.isScheduled;
				if (flag)
				{
					this.isScheduled = false;
					this.element.elementPanel.scheduler.Unschedule(this);
				}
			}

			// Token: 0x060012E2 RID: 4834 RVA: 0x00053D64 File Offset: 0x00051F64
			public bool CanBeActivated()
			{
				return this.element != null && this.element.elementPanel != null && this.element.elementPanel.scheduler != null;
			}

			// Token: 0x04000926 RID: 2342
			public bool isScheduled = false;

			// Token: 0x04000927 RID: 2343
			private VisualElementPanelActivator m_Activator;
		}

		// Token: 0x0200028C RID: 652
		private abstract class VisualElementScheduledItem<ActionType> : VisualElement.BaseVisualElementScheduledItem
		{
			// Token: 0x060012E3 RID: 4835 RVA: 0x00053DA1 File Offset: 0x00051FA1
			public VisualElementScheduledItem(VisualElement handler, ActionType upEvent)
				: base(handler)
			{
				this.updateEvent = upEvent;
			}

			// Token: 0x04000928 RID: 2344
			public ActionType updateEvent;
		}

		// Token: 0x0200028D RID: 653
		private class TimerStateScheduledItem : VisualElement.VisualElementScheduledItem<Action<TimerState>>
		{
			// Token: 0x060012E4 RID: 4836 RVA: 0x00053DB3 File Offset: 0x00051FB3
			public TimerStateScheduledItem(VisualElement handler, Action<TimerState> updateEvent)
				: base(handler, updateEvent)
			{
			}

			// Token: 0x060012E5 RID: 4837 RVA: 0x00053DC0 File Offset: 0x00051FC0
			public override void PerformTimerUpdate(TimerState state)
			{
				bool isScheduled = this.isScheduled;
				if (isScheduled)
				{
					this.updateEvent(state);
				}
			}
		}

		// Token: 0x0200028E RID: 654
		private class SimpleScheduledItem : VisualElement.VisualElementScheduledItem<Action>
		{
			// Token: 0x060012E6 RID: 4838 RVA: 0x00053DE7 File Offset: 0x00051FE7
			public SimpleScheduledItem(VisualElement handler, Action updateEvent)
				: base(handler, updateEvent)
			{
			}

			// Token: 0x060012E7 RID: 4839 RVA: 0x00053DF4 File Offset: 0x00051FF4
			public override void PerformTimerUpdate(TimerState state)
			{
				bool isScheduled = this.isScheduled;
				if (isScheduled)
				{
					this.updateEvent();
				}
			}
		}

		// Token: 0x0200028F RID: 655
		internal class CustomStyleAccess : ICustomStyle
		{
			// Token: 0x060012E8 RID: 4840 RVA: 0x00053E1A File Offset: 0x0005201A
			public void SetContext(Dictionary<string, StylePropertyValue> customProperties, float dpiScaling)
			{
				this.m_CustomProperties = customProperties;
				this.m_DpiScaling = dpiScaling;
			}

			// Token: 0x060012E9 RID: 4841 RVA: 0x00053E2C File Offset: 0x0005202C
			public bool TryGetValue(CustomStyleProperty<float> property, out float value)
			{
				StylePropertyValue stylePropertyValue;
				bool flag = this.TryGetValue(property.name, StyleValueType.Float, out stylePropertyValue);
				if (flag)
				{
					bool flag2 = stylePropertyValue.sheet.TryReadFloat(stylePropertyValue.handle, out value);
					if (flag2)
					{
						return true;
					}
				}
				value = 0f;
				return false;
			}

			// Token: 0x060012EA RID: 4842 RVA: 0x00053E78 File Offset: 0x00052078
			public bool TryGetValue(CustomStyleProperty<int> property, out int value)
			{
				StylePropertyValue stylePropertyValue;
				bool flag = this.TryGetValue(property.name, StyleValueType.Float, out stylePropertyValue);
				if (flag)
				{
					float num;
					bool flag2 = stylePropertyValue.sheet.TryReadFloat(stylePropertyValue.handle, out num);
					if (flag2)
					{
						value = (int)num;
						return true;
					}
				}
				value = 0;
				return false;
			}

			// Token: 0x060012EB RID: 4843 RVA: 0x00053EC8 File Offset: 0x000520C8
			public bool TryGetValue(CustomStyleProperty<Color> property, out Color value)
			{
				StylePropertyValue stylePropertyValue;
				bool flag = this.m_CustomProperties != null && this.m_CustomProperties.TryGetValue(property.name, out stylePropertyValue);
				if (flag)
				{
					StyleValueHandle handle = stylePropertyValue.handle;
					StyleValueType valueType = handle.valueType;
					StyleValueType styleValueType = valueType;
					if (styleValueType != StyleValueType.Color)
					{
						if (styleValueType == StyleValueType.Enum)
						{
							string text = stylePropertyValue.sheet.ReadAsString(handle);
							return StyleSheetColor.TryGetColor(text.ToLowerInvariant(), out value);
						}
						VisualElement.CustomStyleAccess.LogCustomPropertyWarning(property.name, StyleValueType.Color, stylePropertyValue);
					}
					else
					{
						bool flag2 = stylePropertyValue.sheet.TryReadColor(stylePropertyValue.handle, out value);
						if (flag2)
						{
							return true;
						}
					}
				}
				value = Color.clear;
				return false;
			}

			// Token: 0x060012EC RID: 4844 RVA: 0x00053F80 File Offset: 0x00052180
			public bool TryGetValue(CustomStyleProperty<Texture2D> property, out Texture2D value)
			{
				StylePropertyValue stylePropertyValue;
				bool flag = this.m_CustomProperties != null && this.m_CustomProperties.TryGetValue(property.name, out stylePropertyValue);
				if (flag)
				{
					ImageSource imageSource = default(ImageSource);
					bool flag2 = StylePropertyReader.TryGetImageSourceFromValue(stylePropertyValue, this.m_DpiScaling, out imageSource) && imageSource.texture != null;
					if (flag2)
					{
						value = imageSource.texture;
						return true;
					}
				}
				value = null;
				return false;
			}

			// Token: 0x060012ED RID: 4845 RVA: 0x00053FF8 File Offset: 0x000521F8
			public bool TryGetValue(CustomStyleProperty<Sprite> property, out Sprite value)
			{
				StylePropertyValue stylePropertyValue;
				bool flag = this.m_CustomProperties != null && this.m_CustomProperties.TryGetValue(property.name, out stylePropertyValue);
				if (flag)
				{
					ImageSource imageSource = default(ImageSource);
					bool flag2 = StylePropertyReader.TryGetImageSourceFromValue(stylePropertyValue, this.m_DpiScaling, out imageSource) && imageSource.sprite != null;
					if (flag2)
					{
						value = imageSource.sprite;
						return true;
					}
				}
				value = null;
				return false;
			}

			// Token: 0x060012EE RID: 4846 RVA: 0x00054070 File Offset: 0x00052270
			public bool TryGetValue(CustomStyleProperty<VectorImage> property, out VectorImage value)
			{
				StylePropertyValue stylePropertyValue;
				bool flag = this.m_CustomProperties != null && this.m_CustomProperties.TryGetValue(property.name, out stylePropertyValue);
				if (flag)
				{
					ImageSource imageSource = default(ImageSource);
					bool flag2 = StylePropertyReader.TryGetImageSourceFromValue(stylePropertyValue, this.m_DpiScaling, out imageSource) && imageSource.vectorImage != null;
					if (flag2)
					{
						value = imageSource.vectorImage;
						return true;
					}
				}
				value = null;
				return false;
			}

			// Token: 0x060012EF RID: 4847 RVA: 0x000540E8 File Offset: 0x000522E8
			public bool TryGetValue(CustomStyleProperty<string> property, out string value)
			{
				StylePropertyValue stylePropertyValue;
				bool flag = this.m_CustomProperties != null && this.m_CustomProperties.TryGetValue(property.name, out stylePropertyValue);
				bool flag2;
				if (flag)
				{
					value = stylePropertyValue.sheet.ReadAsString(stylePropertyValue.handle);
					flag2 = true;
				}
				else
				{
					value = string.Empty;
					flag2 = false;
				}
				return flag2;
			}

			// Token: 0x060012F0 RID: 4848 RVA: 0x00054140 File Offset: 0x00052340
			private bool TryGetValue(string propertyName, StyleValueType valueType, out StylePropertyValue customProp)
			{
				customProp = default(StylePropertyValue);
				bool flag = this.m_CustomProperties != null && this.m_CustomProperties.TryGetValue(propertyName, out customProp);
				bool flag3;
				if (flag)
				{
					StyleValueHandle handle = customProp.handle;
					bool flag2 = handle.valueType != valueType;
					if (flag2)
					{
						VisualElement.CustomStyleAccess.LogCustomPropertyWarning(propertyName, valueType, customProp);
						flag3 = false;
					}
					else
					{
						flag3 = true;
					}
				}
				else
				{
					flag3 = false;
				}
				return flag3;
			}

			// Token: 0x060012F1 RID: 4849 RVA: 0x000541A6 File Offset: 0x000523A6
			private static void LogCustomPropertyWarning(string propertyName, StyleValueType valueType, StylePropertyValue customProp)
			{
				Debug.LogWarning(string.Format("Trying to read custom property {0} value as {1} while parsed type is {2}", propertyName, valueType, customProp.handle.valueType));
			}

			// Token: 0x04000929 RID: 2345
			private Dictionary<string, StylePropertyValue> m_CustomProperties;

			// Token: 0x0400092A RID: 2346
			private float m_DpiScaling;
		}

		// Token: 0x02000290 RID: 656
		internal class TypeData
		{
			// Token: 0x170004C5 RID: 1221
			// (get) Token: 0x060012F3 RID: 4851 RVA: 0x000541D1 File Offset: 0x000523D1
			public Type type { get; }

			// Token: 0x060012F4 RID: 4852 RVA: 0x000541D9 File Offset: 0x000523D9
			public TypeData(Type type)
			{
				this.type = type;
			}

			// Token: 0x170004C6 RID: 1222
			// (get) Token: 0x060012F5 RID: 4853 RVA: 0x0005420C File Offset: 0x0005240C
			public string fullTypeName
			{
				get
				{
					bool flag = string.IsNullOrEmpty(this.m_FullTypeName);
					if (flag)
					{
						this.m_FullTypeName = this.type.FullName;
					}
					return this.m_FullTypeName;
				}
			}

			// Token: 0x170004C7 RID: 1223
			// (get) Token: 0x060012F6 RID: 4854 RVA: 0x00054244 File Offset: 0x00052444
			public string typeName
			{
				get
				{
					bool flag = string.IsNullOrEmpty(this.m_TypeName);
					if (flag)
					{
						bool isGenericType = this.type.IsGenericType;
						this.m_TypeName = this.type.Name;
						bool flag2 = isGenericType;
						if (flag2)
						{
							int num = this.m_TypeName.IndexOf('`');
							bool flag3 = num >= 0;
							if (flag3)
							{
								this.m_TypeName = this.m_TypeName.Remove(num);
							}
						}
					}
					return this.m_TypeName;
				}
			}

			// Token: 0x170004C8 RID: 1224
			// (get) Token: 0x060012F7 RID: 4855 RVA: 0x000542C4 File Offset: 0x000524C4
			public string typeNamespace
			{
				get
				{
					bool flag = string.IsNullOrEmpty(this.m_TypeNamespace);
					if (flag)
					{
						this.m_TypeNamespace = this.type.Namespace;
					}
					return this.m_TypeNamespace;
				}
			}

			// Token: 0x0400092C RID: 2348
			private string m_FullTypeName = string.Empty;

			// Token: 0x0400092D RID: 2349
			private string m_TypeName = string.Empty;

			// Token: 0x0400092E RID: 2350
			private string m_TypeNamespace = string.Empty;
		}
	}
}
