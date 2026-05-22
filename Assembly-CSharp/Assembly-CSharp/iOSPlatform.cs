using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x020002D5 RID: 725
public class iOSPlatform : Platform
{
	// Token: 0x17000793 RID: 1939
	// (get) Token: 0x06001EA0 RID: 7840 RVA: 0x000CC71C File Offset: 0x000CA91C
	private static bool IsiPhoneX
	{
		get
		{
			if (iOSPlatform.isiPhoneX == -1)
			{
				if (Application.isEditor)
				{
					iOSPlatform.isiPhoneX = ((Main.Instance.AspectRatio > 2f) ? 1 : 0);
				}
				else
				{
					string text = SystemInfo.deviceModel;
					global::Metro.Debug.Log("iOSPlatform: deviceModel = {0}.", new object[] { text });
					if (text == "x86_64")
					{
						text = Environment.GetEnvironmentVariable("SIMULATOR_MODEL_IDENTIFIER");
						global::Metro.Debug.Log("iOSPlatform: Simulated deviceModel = {0}.", new object[] { text });
					}
					if (!text.StartsWith("iPhone"))
					{
						global::Metro.Debug.Log("iOSPlatform: This device ({0}) does not have a safe area.", new object[] { text });
						iOSPlatform.isiPhoneX = 0;
					}
					else if (new List<string> { "iPhone10,3", "iPhone10,6", "iPhone11,8", "iPhone11,2", "iPhone11,4", "iPhone11,6", "iPhone12,1", "iPhone12,3", "iPhone12,5" }.Contains(text))
					{
						iOSPlatform.isiPhoneX = 1;
						global::Metro.Debug.Log("iOSPlatform: Device {0} has a safe area.", new object[] { text });
					}
					else
					{
						string[] array = text.Substring(6, text.Length - 6).Split(',', StringSplitOptions.None);
						int num;
						if (array.Length >= 1 && int.TryParse(array[0], out num) && num > 12)
						{
							float num2 = ((Screen.height > 0) ? ((float)Screen.width / (float)Screen.height) : 0f);
							iOSPlatform.isiPhoneX = ((num2 > 2f) ? 1 : 0);
							global::Metro.Debug.Log("iOSPlatform: Assuming device {0}, with an aspect ratio of {1}, {2} a safe area.", new object[]
							{
								text,
								num2,
								(iOSPlatform.isiPhoneX == 1) ? "has" : "does not have"
							});
						}
						if (iOSPlatform.isiPhoneX == -1)
						{
							global::Metro.Debug.Log("iOSPlatform: Device {0} does not have a safe area.", new object[] { text });
							iOSPlatform.isiPhoneX = 0;
						}
					}
				}
			}
			return iOSPlatform.isiPhoneX == 1;
		}
	}

	// Token: 0x06001EA1 RID: 7841 RVA: 0x00004B87 File Offset: 0x00002D87
	public override void Update()
	{
	}

	// Token: 0x17000794 RID: 1940
	// (get) Token: 0x06001EA2 RID: 7842 RVA: 0x000CC918 File Offset: 0x000CAB18
	public override bool HasHapticEngine
	{
		get
		{
			if (iOSPlatform.hasHapticEngine == -1)
			{
				if (Application.isEditor)
				{
					iOSPlatform.hasHapticEngine = 1;
				}
				else
				{
					string text = SystemInfo.deviceModel;
					global::Metro.Debug.Log("iOSPlatform: deviceModel = {0}.", new object[] { text });
					if (text == "x86_64")
					{
						text = Environment.GetEnvironmentVariable("SIMULATOR_MODEL_IDENTIFIER");
						global::Metro.Debug.Log("iOSPlatform: Simulated deviceModel = {0}.", new object[] { text });
					}
					if (!text.StartsWith("iPhone"))
					{
						global::Metro.Debug.Log("iOSPlatform: This device ({0}) does not have a haptic engine.", new object[] { text });
						iOSPlatform.hasHapticEngine = 0;
					}
					else
					{
						string[] array = text.Substring(6, text.Length - 6).Split(',', StringSplitOptions.None);
						int num;
						if (array.Length >= 1 && int.TryParse(array[0], out num) && num >= 8)
						{
							global::Metro.Debug.Log("iOSPlatform: Assuming device {0} has a haptic engine", new object[] { text });
							iOSPlatform.hasHapticEngine = 1;
						}
					}
					if (iOSPlatform.hasHapticEngine == -1)
					{
						global::Metro.Debug.Log("iOSPlatform: Assuming device {0} does not have a haptic engine.", new object[] { text });
						iOSPlatform.hasHapticEngine = 0;
					}
				}
			}
			return iOSPlatform.hasHapticEngine == 1;
		}
	}

	// Token: 0x06001EA3 RID: 7843 RVA: 0x000CCA23 File Offset: 0x000CAC23
	public override void PrepareHapticEngine()
	{
		if (Profile.Instance.UseHaptic)
		{
			HapticFeedbackAPI.PrepareHapticEngine();
		}
	}

