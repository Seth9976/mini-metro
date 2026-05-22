using System;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200002F RID: 47
	[RequireComponent(typeof(Canvas))]
	[ExecuteAlways]
	[AddComponentMenu("Layout/Canvas Scaler", 101)]
	[DisallowMultipleComponent]
	public class CanvasScaler : UIBehaviour
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000229 RID: 553 RVA: 0x0000C1F4 File Offset: 0x0000A3F4
		// (set) Token: 0x0600022A RID: 554 RVA: 0x0000C1FC File Offset: 0x0000A3FC
		public CanvasScaler.ScaleMode uiScaleMode
		{
			get
			{
				return this.m_UiScaleMode;
			}
			set
			{
				this.m_UiScaleMode = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600022B RID: 555 RVA: 0x0000C205 File Offset: 0x0000A405
		// (set) Token: 0x0600022C RID: 556 RVA: 0x0000C20D File Offset: 0x0000A40D
		public float referencePixelsPerUnit
		{
			get
			{
				return this.m_ReferencePixelsPerUnit;
			}
			set
			{
				this.m_ReferencePixelsPerUnit = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600022D RID: 557 RVA: 0x0000C216 File Offset: 0x0000A416
		// (set) Token: 0x0600022E RID: 558 RVA: 0x0000C21E File Offset: 0x0000A41E
		public float scaleFactor
		{
			get
			{
				return this.m_ScaleFactor;
			}
			set
			{
				this.m_ScaleFactor = Mathf.Max(0.01f, value);
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600022F RID: 559 RVA: 0x0000C231 File Offset: 0x0000A431
		// (set) Token: 0x06000230 RID: 560 RVA: 0x0000C23C File Offset: 0x0000A43C
		public Vector2 referenceResolution
		{
			get
			{
				return this.m_ReferenceResolution;
			}
			set
			{
				this.m_ReferenceResolution = value;
				if (this.m_ReferenceResolution.x > -1E-05f && this.m_ReferenceResolution.x < 1E-05f)
				{
					this.m_ReferenceResolution.x = 1E-05f * Mathf.Sign(this.m_ReferenceResolution.x);
				}
				if (this.m_ReferenceResolution.y > -1E-05f && this.m_ReferenceResolution.y < 1E-05f)
				{
					this.m_ReferenceResolution.y = 1E-05f * Mathf.Sign(this.m_ReferenceResolution.y);
				}
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000231 RID: 561 RVA: 0x0000C2DA File Offset: 0x0000A4DA
		// (set) Token: 0x06000232 RID: 562 RVA: 0x0000C2E2 File Offset: 0x0000A4E2
		public CanvasScaler.ScreenMatchMode screenMatchMode
		{
			get
			{
				return this.m_ScreenMatchMode;
			}
			set
			{
				this.m_ScreenMatchMode = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000233 RID: 563 RVA: 0x0000C2EB File Offset: 0x0000A4EB
		// (set) Token: 0x06000234 RID: 564 RVA: 0x0000C2F3 File Offset: 0x0000A4F3
		public float matchWidthOrHeight
		{
			get
			{
				return this.m_MatchWidthOrHeight;
			}
			set
			{
				this.m_MatchWidthOrHeight = value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000235 RID: 565 RVA: 0x0000C2FC File Offset: 0x0000A4FC
		// (set) Token: 0x06000236 RID: 566 RVA: 0x0000C304 File Offset: 0x0000A504
		public CanvasScaler.Unit physicalUnit
		{
			get
			{
				return this.m_PhysicalUnit;
			}
			set
			{
				this.m_PhysicalUnit = value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000237 RID: 567 RVA: 0x0000C30D File Offset: 0x0000A50D
		// (set) Token: 0x06000238 RID: 568 RVA: 0x0000C315 File Offset: 0x0000A515
		public float fallbackScreenDPI
		{
			get
			{
				return this.m_FallbackScreenDPI;
			}
			set
			{
				this.m_FallbackScreenDPI = value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000239 RID: 569 RVA: 0x0000C31E File Offset: 0x0000A51E
		// (set) Token: 0x0600023A RID: 570 RVA: 0x0000C326 File Offset: 0x0000A526
		public float defaultSpriteDPI
		{
			get
			{
				return this.m_DefaultSpriteDPI;
			}
			set
			{
				this.m_DefaultSpriteDPI = Mathf.Max(1f, value);
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600023B RID: 571 RVA: 0x0000C339 File Offset: 0x0000A539
		// (set) Token: 0x0600023C RID: 572 RVA: 0x0000C341 File Offset: 0x0000A541
		public float dynamicPixelsPerUnit
		{
			get
			{
				return this.m_DynamicPixelsPerUnit;
			}
			set
			{
				this.m_DynamicPixelsPerUnit = value;
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000C34C File Offset: 0x0000A54C
		protected CanvasScaler()
		{
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000C3C8 File Offset: 0x0000A5C8
		protected override void OnEnable()
		{
			base.OnEnable();
			this.m_Canvas = base.GetComponent<Canvas>();
			this.Handle();
			Canvas.preWillRenderCanvases += this.Canvas_preWillRenderCanvases;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000C3F3 File Offset: 0x0000A5F3
		private void Canvas_preWillRenderCanvases()
		{
			this.Handle();
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000C3FB File Offset: 0x0000A5FB
		protected override void OnDisable()
		{
			this.SetScaleFactor(1f);
			this.SetReferencePixelsPerUnit(100f);
			Canvas.preWillRenderCanvases -= this.Canvas_preWillRenderCanvases;
			base.OnDisable();
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000C42C File Offset: 0x0000A62C
		protected virtual void Handle()
		{
			if (this.m_Canvas == null || !this.m_Canvas.isRootCanvas)
			{
				return;
			}
			if (this.m_Canvas.renderMode == RenderMode.WorldSpace)
			{
				this.HandleWorldCanvas();
				return;
			}
			switch (this.m_UiScaleMode)
			{
			case CanvasScaler.ScaleMode.ConstantPixelSize:
				this.HandleConstantPixelSize();
				return;
			case CanvasScaler.ScaleMode.ScaleWithScreenSize:
				this.HandleScaleWithScreenSize();
				return;
			case CanvasScaler.ScaleMode.ConstantPhysicalSize:
				this.HandleConstantPhysicalSize();
				return;
			default:
				return;
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000C498 File Offset: 0x0000A698
		protected virtual void HandleWorldCanvas()
		{
			this.SetScaleFactor(this.m_DynamicPixelsPerUnit);
			this.SetReferencePixelsPerUnit(this.m_ReferencePixelsPerUnit);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000C4B2 File Offset: 0x0000A6B2
		protected virtual void HandleConstantPixelSize()
		{
			this.SetScaleFactor(this.m_ScaleFactor);
			this.SetReferencePixelsPerUnit(this.m_ReferencePixelsPerUnit);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000C4CC File Offset: 0x0000A6CC
		protected virtual void HandleScaleWithScreenSize()
		{
			Vector2 renderingDisplaySize = this.m_Canvas.renderingDisplaySize;
			int targetDisplay = this.m_Canvas.targetDisplay;
			if (targetDisplay > 0 && targetDisplay < Display.displays.Length)
			{
				Display display = Display.displays[targetDisplay];
				renderingDisplaySize = new Vector2((float)display.renderingWidth, (float)display.renderingHeight);
			}
			float num = 0f;
			switch (this.m_ScreenMatchMode)
			{
			case CanvasScaler.ScreenMatchMode.MatchWidthOrHeight:
			{
				float num2 = Mathf.Log(renderingDisplaySize.x / this.m_ReferenceResolution.x, 2f);
				float num3 = Mathf.Log(renderingDisplaySize.y / this.m_ReferenceResolution.y, 2f);
				float num4 = Mathf.Lerp(num2, num3, this.m_MatchWidthOrHeight);
				num = Mathf.Pow(2f, num4);
				break;
			}
			case CanvasScaler.ScreenMatchMode.Expand:
				num = Mathf.Min(renderingDisplaySize.x / this.m_ReferenceResolution.x, renderingDisplaySize.y / this.m_ReferenceResolution.y);
				break;
			case CanvasScaler.ScreenMatchMode.Shrink:
				num = Mathf.Max(renderingDisplaySize.x / this.m_ReferenceResolution.x, renderingDisplaySize.y / this.m_ReferenceResolution.y);
				break;
			}
			this.SetScaleFactor(num);
			this.SetReferencePixelsPerUnit(this.m_ReferencePixelsPerUnit);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000C604 File Offset: 0x0000A804
		protected virtual void HandleConstantPhysicalSize()
		{
			float dpi = Screen.dpi;
			float num = ((dpi == 0f) ? this.m_FallbackScreenDPI : dpi);
			float num2 = 1f;
			switch (this.m_PhysicalUnit)
			{
			case CanvasScaler.Unit.Centimeters:
				num2 = 2.54f;
				break;
			case CanvasScaler.Unit.Millimeters:
				num2 = 25.4f;
				break;
			case CanvasScaler.Unit.Inches:
				num2 = 1f;
				break;
			case CanvasScaler.Unit.Points:
				num2 = 72f;
				break;
			case CanvasScaler.Unit.Picas:
				num2 = 6f;
				break;
			}
			this.SetScaleFactor(num / num2);
			this.SetReferencePixelsPerUnit(this.m_ReferencePixelsPerUnit * num2 / this.m_DefaultSpriteDPI);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000C696 File Offset: 0x0000A896
		protected void SetScaleFactor(float scaleFactor)
		{
			if (scaleFactor == this.m_PrevScaleFactor)
			{
				return;
			}
			this.m_Canvas.scaleFactor = scaleFactor;
			this.m_PrevScaleFactor = scaleFactor;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000C6B5 File Offset: 0x0000A8B5
		protected void SetReferencePixelsPerUnit(float referencePixelsPerUnit)
		{
			if (referencePixelsPerUnit == this.m_PrevReferencePixelsPerUnit)
			{
				return;
			}
			this.m_Canvas.referencePixelsPerUnit = referencePixelsPerUnit;
			this.m_PrevReferencePixelsPerUnit = referencePixelsPerUnit;
		}

		// Token: 0x04000105 RID: 261
		[SerializeField]
		[Tooltip("Determines how UI elements in the Canvas are scaled.")]
		private CanvasScaler.ScaleMode m_UiScaleMode;

		// Token: 0x04000106 RID: 262
		[SerializeField]
		[Tooltip("If a sprite has this 'Pixels Per Unit' setting, then one pixel in the sprite will cover one unit in the UI.")]
		protected float m_ReferencePixelsPerUnit = 100f;

		// Token: 0x04000107 RID: 263
		[SerializeField]
		[Tooltip("Scales all UI elements in the Canvas by this factor.")]
		protected float m_ScaleFactor = 1f;

		// Token: 0x04000108 RID: 264
		[Tooltip("The resolution the UI layout is designed for. If the screen resolution is larger, the UI will be scaled up, and if it's smaller, the UI will be scaled down. This is done in accordance with the Screen Match Mode.")]
		[SerializeField]
		protected Vector2 m_ReferenceResolution = new Vector2(800f, 600f);

		// Token: 0x04000109 RID: 265
		[SerializeField]
		[Tooltip("A mode used to scale the canvas area if the aspect ratio of the current resolution doesn't fit the reference resolution.")]
		protected CanvasScaler.ScreenMatchMode m_ScreenMatchMode;

		// Token: 0x0400010A RID: 266
		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("Determines if the scaling is using the width or height as reference, or a mix in between.")]
		protected float m_MatchWidthOrHeight;

		// Token: 0x0400010B RID: 267
		private const float kLogBase = 2f;

		// Token: 0x0400010C RID: 268
		[SerializeField]
		[Tooltip("The physical unit to specify positions and sizes in.")]
		protected CanvasScaler.Unit m_PhysicalUnit = CanvasScaler.Unit.Points;

		// Token: 0x0400010D RID: 269
		[SerializeField]
		[Tooltip("The DPI to assume if the screen DPI is not known.")]
		protected float m_FallbackScreenDPI = 96f;

		// Token: 0x0400010E RID: 270
		[Tooltip("The pixels per inch to use for sprites that have a 'Pixels Per Unit' setting that matches the 'Reference Pixels Per Unit' setting.")]
		[SerializeField]
		protected float m_DefaultSpriteDPI = 96f;

		// Token: 0x0400010F RID: 271
		[Tooltip("The amount of pixels per unit to use for dynamically created bitmaps in the UI, such as Text.")]
		[SerializeField]
		protected float m_DynamicPixelsPerUnit = 1f;

		// Token: 0x04000110 RID: 272
		private Canvas m_Canvas;

		// Token: 0x04000111 RID: 273
		[NonSerialized]
		private float m_PrevScaleFactor = 1f;

		// Token: 0x04000112 RID: 274
		[NonSerialized]
		private float m_PrevReferencePixelsPerUnit = 100f;

		// Token: 0x04000113 RID: 275
		[SerializeField]
		protected bool m_PresetInfoIsWorld;

		// Token: 0x02000030 RID: 48
		public enum ScaleMode
		{
			// Token: 0x04000115 RID: 277
			ConstantPixelSize,
			// Token: 0x04000116 RID: 278
			ScaleWithScreenSize,
			// Token: 0x04000117 RID: 279
			ConstantPhysicalSize
		}

		// Token: 0x02000031 RID: 49
		public enum ScreenMatchMode
		{
			// Token: 0x04000119 RID: 281
			MatchWidthOrHeight,
			// Token: 0x0400011A RID: 282
			Expand,
			// Token: 0x0400011B RID: 283
			Shrink
		}

		// Token: 0x02000032 RID: 50
		public enum Unit
		{
			// Token: 0x0400011D RID: 285
			Centimeters,
			// Token: 0x0400011E RID: 286
			Millimeters,
			// Token: 0x0400011F RID: 287
			Inches,
			// Token: 0x04000120 RID: 288
			Points,
			// Token: 0x04000121 RID: 289
			Picas
		}
	}
}
