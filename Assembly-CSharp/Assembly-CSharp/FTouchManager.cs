using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x0200002F RID: 47
public class FTouchManager
{
	// Token: 0x06000127 RID: 295 RVA: 0x00008010 File Offset: 0x00006210
	public FTouchManager()
	{
		Input.multiTouchEnabled = true;
		this._touchSlots = new FTouchSlot[12];
		for (int i = 0; i < 12; i++)
		{
			this._touchSlots[i] = new FTouchSlot(i);
		}
	}

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x06000128 RID: 296 RVA: 0x00008092 File Offset: 0x00006292
	public bool IsForceTouchSupported
	{
		get
		{
			return Input.touchPressureSupported;
		}
	}

	// Token: 0x06000129 RID: 297 RVA: 0x0000809C File Offset: 0x0000629C
	public Vector2 MouseToFutile(Vector2 mousePosition, bool offset = true)
	{
		float num = 1f / Futile.displayScale;
		float num2 = -Futile.screen.originX * Futile.screen.pixelWidth;
		float num3 = -Futile.screen.originY * Futile.screen.pixelHeight;
		if (!offset)
		{
			num2 = 0f;
			num3 = 0f;
		}
		return new Vector2((mousePosition.x + num2) * num, (mousePosition.y + num3) * num);
	}