	// Token: 0x06001EA4 RID: 7844 RVA: 0x000CCA36 File Offset: 0x000CAC36
	public override void TriggerHapticEvent(Platform.HapticEventType eventType)
	{
		if (Profile.Instance.UseHaptic)
		{
			switch (eventType)
			{
			case Platform.HapticEventType.LinkStation:
				HapticFeedbackAPI.TriggerHapticLinkStation();
				return;
			case Platform.HapticEventType.UnlinkStation:
				HapticFeedbackAPI.TriggerHapticUnlinkStation();
				return;
			case Platform.HapticEventType.AssetHover:
				HapticFeedbackAPI.TriggerHapticAssetHover();
				return;
			case Platform.HapticEventType.CloseLine:
				HapticFeedbackAPI.TriggerHapticCloseLine();
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x06001EA5 RID: 7845 RVA: 0x000CCA72 File Offset: 0x000CAC72
	public override void ReleaseHapticEngine()
	{
		if (Profile.Instance.UseHaptic)
		{
			HapticFeedbackAPI.ReleaseHapticEngine();
		}
	}

	// Token: 0x17000795 RID: 1941
	// (get) Token: 0x06001EA6 RID: 7846 RVA: 0x000CCA85 File Offset: 0x000CAC85
	public override string LocaleId
	{
		get
		{
			return this.DefaultLocaleId;
		}
	}

	// Token: 0x17000796 RID: 1942
	// (get) Token: 0x06001EA7 RID: 7847 RVA: 0x000CCA8D File Offset: 0x000CAC8D
	public override float SafeAreaHeight
	{
		get
		{
			return Futile.screen.height - iOSPlatform.homeBarOffset.y;
		}
	}

	// Token: 0x06001EA8 RID: 7848 RVA: 0x000CCAA4 File Offset: 0x000CACA4
	public override Vector2 GetSafeAreaOffset(CardinalDirection anchorDirection)
	{
		if (iOSPlatform.IsiPhoneX)
		{
			if (iOSPlatform.notchOffset.x < 0f)
			{
				this.CalculateSafeArea();
			}
			bool flag = Futile.screen.currentOrientation == ScreenOrientation.LandscapeLeft;
			if (anchorDirection == CardinalDirection.EAST)
			{
				if (!flag)
				{
					return iOSPlatform.negativeNotchOffset;
				}
				return iOSPlatform.negativeCurvedCornersOffset;
			}
			else if (anchorDirection == CardinalDirection.WEST)
			{
				if (flag)
				{
					return iOSPlatform.notchOffset;
				}
				return iOSPlatform.curvedCornersOffset;
			}
			else if (anchorDirection == CardinalDirection.SOUTH)
			{
				return iOSPlatform.homeBarOffset;
			}
		}
		return Vector2.zero;
	}

	// Token: 0x06001EA9 RID: 7849 RVA: 0x000C57BC File Offset: 0x000C39BC
	public override float GetMaximumAspectRatio()
	{
		return 1.7777778f;
	}

	// Token: 0x17000797 RID: 1943
	// (get) Token: 0x06001EAA RID: 7850 RVA: 0x000CCB12 File Offset: 0x000CAD12
	public override StringId MiniversaryCrossPromoStringId
	{
		get
		{
			return StringId.MINIVERSARY_CROSS_PROMOTION_APPLE;
		}
	}

	// Token: 0x06001EAB RID: 7851 RVA: 0x000CCB1C File Offset: 0x000CAD1C
	private void CalculateSafeArea()
	{
		iOSPlatform.notchOffset.x = 0.054187194f * Futile.screen.width;
		iOSPlatform.notchOffset.y = 0.056f * Futile.screen.height;
		iOSPlatform.homeBarOffset.y = iOSPlatform.notchOffset.y;
		iOSPlatform.curvedCornersOffset = iOSPlatform.notchOffset;
		iOSPlatform.negativeNotchOffset = new Vector2(-iOSPlatform.notchOffset.x, iOSPlatform.notchOffset.y);
		iOSPlatform.negativeCurvedCornersOffset = new Vector2(-iOSPlatform.curvedCornersOffset.x, iOSPlatform.curvedCornersOffset.y);
	}

	// Token: 0x17000798 RID: 1944
	// (get) Token: 0x06001EAC RID: 7852 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool HasGameCenterChallenges
	{
		get
		{
			return true;
		}
	}

	// Token: 0x040014E4 RID: 5348
	private const float iPhoneXSideMargin = 0.054187194f;

	// Token: 0x040014E5 RID: 5349
	private const float iPhoneXBottomMargin = 0.056f;

	// Token: 0x040014E6 RID: 5350
	private static Vector2 notchOffset = new Vector2(-1f, -1f);

	// Token: 0x040014E7 RID: 5351
	private static Vector2 curvedCornersOffset;

	// Token: 0x040014E8 RID: 5352
	private static Vector2 negativeNotchOffset;

	// Token: 0x040014E9 RID: 5353
	private static Vector2 negativeCurvedCornersOffset;

	// Token: 0x040014EA RID: 5354
	private static Vector2 homeBarOffset;

	// Token: 0x040014EB RID: 5355
	private static bool debugLandscapeLeft = true;

	// Token: 0x040014EC RID: 5356
	private static int isiPhoneX = -1;

	// Token: 0x040014ED RID: 5357
	private static int hasHapticEngine = -1;
}
