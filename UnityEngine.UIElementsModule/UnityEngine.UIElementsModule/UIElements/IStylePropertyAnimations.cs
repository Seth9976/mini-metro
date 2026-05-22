using System;
using System.Collections.Generic;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x020002C8 RID: 712
	internal interface IStylePropertyAnimations
	{
		// Token: 0x06001427 RID: 5159
		bool Start(StylePropertyId id, float from, float to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x06001428 RID: 5160
		bool Start(StylePropertyId id, int from, int to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x06001429 RID: 5161
		bool Start(StylePropertyId id, Length from, Length to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x0600142A RID: 5162
		bool Start(StylePropertyId id, Color from, Color to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x0600142B RID: 5163
		bool StartEnum(StylePropertyId id, int from, int to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x0600142C RID: 5164
		bool Start(StylePropertyId id, Background from, Background to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x0600142D RID: 5165
		bool Start(StylePropertyId id, FontDefinition from, FontDefinition to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x0600142E RID: 5166
		bool Start(StylePropertyId id, Font from, Font to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x0600142F RID: 5167
		bool Start(StylePropertyId id, TextShadow from, TextShadow to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x06001430 RID: 5168
		bool Start(StylePropertyId id, Scale from, Scale to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x06001431 RID: 5169
		bool Start(StylePropertyId id, Translate from, Translate to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x06001432 RID: 5170
		bool Start(StylePropertyId id, Rotate from, Rotate to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x06001433 RID: 5171
		bool Start(StylePropertyId id, TransformOrigin from, TransformOrigin to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x06001434 RID: 5172
		bool Start(StylePropertyId id, BackgroundPosition from, BackgroundPosition to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x06001435 RID: 5173
		bool Start(StylePropertyId id, BackgroundRepeat from, BackgroundRepeat to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x06001436 RID: 5174
		bool Start(StylePropertyId id, BackgroundSize from, BackgroundSize to, int durationMs, int delayMs, Func<float, float> easingCurve);

		// Token: 0x06001437 RID: 5175
		void UpdateAnimation(StylePropertyId id);

		// Token: 0x06001438 RID: 5176
		void GetAllAnimations(List<StylePropertyId> outPropertyIds);

		// Token: 0x06001439 RID: 5177
		void CancelAnimation(StylePropertyId id);

		// Token: 0x0600143A RID: 5178
		void CancelAllAnimations();

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x0600143B RID: 5179
		// (set) Token: 0x0600143C RID: 5180
		int runningAnimationCount { get; set; }

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x0600143D RID: 5181
		// (set) Token: 0x0600143E RID: 5182
		int completedAnimationCount { get; set; }
	}
}