	// Token: 0x0600012A RID: 298 RVA: 0x0000810B File Offset: 0x0000630B
	public Vector2 PenToFutile(Vector2 mousePosition, bool offset = true)
	{
		return this.MouseToFutile(new Vector2(mousePosition.x, Futile.screen.pixelHeight - mousePosition.y), offset);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00008130 File Offset: 0x00006330
	public void Update()
	{
		if (!FTouchManager.isEnabled)
		{
			return;
		}
		if (this._needsPrioritySort)
		{
			this.UpdatePrioritySorting();
		}
		this._tempMultiTouchables.Clear();
		for (int i = 0; i < this._multiTouchables.Count; i++)
		{
			this._tempMultiTouchables.Add(this._multiTouchables[i]);
		}
		this._tempCapturedTouchables.Clear();
		for (int j = 0; j < this._capturedTouchables.Count; j++)
		{
			this._tempCapturedTouchables.Add(this._capturedTouchables[j]);
		}
		bool flag = false;
		FTouch ftouch = new FTouch();
		FTouch ftouch2 = null;
		bool flag2 = false;
		int num = 0;
		if (Input.penEventCount > 0)
		{
			PenData penEvent = Input.GetPenEvent(Input.penEventCount - 1);
			if (FTouchManager._penPressure > 0f || penEvent.pressure > 0f)
			{
				ftouch.position = this.PenToFutile(penEvent.position, true);
				FTouchManager._lastPenPosition = ftouch.position;
				ftouch.fingerId = 0;
				num++;
				ftouch.tapCount = 1;
				ftouch.deltaTime = Time.deltaTime;
				ftouch.source = FTouchSource.Pen;
				if (FTouchManager._penPressure <= 0f)
				{
					ftouch.phase = TouchPhase.Began;
				}
				else if (penEvent.pressure <= 0f)
				{
					ftouch.phase = TouchPhase.Ended;
				}
				else
				{
					ftouch.phase = TouchPhase.Moved;
				}
				FTouchManager._penPressure = penEvent.pressure;
				flag2 = true;
			}
		}
		else if (FTouchManager._penPressure > 0f)
		{
			Vector2 vector = this.MouseToFutile(Input.mousePosition, true);
			ftouch.position = vector;
			ftouch.fingerId = 0;
			num++;
			ftouch.tapCount = 1;
			ftouch.deltaTime = Time.deltaTime;
			ftouch.source = FTouchSource.Pen;
			ftouch.phase = ((vector != FTouchManager._lastPenPosition) ? TouchPhase.Moved : TouchPhase.Stationary);
			flag2 = true;
			FTouchManager._lastPenPosition = vector;
		}
		if (FTouchManager.shouldMouseEmulateTouch && !flag2 && Input.touchCount == 0)
		{
			ftouch.position = this.MouseToFutile(Input.mousePosition, true);
			ftouch.fingerId = num;
			ftouch.tapCount = 1;
			ftouch.deltaTime = Time.deltaTime;
			ftouch.source = FTouchSource.Mouse;
			if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonUp(0))
			{
				if (Input.GetMouseButtonDown(0))
				{
					ftouch.deltaPosition = new Vector2(0f, 0f);
					this._previousMousePosition = ftouch.position;
					ftouch.phase = TouchPhase.Began;
					flag = true;
				}
				if (Input.GetMouseButtonUp(0))
				{
					FTouch ftouch3 = ftouch;
					if (Input.GetMouseButtonDown(0))
					{
						ftouch2 = new FTouch();
						ftouch2.position = ftouch.position;
						ftouch2.fingerId = ftouch.fingerId;
						ftouch2.tapCount = ftouch.tapCount;
						ftouch2.deltaTime = ftouch.deltaTime;
						ftouch3 = ftouch2;
					}
					ftouch3.deltaPosition = new Vector2(ftouch.position.x - this._previousMousePosition.x, ftouch.position.y - this._previousMousePosition.y);
					this._previousMousePosition = ftouch.position;
					ftouch3.phase = TouchPhase.Ended;
					flag = true;
				}
			}
			else if (Input.GetMouseButton(0))
			{
				ftouch.deltaPosition = new Vector2(ftouch.position.x - this._previousMousePosition.x, ftouch.position.y - this._previousMousePosition.y);
				this._previousMousePosition = ftouch.position;
				ftouch.phase = TouchPhase.Moved;
				flag = true;
			}
		}
		if (flag)
		{
			num++;
		}
		int num2 = 0;
		if (!flag2)
		{
			num2 = Input.touchCount;
		}
		num2 += num;
		FTouch[] array = new FTouch[num2];
		if (flag || flag2)
		{
			array[0] = ftouch;
		}
		if (!flag2)
		{
			for (int k = 0; k < Input.touchCount; k++)
			{
				Touch touch = Input.GetTouch(k);
				FTouch ftouch4 = new FTouch();
				ftouch4.source = FTouchSource.Touch;
				ftouch4.deltaTime = touch.deltaTime;
				ftouch4.fingerId = touch.fingerId + num;
				ftouch4.phase = touch.phase;
				ftouch4.position = this.MouseToFutile(touch.position, true);
				ftouch4.tapCount = touch.tapCount;
				ftouch4.force = touch.pressure;
				ftouch4.maximumPossibleForce = touch.maximumPossiblePressure;
				array[k + num] = ftouch4;
			}
		}
		int count = this._tempCapturedTouchables.Count;
		for (int l = 0; l < num2; l++)
		{
			array[l].slot = null;
		}
		for (int m = 0; m < 12; m++)
		{
			FTouchSlot ftouchSlot = this._touchSlots[m];
			if (ftouchSlot.doesHaveTouch)
			{
				bool flag3 = false;
				for (int n = 0; n < num2; n++)
				{
					FTouch ftouch5 = array[n];
					if (ftouchSlot.touch.fingerId == ftouch5.fingerId)
					{
						flag3 = true;
						ftouchSlot.touch = ftouch5;
						ftouch5.slot = ftouchSlot;
						break;
					}
				}
				if (!flag3)
				{
					ftouchSlot.doesHaveTouch = false;
					ftouchSlot.touchable = null;
				}
			}
		}
		for (int num3 = 0; num3 < 12; num3++)
		{
			FTouchSlot ftouchSlot2 = this._touchSlots[num3];
			if (!ftouchSlot2.doesHaveTouch)
			{
				for (int num4 = 0; num4 < num2; num4++)
				{
					FTouch ftouch6 = array[num4];
					if (ftouch6.slot == null)
					{
						ftouchSlot2.touch = ftouch6;
						ftouchSlot2.doesHaveTouch = true;
						ftouch6.slot = ftouchSlot2;
						break;
					}
				}
			}
			if (ftouchSlot2.doesHaveTouch)
			{
				if (ftouchSlot2.touch.phase == TouchPhase.Began)
				{
					int num5 = 0;
					while (num5 < count)
					{
						FCapturedTouchableInterface fcapturedTouchableInterface = this._tempCapturedTouchables[num5];
						FSingleTouchableInterface fsingleTouchableInterface = fcapturedTouchableInterface as FSingleTouchableInterface;
						if (ftouchSlot2.index == 0 && fsingleTouchableInterface != null && fsingleTouchableInterface.HandleSingleTouchBegan(ftouchSlot2.touch))
						{
							ftouchSlot2.isSingleTouchable = true;
							ftouchSlot2.touchable = fcapturedTouchableInterface;
							if (ftouch2 != null)
							{
								ftouchSlot2.touch = ftouch2;
								fsingleTouchableInterface.HandleSingleTouchEnded(ftouchSlot2.touch);
								ftouchSlot2.touch = ftouch2;
								ftouchSlot2.touchable = null;
								ftouchSlot2.doesHaveTouch = false;
								break;
							}
							break;
						}
						else
						{
							FSmartTouchableInterface fsmartTouchableInterface = fcapturedTouchableInterface as FSmartTouchableInterface;
							if (fsmartTouchableInterface != null && fsmartTouchableInterface.HandleSmartTouchBegan(ftouchSlot2.index, ftouchSlot2.touch))
							{
								ftouchSlot2.isSingleTouchable = false;
								ftouchSlot2.touchable = fcapturedTouchableInterface;
								if (ftouch2 != null)
								{
									ftouchSlot2.touch = ftouch2;
									fsmartTouchableInterface.HandleSmartTouchEnded(ftouchSlot2.index, ftouchSlot2.touch);
									ftouchSlot2.touchable = null;
									ftouchSlot2.doesHaveTouch = false;
									break;
								}
								break;
							}
							else
							{
								num5++;
							}
						}
					}
				}
				else if (ftouchSlot2.touch.phase == TouchPhase.Moved)
				{
					if (ftouchSlot2.touchable != null)
					{
						if (ftouchSlot2.isSingleTouchable)
						{
							(ftouchSlot2.touchable as FSingleTouchableInterface).HandleSingleTouchMoved(ftouchSlot2.touch);
						}
						else
						{
							(ftouchSlot2.touchable as FSmartTouchableInterface).HandleSmartTouchMoved(ftouchSlot2.index, ftouchSlot2.touch);
						}
					}
				}
				else if (ftouchSlot2.touch.phase == TouchPhase.Ended)
				{
					if (ftouchSlot2.touchable != null)
					{
						if (ftouchSlot2.isSingleTouchable)
						{
							(ftouchSlot2.touchable as FSingleTouchableInterface).HandleSingleTouchEnded(ftouchSlot2.touch);
						}
						else
						{
							(ftouchSlot2.touchable as FSmartTouchableInterface).HandleSmartTouchEnded(ftouchSlot2.index, ftouchSlot2.touch);
						}
					}
					ftouchSlot2.touchable = null;
					ftouchSlot2.doesHaveTouch = false;
				}
				else if (ftouchSlot2.touch.phase == TouchPhase.Canceled)
				{
					if (ftouchSlot2.touchable != null)
					{
						if (ftouchSlot2.isSingleTouchable)
						{
							(ftouchSlot2.touchable as FSingleTouchableInterface).HandleSingleTouchCanceled(ftouchSlot2.touch);
						}
						else
						{
							(ftouchSlot2.touchable as FSmartTouchableInterface).HandleSmartTouchCanceled(ftouchSlot2.index, ftouchSlot2.touch);
						}
					}
					ftouchSlot2.touchable = null;
					ftouchSlot2.doesHaveTouch = false;
				}
			}
			else
			{
				ftouchSlot2.touchable = null;
				ftouchSlot2.doesHaveTouch = false;
			}
		}
		if (num2 > 0)
		{
			int count2 = this._tempMultiTouchables.Count;
			for (int num6 = 0; num6 < count2; num6++)
			{
				this._tempMultiTouchables[num6].HandleMultiTouch(array);
			}
			if (ftouch2 != null)
			{
				array[0] = ftouch2;
				for (int num7 = 0; num7 < count2; num7++)
				{
					this._tempMultiTouchables[num7].HandleMultiTouch(array);
				}
			}
		}
	}

