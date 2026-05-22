using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003D8 RID: 984
	public class Scrubber : Element, FSingleTouchableInterface, FCapturedTouchableInterface
	{
		// Token: 0x14000037 RID: 55
		// (add) Token: 0x060028A1 RID: 10401 RVA: 0x000F9BF0 File Offset: 0x000F7DF0
		// (remove) Token: 0x060028A2 RID: 10402 RVA: 0x000F9C28 File Offset: 0x000F7E28
		public event Scrubber.ScrubPositionEventDelegate SignalPosition;

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x060028A3 RID: 10403 RVA: 0x000F9C60 File Offset: 0x000F7E60
		// (remove) Token: 0x060028A4 RID: 10404 RVA: 0x000F9C98 File Offset: 0x000F7E98
		public event Scrubber.ScrubEventDelegate SignalStop;

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x060028A5 RID: 10405 RVA: 0x000F9CD0 File Offset: 0x000F7ED0
		// (remove) Token: 0x060028A6 RID: 10406 RVA: 0x000F9D08 File Offset: 0x000F7F08
		public event Scrubber.ScrubEventDelegate SignalPause;

		// Token: 0x060028A7 RID: 10407 RVA: 0x000F9D40 File Offset: 0x000F7F40
		public Scrubber(Theme theme, float width)
		{
			this.width = width;
			FGeo fgeo = this.BuildTimelineGeo(this.width * -0.5f, this.width * 0.5f, 8.5f / Main.AspectRatioDelta, true);
			this.timelineSprite = new FGeoSprite(fgeo, Main.Instance.Scene.MenuGeoPartitionId, 1, null, -1, null);
			this.timelineSprite.color = Constants.SCRUBBER_TRACK_GREY;
			this.AddChild(this.timelineSprite);
			this.cursor = new ScrubberHandle(theme, new ButtonContext(), 1);
			this.AddChild(this.cursor);
			this.cursor.SignalPress += this.OnCursorPress;
			this.cursor.SignalMove += this.OnCursorMove;
			this.cursorPosition = 0f;
			this.UpdateCursorPosition();
		}

		// Token: 0x060028A8 RID: 10408 RVA: 0x000F9E22 File Offset: 0x000F8022
		public void SetCursorEnabled(bool enabled)
		{
			this.cursor.IsActive = enabled;
			this.cursor.isVisible = enabled;
		}

		// Token: 0x060028A9 RID: 10409 RVA: 0x000F9E3C File Offset: 0x000F803C
		public void Play(float duration)
		{
			if (this.CursorPosition == 1f)
			{
				this.CursorPosition = 0f;
			}
			if (this.playTween != null)
			{
				this.playTween.destroy();
			}
			duration *= 1f - this.CursorPosition;
			this.playTween = Go.to(this, duration, new GoTweenConfig().floatProp("CursorPosition", 1f, false).setEaseType(GoEaseType.Linear));
			this.playTween.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnPlayFinish));
		}

		// Token: 0x060028AA RID: 10410 RVA: 0x000F9EC3 File Offset: 0x000F80C3
		private void OnPlayFinish(AbstractGoTween tween)
		{
			this.playTween = null;
			if (this.SignalStop != null)
			{
				this.SignalStop(this);
			}
		}

		// Token: 0x060028AB RID: 10411 RVA: 0x000F9EE0 File Offset: 0x000F80E0
		public void Pause()
		{
			if (this.playTween != null)
			{
				this.playTween.destroy();
				this.playTween = null;
			}
			if (this.SignalPause != null)
			{
				this.SignalPause(this);
			}
		}

		// Token: 0x060028AC RID: 10412 RVA: 0x000F9F10 File Offset: 0x000F8110
		public override void HandleThemeChanged(Theme theme)
		{
			this.cursor.HandleThemeChanged(theme);
			this.timelineSprite.color = Constants.SCRUBBER_TRACK_GREY.GetColor(theme);
			if (this.timelinePlayedSprite != null)
			{
				this.timelinePlayedSprite.color = Constants.BLACK.GetColor(theme);
			}
		}

		// Token: 0x060028AD RID: 10413 RVA: 0x000F9F5D File Offset: 0x000F815D
		private void OnCursorPress(Button button, FTouch touch)
		{
			this.cursorPressOffset = this.cursor.LocalToGlobal(Vector2.zero) - touch.position;
			this.Pause();
		}

		// Token: 0x060028AE RID: 10414 RVA: 0x000F9F88 File Offset: 0x000F8188
		private void OnCursorMove(Button button, FTouch touch)
		{
			float num = touch.position.x + this.cursorPressOffset.x;
			float x = base.LocalToGlobal(new Vector2(-this.width * 0.5f, 0f)).x;
			float x2 = base.LocalToGlobal(new Vector2(this.width * 0.5f, 0f)).x;
			float num2 = Math.Min(1f, Math.Max(0f, (num - x) / (x2 - x)));
			this.CursorPosition = num2;
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x060028AF RID: 10415 RVA: 0x000FA015 File Offset: 0x000F8215
		// (set) Token: 0x060028B0 RID: 10416 RVA: 0x000FA01D File Offset: 0x000F821D
		public float CursorPosition
		{
			get
			{
				return this.cursorPosition;
			}
			set
			{
				if (this.cursorPosition != value)
				{
					this.cursorPosition = value;
					this.UpdateCursorPosition();
					if (this.SignalPosition != null)
					{
						this.SignalPosition(this, this.cursorPosition);
					}
				}
			}
		}

		// Token: 0x060028B1 RID: 10417 RVA: 0x000FA050 File Offset: 0x000F8250
		private void UpdateCursorPosition()
		{
			float num = this.width * 0.5f * this.CursorPosition;
			this.cursor.x = this.width * -0.5f + this.CursorPosition * this.width;
			float num2 = this.width * -0.5f;
			float num3 = num2 + num * 2f;
			if (this.timelinePlayedSprite != null)
			{
				this.timelinePlayedSprite.RemoveFromContainer();
			}
			this.timelinePlayedGeo = this.BuildTimelineGeo(num2, num3, 8.5f / Main.AspectRatioDelta, false);
			this.timelinePlayedSprite = new FGeoSprite(this.timelinePlayedGeo, Main.Instance.Scene.MenuGeoPartitionId, 1, null, -1, null);
			this.timelinePlayedSprite.color = Constants.BLACK;
			this.AddChild(this.timelinePlayedSprite);
		}

		// Token: 0x060028B2 RID: 10418 RVA: 0x00003D18 File Offset: 0x00001F18
		public bool HandleSingleTouchBegan(FTouch touch)
		{
			return false;
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x00004B87 File Offset: 0x00002D87
		public void HandleSingleTouchMoved(FTouch touch)
		{
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x00004B87 File Offset: 0x00002D87
		public void HandleSingleTouchEnded(FTouch touch)
		{
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x00004B87 File Offset: 0x00002D87
		public void HandleSingleTouchCanceled(FTouch touch)
		{
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x000FA120 File Offset: 0x000F8320
		private FGeo BuildTimelineGeo(float minX, float maxX, float height, bool isStatic)
		{
			FPath fpath = new FPath(true);
			fpath.AddArc(new Vector2(minX + height * 0.5f, 0f), height * 0.5f, -1.5707964f, -3.1415927f, false, 1f);
			if (isStatic)
			{
				fpath.AddArc(new Vector2(maxX - height * 0.5f, 0f), height * 0.5f, 1.5707964f, -3.1415927f, false, 1f);
			}
			else
			{
				fpath.AddPoint(new Vector2(maxX, height * 0.5f));
				fpath.AddPoint(new Vector2(maxX, height * -0.5f));
			}
			return fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
		}

		// Token: 0x04001BF5 RID: 7157
		private const float TimelineHeight = 8.5f;

		// Token: 0x04001BF6 RID: 7158
		private FGeoSprite timelineSprite;

		// Token: 0x04001BF7 RID: 7159
		private FGeo timelinePlayedGeo;

		// Token: 0x04001BF8 RID: 7160
		private FGeoSprite timelinePlayedSprite;

		// Token: 0x04001BF9 RID: 7161
		private CircleButton cursor;

		// Token: 0x04001BFA RID: 7162
		private float width;

		// Token: 0x04001BFB RID: 7163
		private float cursorPosition;

		// Token: 0x04001BFC RID: 7164
		private Vector2 cursorPressOffset;

		// Token: 0x04001BFD RID: 7165
		private AbstractGoTween playTween;

		// Token: 0x020003D9 RID: 985
		// (Invoke) Token: 0x060028B8 RID: 10424
		public delegate void ScrubPositionEventDelegate(Scrubber scrubber, float position);

		// Token: 0x020003DA RID: 986
		// (Invoke) Token: 0x060028BC RID: 10428
		public delegate void ScrubEventDelegate(Scrubber scrubber);
	}
}
