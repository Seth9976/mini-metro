using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	// Token: 0x020003D1 RID: 977
	public class ScrollPanel : Element, FMultiTouchableInterface
	{
		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x0600285B RID: 10331 RVA: 0x000F852D File Offset: 0x000F672D
		// (set) Token: 0x0600285C RID: 10332 RVA: 0x000F8535 File Offset: 0x000F6735
		public Vector2 LogicalPosition { get; set; }

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x0600285D RID: 10333 RVA: 0x000F853E File Offset: 0x000F673E
		// (set) Token: 0x0600285E RID: 10334 RVA: 0x000F8546 File Offset: 0x000F6746
		public Vector2 VisualPosition { get; set; }

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x0600285F RID: 10335 RVA: 0x000F854F File Offset: 0x000F674F
		// (set) Token: 0x06002860 RID: 10336 RVA: 0x000F8557 File Offset: 0x000F6757
		public bool InputBlocked { get; set; }

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06002861 RID: 10337 RVA: 0x000F8560 File Offset: 0x000F6760
		// (set) Token: 0x06002862 RID: 10338 RVA: 0x000F8568 File Offset: 0x000F6768
		public int IgnoreInputOnFrame { get; set; }

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06002863 RID: 10339 RVA: 0x000F8574 File Offset: 0x000F6774
		// (remove) Token: 0x06002864 RID: 10340 RVA: 0x000F85AC File Offset: 0x000F67AC
		public event ScrollPanel.PositionDelegate SignalPosition;

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06002865 RID: 10341 RVA: 0x000F85E4 File Offset: 0x000F67E4
		// (remove) Token: 0x06002866 RID: 10342 RVA: 0x000F861C File Offset: 0x000F681C
		public event ScrollPanel.SnapDelegate SignalDocking;

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06002867 RID: 10343 RVA: 0x000F8654 File Offset: 0x000F6854
		// (remove) Token: 0x06002868 RID: 10344 RVA: 0x000F868C File Offset: 0x000F688C
		public event ScrollPanel.ScrollDelegate SignalScrollStart;

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x06002869 RID: 10345 RVA: 0x000F86C4 File Offset: 0x000F68C4
		// (remove) Token: 0x0600286A RID: 10346 RVA: 0x000F86FC File Offset: 0x000F68FC
		public event ScrollPanel.ScrollEndDelegate SignalScrollEnd;

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x0600286B RID: 10347 RVA: 0x000F8734 File Offset: 0x000F6934
		// (remove) Token: 0x0600286C RID: 10348 RVA: 0x000F876C File Offset: 0x000F696C
		public event ScrollPanel.ScrollDelegate SignalAutoScrollEnd;

		// Token: 0x0600286D RID: 10349 RVA: 0x000F87A4 File Offset: 0x000F69A4
		public ScrollPanel(Vector2 localStart, Vector2 localEnd)
		{
			this.SetLocalCoordinates(localStart, localEnd);
			this.IgnoreInputOnFrame = -1;
			base.EnableMultiTouch();
		}

		// Token: 0x0600286E RID: 10350 RVA: 0x000F87F0 File Offset: 0x000F69F0
		public virtual void Release()
		{
			base.DisableMultiTouch();
		}

		// Token: 0x0600286F RID: 10351 RVA: 0x000F87F8 File Offset: 0x000F69F8
		public void Reset()
		{
			this.targetSnapPoint = -1;
			this.isRubberBanding = false;
			this.LogicalPosition = this.touchStart;
			this.VisualPosition = this.touchStart;
		}

		// Token: 0x06002870 RID: 10352 RVA: 0x000F8820 File Offset: 0x000F6A20
		public void SetLocalCoordinates(Vector2 localStart, Vector2 localEnd)
		{
			this.localStart = localStart;
			this.localEnd = localEnd;
			if (Mathf.Approximately((this.localStart - this.localEnd).sqrMagnitude, 0f))
			{
				this.isConfigured = false;
			}
		}

		// Token: 0x06002871 RID: 10353 RVA: 0x000F8868 File Offset: 0x000F6A68
		public void SetTouchCoordinates(Vector2 touchStart, Vector2 touchEnd)
		{
			this.touchStart = touchStart;
			this.touchEnd = touchEnd;
			if (Mathf.Approximately((touchStart - touchEnd).sqrMagnitude, 0f))
			{
				this.isConfigured = false;
				return;
			}
			this.directionToStart = (touchStart - touchEnd).normalized;
			this.directionToEnd = (touchEnd - touchStart).normalized;
			this.LogicalPosition = touchStart;
			this.VisualPosition = touchStart;
			this.direction = ((this.touchStart.x != this.touchEnd.x) ? ScrollPanel.Direction.HORIZONTAL : ScrollPanel.Direction.VERTICAL);
			this.isConfigured = true;
		}

		// Token: 0x06002872 RID: 10354 RVA: 0x000F8908 File Offset: 0x000F6B08
		public void SetLocalPosition(Vector2 localPosition)
		{
			Vector2 vector = this.LocalToTouch(localPosition);
			this.LogicalPosition = vector;
			this.VisualPosition = vector;
		}

		// Token: 0x06002873 RID: 10355 RVA: 0x000F892C File Offset: 0x000F6B2C
		public bool TouchWithinBounds(Vector2 touchPosition)
		{
			return !(this.touchableArea != Rect.zero) || (touchPosition.x > this.touchableArea.xMin && touchPosition.x < this.touchableArea.xMax && touchPosition.y > this.touchableArea.yMin && touchPosition.y < this.touchableArea.yMax);
		}

		// Token: 0x06002874 RID: 10356 RVA: 0x000F899B File Offset: 0x000F6B9B
		public void SetTouchableArea(Rect bounds)
		{
			this.touchableArea = bounds;
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x000F89A4 File Offset: 0x000F6BA4
		public void SetSnapPoints(List<float> snapPoints)
		{
			this.snapPoints.Clear();
			for (int i = 0; i < snapPoints.Count; i++)
			{
				float num = (float)i / (float)(snapPoints.Count - 1);
				this.snapPoints.Add(this.touchStart * (1f - num) + this.touchEnd * num);
			}
		}

		// Token: 0x06002876 RID: 10358 RVA: 0x000F8A08 File Offset: 0x000F6C08
		public void SetNumSnapPoints(int numSnapPoints)
		{
			List<float> list = new List<float>(numSnapPoints);
			for (int i = 0; i < numSnapPoints; i++)
			{
				list.Add((float)(i / numSnapPoints) - 1f);
			}
			this.SetSnapPoints(list);
		}

		// Token: 0x06002877 RID: 10359 RVA: 0x000F8A3F File Offset: 0x000F6C3F
		public int GetNumSnapPoints()
		{
			return this.snapPoints.Count;
		}

		// Token: 0x06002878 RID: 10360 RVA: 0x000F8A4C File Offset: 0x000F6C4C
		public void AutoScroll(float target, float duration, float delay = 0f)
		{
			this.autoScrollTween = Go.to(this, duration, new GoTweenConfig().floatProp("Position", target, false).setEaseType(GoEaseType.SineInOut).setDelay(delay));
			this.autoScrollTween.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnAutoScrollFinish));
		}

		// Token: 0x06002879 RID: 10361 RVA: 0x000F8A9A File Offset: 0x000F6C9A
		public void CancelAutoScroll()
		{
			if (this.autoScrollTween != null)
			{
				this.autoScrollTween.destroy();
				this.autoScrollTween = null;
			}
		}

		// Token: 0x0600287A RID: 10362 RVA: 0x000F8AB6 File Offset: 0x000F6CB6
		private void OnAutoScrollFinish(AbstractGoTween tween)
		{
			if (this.SignalAutoScrollEnd != null)
			{
				this.SignalAutoScrollEnd();
			}
		}

		// Token: 0x0600287B RID: 10363 RVA: 0x000F8ACC File Offset: 0x000F6CCC
		public void Update(TimeInterval time)
		{
			if (this.isConfigured && !base.IsLocked && !this.isPressed)
			{
				if (this.isRubberBanding)
				{
					this.rubberBandDuration += time.Delta;
					float num = this.rubberBandDuration / this.rubberBandTotalDuration;
					if (num >= 1f)
					{
						num = 1f;
						this.isRubberBanding = false;
					}
					if (this.rubberBandTweenType == ScrollPanel.TWEEN.SINE_PI)
					{
						num = Mathf.Sin((1f - num) * (1f - num) * 3.1415927f);
					}
					else if (this.rubberBandTweenType == ScrollPanel.TWEEN.SINE_HALF_PI)
					{
						num = 1f - Mathf.Sin(num * 3.1415927f * 0.5f);
					}
					this.UpdatePosition(this.rubberBandPeak * num + this.rubberBandTarget * (1f - num));
					return;
				}
				if (this.targetSnapPoint != -1)
				{
					if ((this.LogicalPosition - this.snapPoints[this.targetSnapPoint]).magnitude < 40f)
					{
						float num2;
						if (this.direction == ScrollPanel.Direction.HORIZONTAL)
						{
							num2 = (this.snapPoints[this.targetSnapPoint].x - this.touchStart.x) / (this.touchEnd.x - this.touchStart.x);
						}
						else
						{
							num2 = (this.snapPoints[this.targetSnapPoint].y - this.touchStart.y) / (this.touchEnd.y - this.touchStart.y);
						}
						this.StopScrollTween();
						this.scrollTween = Go.to(this, 0.15f, new GoTweenConfig().floatProp("Position", num2, false).setEaseType(GoEaseType.CubicOut));
						this.scrollTween.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnDockEnd));
						if (this.SignalDocking != null)
						{
							this.SignalDocking(this.targetSnapPoint);
						}
						this.targetSnapPoint = -1;
						return;
					}
				}
				else if (this.HasCrossedStartBoundary(0.1f) || this.HasCrossedEndBoundary(0.1f))
				{
					this.StopScrollTween();
					float num3 = Mathf.Min(Mathf.Abs(this.CalculateReleaseVelocity()) / 40f, 1f);
					this.isRubberBanding = true;
					this.rubberBandTarget = (this.HasCrossedStartBoundary(0.1f) ? this.touchStart : this.touchEnd);
					this.rubberBandPeak = this.rubberBandTarget + (this.HasCrossedStartBoundary(0.1f) ? this.directionToStart : this.directionToEnd) * num3 * 100f;
					this.rubberBandDuration = 0f;
					this.rubberBandTotalDuration = 0.5f;
					this.rubberBandTweenType = ScrollPanel.TWEEN.SINE_PI;
					this.ClearVelocity();
					if (this.snapPoints.Count > 0)
					{
						if (this.HasCrossedStartBoundary(0.1f))
						{
							this.targetSnapPoint = 0;
							return;
						}
						this.targetSnapPoint = this.snapPoints.Count - 1;
					}
				}
			}
		}

		// Token: 0x0600287C RID: 10364 RVA: 0x000F8DC8 File Offset: 0x000F6FC8
		public void HandleMultiTouch(FTouch[] touches)
		{
			if (this.InputBlocked || this.IgnoreInputOnFrame == Time.frameCount)
			{
				if (this.IsPressed)
				{
					this.isPressed = false;
					this.HandleTouchEnd();
				}
				return;
			}
			if (!base.IsLocked && this.isConfigured && touches.Length != 0)
			{
				if (this.isPressed)
				{
					this.targetSnapPoint = -1;
					this.isRubberBanding = false;
					if (touches[0].phase == TouchPhase.Ended)
					{
						this.isPressed = false;
						this.HandleTouchEnd();
						return;
					}
					if (this.SignalPosition != null)
					{
						this.movementSinceTouchBegan = this.touchOrigin - touches[0].position;
						if (this.direction == ScrollPanel.Direction.HORIZONTAL)
						{
							this.movementSinceTouchBegan.y = 0f;
						}
						else
						{
							this.movementSinceTouchBegan.x = 0f;
						}
						if (this.movementSinceTouchBegan.sqrMagnitude > 0.25f)
						{
							Vector2 vector = this.touchPosition + this.movementSinceTouchBegan;
							float num;
							if (this.direction == ScrollPanel.Direction.HORIZONTAL)
							{
								num = vector.x - this.LogicalPosition.x;
							}
							else
							{
								num = vector.y - this.LogicalPosition.y;
							}
							this.velocities.Add(num);
							while (this.velocities.Count > 5)
							{
								this.velocities.RemoveAt(0);
							}
							if (!this.scrollStarted)
							{
								this.scrollStarted = true;
								if (this.SignalScrollStart != null)
								{
									this.SignalScrollStart();
								}
							}
							this.UpdatePosition(vector);
							return;
						}
					}
				}
				else if (touches[0].phase == TouchPhase.Began && this.TouchWithinBounds(touches[0].position))
				{
					this.touchOrigin = touches[0].position;
					this.touchPosition = this.LogicalPosition;
					this.ClearVelocity();
					this.StopScrollTween();
					this.isPressed = true;
					this.CancelAutoScroll();
				}
			}
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x0600287D RID: 10365 RVA: 0x000F8F93 File Offset: 0x000F7193
		public bool IsPressed
		{
			get
			{
				return this.isPressed;
			}
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x0600287E RID: 10366 RVA: 0x000F8F9B File Offset: 0x000F719B
		public bool IsStopped
		{
			get
			{
				return this.CalculateReleaseVelocity() == 0f && !this.isRubberBanding;
			}
		}

		// Token: 0x0600287F RID: 10367 RVA: 0x000F8FB5 File Offset: 0x000F71B5
		public void CancelPress()
		{
			if (this.isPressed)
			{
				this.isPressed = false;
				this.HandleTouchEnd();
			}
		}

		// Token: 0x06002880 RID: 10368 RVA: 0x000F8FCC File Offset: 0x000F71CC
		protected override void HandleLockChanged()
		{
			if (base.IsLocked)
			{
				this.isPressed = false;
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06002881 RID: 10369 RVA: 0x000F8FE0 File Offset: 0x000F71E0
		// (set) Token: 0x06002882 RID: 10370 RVA: 0x000F9054 File Offset: 0x000F7254
		public float Position
		{
			get
			{
				if (this.direction == ScrollPanel.Direction.HORIZONTAL)
				{
					return (this.LogicalPosition.x - this.touchStart.x) / (this.touchEnd.x - this.touchStart.x);
				}
				return (this.LogicalPosition.y - this.touchStart.y) / (this.touchEnd.y - this.touchStart.y);
			}
			set
			{
				this.UpdatePosition(this.touchStart + (this.touchEnd - this.touchStart) * value);
			}
		}

		// Token: 0x06002883 RID: 10371 RVA: 0x000F9080 File Offset: 0x000F7280
		public void ScrollToSnapPoint(int snapPoint, float duration = 0.6f, bool organic = false)
		{
			if (snapPoint >= this.snapPoints.Count)
			{
				return;
			}
			this.organic = organic;
			this.targetSnapPoint = snapPoint;
			float num;
			if (this.direction == ScrollPanel.Direction.HORIZONTAL)
			{
				num = (this.snapPoints[snapPoint].x - this.touchStart.x) / (this.touchEnd.x - this.touchStart.x);
			}
			else
			{
				num = (this.snapPoints[snapPoint].y - this.touchStart.y) / (this.touchEnd.y - this.touchStart.y);
			}
			this.StopScrollTween();
			if (duration == 0f)
			{
				this.Position = num;
				return;
			}
			this.scrollTween = Go.to(this, duration, new GoTweenConfig().floatProp("Position", num, false).setEaseType(GoEaseType.SineOut));
			this.scrollTween.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnFlickEnd));
			if (this.SignalScrollStart != null)
			{
				this.SignalScrollStart();
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06002884 RID: 10372 RVA: 0x000F9184 File Offset: 0x000F7384
		public int TargetSnapPoint
		{
			get
			{
				return this.targetSnapPoint;
			}
		}

		// Token: 0x06002885 RID: 10373 RVA: 0x000F918C File Offset: 0x000F738C
		public void ClearVelocity()
		{
			this.velocities.Clear();
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x000F9199 File Offset: 0x000F7399
		private bool HasCrossedStartBoundary(float margin = 0f)
		{
			if (this.direction == ScrollPanel.Direction.HORIZONTAL)
			{
				return this.LogicalPosition.x < this.touchStart.x - margin;
			}
			return this.LogicalPosition.y > this.touchStart.y + margin;
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x000F91D8 File Offset: 0x000F73D8
		private bool HasCrossedEndBoundary(float margin = 0f)
		{
			if (this.direction == ScrollPanel.Direction.HORIZONTAL)
			{
				return this.LogicalPosition.x > this.touchEnd.x + margin;
			}
			return this.LogicalPosition.y < this.touchEnd.y - margin;
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x000F9218 File Offset: 0x000F7418
		private void UpdatePosition(Vector2 logicalPosition)
		{
			this.LogicalPosition = logicalPosition;
			if (this.HasCrossedStartBoundary(0f))
			{
				float magnitude = (this.touchStart - this.LogicalPosition).magnitude;
				float num = Mathf.Min(2f, Mathf.Min(500f, magnitude) / 250f);
				num = Mathf.Sin(num * 0.25f * 3.1415927f);
				this.VisualPosition = this.touchStart + this.directionToStart * num * 250f;
			}
			else if (this.HasCrossedEndBoundary(0f))
			{
				float magnitude2 = (this.touchEnd - this.LogicalPosition).magnitude;
				float num2 = Mathf.Min(2f, Mathf.Min(500f, magnitude2) / 250f);
				num2 = Mathf.Sin(num2 * 0.25f * 3.1415927f);
				this.VisualPosition = this.touchEnd + this.directionToEnd * num2 * 250f;
			}
			else
			{
				this.VisualPosition = this.LogicalPosition;
			}
			Vector2 vector = this.TouchToLocal(this.VisualPosition);
			bool flag = this.movementSinceTouchBegan.sqrMagnitude > 225f;
			this.SignalPosition(vector, this.LocalScrollPercentage(vector), flag);
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x000F9378 File Offset: 0x000F7578
		private float LocalScrollPercentage(Vector2 position)
		{
			if (this.direction == ScrollPanel.Direction.HORIZONTAL)
			{
				return (this.localStart.x - position.x) / (this.localStart.x - this.localEnd.x);
			}
			return (this.localStart.y - position.y) / (this.localStart.y - this.localEnd.y);
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x000F93E4 File Offset: 0x000F75E4
		private Vector2 LocalToTouch(Vector2 localPosition)
		{
			float num = this.LocalScrollPercentage(localPosition);
			return this.touchStart * (1f - num) + this.touchEnd * num;
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x000F941C File Offset: 0x000F761C
		private Vector2 TouchToLocal(Vector2 touchPosition)
		{
			float num;
			if (this.direction == ScrollPanel.Direction.HORIZONTAL)
			{
				num = (this.touchStart.x - touchPosition.x) / (this.touchStart.x - this.touchEnd.x);
			}
			else
			{
				num = (this.touchStart.y - touchPosition.y) / (this.touchStart.y - this.touchEnd.y);
			}
			return this.localStart * (1f - num) + this.localEnd * num;
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x000F94AC File Offset: 0x000F76AC
		private void HandleTouchEnd()
		{
			if (this.IgnoreInputOnFrame == Time.frameCount)
			{
				return;
			}
			if (this.HasCrossedStartBoundary(0.1f) || this.HasCrossedEndBoundary(0.1f))
			{
				this.isRubberBanding = true;
				this.rubberBandPeak = this.LogicalPosition;
				this.rubberBandTarget = (this.HasCrossedStartBoundary(0.1f) ? this.touchStart : this.touchEnd);
				this.rubberBandDuration = 0f;
				this.rubberBandTotalDuration = 0.15f;
				this.rubberBandTweenType = ScrollPanel.TWEEN.SINE_HALF_PI;
				this.ClearVelocity();
				if (this.snapPoints.Count > 0)
				{
					this.targetSnapPoint = (this.HasCrossedStartBoundary(0.1f) ? 0 : (this.snapPoints.Count - 1));
					return;
				}
			}
			else
			{
				float num = this.CalculateReleaseVelocity();
				if (num != 0f)
				{
					float num2 = (0f - num * num) / -16f;
					float num3;
					if (num > 0f)
					{
						if (this.direction == ScrollPanel.Direction.HORIZONTAL)
						{
							num3 = this.LogicalPosition.x + this.directionToEnd.x * num2;
						}
						else
						{
							num3 = this.LogicalPosition.y - this.directionToEnd.y * num2;
						}
					}
					else if (this.direction == ScrollPanel.Direction.HORIZONTAL)
					{
						num3 = this.LogicalPosition.x + this.directionToStart.x * num2;
					}
					else
					{
						num3 = this.LogicalPosition.y - this.directionToStart.y * num2;
					}
					bool flag;
					bool flag2;
					if (this.direction == ScrollPanel.Direction.HORIZONTAL)
					{
						flag = num3 < this.touchStart.x;
						flag2 = num3 > this.touchEnd.x;
					}
					else
					{
						flag = num3 > this.touchStart.y;
						flag2 = num3 < this.touchEnd.y;
					}
					float num4;
					if (flag2 || flag || this.snapPoints.Count == 0)
					{
						if (this.direction == ScrollPanel.Direction.HORIZONTAL)
						{
							num4 = (num3 - this.touchStart.x) / (this.touchEnd.x - this.touchStart.x);
						}
						else
						{
							num4 = (num3 - this.touchStart.y) / (this.touchEnd.y - this.touchStart.y);
						}
						this.targetSnapPoint = -1;
					}
					else
					{
						int num5 = -1;
						int num6 = -1;
						float num7 = float.MaxValue;
						float num8 = float.MaxValue;
						for (int i = 0; i < this.snapPoints.Count; i++)
						{
							float num9;
							float num10;
							if (this.direction == ScrollPanel.Direction.HORIZONTAL)
							{
								num9 = Mathf.Abs(this.snapPoints[i].x - num3);
								num10 = Mathf.Abs(this.snapPoints[i].x - this.LogicalPosition.x);
							}
							else
							{
								num9 = Mathf.Abs(this.snapPoints[i].y - num3);
								num10 = Mathf.Abs(this.snapPoints[i].y - this.LogicalPosition.y);
							}
							if (num5 == -1 || num9 < num7)
							{
								num5 = i;
								num7 = num9;
							}
							if (num6 == -1 || num10 < num8)
							{
								num6 = i;
								num8 = num10;
							}
						}
						if (num5 == num6)
						{
							if (this.direction == ScrollPanel.Direction.HORIZONTAL)
							{
								if (num > 0f)
								{
									if (this.snapPoints[num6].x <= this.LogicalPosition.x)
									{
										num5 = Mathf.Min(num5 + 1, this.snapPoints.Count - 1);
									}
								}
								else if (num < 0f && this.snapPoints[num6].x >= this.LogicalPosition.x)
								{
									num5 = Mathf.Max(num5 - 1, 0);
								}
							}
							else if (num > 0f)
							{
								if (this.snapPoints[num6].y <= this.LogicalPosition.y)
								{
									num5 = Mathf.Max(num5 - 1, 0);
								}
							}
							else if (num < 0f && this.snapPoints[num6].y >= this.LogicalPosition.y)
							{
								num5 = Mathf.Min(num5 + 1, this.snapPoints.Count - 1);
							}
							if (num5 != num6)
							{
								num2 = (this.snapPoints[num5] - this.snapPoints[num6]).magnitude;
								num = Mathf.Sqrt(2f * Mathf.Abs(-8f) * num2);
							}
						}
						if (this.direction == ScrollPanel.Direction.HORIZONTAL)
						{
							num4 = (this.snapPoints[num5].x - this.touchStart.x) / (this.touchEnd.x - this.touchStart.x);
						}
						else
						{
							num4 = (this.snapPoints[num5].y - this.touchStart.y) / (this.touchEnd.y - this.touchStart.y);
						}
						this.targetSnapPoint = num5;
					}
					float num11 = Mathf.Max(Mathf.Abs(num / -8f) / 10f, 0.25f);
					this.StopScrollTween();
					this.scrollTween = Go.to(this, num11, new GoTweenConfig().floatProp("Position", num4, false).setEaseType(GoEaseType.ExpoOut));
					this.scrollTween.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnFlickEnd));
					return;
				}
				if (this.targetSnapPoint == -1 && this.snapPoints.Count > 0)
				{
					int num12 = -1;
					float num13 = float.MaxValue;
					for (int j = 0; j < this.snapPoints.Count; j++)
					{
						float num14 = ((this.direction == ScrollPanel.Direction.HORIZONTAL) ? Mathf.Abs(this.snapPoints[j].x - this.LogicalPosition.x) : Mathf.Abs(this.snapPoints[j].y - this.LogicalPosition.y));
						if (num12 == -1 || num14 < num13)
						{
							num12 = j;
							num13 = num14;
						}
					}
					float num15 = Mathf.Abs((this.direction == ScrollPanel.Direction.HORIZONTAL) ? (this.snapPoints[0].x - this.snapPoints[1].x) : (this.snapPoints[0].y - this.snapPoints[1].y)) * 0.5f;
					this.ScrollToSnapPoint(num12, (num13 * 0.6f + num15 * 0.4f) / num15 * 0.6f, true);
				}
			}
		}

		// Token: 0x0600288D RID: 10381 RVA: 0x000F9B17 File Offset: 0x000F7D17
		private void OnFlickEnd(AbstractGoTween tween)
		{
			this.ClearVelocity();
		}

		// Token: 0x0600288E RID: 10382 RVA: 0x000F9B1F File Offset: 0x000F7D1F
		private void OnDockEnd(AbstractGoTween tween)
		{
			this.ClearVelocity();
			this.scrollStarted = false;
			if (this.SignalScrollEnd != null)
			{
				this.SignalScrollEnd(this.organic);
			}
			this.organic = true;
		}

		// Token: 0x0600288F RID: 10383 RVA: 0x000F9B50 File Offset: 0x000F7D50
		private float CalculateReleaseVelocity()
		{
			if (this.velocities.Count == 0)
			{
				return 0f;
			}
			if (this.velocities.Count > 1 && Mathf.Abs(this.velocities[this.velocities.Count - 1]) < 0.001f)
			{
				return this.velocities[this.velocities.Count - 2];
			}
			return this.velocities[this.velocities.Count - 1];
		}

		// Token: 0x06002890 RID: 10384 RVA: 0x000F9BD3 File Offset: 0x000F7DD3
		private void StopScrollTween()
		{
			if (this.scrollTween != null)
			{
				this.scrollTween.destroy();
				this.scrollTween = null;
			}
		}

		// Token: 0x04001BC6 RID: 7110
		private bool organic = true;

		// Token: 0x04001BC7 RID: 7111
		private ScrollPanel.Direction direction;

		// Token: 0x04001BC8 RID: 7112
		private Vector2 localStart;

		// Token: 0x04001BC9 RID: 7113
		private Vector2 localEnd;

		// Token: 0x04001BCA RID: 7114
		private Vector2 touchStart;

		// Token: 0x04001BCB RID: 7115
		private Vector2 touchEnd;

		// Token: 0x04001BCC RID: 7116
		private Rect touchableArea;

		// Token: 0x04001BCF RID: 7119
		private Vector2 directionToStart;

		// Token: 0x04001BD0 RID: 7120
		private Vector2 directionToEnd;

		// Token: 0x04001BD2 RID: 7122
		private bool isPressed;

		// Token: 0x04001BD3 RID: 7123
		private Vector2 touchOrigin;

		// Token: 0x04001BD4 RID: 7124
		private Vector2 touchPosition;

		// Token: 0x04001BD5 RID: 7125
		private List<float> velocities = new List<float>();

		// Token: 0x04001BD6 RID: 7126
		private const int MAX_NUM_VELOCITIES = 5;

		// Token: 0x04001BD7 RID: 7127
		private Vector2 movementSinceTouchBegan;

		// Token: 0x04001BD8 RID: 7128
		private const float Threshold = 15f;

		// Token: 0x04001BD9 RID: 7129
		private bool isConfigured;

		// Token: 0x04001BDA RID: 7130
		private bool isRubberBanding;

		// Token: 0x04001BDB RID: 7131
		private Vector2 rubberBandPeak;

		// Token: 0x04001BDC RID: 7132
		private Vector2 rubberBandTarget;

		// Token: 0x04001BDD RID: 7133
		private float rubberBandDuration;

		// Token: 0x04001BDE RID: 7134
		private float rubberBandTotalDuration;

		// Token: 0x04001BDF RID: 7135
		private ScrollPanel.TWEEN rubberBandTweenType;

		// Token: 0x04001BE0 RID: 7136
		private AbstractGoTween scrollTween;

		// Token: 0x04001BE1 RID: 7137
		private int targetSnapPoint = -1;

		// Token: 0x04001BE2 RID: 7138
		private AbstractGoTween autoScrollTween;

		// Token: 0x04001BE4 RID: 7140
		private const float acceleration = -8f;

		// Token: 0x04001BE5 RID: 7141
		private const float dockingDistance = 40f;

		// Token: 0x04001BE6 RID: 7142
		private const float dockingDuration = 0.15f;

		// Token: 0x04001BE7 RID: 7143
		private List<Vector2> snapPoints = new List<Vector2>();

		// Token: 0x04001BED RID: 7149
		private bool scrollStarted;

		// Token: 0x04001BEE RID: 7150
		private const float SnapDuration = 0.6f;

		// Token: 0x020003D2 RID: 978
		private enum Direction
		{
			// Token: 0x04001BF0 RID: 7152
			HORIZONTAL,
			// Token: 0x04001BF1 RID: 7153
			VERTICAL
		}

		// Token: 0x020003D3 RID: 979
		private enum TWEEN
		{
			// Token: 0x04001BF3 RID: 7155
			SINE_PI,
			// Token: 0x04001BF4 RID: 7156
			SINE_HALF_PI
		}

		// Token: 0x020003D4 RID: 980
		// (Invoke) Token: 0x06002892 RID: 10386
		public delegate void PositionDelegate(Vector2 position, float percentage, bool overThreshold);

		// Token: 0x020003D5 RID: 981
		// (Invoke) Token: 0x06002896 RID: 10390
		public delegate void SnapDelegate(int snapPoint);

		// Token: 0x020003D6 RID: 982
		// (Invoke) Token: 0x0600289A RID: 10394
		public delegate void ScrollDelegate();

		// Token: 0x020003D7 RID: 983
		// (Invoke) Token: 0x0600289E RID: 10398
		public delegate void ScrollEndDelegate(bool organic);
	}
}