	// Token: 0x0600012C RID: 300 RVA: 0x0000895B File Offset: 0x00006B5B
	public void HandleDepthChange()
	{
		this._needsPrioritySort = true;
	}

	// Token: 0x0600012D RID: 301 RVA: 0x00008964 File Offset: 0x00006B64
	private static int CapturablePriorityComparison(FCapturedTouchableInterface a, FCapturedTouchableInterface b)
	{
		return b.touchPriority - a.touchPriority;
	}

	// Token: 0x0600012E RID: 302 RVA: 0x00008973 File Offset: 0x00006B73
	private void UpdatePrioritySorting()
	{
		this._needsPrioritySort = false;
		this._capturedTouchables.Sort(new Comparison<FCapturedTouchableInterface>(FTouchManager.CapturablePriorityComparison));
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00008993 File Offset: 0x00006B93
	public void AddSingleTouchTarget(FSingleTouchableInterface touchable)
	{
		if (!this._capturedTouchables.Contains(touchable))
		{
			this._capturedTouchables.Add(touchable);
			this._needsPrioritySort = true;
		}
	}

	// Token: 0x06000130 RID: 304 RVA: 0x000089B6 File Offset: 0x00006BB6
	public void RemoveSingleTouchTarget(FSingleTouchableInterface touchable)
	{
		this._capturedTouchables.Remove(touchable);
	}

	// Token: 0x06000131 RID: 305 RVA: 0x000089C5 File Offset: 0x00006BC5
	public void AddMultiTouchTarget(FMultiTouchableInterface touchable)
	{
		if (!this._multiTouchables.Contains(touchable))
		{
			this._multiTouchables.Add(touchable);
		}
	}

	// Token: 0x06000132 RID: 306 RVA: 0x000089E1 File Offset: 0x00006BE1
	public void RemoveMultiTouchTarget(FMultiTouchableInterface touchable)
	{
		this._multiTouchables.Remove(touchable);
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00008993 File Offset: 0x00006B93
	public void AddSmartTouchTarget(FSmartTouchableInterface touchable)
	{
		if (!this._capturedTouchables.Contains(touchable))
		{
			this._capturedTouchables.Add(touchable);
			this._needsPrioritySort = true;
		}
	}

	// Token: 0x06000134 RID: 308 RVA: 0x000089B6 File Offset: 0x00006BB6
	public void RemoveSmartTouchTarget(FSmartTouchableInterface touchable)
	{
		this._capturedTouchables.Remove(touchable);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x000089F0 File Offset: 0x00006BF0
	public void ReplaceCapturedTouchable(FCapturedTouchableInterface oldCapturedTouchable, FCapturedTouchableInterface newCapturedTouchable)
	{
		for (int i = 0; i < 12; i++)
		{
			FTouchSlot ftouchSlot = this._touchSlots[i];
			if (ftouchSlot.touchable == oldCapturedTouchable)
			{
				ftouchSlot.touchable = newCapturedTouchable;
			}
		}
	}

	// Token: 0x06000136 RID: 310 RVA: 0x00008A24 File Offset: 0x00006C24
	public void LogAllListeners()
	{
		StringBuilder stringBuilder = new StringBuilder("MultiTouchables(" + this._multiTouchables.Count.ToString() + "): ");
		for (int i = 0; i < this._multiTouchables.Count; i++)
		{
			stringBuilder.Append(this._multiTouchables[i]);
			if (i < this._multiTouchables.Count - 1)
			{
				stringBuilder.Append(", ");
			}
		}
		Debug.Log(stringBuilder.ToString());
		stringBuilder = new StringBuilder("CapturedTouchables(" + this._capturedTouchables.Count.ToString() + "): ");
		for (int j = 0; j < this._capturedTouchables.Count; j++)
		{
			stringBuilder.Append(this._capturedTouchables[j]);
			if (j < this._capturedTouchables.Count - 1)
			{
				stringBuilder.Append(", ");
			}
		}
		Debug.Log(stringBuilder.ToString());
	}

	// Token: 0x040000E6 RID: 230
	private const int SLOT_COUNT = 12;

	// Token: 0x040000E7 RID: 231
	private static bool shouldMouseEmulateTouch = true;

	// Token: 0x040000E8 RID: 232
	private static bool isEnabled = true;

	// Token: 0x040000E9 RID: 233
	private static float _penPressure = 0f;

	// Token: 0x040000EA RID: 234
	private static Vector2 _lastPenPosition;

	// Token: 0x040000EB RID: 235
	private List<FMultiTouchableInterface> _multiTouchables = new List<FMultiTouchableInterface>();

	// Token: 0x040000EC RID: 236
	private List<FCapturedTouchableInterface> _capturedTouchables = new List<FCapturedTouchableInterface>();

	// Token: 0x040000ED RID: 237
	private List<FMultiTouchableInterface> _tempMultiTouchables = new List<FMultiTouchableInterface>();

	// Token: 0x040000EE RID: 238
	private List<FCapturedTouchableInterface> _tempCapturedTouchables = new List<FCapturedTouchableInterface>();

	// Token: 0x040000EF RID: 239
	private bool _needsPrioritySort;

	// Token: 0x040000F0 RID: 240
	private Vector2 _previousMousePosition = new Vector2(0f, 0f);

	// Token: 0x040000F1 RID: 241
	private FTouchSlot[] _touchSlots;
}
