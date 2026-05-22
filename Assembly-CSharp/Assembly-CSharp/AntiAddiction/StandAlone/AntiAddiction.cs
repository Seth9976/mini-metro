using System;
using AOT;
using UnityEngine;

namespace AntiAddiction.StandAlone
{
	// Token: 0x02000387 RID: 903
	public class AntiAddiction : MonoBehaviour
	{
		// Token: 0x060024FE RID: 9470 RVA: 0x000E45DA File Offset: 0x000E27DA
		[MonoPInvokeCallback(typeof(AntiAddiction.AntiAddictionDelegate))]
		private static void antiAddictionCallback(int resultCode, string message)
		{
			AntiAddiction.antiAddictionResult(resultCode, message);
		}

		// Token: 0x060024FF RID: 9471 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void init(Action<int, string> onAntiAddictionResult)
		{
		}

		// Token: 0x06002500 RID: 9472 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void fuctionConfig(bool useSdkRealName, bool useSdkPaymentLimit, bool useSdkOnlineTimeLimit)
		{
		}

		// Token: 0x06002501 RID: 9473 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void saveBizIdAndSku(string bizId, string sku)
		{
		}

		// Token: 0x06002502 RID: 9474 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void logCurrentUserInfo()
		{
		}

		// Token: 0x06002503 RID: 9475 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void closeCheckID()
		{
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void fuctionConfig(AntiAddictionConfig config)
		{
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void login(string userId, int userType, string pi)
		{
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void checkLogin(string userId)
		{
		}

		// Token: 0x06002507 RID: 9479 RVA: 0x000E45E8 File Offset: 0x000E27E8
		public static string getDeviceId()
		{
			return "123456";
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void updateUserType(int userType)
		{
		}

		// Token: 0x06002509 RID: 9481 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void logout()
		{
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x00003D18 File Offset: 0x00001F18
		public static int getUserType(string userId)
		{
			return 0;
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void checkPayLimit(int price)
		{
		}

		// Token: 0x0600250C RID: 9484 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void paySuccess(int price)
		{
		}

		// Token: 0x0600250D RID: 9485 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void checkChatLimit()
		{
		}

		// Token: 0x0600250E RID: 9486 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void openRealName()
		{
		}

		// Token: 0x0600250F RID: 9487 RVA: 0x000E45EF File Offset: 0x000E27EF
		public static int checkPayLimitSync(int price)
		{
			return 1020;
		}

		// Token: 0x06002510 RID: 9488 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void onResume()
		{
		}

		// Token: 0x06002511 RID: 9489 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void onStop()
		{
		}

		// Token: 0x06002512 RID: 9490 RVA: 0x00004B87 File Offset: 0x00002D87
		private static void AntiAddictionInit(AntiAddiction.AntiAddictionDelegate antiDelegate)
		{
		}

		// Token: 0x06002513 RID: 9491 RVA: 0x00004B87 File Offset: 0x00002D87
		private static void AntiAddictionFunctionConfig(bool useSdkRealName, bool useSdkPaymentLimit, bool useSdkOnlineTimeLimit, bool showSwitchAccountButton)
		{
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x00004B87 File Offset: 0x00002D87
		private static void AntiAddictionLogin(string userId, int userType, string pi)
		{
		}

		// Token: 0x06002515 RID: 9493 RVA: 0x00004B87 File Offset: 0x00002D87
		private static void AntiAddictionCheckLogin(string userId)
		{
		}

		// Token: 0x06002516 RID: 9494 RVA: 0x00004B87 File Offset: 0x00002D87
		private static void AntiAddictionUpdateUserType(int userType)
		{
		}

		// Token: 0x06002517 RID: 9495 RVA: 0x00004B87 File Offset: 0x00002D87
		private static void AntiAddictionLogout()
		{
		}

		// Token: 0x06002518 RID: 9496 RVA: 0x00003D18 File Offset: 0x00001F18
		private static int AntiAddictionGetUserType(string userId)
		{
			return 0;
		}

		// Token: 0x06002519 RID: 9497 RVA: 0x00004B87 File Offset: 0x00002D87
		private static void AntiAddictionCheckPayLimit(int amount)
		{
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x00003D18 File Offset: 0x00001F18
		private static int AntiAddictionCheckCurrentPayLimit(int amount)
		{
			return 0;
		}

		// Token: 0x0600251B RID: 9499 RVA: 0x00004B87 File Offset: 0x00002D87
		private static void AntiAddictionPaySuccess(int amount)
		{
		}

		// Token: 0x0600251C RID: 9500 RVA: 0x00004B87 File Offset: 0x00002D87
		private static void AntiAddictionCheckChatLimit()
		{
		}

		// Token: 0x0600251D RID: 9501 RVA: 0x00004B87 File Offset: 0x00002D87
		private static void AntiAddictionOpenRealName()
		{
		}

		// Token: 0x0600251E RID: 9502 RVA: 0x000C7CDB File Offset: 0x000C5EDB
		private static string GetDeviceID_plugin()
		{
			return "";
		}

		// Token: 0x0600251F RID: 9503 RVA: 0x00004B87 File Offset: 0x00002D87
		private static void AcceptBizIdAndSKU(string bizId, string Sku)
		{
		}

		// Token: 0x06002520 RID: 9504 RVA: 0x00004B87 File Offset: 0x00002D87
		private static void LogCurrentUserInfo()
		{
		}

		// Token: 0x06002521 RID: 9505 RVA: 0x00004B87 File Offset: 0x00002D87
		private static void CloseCheckID()
		{
		}

		// Token: 0x040018E3 RID: 6371
		private static AndroidJavaClass AntiAddictionClass;

		// Token: 0x040018E4 RID: 6372
		private static bool sdkInited;

		// Token: 0x040018E5 RID: 6373
		private static Action<int, string> antiAddictionResult;

		// Token: 0x02000388 RID: 904
		// (Invoke) Token: 0x06002524 RID: 9508
		private delegate void AntiAddictionDelegate(int resultCode, string message);
	}
}
