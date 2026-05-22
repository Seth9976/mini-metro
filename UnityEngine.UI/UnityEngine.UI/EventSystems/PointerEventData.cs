using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace UnityEngine.EventSystems
{
	// Token: 0x0200008A RID: 138
	public class PointerEventData : BaseEventData
	{
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x0001748B File Offset: 0x0001568B
		// (set) Token: 0x060005A1 RID: 1441 RVA: 0x00017493 File Offset: 0x00015693
		public GameObject pointerEnter { get; set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0001749C File Offset: 0x0001569C
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x000174A4 File Offset: 0x000156A4
		public GameObject lastPress { get; private set; }

		// Token: 0x1700018E RID: 398
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x000174AD File Offset: 0x000156AD
		public GameObject rawPointerPress
		{
			[CompilerGenerated]
			set
			{
				this.<rawPointerPress>k__BackingField = value;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x000174B6 File Offset: 0x000156B6
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x000174BE File Offset: 0x000156BE
		public GameObject pointerDrag { get; set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x000174C7 File Offset: 0x000156C7
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x000174CF File Offset: 0x000156CF
		public GameObject pointerClick { get; set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x000174D8 File Offset: 0x000156D8
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x000174E0 File Offset: 0x000156E0
		public RaycastResult pointerCurrentRaycast { get; set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x000174E9 File Offset: 0x000156E9
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x000174F1 File Offset: 0x000156F1
		public RaycastResult pointerPressRaycast { get; set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x000174FA File Offset: 0x000156FA
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x00017502 File Offset: 0x00015702
		public bool eligibleForClick { get; set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0001750B File Offset: 0x0001570B
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x00017513 File Offset: 0x00015713
		public int displayIndex { get; set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0001751C File Offset: 0x0001571C
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x00017524 File Offset: 0x00015724
		public int pointerId { get; set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0001752D File Offset: 0x0001572D
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x00017535 File Offset: 0x00015735
		public Vector2 position { get; set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0001753E File Offset: 0x0001573E
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00017546 File Offset: 0x00015746
		public Vector2 delta { get; set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0001754F File Offset: 0x0001574F
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x00017557 File Offset: 0x00015757
		public Vector2 pressPosition { get; set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00017560 File Offset: 0x00015760
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x00017568 File Offset: 0x00015768
		public float clickTime { get; set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00017571 File Offset: 0x00015771
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x00017579 File Offset: 0x00015779
		public int clickCount { get; set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x00017582 File Offset: 0x00015782
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x0001758A File Offset: 0x0001578A
		public Vector2 scrollDelta { get; set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00017593 File Offset: 0x00015793
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x0001759B File Offset: 0x0001579B
		public bool useDragThreshold { get; set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x000175A4 File Offset: 0x000157A4
		// (set) Token: 0x060005C2 RID: 1474 RVA: 0x000175AC File Offset: 0x000157AC
		public bool dragging { get; set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x000175B5 File Offset: 0x000157B5
		// (set) Token: 0x060005C4 RID: 1476 RVA: 0x000175BD File Offset: 0x000157BD
		public PointerEventData.InputButton button { get; set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x000175C6 File Offset: 0x000157C6
		// (set) Token: 0x060005C6 RID: 1478 RVA: 0x000175CE File Offset: 0x000157CE
		public float pressure { get; set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x000175D7 File Offset: 0x000157D7
		// (set) Token: 0x060005C8 RID: 1480 RVA: 0x000175DF File Offset: 0x000157DF
		public float tangentialPressure { get; set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x000175E8 File Offset: 0x000157E8
		// (set) Token: 0x060005CA RID: 1482 RVA: 0x000175F0 File Offset: 0x000157F0
		public float altitudeAngle { get; set; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x000175F9 File Offset: 0x000157F9
		// (set) Token: 0x060005CC RID: 1484 RVA: 0x00017601 File Offset: 0x00015801
		public float azimuthAngle { get; set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x0001760A File Offset: 0x0001580A
		// (set) Token: 0x060005CE RID: 1486 RVA: 0x00017612 File Offset: 0x00015812
		public float twist { get; set; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x0001761B File Offset: 0x0001581B
		// (set) Token: 0x060005D0 RID: 1488 RVA: 0x00017623 File Offset: 0x00015823
		public Vector2 tilt { get; set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0001762C File Offset: 0x0001582C
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x00017634 File Offset: 0x00015834
		public PenStatus penStatus { get; set; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001763D File Offset: 0x0001583D
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x00017645 File Offset: 0x00015845
		public Vector2 radius { get; set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001764E File Offset: 0x0001584E
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x00017656 File Offset: 0x00015856
		public Vector2 radiusVariance { get; set; }

		// Token: 0x170001A8 RID: 424
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x0001765F File Offset: 0x0001585F
		public bool fullyExited
		{
			[CompilerGenerated]
			set
			{
				this.<fullyExited>k__BackingField = value;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x00017668 File Offset: 0x00015868
		// (set) Token: 0x060005D9 RID: 1497 RVA: 0x00017670 File Offset: 0x00015870
		public bool reentered { get; set; }

		// Token: 0x060005DA RID: 1498 RVA: 0x0001767C File Offset: 0x0001587C
		public PointerEventData(EventSystem eventSystem)
			: base(eventSystem)
		{
			this.eligibleForClick = false;
			this.displayIndex = 0;
			this.pointerId = -1;
			this.position = Vector2.zero;
			this.delta = Vector2.zero;
			this.pressPosition = Vector2.zero;
			this.clickTime = 0f;
			this.clickCount = 0;
			this.scrollDelta = Vector2.zero;
			this.useDragThreshold = true;
			this.dragging = false;
			this.button = PointerEventData.InputButton.Left;
			this.pressure = 0f;
			this.tangentialPressure = 0f;
			this.altitudeAngle = 0f;
			this.azimuthAngle = 0f;
			this.twist = 0f;
			this.tilt = new Vector2(0f, 0f);
			this.penStatus = PenStatus.None;
			this.radius = Vector2.zero;
			this.radiusVariance = Vector2.zero;
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001776C File Offset: 0x0001596C
		public bool IsPointerMoving()
		{
			return this.delta.sqrMagnitude > 0f;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00017790 File Offset: 0x00015990
		public bool IsScrolling()
		{
			return this.scrollDelta.sqrMagnitude > 0f;
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x000177B2 File Offset: 0x000159B2
		public Camera enterEventCamera
		{
			get
			{
				if (!(this.pointerCurrentRaycast.module == null))
				{
					return this.pointerCurrentRaycast.module.eventCamera;
				}
				return null;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x000177D9 File Offset: 0x000159D9
		public Camera pressEventCamera
		{
			get
			{
				if (!(this.pointerPressRaycast.module == null))
				{
					return this.pointerPressRaycast.module.eventCamera;
				}
				return null;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x00017800 File Offset: 0x00015A00
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x00017808 File Offset: 0x00015A08
		public GameObject pointerPress
		{
			get
			{
				return this.m_PointerPress;
			}
			set
			{
				if (this.m_PointerPress == value)
				{
					return;
				}
				this.lastPress = this.m_PointerPress;
				this.m_PointerPress = value;
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001782C File Offset: 0x00015A2C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<b>Position</b>: " + this.position.ToString());
			stringBuilder.AppendLine("<b>delta</b>: " + this.delta.ToString());
			stringBuilder.AppendLine("<b>eligibleForClick</b>: " + this.eligibleForClick.ToString());
			string text = "<b>pointerEnter</b>: ";
			GameObject pointerEnter = this.pointerEnter;
			stringBuilder.AppendLine(text + ((pointerEnter != null) ? pointerEnter.ToString() : null));
			string text2 = "<b>pointerPress</b>: ";
			GameObject pointerPress = this.pointerPress;
			stringBuilder.AppendLine(text2 + ((pointerPress != null) ? pointerPress.ToString() : null));
			string text3 = "<b>lastPointerPress</b>: ";
			GameObject lastPress = this.lastPress;
			stringBuilder.AppendLine(text3 + ((lastPress != null) ? lastPress.ToString() : null));
			string text4 = "<b>pointerDrag</b>: ";
			GameObject pointerDrag = this.pointerDrag;
			stringBuilder.AppendLine(text4 + ((pointerDrag != null) ? pointerDrag.ToString() : null));
			stringBuilder.AppendLine("<b>Use Drag Threshold</b>: " + this.useDragThreshold.ToString());
			stringBuilder.AppendLine("<b>Current Raycast:</b>");
			stringBuilder.AppendLine(this.pointerCurrentRaycast.ToString());
			stringBuilder.AppendLine("<b>Press Raycast:</b>");
			stringBuilder.AppendLine(this.pointerPressRaycast.ToString());
			stringBuilder.AppendLine("<b>Display Index:</b>");
			stringBuilder.AppendLine(this.displayIndex.ToString());
			stringBuilder.AppendLine("<b>pressure</b>: " + this.pressure.ToString());
			stringBuilder.AppendLine("<b>tangentialPressure</b>: " + this.tangentialPressure.ToString());
			stringBuilder.AppendLine("<b>altitudeAngle</b>: " + this.altitudeAngle.ToString());
			stringBuilder.AppendLine("<b>azimuthAngle</b>: " + this.azimuthAngle.ToString());
			stringBuilder.AppendLine("<b>twist</b>: " + this.twist.ToString());
			stringBuilder.AppendLine("<b>tilt</b>: " + this.tilt.ToString());
			stringBuilder.AppendLine("<b>penStatus</b>: " + this.penStatus.ToString());
			stringBuilder.AppendLine("<b>radius</b>: " + this.radius.ToString());
			stringBuilder.AppendLine("<b>radiusVariance</b>: " + this.radiusVariance.ToString());
			return stringBuilder.ToString();
		}

		// Token: 0x04000282 RID: 642
		private GameObject m_PointerPress;

		// Token: 0x04000289 RID: 649
		public List<GameObject> hovered = new List<GameObject>();

		// Token: 0x0200008B RID: 139
		public enum InputButton
		{
			// Token: 0x040002A4 RID: 676
			Left,
			// Token: 0x040002A5 RID: 677
			Right,
			// Token: 0x040002A6 RID: 678
			Middle
		}

		// Token: 0x0200008C RID: 140
		public enum FramePressState
		{
			// Token: 0x040002A8 RID: 680
			Pressed,
			// Token: 0x040002A9 RID: 681
			Released,
			// Token: 0x040002AA RID: 682
			PressedAndReleased,
			// Token: 0x040002AB RID: 683
			NotChanged
		}
	}
}
