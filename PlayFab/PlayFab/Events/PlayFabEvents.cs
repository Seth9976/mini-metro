using System;
using PlayFab.AuthenticationModels;
using PlayFab.ClientModels;
using PlayFab.CloudScriptModels;
using PlayFab.DataModels;
using PlayFab.EconomyModels;
using PlayFab.EventsModels;
using PlayFab.ExperimentationModels;
using PlayFab.GroupsModels;
using PlayFab.InsightsModels;
using PlayFab.Internal;
using PlayFab.LocalizationModels;
using PlayFab.MultiplayerModels;
using PlayFab.ProfilesModels;
using PlayFab.SharedModels;

namespace PlayFab.Events
{
	// Token: 0x0200042A RID: 1066
	public class PlayFabEvents
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000884 RID: 2180 RVA: 0x00018A2C File Offset: 0x00016C2C
		// (remove) Token: 0x06000885 RID: 2181 RVA: 0x00018A64 File Offset: 0x00016C64
		public event PlayFabEvents.PlayFabRequestEvent<AuthenticateCustomIdRequest> OnAuthenticationAuthenticateGameServerWithCustomIdRequestEvent;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000886 RID: 2182 RVA: 0x00018A9C File Offset: 0x00016C9C
		// (remove) Token: 0x06000887 RID: 2183 RVA: 0x00018AD4 File Offset: 0x00016CD4
		public event PlayFabEvents.PlayFabResultEvent<AuthenticateCustomIdResult> OnAuthenticationAuthenticateGameServerWithCustomIdResultEvent;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000888 RID: 2184 RVA: 0x00018B0C File Offset: 0x00016D0C
		// (remove) Token: 0x06000889 RID: 2185 RVA: 0x00018B44 File Offset: 0x00016D44
		public event PlayFabEvents.PlayFabRequestEvent<DeleteRequest> OnAuthenticationDeleteRequestEvent;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600088A RID: 2186 RVA: 0x00018B7C File Offset: 0x00016D7C
		// (remove) Token: 0x0600088B RID: 2187 RVA: 0x00018BB4 File Offset: 0x00016DB4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.AuthenticationModels.EmptyResponse> OnAuthenticationDeleteResultEvent;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600088C RID: 2188 RVA: 0x00018BEC File Offset: 0x00016DEC
		// (remove) Token: 0x0600088D RID: 2189 RVA: 0x00018C24 File Offset: 0x00016E24
		public event PlayFabEvents.PlayFabRequestEvent<GetEntityTokenRequest> OnAuthenticationGetEntityTokenRequestEvent;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600088E RID: 2190 RVA: 0x00018C5C File Offset: 0x00016E5C
		// (remove) Token: 0x0600088F RID: 2191 RVA: 0x00018C94 File Offset: 0x00016E94
		public event PlayFabEvents.PlayFabResultEvent<GetEntityTokenResponse> OnAuthenticationGetEntityTokenResultEvent;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000890 RID: 2192 RVA: 0x00018CCC File Offset: 0x00016ECC
		// (remove) Token: 0x06000891 RID: 2193 RVA: 0x00018D04 File Offset: 0x00016F04
		public event PlayFabEvents.PlayFabRequestEvent<ValidateEntityTokenRequest> OnAuthenticationValidateEntityTokenRequestEvent;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000892 RID: 2194 RVA: 0x00018D3C File Offset: 0x00016F3C
		// (remove) Token: 0x06000893 RID: 2195 RVA: 0x00018D74 File Offset: 0x00016F74
		public event PlayFabEvents.PlayFabResultEvent<ValidateEntityTokenResponse> OnAuthenticationValidateEntityTokenResultEvent;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000894 RID: 2196 RVA: 0x00018DAC File Offset: 0x00016FAC
		// (remove) Token: 0x06000895 RID: 2197 RVA: 0x00018DE4 File Offset: 0x00016FE4
		public event PlayFabEvents.PlayFabResultEvent<LoginResult> OnLoginResultEvent;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000896 RID: 2198 RVA: 0x00018E1C File Offset: 0x0001701C
		// (remove) Token: 0x06000897 RID: 2199 RVA: 0x00018E54 File Offset: 0x00017054
		public event PlayFabEvents.PlayFabRequestEvent<AcceptTradeRequest> OnAcceptTradeRequestEvent;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000898 RID: 2200 RVA: 0x00018E8C File Offset: 0x0001708C
		// (remove) Token: 0x06000899 RID: 2201 RVA: 0x00018EC4 File Offset: 0x000170C4
		public event PlayFabEvents.PlayFabResultEvent<AcceptTradeResponse> OnAcceptTradeResultEvent;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x0600089A RID: 2202 RVA: 0x00018EFC File Offset: 0x000170FC
		// (remove) Token: 0x0600089B RID: 2203 RVA: 0x00018F34 File Offset: 0x00017134
		public event PlayFabEvents.PlayFabRequestEvent<AddFriendRequest> OnAddFriendRequestEvent;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x0600089C RID: 2204 RVA: 0x00018F6C File Offset: 0x0001716C
		// (remove) Token: 0x0600089D RID: 2205 RVA: 0x00018FA4 File Offset: 0x000171A4
		public event PlayFabEvents.PlayFabResultEvent<AddFriendResult> OnAddFriendResultEvent;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x0600089E RID: 2206 RVA: 0x00018FDC File Offset: 0x000171DC
		// (remove) Token: 0x0600089F RID: 2207 RVA: 0x00019014 File Offset: 0x00017214
		public event PlayFabEvents.PlayFabRequestEvent<AddGenericIDRequest> OnAddGenericIDRequestEvent;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060008A0 RID: 2208 RVA: 0x0001904C File Offset: 0x0001724C
		// (remove) Token: 0x060008A1 RID: 2209 RVA: 0x00019084 File Offset: 0x00017284
		public event PlayFabEvents.PlayFabResultEvent<AddGenericIDResult> OnAddGenericIDResultEvent;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060008A2 RID: 2210 RVA: 0x000190BC File Offset: 0x000172BC
		// (remove) Token: 0x060008A3 RID: 2211 RVA: 0x000190F4 File Offset: 0x000172F4
		public event PlayFabEvents.PlayFabRequestEvent<AddOrUpdateContactEmailRequest> OnAddOrUpdateContactEmailRequestEvent;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x060008A4 RID: 2212 RVA: 0x0001912C File Offset: 0x0001732C
		// (remove) Token: 0x060008A5 RID: 2213 RVA: 0x00019164 File Offset: 0x00017364
		public event PlayFabEvents.PlayFabResultEvent<AddOrUpdateContactEmailResult> OnAddOrUpdateContactEmailResultEvent;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060008A6 RID: 2214 RVA: 0x0001919C File Offset: 0x0001739C
		// (remove) Token: 0x060008A7 RID: 2215 RVA: 0x000191D4 File Offset: 0x000173D4
		public event PlayFabEvents.PlayFabRequestEvent<AddSharedGroupMembersRequest> OnAddSharedGroupMembersRequestEvent;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x060008A8 RID: 2216 RVA: 0x0001920C File Offset: 0x0001740C
		// (remove) Token: 0x060008A9 RID: 2217 RVA: 0x00019244 File Offset: 0x00017444
		public event PlayFabEvents.PlayFabResultEvent<AddSharedGroupMembersResult> OnAddSharedGroupMembersResultEvent;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x060008AA RID: 2218 RVA: 0x0001927C File Offset: 0x0001747C
		// (remove) Token: 0x060008AB RID: 2219 RVA: 0x000192B4 File Offset: 0x000174B4
		public event PlayFabEvents.PlayFabRequestEvent<AddUsernamePasswordRequest> OnAddUsernamePasswordRequestEvent;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x060008AC RID: 2220 RVA: 0x000192EC File Offset: 0x000174EC
		// (remove) Token: 0x060008AD RID: 2221 RVA: 0x00019324 File Offset: 0x00017524
		public event PlayFabEvents.PlayFabResultEvent<AddUsernamePasswordResult> OnAddUsernamePasswordResultEvent;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x060008AE RID: 2222 RVA: 0x0001935C File Offset: 0x0001755C
		// (remove) Token: 0x060008AF RID: 2223 RVA: 0x00019394 File Offset: 0x00017594
		public event PlayFabEvents.PlayFabRequestEvent<AddUserVirtualCurrencyRequest> OnAddUserVirtualCurrencyRequestEvent;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x060008B0 RID: 2224 RVA: 0x000193CC File Offset: 0x000175CC
		// (remove) Token: 0x060008B1 RID: 2225 RVA: 0x00019404 File Offset: 0x00017604
		public event PlayFabEvents.PlayFabResultEvent<ModifyUserVirtualCurrencyResult> OnAddUserVirtualCurrencyResultEvent;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x060008B2 RID: 2226 RVA: 0x0001943C File Offset: 0x0001763C
		// (remove) Token: 0x060008B3 RID: 2227 RVA: 0x00019474 File Offset: 0x00017674
		public event PlayFabEvents.PlayFabRequestEvent<AndroidDevicePushNotificationRegistrationRequest> OnAndroidDevicePushNotificationRegistrationRequestEvent;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x060008B4 RID: 2228 RVA: 0x000194AC File Offset: 0x000176AC
		// (remove) Token: 0x060008B5 RID: 2229 RVA: 0x000194E4 File Offset: 0x000176E4
		public event PlayFabEvents.PlayFabResultEvent<AndroidDevicePushNotificationRegistrationResult> OnAndroidDevicePushNotificationRegistrationResultEvent;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x060008B6 RID: 2230 RVA: 0x0001951C File Offset: 0x0001771C
		// (remove) Token: 0x060008B7 RID: 2231 RVA: 0x00019554 File Offset: 0x00017754
		public event PlayFabEvents.PlayFabRequestEvent<AttributeInstallRequest> OnAttributeInstallRequestEvent;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x060008B8 RID: 2232 RVA: 0x0001958C File Offset: 0x0001778C
		// (remove) Token: 0x060008B9 RID: 2233 RVA: 0x000195C4 File Offset: 0x000177C4
		public event PlayFabEvents.PlayFabResultEvent<AttributeInstallResult> OnAttributeInstallResultEvent;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x060008BA RID: 2234 RVA: 0x000195FC File Offset: 0x000177FC
		// (remove) Token: 0x060008BB RID: 2235 RVA: 0x00019634 File Offset: 0x00017834
		public event PlayFabEvents.PlayFabRequestEvent<CancelTradeRequest> OnCancelTradeRequestEvent;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x060008BC RID: 2236 RVA: 0x0001966C File Offset: 0x0001786C
		// (remove) Token: 0x060008BD RID: 2237 RVA: 0x000196A4 File Offset: 0x000178A4
		public event PlayFabEvents.PlayFabResultEvent<CancelTradeResponse> OnCancelTradeResultEvent;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x060008BE RID: 2238 RVA: 0x000196DC File Offset: 0x000178DC
		// (remove) Token: 0x060008BF RID: 2239 RVA: 0x00019714 File Offset: 0x00017914
		public event PlayFabEvents.PlayFabRequestEvent<ConfirmPurchaseRequest> OnConfirmPurchaseRequestEvent;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x060008C0 RID: 2240 RVA: 0x0001974C File Offset: 0x0001794C
		// (remove) Token: 0x060008C1 RID: 2241 RVA: 0x00019784 File Offset: 0x00017984
		public event PlayFabEvents.PlayFabResultEvent<ConfirmPurchaseResult> OnConfirmPurchaseResultEvent;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x060008C2 RID: 2242 RVA: 0x000197BC File Offset: 0x000179BC
		// (remove) Token: 0x060008C3 RID: 2243 RVA: 0x000197F4 File Offset: 0x000179F4
		public event PlayFabEvents.PlayFabRequestEvent<ConsumeItemRequest> OnConsumeItemRequestEvent;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x060008C4 RID: 2244 RVA: 0x0001982C File Offset: 0x00017A2C
		// (remove) Token: 0x060008C5 RID: 2245 RVA: 0x00019864 File Offset: 0x00017A64
		public event PlayFabEvents.PlayFabResultEvent<ConsumeItemResult> OnConsumeItemResultEvent;

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x060008C6 RID: 2246 RVA: 0x0001989C File Offset: 0x00017A9C
		// (remove) Token: 0x060008C7 RID: 2247 RVA: 0x000198D4 File Offset: 0x00017AD4
		public event PlayFabEvents.PlayFabRequestEvent<ConsumeMicrosoftStoreEntitlementsRequest> OnConsumeMicrosoftStoreEntitlementsRequestEvent;

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x060008C8 RID: 2248 RVA: 0x0001990C File Offset: 0x00017B0C
		// (remove) Token: 0x060008C9 RID: 2249 RVA: 0x00019944 File Offset: 0x00017B44
		public event PlayFabEvents.PlayFabResultEvent<ConsumeMicrosoftStoreEntitlementsResponse> OnConsumeMicrosoftStoreEntitlementsResultEvent;

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x060008CA RID: 2250 RVA: 0x0001997C File Offset: 0x00017B7C
		// (remove) Token: 0x060008CB RID: 2251 RVA: 0x000199B4 File Offset: 0x00017BB4
		public event PlayFabEvents.PlayFabRequestEvent<ConsumePS5EntitlementsRequest> OnConsumePS5EntitlementsRequestEvent;

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060008CC RID: 2252 RVA: 0x000199EC File Offset: 0x00017BEC
		// (remove) Token: 0x060008CD RID: 2253 RVA: 0x00019A24 File Offset: 0x00017C24
		public event PlayFabEvents.PlayFabResultEvent<ConsumePS5EntitlementsResult> OnConsumePS5EntitlementsResultEvent;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060008CE RID: 2254 RVA: 0x00019A5C File Offset: 0x00017C5C
		// (remove) Token: 0x060008CF RID: 2255 RVA: 0x00019A94 File Offset: 0x00017C94
		public event PlayFabEvents.PlayFabRequestEvent<ConsumePSNEntitlementsRequest> OnConsumePSNEntitlementsRequestEvent;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x060008D0 RID: 2256 RVA: 0x00019ACC File Offset: 0x00017CCC
		// (remove) Token: 0x060008D1 RID: 2257 RVA: 0x00019B04 File Offset: 0x00017D04
		public event PlayFabEvents.PlayFabResultEvent<ConsumePSNEntitlementsResult> OnConsumePSNEntitlementsResultEvent;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x060008D2 RID: 2258 RVA: 0x00019B3C File Offset: 0x00017D3C
		// (remove) Token: 0x060008D3 RID: 2259 RVA: 0x00019B74 File Offset: 0x00017D74
		public event PlayFabEvents.PlayFabRequestEvent<ConsumeXboxEntitlementsRequest> OnConsumeXboxEntitlementsRequestEvent;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x060008D4 RID: 2260 RVA: 0x00019BAC File Offset: 0x00017DAC
		// (remove) Token: 0x060008D5 RID: 2261 RVA: 0x00019BE4 File Offset: 0x00017DE4
		public event PlayFabEvents.PlayFabResultEvent<ConsumeXboxEntitlementsResult> OnConsumeXboxEntitlementsResultEvent;

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060008D6 RID: 2262 RVA: 0x00019C1C File Offset: 0x00017E1C
		// (remove) Token: 0x060008D7 RID: 2263 RVA: 0x00019C54 File Offset: 0x00017E54
		public event PlayFabEvents.PlayFabRequestEvent<CreateSharedGroupRequest> OnCreateSharedGroupRequestEvent;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x060008D8 RID: 2264 RVA: 0x00019C8C File Offset: 0x00017E8C
		// (remove) Token: 0x060008D9 RID: 2265 RVA: 0x00019CC4 File Offset: 0x00017EC4
		public event PlayFabEvents.PlayFabResultEvent<CreateSharedGroupResult> OnCreateSharedGroupResultEvent;

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x060008DA RID: 2266 RVA: 0x00019CFC File Offset: 0x00017EFC
		// (remove) Token: 0x060008DB RID: 2267 RVA: 0x00019D34 File Offset: 0x00017F34
		public event PlayFabEvents.PlayFabRequestEvent<ExecuteCloudScriptRequest> OnExecuteCloudScriptRequestEvent;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x060008DC RID: 2268 RVA: 0x00019D6C File Offset: 0x00017F6C
		// (remove) Token: 0x060008DD RID: 2269 RVA: 0x00019DA4 File Offset: 0x00017FA4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.ExecuteCloudScriptResult> OnExecuteCloudScriptResultEvent;

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x060008DE RID: 2270 RVA: 0x00019DDC File Offset: 0x00017FDC
		// (remove) Token: 0x060008DF RID: 2271 RVA: 0x00019E14 File Offset: 0x00018014
		public event PlayFabEvents.PlayFabRequestEvent<GetAccountInfoRequest> OnGetAccountInfoRequestEvent;

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x060008E0 RID: 2272 RVA: 0x00019E4C File Offset: 0x0001804C
		// (remove) Token: 0x060008E1 RID: 2273 RVA: 0x00019E84 File Offset: 0x00018084
		public event PlayFabEvents.PlayFabResultEvent<GetAccountInfoResult> OnGetAccountInfoResultEvent;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x060008E2 RID: 2274 RVA: 0x00019EBC File Offset: 0x000180BC
		// (remove) Token: 0x060008E3 RID: 2275 RVA: 0x00019EF4 File Offset: 0x000180F4
		public event PlayFabEvents.PlayFabRequestEvent<GetAdPlacementsRequest> OnGetAdPlacementsRequestEvent;

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x060008E4 RID: 2276 RVA: 0x00019F2C File Offset: 0x0001812C
		// (remove) Token: 0x060008E5 RID: 2277 RVA: 0x00019F64 File Offset: 0x00018164
		public event PlayFabEvents.PlayFabResultEvent<GetAdPlacementsResult> OnGetAdPlacementsResultEvent;

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x060008E6 RID: 2278 RVA: 0x00019F9C File Offset: 0x0001819C
		// (remove) Token: 0x060008E7 RID: 2279 RVA: 0x00019FD4 File Offset: 0x000181D4
		public event PlayFabEvents.PlayFabRequestEvent<ListUsersCharactersRequest> OnGetAllUsersCharactersRequestEvent;

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x060008E8 RID: 2280 RVA: 0x0001A00C File Offset: 0x0001820C
		// (remove) Token: 0x060008E9 RID: 2281 RVA: 0x0001A044 File Offset: 0x00018244
		public event PlayFabEvents.PlayFabResultEvent<ListUsersCharactersResult> OnGetAllUsersCharactersResultEvent;

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x060008EA RID: 2282 RVA: 0x0001A07C File Offset: 0x0001827C
		// (remove) Token: 0x060008EB RID: 2283 RVA: 0x0001A0B4 File Offset: 0x000182B4
		public event PlayFabEvents.PlayFabRequestEvent<GetCatalogItemsRequest> OnGetCatalogItemsRequestEvent;

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x060008EC RID: 2284 RVA: 0x0001A0EC File Offset: 0x000182EC
		// (remove) Token: 0x060008ED RID: 2285 RVA: 0x0001A124 File Offset: 0x00018324
		public event PlayFabEvents.PlayFabResultEvent<GetCatalogItemsResult> OnGetCatalogItemsResultEvent;

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x060008EE RID: 2286 RVA: 0x0001A15C File Offset: 0x0001835C
		// (remove) Token: 0x060008EF RID: 2287 RVA: 0x0001A194 File Offset: 0x00018394
		public event PlayFabEvents.PlayFabRequestEvent<GetCharacterDataRequest> OnGetCharacterDataRequestEvent;

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x060008F0 RID: 2288 RVA: 0x0001A1CC File Offset: 0x000183CC
		// (remove) Token: 0x060008F1 RID: 2289 RVA: 0x0001A204 File Offset: 0x00018404
		public event PlayFabEvents.PlayFabResultEvent<GetCharacterDataResult> OnGetCharacterDataResultEvent;

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x060008F2 RID: 2290 RVA: 0x0001A23C File Offset: 0x0001843C
		// (remove) Token: 0x060008F3 RID: 2291 RVA: 0x0001A274 File Offset: 0x00018474
		public event PlayFabEvents.PlayFabRequestEvent<GetCharacterInventoryRequest> OnGetCharacterInventoryRequestEvent;

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x060008F4 RID: 2292 RVA: 0x0001A2AC File Offset: 0x000184AC
		// (remove) Token: 0x060008F5 RID: 2293 RVA: 0x0001A2E4 File Offset: 0x000184E4
		public event PlayFabEvents.PlayFabResultEvent<GetCharacterInventoryResult> OnGetCharacterInventoryResultEvent;

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x060008F6 RID: 2294 RVA: 0x0001A31C File Offset: 0x0001851C
		// (remove) Token: 0x060008F7 RID: 2295 RVA: 0x0001A354 File Offset: 0x00018554
		public event PlayFabEvents.PlayFabRequestEvent<GetCharacterLeaderboardRequest> OnGetCharacterLeaderboardRequestEvent;

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x060008F8 RID: 2296 RVA: 0x0001A38C File Offset: 0x0001858C
		// (remove) Token: 0x060008F9 RID: 2297 RVA: 0x0001A3C4 File Offset: 0x000185C4
		public event PlayFabEvents.PlayFabResultEvent<GetCharacterLeaderboardResult> OnGetCharacterLeaderboardResultEvent;

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x060008FA RID: 2298 RVA: 0x0001A3FC File Offset: 0x000185FC
		// (remove) Token: 0x060008FB RID: 2299 RVA: 0x0001A434 File Offset: 0x00018634
		public event PlayFabEvents.PlayFabRequestEvent<GetCharacterDataRequest> OnGetCharacterReadOnlyDataRequestEvent;

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x060008FC RID: 2300 RVA: 0x0001A46C File Offset: 0x0001866C
		// (remove) Token: 0x060008FD RID: 2301 RVA: 0x0001A4A4 File Offset: 0x000186A4
		public event PlayFabEvents.PlayFabResultEvent<GetCharacterDataResult> OnGetCharacterReadOnlyDataResultEvent;

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x060008FE RID: 2302 RVA: 0x0001A4DC File Offset: 0x000186DC
		// (remove) Token: 0x060008FF RID: 2303 RVA: 0x0001A514 File Offset: 0x00018714
		public event PlayFabEvents.PlayFabRequestEvent<GetCharacterStatisticsRequest> OnGetCharacterStatisticsRequestEvent;

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x06000900 RID: 2304 RVA: 0x0001A54C File Offset: 0x0001874C
		// (remove) Token: 0x06000901 RID: 2305 RVA: 0x0001A584 File Offset: 0x00018784
		public event PlayFabEvents.PlayFabResultEvent<GetCharacterStatisticsResult> OnGetCharacterStatisticsResultEvent;

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x06000902 RID: 2306 RVA: 0x0001A5BC File Offset: 0x000187BC
		// (remove) Token: 0x06000903 RID: 2307 RVA: 0x0001A5F4 File Offset: 0x000187F4
		public event PlayFabEvents.PlayFabRequestEvent<GetContentDownloadUrlRequest> OnGetContentDownloadUrlRequestEvent;

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x06000904 RID: 2308 RVA: 0x0001A62C File Offset: 0x0001882C
		// (remove) Token: 0x06000905 RID: 2309 RVA: 0x0001A664 File Offset: 0x00018864
		public event PlayFabEvents.PlayFabResultEvent<GetContentDownloadUrlResult> OnGetContentDownloadUrlResultEvent;

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x06000906 RID: 2310 RVA: 0x0001A69C File Offset: 0x0001889C
		// (remove) Token: 0x06000907 RID: 2311 RVA: 0x0001A6D4 File Offset: 0x000188D4
		public event PlayFabEvents.PlayFabRequestEvent<CurrentGamesRequest> OnGetCurrentGamesRequestEvent;

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06000908 RID: 2312 RVA: 0x0001A70C File Offset: 0x0001890C
		// (remove) Token: 0x06000909 RID: 2313 RVA: 0x0001A744 File Offset: 0x00018944
		public event PlayFabEvents.PlayFabResultEvent<CurrentGamesResult> OnGetCurrentGamesResultEvent;

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x0600090A RID: 2314 RVA: 0x0001A77C File Offset: 0x0001897C
		// (remove) Token: 0x0600090B RID: 2315 RVA: 0x0001A7B4 File Offset: 0x000189B4
		public event PlayFabEvents.PlayFabRequestEvent<GetFriendLeaderboardRequest> OnGetFriendLeaderboardRequestEvent;

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x0600090C RID: 2316 RVA: 0x0001A7EC File Offset: 0x000189EC
		// (remove) Token: 0x0600090D RID: 2317 RVA: 0x0001A824 File Offset: 0x00018A24
		public event PlayFabEvents.PlayFabResultEvent<GetLeaderboardResult> OnGetFriendLeaderboardResultEvent;

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x0600090E RID: 2318 RVA: 0x0001A85C File Offset: 0x00018A5C
		// (remove) Token: 0x0600090F RID: 2319 RVA: 0x0001A894 File Offset: 0x00018A94
		public event PlayFabEvents.PlayFabRequestEvent<GetFriendLeaderboardAroundPlayerRequest> OnGetFriendLeaderboardAroundPlayerRequestEvent;

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x06000910 RID: 2320 RVA: 0x0001A8CC File Offset: 0x00018ACC
		// (remove) Token: 0x06000911 RID: 2321 RVA: 0x0001A904 File Offset: 0x00018B04
		public event PlayFabEvents.PlayFabResultEvent<GetFriendLeaderboardAroundPlayerResult> OnGetFriendLeaderboardAroundPlayerResultEvent;

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x06000912 RID: 2322 RVA: 0x0001A93C File Offset: 0x00018B3C
		// (remove) Token: 0x06000913 RID: 2323 RVA: 0x0001A974 File Offset: 0x00018B74
		public event PlayFabEvents.PlayFabRequestEvent<GetFriendsListRequest> OnGetFriendsListRequestEvent;

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x06000914 RID: 2324 RVA: 0x0001A9AC File Offset: 0x00018BAC
		// (remove) Token: 0x06000915 RID: 2325 RVA: 0x0001A9E4 File Offset: 0x00018BE4
		public event PlayFabEvents.PlayFabResultEvent<GetFriendsListResult> OnGetFriendsListResultEvent;

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x06000916 RID: 2326 RVA: 0x0001AA1C File Offset: 0x00018C1C
		// (remove) Token: 0x06000917 RID: 2327 RVA: 0x0001AA54 File Offset: 0x00018C54
		public event PlayFabEvents.PlayFabRequestEvent<GameServerRegionsRequest> OnGetGameServerRegionsRequestEvent;

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06000918 RID: 2328 RVA: 0x0001AA8C File Offset: 0x00018C8C
		// (remove) Token: 0x06000919 RID: 2329 RVA: 0x0001AAC4 File Offset: 0x00018CC4
		public event PlayFabEvents.PlayFabResultEvent<GameServerRegionsResult> OnGetGameServerRegionsResultEvent;

		// Token: 0x1400004E RID: 78
		// (add) Token: 0x0600091A RID: 2330 RVA: 0x0001AAFC File Offset: 0x00018CFC
		// (remove) Token: 0x0600091B RID: 2331 RVA: 0x0001AB34 File Offset: 0x00018D34
		public event PlayFabEvents.PlayFabRequestEvent<GetLeaderboardRequest> OnGetLeaderboardRequestEvent;

		// Token: 0x1400004F RID: 79
		// (add) Token: 0x0600091C RID: 2332 RVA: 0x0001AB6C File Offset: 0x00018D6C
		// (remove) Token: 0x0600091D RID: 2333 RVA: 0x0001ABA4 File Offset: 0x00018DA4
		public event PlayFabEvents.PlayFabResultEvent<GetLeaderboardResult> OnGetLeaderboardResultEvent;

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x0600091E RID: 2334 RVA: 0x0001ABDC File Offset: 0x00018DDC
		// (remove) Token: 0x0600091F RID: 2335 RVA: 0x0001AC14 File Offset: 0x00018E14
		public event PlayFabEvents.PlayFabRequestEvent<GetLeaderboardAroundCharacterRequest> OnGetLeaderboardAroundCharacterRequestEvent;

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x06000920 RID: 2336 RVA: 0x0001AC4C File Offset: 0x00018E4C
		// (remove) Token: 0x06000921 RID: 2337 RVA: 0x0001AC84 File Offset: 0x00018E84
		public event PlayFabEvents.PlayFabResultEvent<GetLeaderboardAroundCharacterResult> OnGetLeaderboardAroundCharacterResultEvent;

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x06000922 RID: 2338 RVA: 0x0001ACBC File Offset: 0x00018EBC
		// (remove) Token: 0x06000923 RID: 2339 RVA: 0x0001ACF4 File Offset: 0x00018EF4
		public event PlayFabEvents.PlayFabRequestEvent<GetLeaderboardAroundPlayerRequest> OnGetLeaderboardAroundPlayerRequestEvent;

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x06000924 RID: 2340 RVA: 0x0001AD2C File Offset: 0x00018F2C
		// (remove) Token: 0x06000925 RID: 2341 RVA: 0x0001AD64 File Offset: 0x00018F64
		public event PlayFabEvents.PlayFabResultEvent<GetLeaderboardAroundPlayerResult> OnGetLeaderboardAroundPlayerResultEvent;

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x06000926 RID: 2342 RVA: 0x0001AD9C File Offset: 0x00018F9C
		// (remove) Token: 0x06000927 RID: 2343 RVA: 0x0001ADD4 File Offset: 0x00018FD4
		public event PlayFabEvents.PlayFabRequestEvent<GetLeaderboardForUsersCharactersRequest> OnGetLeaderboardForUserCharactersRequestEvent;

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x06000928 RID: 2344 RVA: 0x0001AE0C File Offset: 0x0001900C
		// (remove) Token: 0x06000929 RID: 2345 RVA: 0x0001AE44 File Offset: 0x00019044
		public event PlayFabEvents.PlayFabResultEvent<GetLeaderboardForUsersCharactersResult> OnGetLeaderboardForUserCharactersResultEvent;

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x0600092A RID: 2346 RVA: 0x0001AE7C File Offset: 0x0001907C
		// (remove) Token: 0x0600092B RID: 2347 RVA: 0x0001AEB4 File Offset: 0x000190B4
		public event PlayFabEvents.PlayFabRequestEvent<GetPaymentTokenRequest> OnGetPaymentTokenRequestEvent;

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x0600092C RID: 2348 RVA: 0x0001AEEC File Offset: 0x000190EC
		// (remove) Token: 0x0600092D RID: 2349 RVA: 0x0001AF24 File Offset: 0x00019124
		public event PlayFabEvents.PlayFabResultEvent<GetPaymentTokenResult> OnGetPaymentTokenResultEvent;

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x0600092E RID: 2350 RVA: 0x0001AF5C File Offset: 0x0001915C
		// (remove) Token: 0x0600092F RID: 2351 RVA: 0x0001AF94 File Offset: 0x00019194
		public event PlayFabEvents.PlayFabRequestEvent<GetPhotonAuthenticationTokenRequest> OnGetPhotonAuthenticationTokenRequestEvent;

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x06000930 RID: 2352 RVA: 0x0001AFCC File Offset: 0x000191CC
		// (remove) Token: 0x06000931 RID: 2353 RVA: 0x0001B004 File Offset: 0x00019204
		public event PlayFabEvents.PlayFabResultEvent<GetPhotonAuthenticationTokenResult> OnGetPhotonAuthenticationTokenResultEvent;

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06000932 RID: 2354 RVA: 0x0001B03C File Offset: 0x0001923C
		// (remove) Token: 0x06000933 RID: 2355 RVA: 0x0001B074 File Offset: 0x00019274
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayerCombinedInfoRequest> OnGetPlayerCombinedInfoRequestEvent;

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06000934 RID: 2356 RVA: 0x0001B0AC File Offset: 0x000192AC
		// (remove) Token: 0x06000935 RID: 2357 RVA: 0x0001B0E4 File Offset: 0x000192E4
		public event PlayFabEvents.PlayFabResultEvent<GetPlayerCombinedInfoResult> OnGetPlayerCombinedInfoResultEvent;

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06000936 RID: 2358 RVA: 0x0001B11C File Offset: 0x0001931C
		// (remove) Token: 0x06000937 RID: 2359 RVA: 0x0001B154 File Offset: 0x00019354
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayerProfileRequest> OnGetPlayerProfileRequestEvent;

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x06000938 RID: 2360 RVA: 0x0001B18C File Offset: 0x0001938C
		// (remove) Token: 0x06000939 RID: 2361 RVA: 0x0001B1C4 File Offset: 0x000193C4
		public event PlayFabEvents.PlayFabResultEvent<GetPlayerProfileResult> OnGetPlayerProfileResultEvent;

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x0600093A RID: 2362 RVA: 0x0001B1FC File Offset: 0x000193FC
		// (remove) Token: 0x0600093B RID: 2363 RVA: 0x0001B234 File Offset: 0x00019434
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayerSegmentsRequest> OnGetPlayerSegmentsRequestEvent;

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x0600093C RID: 2364 RVA: 0x0001B26C File Offset: 0x0001946C
		// (remove) Token: 0x0600093D RID: 2365 RVA: 0x0001B2A4 File Offset: 0x000194A4
		public event PlayFabEvents.PlayFabResultEvent<GetPlayerSegmentsResult> OnGetPlayerSegmentsResultEvent;

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x0600093E RID: 2366 RVA: 0x0001B2DC File Offset: 0x000194DC
		// (remove) Token: 0x0600093F RID: 2367 RVA: 0x0001B314 File Offset: 0x00019514
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayerStatisticsRequest> OnGetPlayerStatisticsRequestEvent;

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x06000940 RID: 2368 RVA: 0x0001B34C File Offset: 0x0001954C
		// (remove) Token: 0x06000941 RID: 2369 RVA: 0x0001B384 File Offset: 0x00019584
		public event PlayFabEvents.PlayFabResultEvent<GetPlayerStatisticsResult> OnGetPlayerStatisticsResultEvent;

		// Token: 0x14000062 RID: 98
		// (add) Token: 0x06000942 RID: 2370 RVA: 0x0001B3BC File Offset: 0x000195BC
		// (remove) Token: 0x06000943 RID: 2371 RVA: 0x0001B3F4 File Offset: 0x000195F4
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayerStatisticVersionsRequest> OnGetPlayerStatisticVersionsRequestEvent;

		// Token: 0x14000063 RID: 99
		// (add) Token: 0x06000944 RID: 2372 RVA: 0x0001B42C File Offset: 0x0001962C
		// (remove) Token: 0x06000945 RID: 2373 RVA: 0x0001B464 File Offset: 0x00019664
		public event PlayFabEvents.PlayFabResultEvent<GetPlayerStatisticVersionsResult> OnGetPlayerStatisticVersionsResultEvent;

		// Token: 0x14000064 RID: 100
		// (add) Token: 0x06000946 RID: 2374 RVA: 0x0001B49C File Offset: 0x0001969C
		// (remove) Token: 0x06000947 RID: 2375 RVA: 0x0001B4D4 File Offset: 0x000196D4
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayerTagsRequest> OnGetPlayerTagsRequestEvent;

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x06000948 RID: 2376 RVA: 0x0001B50C File Offset: 0x0001970C
		// (remove) Token: 0x06000949 RID: 2377 RVA: 0x0001B544 File Offset: 0x00019744
		public event PlayFabEvents.PlayFabResultEvent<GetPlayerTagsResult> OnGetPlayerTagsResultEvent;

		// Token: 0x14000066 RID: 102
		// (add) Token: 0x0600094A RID: 2378 RVA: 0x0001B57C File Offset: 0x0001977C
		// (remove) Token: 0x0600094B RID: 2379 RVA: 0x0001B5B4 File Offset: 0x000197B4
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayerTradesRequest> OnGetPlayerTradesRequestEvent;

		// Token: 0x14000067 RID: 103
		// (add) Token: 0x0600094C RID: 2380 RVA: 0x0001B5EC File Offset: 0x000197EC
		// (remove) Token: 0x0600094D RID: 2381 RVA: 0x0001B624 File Offset: 0x00019824
		public event PlayFabEvents.PlayFabResultEvent<GetPlayerTradesResponse> OnGetPlayerTradesResultEvent;

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x0600094E RID: 2382 RVA: 0x0001B65C File Offset: 0x0001985C
		// (remove) Token: 0x0600094F RID: 2383 RVA: 0x0001B694 File Offset: 0x00019894
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromFacebookIDsRequest> OnGetPlayFabIDsFromFacebookIDsRequestEvent;

		// Token: 0x14000069 RID: 105
		// (add) Token: 0x06000950 RID: 2384 RVA: 0x0001B6CC File Offset: 0x000198CC
		// (remove) Token: 0x06000951 RID: 2385 RVA: 0x0001B704 File Offset: 0x00019904
		public event PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromFacebookIDsResult> OnGetPlayFabIDsFromFacebookIDsResultEvent;

		// Token: 0x1400006A RID: 106
		// (add) Token: 0x06000952 RID: 2386 RVA: 0x0001B73C File Offset: 0x0001993C
		// (remove) Token: 0x06000953 RID: 2387 RVA: 0x0001B774 File Offset: 0x00019974
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromFacebookInstantGamesIdsRequest> OnGetPlayFabIDsFromFacebookInstantGamesIdsRequestEvent;

		// Token: 0x1400006B RID: 107
		// (add) Token: 0x06000954 RID: 2388 RVA: 0x0001B7AC File Offset: 0x000199AC
		// (remove) Token: 0x06000955 RID: 2389 RVA: 0x0001B7E4 File Offset: 0x000199E4
		public event PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromFacebookInstantGamesIdsResult> OnGetPlayFabIDsFromFacebookInstantGamesIdsResultEvent;

		// Token: 0x1400006C RID: 108
		// (add) Token: 0x06000956 RID: 2390 RVA: 0x0001B81C File Offset: 0x00019A1C
		// (remove) Token: 0x06000957 RID: 2391 RVA: 0x0001B854 File Offset: 0x00019A54
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromGameCenterIDsRequest> OnGetPlayFabIDsFromGameCenterIDsRequestEvent;

		// Token: 0x1400006D RID: 109
		// (add) Token: 0x06000958 RID: 2392 RVA: 0x0001B88C File Offset: 0x00019A8C
		// (remove) Token: 0x06000959 RID: 2393 RVA: 0x0001B8C4 File Offset: 0x00019AC4
		public event PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromGameCenterIDsResult> OnGetPlayFabIDsFromGameCenterIDsResultEvent;

		// Token: 0x1400006E RID: 110
		// (add) Token: 0x0600095A RID: 2394 RVA: 0x0001B8FC File Offset: 0x00019AFC
		// (remove) Token: 0x0600095B RID: 2395 RVA: 0x0001B934 File Offset: 0x00019B34
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromGenericIDsRequest> OnGetPlayFabIDsFromGenericIDsRequestEvent;

		// Token: 0x1400006F RID: 111
		// (add) Token: 0x0600095C RID: 2396 RVA: 0x0001B96C File Offset: 0x00019B6C
		// (remove) Token: 0x0600095D RID: 2397 RVA: 0x0001B9A4 File Offset: 0x00019BA4
		public event PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromGenericIDsResult> OnGetPlayFabIDsFromGenericIDsResultEvent;

		// Token: 0x14000070 RID: 112
		// (add) Token: 0x0600095E RID: 2398 RVA: 0x0001B9DC File Offset: 0x00019BDC
		// (remove) Token: 0x0600095F RID: 2399 RVA: 0x0001BA14 File Offset: 0x00019C14
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromGoogleIDsRequest> OnGetPlayFabIDsFromGoogleIDsRequestEvent;

		// Token: 0x14000071 RID: 113
		// (add) Token: 0x06000960 RID: 2400 RVA: 0x0001BA4C File Offset: 0x00019C4C
		// (remove) Token: 0x06000961 RID: 2401 RVA: 0x0001BA84 File Offset: 0x00019C84
		public event PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromGoogleIDsResult> OnGetPlayFabIDsFromGoogleIDsResultEvent;

		// Token: 0x14000072 RID: 114
		// (add) Token: 0x06000962 RID: 2402 RVA: 0x0001BABC File Offset: 0x00019CBC
		// (remove) Token: 0x06000963 RID: 2403 RVA: 0x0001BAF4 File Offset: 0x00019CF4
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest> OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsRequestEvent;

		// Token: 0x14000073 RID: 115
		// (add) Token: 0x06000964 RID: 2404 RVA: 0x0001BB2C File Offset: 0x00019D2C
		// (remove) Token: 0x06000965 RID: 2405 RVA: 0x0001BB64 File Offset: 0x00019D64
		public event PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult> OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsResultEvent;

		// Token: 0x14000074 RID: 116
		// (add) Token: 0x06000966 RID: 2406 RVA: 0x0001BB9C File Offset: 0x00019D9C
		// (remove) Token: 0x06000967 RID: 2407 RVA: 0x0001BBD4 File Offset: 0x00019DD4
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromKongregateIDsRequest> OnGetPlayFabIDsFromKongregateIDsRequestEvent;

		// Token: 0x14000075 RID: 117
		// (add) Token: 0x06000968 RID: 2408 RVA: 0x0001BC0C File Offset: 0x00019E0C
		// (remove) Token: 0x06000969 RID: 2409 RVA: 0x0001BC44 File Offset: 0x00019E44
		public event PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromKongregateIDsResult> OnGetPlayFabIDsFromKongregateIDsResultEvent;

		// Token: 0x14000076 RID: 118
		// (add) Token: 0x0600096A RID: 2410 RVA: 0x0001BC7C File Offset: 0x00019E7C
		// (remove) Token: 0x0600096B RID: 2411 RVA: 0x0001BCB4 File Offset: 0x00019EB4
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromNintendoServiceAccountIdsRequest> OnGetPlayFabIDsFromNintendoServiceAccountIdsRequestEvent;

		// Token: 0x14000077 RID: 119
		// (add) Token: 0x0600096C RID: 2412 RVA: 0x0001BCEC File Offset: 0x00019EEC
		// (remove) Token: 0x0600096D RID: 2413 RVA: 0x0001BD24 File Offset: 0x00019F24
		public event PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromNintendoServiceAccountIdsResult> OnGetPlayFabIDsFromNintendoServiceAccountIdsResultEvent;

		// Token: 0x14000078 RID: 120
		// (add) Token: 0x0600096E RID: 2414 RVA: 0x0001BD5C File Offset: 0x00019F5C
		// (remove) Token: 0x0600096F RID: 2415 RVA: 0x0001BD94 File Offset: 0x00019F94
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest> OnGetPlayFabIDsFromNintendoSwitchDeviceIdsRequestEvent;

		// Token: 0x14000079 RID: 121
		// (add) Token: 0x06000970 RID: 2416 RVA: 0x0001BDCC File Offset: 0x00019FCC
		// (remove) Token: 0x06000971 RID: 2417 RVA: 0x0001BE04 File Offset: 0x0001A004
		public event PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult> OnGetPlayFabIDsFromNintendoSwitchDeviceIdsResultEvent;

		// Token: 0x1400007A RID: 122
		// (add) Token: 0x06000972 RID: 2418 RVA: 0x0001BE3C File Offset: 0x0001A03C
		// (remove) Token: 0x06000973 RID: 2419 RVA: 0x0001BE74 File Offset: 0x0001A074
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromPSNAccountIDsRequest> OnGetPlayFabIDsFromPSNAccountIDsRequestEvent;

		// Token: 0x1400007B RID: 123
		// (add) Token: 0x06000974 RID: 2420 RVA: 0x0001BEAC File Offset: 0x0001A0AC
		// (remove) Token: 0x06000975 RID: 2421 RVA: 0x0001BEE4 File Offset: 0x0001A0E4
		public event PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromPSNAccountIDsResult> OnGetPlayFabIDsFromPSNAccountIDsResultEvent;

		// Token: 0x1400007C RID: 124
		// (add) Token: 0x06000976 RID: 2422 RVA: 0x0001BF1C File Offset: 0x0001A11C
		// (remove) Token: 0x06000977 RID: 2423 RVA: 0x0001BF54 File Offset: 0x0001A154
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromSteamIDsRequest> OnGetPlayFabIDsFromSteamIDsRequestEvent;

		// Token: 0x1400007D RID: 125
		// (add) Token: 0x06000978 RID: 2424 RVA: 0x0001BF8C File Offset: 0x0001A18C
		// (remove) Token: 0x06000979 RID: 2425 RVA: 0x0001BFC4 File Offset: 0x0001A1C4
		public event PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromSteamIDsResult> OnGetPlayFabIDsFromSteamIDsResultEvent;

		// Token: 0x1400007E RID: 126
		// (add) Token: 0x0600097A RID: 2426 RVA: 0x0001BFFC File Offset: 0x0001A1FC
		// (remove) Token: 0x0600097B RID: 2427 RVA: 0x0001C034 File Offset: 0x0001A234
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromTwitchIDsRequest> OnGetPlayFabIDsFromTwitchIDsRequestEvent;

		// Token: 0x1400007F RID: 127
		// (add) Token: 0x0600097C RID: 2428 RVA: 0x0001C06C File Offset: 0x0001A26C
		// (remove) Token: 0x0600097D RID: 2429 RVA: 0x0001C0A4 File Offset: 0x0001A2A4
		public event PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromTwitchIDsResult> OnGetPlayFabIDsFromTwitchIDsResultEvent;

		// Token: 0x14000080 RID: 128
		// (add) Token: 0x0600097E RID: 2430 RVA: 0x0001C0DC File Offset: 0x0001A2DC
		// (remove) Token: 0x0600097F RID: 2431 RVA: 0x0001C114 File Offset: 0x0001A314
		public event PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromXboxLiveIDsRequest> OnGetPlayFabIDsFromXboxLiveIDsRequestEvent;

		// Token: 0x14000081 RID: 129
		// (add) Token: 0x06000980 RID: 2432 RVA: 0x0001C14C File Offset: 0x0001A34C
		// (remove) Token: 0x06000981 RID: 2433 RVA: 0x0001C184 File Offset: 0x0001A384
		public event PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromXboxLiveIDsResult> OnGetPlayFabIDsFromXboxLiveIDsResultEvent;

		// Token: 0x14000082 RID: 130
		// (add) Token: 0x06000982 RID: 2434 RVA: 0x0001C1BC File Offset: 0x0001A3BC
		// (remove) Token: 0x06000983 RID: 2435 RVA: 0x0001C1F4 File Offset: 0x0001A3F4
		public event PlayFabEvents.PlayFabRequestEvent<GetPublisherDataRequest> OnGetPublisherDataRequestEvent;

		// Token: 0x14000083 RID: 131
		// (add) Token: 0x06000984 RID: 2436 RVA: 0x0001C22C File Offset: 0x0001A42C
		// (remove) Token: 0x06000985 RID: 2437 RVA: 0x0001C264 File Offset: 0x0001A464
		public event PlayFabEvents.PlayFabResultEvent<GetPublisherDataResult> OnGetPublisherDataResultEvent;

		// Token: 0x14000084 RID: 132
		// (add) Token: 0x06000986 RID: 2438 RVA: 0x0001C29C File Offset: 0x0001A49C
		// (remove) Token: 0x06000987 RID: 2439 RVA: 0x0001C2D4 File Offset: 0x0001A4D4
		public event PlayFabEvents.PlayFabRequestEvent<GetPurchaseRequest> OnGetPurchaseRequestEvent;

		// Token: 0x14000085 RID: 133
		// (add) Token: 0x06000988 RID: 2440 RVA: 0x0001C30C File Offset: 0x0001A50C
		// (remove) Token: 0x06000989 RID: 2441 RVA: 0x0001C344 File Offset: 0x0001A544
		public event PlayFabEvents.PlayFabResultEvent<GetPurchaseResult> OnGetPurchaseResultEvent;

		// Token: 0x14000086 RID: 134
		// (add) Token: 0x0600098A RID: 2442 RVA: 0x0001C37C File Offset: 0x0001A57C
		// (remove) Token: 0x0600098B RID: 2443 RVA: 0x0001C3B4 File Offset: 0x0001A5B4
		public event PlayFabEvents.PlayFabRequestEvent<GetSharedGroupDataRequest> OnGetSharedGroupDataRequestEvent;

		// Token: 0x14000087 RID: 135
		// (add) Token: 0x0600098C RID: 2444 RVA: 0x0001C3EC File Offset: 0x0001A5EC
		// (remove) Token: 0x0600098D RID: 2445 RVA: 0x0001C424 File Offset: 0x0001A624
		public event PlayFabEvents.PlayFabResultEvent<GetSharedGroupDataResult> OnGetSharedGroupDataResultEvent;

		// Token: 0x14000088 RID: 136
		// (add) Token: 0x0600098E RID: 2446 RVA: 0x0001C45C File Offset: 0x0001A65C
		// (remove) Token: 0x0600098F RID: 2447 RVA: 0x0001C494 File Offset: 0x0001A694
		public event PlayFabEvents.PlayFabRequestEvent<GetStoreItemsRequest> OnGetStoreItemsRequestEvent;

		// Token: 0x14000089 RID: 137
		// (add) Token: 0x06000990 RID: 2448 RVA: 0x0001C4CC File Offset: 0x0001A6CC
		// (remove) Token: 0x06000991 RID: 2449 RVA: 0x0001C504 File Offset: 0x0001A704
		public event PlayFabEvents.PlayFabResultEvent<GetStoreItemsResult> OnGetStoreItemsResultEvent;

		// Token: 0x1400008A RID: 138
		// (add) Token: 0x06000992 RID: 2450 RVA: 0x0001C53C File Offset: 0x0001A73C
		// (remove) Token: 0x06000993 RID: 2451 RVA: 0x0001C574 File Offset: 0x0001A774
		public event PlayFabEvents.PlayFabRequestEvent<GetTimeRequest> OnGetTimeRequestEvent;

		// Token: 0x1400008B RID: 139
		// (add) Token: 0x06000994 RID: 2452 RVA: 0x0001C5AC File Offset: 0x0001A7AC
		// (remove) Token: 0x06000995 RID: 2453 RVA: 0x0001C5E4 File Offset: 0x0001A7E4
		public event PlayFabEvents.PlayFabResultEvent<GetTimeResult> OnGetTimeResultEvent;

		// Token: 0x1400008C RID: 140
		// (add) Token: 0x06000996 RID: 2454 RVA: 0x0001C61C File Offset: 0x0001A81C
		// (remove) Token: 0x06000997 RID: 2455 RVA: 0x0001C654 File Offset: 0x0001A854
		public event PlayFabEvents.PlayFabRequestEvent<GetTitleDataRequest> OnGetTitleDataRequestEvent;

		// Token: 0x1400008D RID: 141
		// (add) Token: 0x06000998 RID: 2456 RVA: 0x0001C68C File Offset: 0x0001A88C
		// (remove) Token: 0x06000999 RID: 2457 RVA: 0x0001C6C4 File Offset: 0x0001A8C4
		public event PlayFabEvents.PlayFabResultEvent<GetTitleDataResult> OnGetTitleDataResultEvent;

		// Token: 0x1400008E RID: 142
		// (add) Token: 0x0600099A RID: 2458 RVA: 0x0001C6FC File Offset: 0x0001A8FC
		// (remove) Token: 0x0600099B RID: 2459 RVA: 0x0001C734 File Offset: 0x0001A934
		public event PlayFabEvents.PlayFabRequestEvent<GetTitleNewsRequest> OnGetTitleNewsRequestEvent;

		// Token: 0x1400008F RID: 143
		// (add) Token: 0x0600099C RID: 2460 RVA: 0x0001C76C File Offset: 0x0001A96C
		// (remove) Token: 0x0600099D RID: 2461 RVA: 0x0001C7A4 File Offset: 0x0001A9A4
		public event PlayFabEvents.PlayFabResultEvent<GetTitleNewsResult> OnGetTitleNewsResultEvent;

		// Token: 0x14000090 RID: 144
		// (add) Token: 0x0600099E RID: 2462 RVA: 0x0001C7DC File Offset: 0x0001A9DC
		// (remove) Token: 0x0600099F RID: 2463 RVA: 0x0001C814 File Offset: 0x0001AA14
		public event PlayFabEvents.PlayFabRequestEvent<GetTitlePublicKeyRequest> OnGetTitlePublicKeyRequestEvent;

		// Token: 0x14000091 RID: 145
		// (add) Token: 0x060009A0 RID: 2464 RVA: 0x0001C84C File Offset: 0x0001AA4C
		// (remove) Token: 0x060009A1 RID: 2465 RVA: 0x0001C884 File Offset: 0x0001AA84
		public event PlayFabEvents.PlayFabResultEvent<GetTitlePublicKeyResult> OnGetTitlePublicKeyResultEvent;

		// Token: 0x14000092 RID: 146
		// (add) Token: 0x060009A2 RID: 2466 RVA: 0x0001C8BC File Offset: 0x0001AABC
		// (remove) Token: 0x060009A3 RID: 2467 RVA: 0x0001C8F4 File Offset: 0x0001AAF4
		public event PlayFabEvents.PlayFabRequestEvent<GetTradeStatusRequest> OnGetTradeStatusRequestEvent;

		// Token: 0x14000093 RID: 147
		// (add) Token: 0x060009A4 RID: 2468 RVA: 0x0001C92C File Offset: 0x0001AB2C
		// (remove) Token: 0x060009A5 RID: 2469 RVA: 0x0001C964 File Offset: 0x0001AB64
		public event PlayFabEvents.PlayFabResultEvent<GetTradeStatusResponse> OnGetTradeStatusResultEvent;

		// Token: 0x14000094 RID: 148
		// (add) Token: 0x060009A6 RID: 2470 RVA: 0x0001C99C File Offset: 0x0001AB9C
		// (remove) Token: 0x060009A7 RID: 2471 RVA: 0x0001C9D4 File Offset: 0x0001ABD4
		public event PlayFabEvents.PlayFabRequestEvent<GetUserDataRequest> OnGetUserDataRequestEvent;

		// Token: 0x14000095 RID: 149
		// (add) Token: 0x060009A8 RID: 2472 RVA: 0x0001CA0C File Offset: 0x0001AC0C
		// (remove) Token: 0x060009A9 RID: 2473 RVA: 0x0001CA44 File Offset: 0x0001AC44
		public event PlayFabEvents.PlayFabResultEvent<GetUserDataResult> OnGetUserDataResultEvent;

		// Token: 0x14000096 RID: 150
		// (add) Token: 0x060009AA RID: 2474 RVA: 0x0001CA7C File Offset: 0x0001AC7C
		// (remove) Token: 0x060009AB RID: 2475 RVA: 0x0001CAB4 File Offset: 0x0001ACB4
		public event PlayFabEvents.PlayFabRequestEvent<GetUserInventoryRequest> OnGetUserInventoryRequestEvent;

		// Token: 0x14000097 RID: 151
		// (add) Token: 0x060009AC RID: 2476 RVA: 0x0001CAEC File Offset: 0x0001ACEC
		// (remove) Token: 0x060009AD RID: 2477 RVA: 0x0001CB24 File Offset: 0x0001AD24
		public event PlayFabEvents.PlayFabResultEvent<GetUserInventoryResult> OnGetUserInventoryResultEvent;

		// Token: 0x14000098 RID: 152
		// (add) Token: 0x060009AE RID: 2478 RVA: 0x0001CB5C File Offset: 0x0001AD5C
		// (remove) Token: 0x060009AF RID: 2479 RVA: 0x0001CB94 File Offset: 0x0001AD94
		public event PlayFabEvents.PlayFabRequestEvent<GetUserDataRequest> OnGetUserPublisherDataRequestEvent;

		// Token: 0x14000099 RID: 153
		// (add) Token: 0x060009B0 RID: 2480 RVA: 0x0001CBCC File Offset: 0x0001ADCC
		// (remove) Token: 0x060009B1 RID: 2481 RVA: 0x0001CC04 File Offset: 0x0001AE04
		public event PlayFabEvents.PlayFabResultEvent<GetUserDataResult> OnGetUserPublisherDataResultEvent;

		// Token: 0x1400009A RID: 154
		// (add) Token: 0x060009B2 RID: 2482 RVA: 0x0001CC3C File Offset: 0x0001AE3C
		// (remove) Token: 0x060009B3 RID: 2483 RVA: 0x0001CC74 File Offset: 0x0001AE74
		public event PlayFabEvents.PlayFabRequestEvent<GetUserDataRequest> OnGetUserPublisherReadOnlyDataRequestEvent;

		// Token: 0x1400009B RID: 155
		// (add) Token: 0x060009B4 RID: 2484 RVA: 0x0001CCAC File Offset: 0x0001AEAC
		// (remove) Token: 0x060009B5 RID: 2485 RVA: 0x0001CCE4 File Offset: 0x0001AEE4
		public event PlayFabEvents.PlayFabResultEvent<GetUserDataResult> OnGetUserPublisherReadOnlyDataResultEvent;

		// Token: 0x1400009C RID: 156
		// (add) Token: 0x060009B6 RID: 2486 RVA: 0x0001CD1C File Offset: 0x0001AF1C
		// (remove) Token: 0x060009B7 RID: 2487 RVA: 0x0001CD54 File Offset: 0x0001AF54
		public event PlayFabEvents.PlayFabRequestEvent<GetUserDataRequest> OnGetUserReadOnlyDataRequestEvent;

		// Token: 0x1400009D RID: 157
		// (add) Token: 0x060009B8 RID: 2488 RVA: 0x0001CD8C File Offset: 0x0001AF8C
		// (remove) Token: 0x060009B9 RID: 2489 RVA: 0x0001CDC4 File Offset: 0x0001AFC4
		public event PlayFabEvents.PlayFabResultEvent<GetUserDataResult> OnGetUserReadOnlyDataResultEvent;

		// Token: 0x1400009E RID: 158
		// (add) Token: 0x060009BA RID: 2490 RVA: 0x0001CDFC File Offset: 0x0001AFFC
		// (remove) Token: 0x060009BB RID: 2491 RVA: 0x0001CE34 File Offset: 0x0001B034
		public event PlayFabEvents.PlayFabRequestEvent<GrantCharacterToUserRequest> OnGrantCharacterToUserRequestEvent;

		// Token: 0x1400009F RID: 159
		// (add) Token: 0x060009BC RID: 2492 RVA: 0x0001CE6C File Offset: 0x0001B06C
		// (remove) Token: 0x060009BD RID: 2493 RVA: 0x0001CEA4 File Offset: 0x0001B0A4
		public event PlayFabEvents.PlayFabResultEvent<GrantCharacterToUserResult> OnGrantCharacterToUserResultEvent;

		// Token: 0x140000A0 RID: 160
		// (add) Token: 0x060009BE RID: 2494 RVA: 0x0001CEDC File Offset: 0x0001B0DC
		// (remove) Token: 0x060009BF RID: 2495 RVA: 0x0001CF14 File Offset: 0x0001B114
		public event PlayFabEvents.PlayFabRequestEvent<LinkAndroidDeviceIDRequest> OnLinkAndroidDeviceIDRequestEvent;

		// Token: 0x140000A1 RID: 161
		// (add) Token: 0x060009C0 RID: 2496 RVA: 0x0001CF4C File Offset: 0x0001B14C
		// (remove) Token: 0x060009C1 RID: 2497 RVA: 0x0001CF84 File Offset: 0x0001B184
		public event PlayFabEvents.PlayFabResultEvent<LinkAndroidDeviceIDResult> OnLinkAndroidDeviceIDResultEvent;

		// Token: 0x140000A2 RID: 162
		// (add) Token: 0x060009C2 RID: 2498 RVA: 0x0001CFBC File Offset: 0x0001B1BC
		// (remove) Token: 0x060009C3 RID: 2499 RVA: 0x0001CFF4 File Offset: 0x0001B1F4
		public event PlayFabEvents.PlayFabRequestEvent<LinkAppleRequest> OnLinkAppleRequestEvent;

		// Token: 0x140000A3 RID: 163
		// (add) Token: 0x060009C4 RID: 2500 RVA: 0x0001D02C File Offset: 0x0001B22C
		// (remove) Token: 0x060009C5 RID: 2501 RVA: 0x0001D064 File Offset: 0x0001B264
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResult> OnLinkAppleResultEvent;

		// Token: 0x140000A4 RID: 164
		// (add) Token: 0x060009C6 RID: 2502 RVA: 0x0001D09C File Offset: 0x0001B29C
		// (remove) Token: 0x060009C7 RID: 2503 RVA: 0x0001D0D4 File Offset: 0x0001B2D4
		public event PlayFabEvents.PlayFabRequestEvent<LinkCustomIDRequest> OnLinkCustomIDRequestEvent;

		// Token: 0x140000A5 RID: 165
		// (add) Token: 0x060009C8 RID: 2504 RVA: 0x0001D10C File Offset: 0x0001B30C
		// (remove) Token: 0x060009C9 RID: 2505 RVA: 0x0001D144 File Offset: 0x0001B344
		public event PlayFabEvents.PlayFabResultEvent<LinkCustomIDResult> OnLinkCustomIDResultEvent;

		// Token: 0x140000A6 RID: 166
		// (add) Token: 0x060009CA RID: 2506 RVA: 0x0001D17C File Offset: 0x0001B37C
		// (remove) Token: 0x060009CB RID: 2507 RVA: 0x0001D1B4 File Offset: 0x0001B3B4
		public event PlayFabEvents.PlayFabRequestEvent<LinkFacebookAccountRequest> OnLinkFacebookAccountRequestEvent;

		// Token: 0x140000A7 RID: 167
		// (add) Token: 0x060009CC RID: 2508 RVA: 0x0001D1EC File Offset: 0x0001B3EC
		// (remove) Token: 0x060009CD RID: 2509 RVA: 0x0001D224 File Offset: 0x0001B424
		public event PlayFabEvents.PlayFabResultEvent<LinkFacebookAccountResult> OnLinkFacebookAccountResultEvent;

		// Token: 0x140000A8 RID: 168
		// (add) Token: 0x060009CE RID: 2510 RVA: 0x0001D25C File Offset: 0x0001B45C
		// (remove) Token: 0x060009CF RID: 2511 RVA: 0x0001D294 File Offset: 0x0001B494
		public event PlayFabEvents.PlayFabRequestEvent<LinkFacebookInstantGamesIdRequest> OnLinkFacebookInstantGamesIdRequestEvent;

		// Token: 0x140000A9 RID: 169
		// (add) Token: 0x060009D0 RID: 2512 RVA: 0x0001D2CC File Offset: 0x0001B4CC
		// (remove) Token: 0x060009D1 RID: 2513 RVA: 0x0001D304 File Offset: 0x0001B504
		public event PlayFabEvents.PlayFabResultEvent<LinkFacebookInstantGamesIdResult> OnLinkFacebookInstantGamesIdResultEvent;

		// Token: 0x140000AA RID: 170
		// (add) Token: 0x060009D2 RID: 2514 RVA: 0x0001D33C File Offset: 0x0001B53C
		// (remove) Token: 0x060009D3 RID: 2515 RVA: 0x0001D374 File Offset: 0x0001B574
		public event PlayFabEvents.PlayFabRequestEvent<LinkGameCenterAccountRequest> OnLinkGameCenterAccountRequestEvent;

		// Token: 0x140000AB RID: 171
		// (add) Token: 0x060009D4 RID: 2516 RVA: 0x0001D3AC File Offset: 0x0001B5AC
		// (remove) Token: 0x060009D5 RID: 2517 RVA: 0x0001D3E4 File Offset: 0x0001B5E4
		public event PlayFabEvents.PlayFabResultEvent<LinkGameCenterAccountResult> OnLinkGameCenterAccountResultEvent;

		// Token: 0x140000AC RID: 172
		// (add) Token: 0x060009D6 RID: 2518 RVA: 0x0001D41C File Offset: 0x0001B61C
		// (remove) Token: 0x060009D7 RID: 2519 RVA: 0x0001D454 File Offset: 0x0001B654
		public event PlayFabEvents.PlayFabRequestEvent<LinkGoogleAccountRequest> OnLinkGoogleAccountRequestEvent;

		// Token: 0x140000AD RID: 173
		// (add) Token: 0x060009D8 RID: 2520 RVA: 0x0001D48C File Offset: 0x0001B68C
		// (remove) Token: 0x060009D9 RID: 2521 RVA: 0x0001D4C4 File Offset: 0x0001B6C4
		public event PlayFabEvents.PlayFabResultEvent<LinkGoogleAccountResult> OnLinkGoogleAccountResultEvent;

		// Token: 0x140000AE RID: 174
		// (add) Token: 0x060009DA RID: 2522 RVA: 0x0001D4FC File Offset: 0x0001B6FC
		// (remove) Token: 0x060009DB RID: 2523 RVA: 0x0001D534 File Offset: 0x0001B734
		public event PlayFabEvents.PlayFabRequestEvent<LinkGooglePlayGamesServicesAccountRequest> OnLinkGooglePlayGamesServicesAccountRequestEvent;

		// Token: 0x140000AF RID: 175
		// (add) Token: 0x060009DC RID: 2524 RVA: 0x0001D56C File Offset: 0x0001B76C
		// (remove) Token: 0x060009DD RID: 2525 RVA: 0x0001D5A4 File Offset: 0x0001B7A4
		public event PlayFabEvents.PlayFabResultEvent<LinkGooglePlayGamesServicesAccountResult> OnLinkGooglePlayGamesServicesAccountResultEvent;

		// Token: 0x140000B0 RID: 176
		// (add) Token: 0x060009DE RID: 2526 RVA: 0x0001D5DC File Offset: 0x0001B7DC
		// (remove) Token: 0x060009DF RID: 2527 RVA: 0x0001D614 File Offset: 0x0001B814
		public event PlayFabEvents.PlayFabRequestEvent<LinkIOSDeviceIDRequest> OnLinkIOSDeviceIDRequestEvent;

		// Token: 0x140000B1 RID: 177
		// (add) Token: 0x060009E0 RID: 2528 RVA: 0x0001D64C File Offset: 0x0001B84C
		// (remove) Token: 0x060009E1 RID: 2529 RVA: 0x0001D684 File Offset: 0x0001B884
		public event PlayFabEvents.PlayFabResultEvent<LinkIOSDeviceIDResult> OnLinkIOSDeviceIDResultEvent;

		// Token: 0x140000B2 RID: 178
		// (add) Token: 0x060009E2 RID: 2530 RVA: 0x0001D6BC File Offset: 0x0001B8BC
		// (remove) Token: 0x060009E3 RID: 2531 RVA: 0x0001D6F4 File Offset: 0x0001B8F4
		public event PlayFabEvents.PlayFabRequestEvent<LinkKongregateAccountRequest> OnLinkKongregateRequestEvent;

		// Token: 0x140000B3 RID: 179
		// (add) Token: 0x060009E4 RID: 2532 RVA: 0x0001D72C File Offset: 0x0001B92C
		// (remove) Token: 0x060009E5 RID: 2533 RVA: 0x0001D764 File Offset: 0x0001B964
		public event PlayFabEvents.PlayFabResultEvent<LinkKongregateAccountResult> OnLinkKongregateResultEvent;

		// Token: 0x140000B4 RID: 180
		// (add) Token: 0x060009E6 RID: 2534 RVA: 0x0001D79C File Offset: 0x0001B99C
		// (remove) Token: 0x060009E7 RID: 2535 RVA: 0x0001D7D4 File Offset: 0x0001B9D4
		public event PlayFabEvents.PlayFabRequestEvent<LinkNintendoServiceAccountRequest> OnLinkNintendoServiceAccountRequestEvent;

		// Token: 0x140000B5 RID: 181
		// (add) Token: 0x060009E8 RID: 2536 RVA: 0x0001D80C File Offset: 0x0001BA0C
		// (remove) Token: 0x060009E9 RID: 2537 RVA: 0x0001D844 File Offset: 0x0001BA44
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResult> OnLinkNintendoServiceAccountResultEvent;

		// Token: 0x140000B6 RID: 182
		// (add) Token: 0x060009EA RID: 2538 RVA: 0x0001D87C File Offset: 0x0001BA7C
		// (remove) Token: 0x060009EB RID: 2539 RVA: 0x0001D8B4 File Offset: 0x0001BAB4
		public event PlayFabEvents.PlayFabRequestEvent<LinkNintendoSwitchDeviceIdRequest> OnLinkNintendoSwitchDeviceIdRequestEvent;

		// Token: 0x140000B7 RID: 183
		// (add) Token: 0x060009EC RID: 2540 RVA: 0x0001D8EC File Offset: 0x0001BAEC
		// (remove) Token: 0x060009ED RID: 2541 RVA: 0x0001D924 File Offset: 0x0001BB24
		public event PlayFabEvents.PlayFabResultEvent<LinkNintendoSwitchDeviceIdResult> OnLinkNintendoSwitchDeviceIdResultEvent;

		// Token: 0x140000B8 RID: 184
		// (add) Token: 0x060009EE RID: 2542 RVA: 0x0001D95C File Offset: 0x0001BB5C
		// (remove) Token: 0x060009EF RID: 2543 RVA: 0x0001D994 File Offset: 0x0001BB94
		public event PlayFabEvents.PlayFabRequestEvent<LinkOpenIdConnectRequest> OnLinkOpenIdConnectRequestEvent;

		// Token: 0x140000B9 RID: 185
		// (add) Token: 0x060009F0 RID: 2544 RVA: 0x0001D9CC File Offset: 0x0001BBCC
		// (remove) Token: 0x060009F1 RID: 2545 RVA: 0x0001DA04 File Offset: 0x0001BC04
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResult> OnLinkOpenIdConnectResultEvent;

		// Token: 0x140000BA RID: 186
		// (add) Token: 0x060009F2 RID: 2546 RVA: 0x0001DA3C File Offset: 0x0001BC3C
		// (remove) Token: 0x060009F3 RID: 2547 RVA: 0x0001DA74 File Offset: 0x0001BC74
		public event PlayFabEvents.PlayFabRequestEvent<LinkPSNAccountRequest> OnLinkPSNAccountRequestEvent;

		// Token: 0x140000BB RID: 187
		// (add) Token: 0x060009F4 RID: 2548 RVA: 0x0001DAAC File Offset: 0x0001BCAC
		// (remove) Token: 0x060009F5 RID: 2549 RVA: 0x0001DAE4 File Offset: 0x0001BCE4
		public event PlayFabEvents.PlayFabResultEvent<LinkPSNAccountResult> OnLinkPSNAccountResultEvent;

		// Token: 0x140000BC RID: 188
		// (add) Token: 0x060009F6 RID: 2550 RVA: 0x0001DB1C File Offset: 0x0001BD1C
		// (remove) Token: 0x060009F7 RID: 2551 RVA: 0x0001DB54 File Offset: 0x0001BD54
		public event PlayFabEvents.PlayFabRequestEvent<LinkSteamAccountRequest> OnLinkSteamAccountRequestEvent;

		// Token: 0x140000BD RID: 189
		// (add) Token: 0x060009F8 RID: 2552 RVA: 0x0001DB8C File Offset: 0x0001BD8C
		// (remove) Token: 0x060009F9 RID: 2553 RVA: 0x0001DBC4 File Offset: 0x0001BDC4
		public event PlayFabEvents.PlayFabResultEvent<LinkSteamAccountResult> OnLinkSteamAccountResultEvent;

		// Token: 0x140000BE RID: 190
		// (add) Token: 0x060009FA RID: 2554 RVA: 0x0001DBFC File Offset: 0x0001BDFC
		// (remove) Token: 0x060009FB RID: 2555 RVA: 0x0001DC34 File Offset: 0x0001BE34
		public event PlayFabEvents.PlayFabRequestEvent<LinkTwitchAccountRequest> OnLinkTwitchRequestEvent;

		// Token: 0x140000BF RID: 191
		// (add) Token: 0x060009FC RID: 2556 RVA: 0x0001DC6C File Offset: 0x0001BE6C
		// (remove) Token: 0x060009FD RID: 2557 RVA: 0x0001DCA4 File Offset: 0x0001BEA4
		public event PlayFabEvents.PlayFabResultEvent<LinkTwitchAccountResult> OnLinkTwitchResultEvent;

		// Token: 0x140000C0 RID: 192
		// (add) Token: 0x060009FE RID: 2558 RVA: 0x0001DCDC File Offset: 0x0001BEDC
		// (remove) Token: 0x060009FF RID: 2559 RVA: 0x0001DD14 File Offset: 0x0001BF14
		public event PlayFabEvents.PlayFabRequestEvent<LinkXboxAccountRequest> OnLinkXboxAccountRequestEvent;

		// Token: 0x140000C1 RID: 193
		// (add) Token: 0x06000A00 RID: 2560 RVA: 0x0001DD4C File Offset: 0x0001BF4C
		// (remove) Token: 0x06000A01 RID: 2561 RVA: 0x0001DD84 File Offset: 0x0001BF84
		public event PlayFabEvents.PlayFabResultEvent<LinkXboxAccountResult> OnLinkXboxAccountResultEvent;

		// Token: 0x140000C2 RID: 194
		// (add) Token: 0x06000A02 RID: 2562 RVA: 0x0001DDBC File Offset: 0x0001BFBC
		// (remove) Token: 0x06000A03 RID: 2563 RVA: 0x0001DDF4 File Offset: 0x0001BFF4
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithAndroidDeviceIDRequest> OnLoginWithAndroidDeviceIDRequestEvent;

		// Token: 0x140000C3 RID: 195
		// (add) Token: 0x06000A04 RID: 2564 RVA: 0x0001DE2C File Offset: 0x0001C02C
		// (remove) Token: 0x06000A05 RID: 2565 RVA: 0x0001DE64 File Offset: 0x0001C064
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithAppleRequest> OnLoginWithAppleRequestEvent;

		// Token: 0x140000C4 RID: 196
		// (add) Token: 0x06000A06 RID: 2566 RVA: 0x0001DE9C File Offset: 0x0001C09C
		// (remove) Token: 0x06000A07 RID: 2567 RVA: 0x0001DED4 File Offset: 0x0001C0D4
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithCustomIDRequest> OnLoginWithCustomIDRequestEvent;

		// Token: 0x140000C5 RID: 197
		// (add) Token: 0x06000A08 RID: 2568 RVA: 0x0001DF0C File Offset: 0x0001C10C
		// (remove) Token: 0x06000A09 RID: 2569 RVA: 0x0001DF44 File Offset: 0x0001C144
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithEmailAddressRequest> OnLoginWithEmailAddressRequestEvent;

		// Token: 0x140000C6 RID: 198
		// (add) Token: 0x06000A0A RID: 2570 RVA: 0x0001DF7C File Offset: 0x0001C17C
		// (remove) Token: 0x06000A0B RID: 2571 RVA: 0x0001DFB4 File Offset: 0x0001C1B4
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithFacebookRequest> OnLoginWithFacebookRequestEvent;

		// Token: 0x140000C7 RID: 199
		// (add) Token: 0x06000A0C RID: 2572 RVA: 0x0001DFEC File Offset: 0x0001C1EC
		// (remove) Token: 0x06000A0D RID: 2573 RVA: 0x0001E024 File Offset: 0x0001C224
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithFacebookInstantGamesIdRequest> OnLoginWithFacebookInstantGamesIdRequestEvent;

		// Token: 0x140000C8 RID: 200
		// (add) Token: 0x06000A0E RID: 2574 RVA: 0x0001E05C File Offset: 0x0001C25C
		// (remove) Token: 0x06000A0F RID: 2575 RVA: 0x0001E094 File Offset: 0x0001C294
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithGameCenterRequest> OnLoginWithGameCenterRequestEvent;

		// Token: 0x140000C9 RID: 201
		// (add) Token: 0x06000A10 RID: 2576 RVA: 0x0001E0CC File Offset: 0x0001C2CC
		// (remove) Token: 0x06000A11 RID: 2577 RVA: 0x0001E104 File Offset: 0x0001C304
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithGoogleAccountRequest> OnLoginWithGoogleAccountRequestEvent;

		// Token: 0x140000CA RID: 202
		// (add) Token: 0x06000A12 RID: 2578 RVA: 0x0001E13C File Offset: 0x0001C33C
		// (remove) Token: 0x06000A13 RID: 2579 RVA: 0x0001E174 File Offset: 0x0001C374
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithGooglePlayGamesServicesRequest> OnLoginWithGooglePlayGamesServicesRequestEvent;

		// Token: 0x140000CB RID: 203
		// (add) Token: 0x06000A14 RID: 2580 RVA: 0x0001E1AC File Offset: 0x0001C3AC
		// (remove) Token: 0x06000A15 RID: 2581 RVA: 0x0001E1E4 File Offset: 0x0001C3E4
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithIOSDeviceIDRequest> OnLoginWithIOSDeviceIDRequestEvent;

		// Token: 0x140000CC RID: 204
		// (add) Token: 0x06000A16 RID: 2582 RVA: 0x0001E21C File Offset: 0x0001C41C
		// (remove) Token: 0x06000A17 RID: 2583 RVA: 0x0001E254 File Offset: 0x0001C454
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithKongregateRequest> OnLoginWithKongregateRequestEvent;

		// Token: 0x140000CD RID: 205
		// (add) Token: 0x06000A18 RID: 2584 RVA: 0x0001E28C File Offset: 0x0001C48C
		// (remove) Token: 0x06000A19 RID: 2585 RVA: 0x0001E2C4 File Offset: 0x0001C4C4
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithNintendoServiceAccountRequest> OnLoginWithNintendoServiceAccountRequestEvent;

		// Token: 0x140000CE RID: 206
		// (add) Token: 0x06000A1A RID: 2586 RVA: 0x0001E2FC File Offset: 0x0001C4FC
		// (remove) Token: 0x06000A1B RID: 2587 RVA: 0x0001E334 File Offset: 0x0001C534
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithNintendoSwitchDeviceIdRequest> OnLoginWithNintendoSwitchDeviceIdRequestEvent;

		// Token: 0x140000CF RID: 207
		// (add) Token: 0x06000A1C RID: 2588 RVA: 0x0001E36C File Offset: 0x0001C56C
		// (remove) Token: 0x06000A1D RID: 2589 RVA: 0x0001E3A4 File Offset: 0x0001C5A4
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithOpenIdConnectRequest> OnLoginWithOpenIdConnectRequestEvent;

		// Token: 0x140000D0 RID: 208
		// (add) Token: 0x06000A1E RID: 2590 RVA: 0x0001E3DC File Offset: 0x0001C5DC
		// (remove) Token: 0x06000A1F RID: 2591 RVA: 0x0001E414 File Offset: 0x0001C614
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithPlayFabRequest> OnLoginWithPlayFabRequestEvent;

		// Token: 0x140000D1 RID: 209
		// (add) Token: 0x06000A20 RID: 2592 RVA: 0x0001E44C File Offset: 0x0001C64C
		// (remove) Token: 0x06000A21 RID: 2593 RVA: 0x0001E484 File Offset: 0x0001C684
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithPSNRequest> OnLoginWithPSNRequestEvent;

		// Token: 0x140000D2 RID: 210
		// (add) Token: 0x06000A22 RID: 2594 RVA: 0x0001E4BC File Offset: 0x0001C6BC
		// (remove) Token: 0x06000A23 RID: 2595 RVA: 0x0001E4F4 File Offset: 0x0001C6F4
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithSteamRequest> OnLoginWithSteamRequestEvent;

		// Token: 0x140000D3 RID: 211
		// (add) Token: 0x06000A24 RID: 2596 RVA: 0x0001E52C File Offset: 0x0001C72C
		// (remove) Token: 0x06000A25 RID: 2597 RVA: 0x0001E564 File Offset: 0x0001C764
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithTwitchRequest> OnLoginWithTwitchRequestEvent;

		// Token: 0x140000D4 RID: 212
		// (add) Token: 0x06000A26 RID: 2598 RVA: 0x0001E59C File Offset: 0x0001C79C
		// (remove) Token: 0x06000A27 RID: 2599 RVA: 0x0001E5D4 File Offset: 0x0001C7D4
		public event PlayFabEvents.PlayFabRequestEvent<LoginWithXboxRequest> OnLoginWithXboxRequestEvent;

		// Token: 0x140000D5 RID: 213
		// (add) Token: 0x06000A28 RID: 2600 RVA: 0x0001E60C File Offset: 0x0001C80C
		// (remove) Token: 0x06000A29 RID: 2601 RVA: 0x0001E644 File Offset: 0x0001C844
		public event PlayFabEvents.PlayFabRequestEvent<MatchmakeRequest> OnMatchmakeRequestEvent;

		// Token: 0x140000D6 RID: 214
		// (add) Token: 0x06000A2A RID: 2602 RVA: 0x0001E67C File Offset: 0x0001C87C
		// (remove) Token: 0x06000A2B RID: 2603 RVA: 0x0001E6B4 File Offset: 0x0001C8B4
		public event PlayFabEvents.PlayFabResultEvent<MatchmakeResult> OnMatchmakeResultEvent;

		// Token: 0x140000D7 RID: 215
		// (add) Token: 0x06000A2C RID: 2604 RVA: 0x0001E6EC File Offset: 0x0001C8EC
		// (remove) Token: 0x06000A2D RID: 2605 RVA: 0x0001E724 File Offset: 0x0001C924
		public event PlayFabEvents.PlayFabRequestEvent<OpenTradeRequest> OnOpenTradeRequestEvent;

		// Token: 0x140000D8 RID: 216
		// (add) Token: 0x06000A2E RID: 2606 RVA: 0x0001E75C File Offset: 0x0001C95C
		// (remove) Token: 0x06000A2F RID: 2607 RVA: 0x0001E794 File Offset: 0x0001C994
		public event PlayFabEvents.PlayFabResultEvent<OpenTradeResponse> OnOpenTradeResultEvent;

		// Token: 0x140000D9 RID: 217
		// (add) Token: 0x06000A30 RID: 2608 RVA: 0x0001E7CC File Offset: 0x0001C9CC
		// (remove) Token: 0x06000A31 RID: 2609 RVA: 0x0001E804 File Offset: 0x0001CA04
		public event PlayFabEvents.PlayFabRequestEvent<PayForPurchaseRequest> OnPayForPurchaseRequestEvent;

		// Token: 0x140000DA RID: 218
		// (add) Token: 0x06000A32 RID: 2610 RVA: 0x0001E83C File Offset: 0x0001CA3C
		// (remove) Token: 0x06000A33 RID: 2611 RVA: 0x0001E874 File Offset: 0x0001CA74
		public event PlayFabEvents.PlayFabResultEvent<PayForPurchaseResult> OnPayForPurchaseResultEvent;

		// Token: 0x140000DB RID: 219
		// (add) Token: 0x06000A34 RID: 2612 RVA: 0x0001E8AC File Offset: 0x0001CAAC
		// (remove) Token: 0x06000A35 RID: 2613 RVA: 0x0001E8E4 File Offset: 0x0001CAE4
		public event PlayFabEvents.PlayFabRequestEvent<PurchaseItemRequest> OnPurchaseItemRequestEvent;

		// Token: 0x140000DC RID: 220
		// (add) Token: 0x06000A36 RID: 2614 RVA: 0x0001E91C File Offset: 0x0001CB1C
		// (remove) Token: 0x06000A37 RID: 2615 RVA: 0x0001E954 File Offset: 0x0001CB54
		public event PlayFabEvents.PlayFabResultEvent<PurchaseItemResult> OnPurchaseItemResultEvent;

		// Token: 0x140000DD RID: 221
		// (add) Token: 0x06000A38 RID: 2616 RVA: 0x0001E98C File Offset: 0x0001CB8C
		// (remove) Token: 0x06000A39 RID: 2617 RVA: 0x0001E9C4 File Offset: 0x0001CBC4
		public event PlayFabEvents.PlayFabRequestEvent<RedeemCouponRequest> OnRedeemCouponRequestEvent;

		// Token: 0x140000DE RID: 222
		// (add) Token: 0x06000A3A RID: 2618 RVA: 0x0001E9FC File Offset: 0x0001CBFC
		// (remove) Token: 0x06000A3B RID: 2619 RVA: 0x0001EA34 File Offset: 0x0001CC34
		public event PlayFabEvents.PlayFabResultEvent<RedeemCouponResult> OnRedeemCouponResultEvent;

		// Token: 0x140000DF RID: 223
		// (add) Token: 0x06000A3C RID: 2620 RVA: 0x0001EA6C File Offset: 0x0001CC6C
		// (remove) Token: 0x06000A3D RID: 2621 RVA: 0x0001EAA4 File Offset: 0x0001CCA4
		public event PlayFabEvents.PlayFabRequestEvent<RefreshPSNAuthTokenRequest> OnRefreshPSNAuthTokenRequestEvent;

		// Token: 0x140000E0 RID: 224
		// (add) Token: 0x06000A3E RID: 2622 RVA: 0x0001EADC File Offset: 0x0001CCDC
		// (remove) Token: 0x06000A3F RID: 2623 RVA: 0x0001EB14 File Offset: 0x0001CD14
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResponse> OnRefreshPSNAuthTokenResultEvent;

		// Token: 0x140000E1 RID: 225
		// (add) Token: 0x06000A40 RID: 2624 RVA: 0x0001EB4C File Offset: 0x0001CD4C
		// (remove) Token: 0x06000A41 RID: 2625 RVA: 0x0001EB84 File Offset: 0x0001CD84
		public event PlayFabEvents.PlayFabRequestEvent<RegisterForIOSPushNotificationRequest> OnRegisterForIOSPushNotificationRequestEvent;

		// Token: 0x140000E2 RID: 226
		// (add) Token: 0x06000A42 RID: 2626 RVA: 0x0001EBBC File Offset: 0x0001CDBC
		// (remove) Token: 0x06000A43 RID: 2627 RVA: 0x0001EBF4 File Offset: 0x0001CDF4
		public event PlayFabEvents.PlayFabResultEvent<RegisterForIOSPushNotificationResult> OnRegisterForIOSPushNotificationResultEvent;

		// Token: 0x140000E3 RID: 227
		// (add) Token: 0x06000A44 RID: 2628 RVA: 0x0001EC2C File Offset: 0x0001CE2C
		// (remove) Token: 0x06000A45 RID: 2629 RVA: 0x0001EC64 File Offset: 0x0001CE64
		public event PlayFabEvents.PlayFabRequestEvent<RegisterPlayFabUserRequest> OnRegisterPlayFabUserRequestEvent;

		// Token: 0x140000E4 RID: 228
		// (add) Token: 0x06000A46 RID: 2630 RVA: 0x0001EC9C File Offset: 0x0001CE9C
		// (remove) Token: 0x06000A47 RID: 2631 RVA: 0x0001ECD4 File Offset: 0x0001CED4
		public event PlayFabEvents.PlayFabResultEvent<RegisterPlayFabUserResult> OnRegisterPlayFabUserResultEvent;

		// Token: 0x140000E5 RID: 229
		// (add) Token: 0x06000A48 RID: 2632 RVA: 0x0001ED0C File Offset: 0x0001CF0C
		// (remove) Token: 0x06000A49 RID: 2633 RVA: 0x0001ED44 File Offset: 0x0001CF44
		public event PlayFabEvents.PlayFabRequestEvent<RemoveContactEmailRequest> OnRemoveContactEmailRequestEvent;

		// Token: 0x140000E6 RID: 230
		// (add) Token: 0x06000A4A RID: 2634 RVA: 0x0001ED7C File Offset: 0x0001CF7C
		// (remove) Token: 0x06000A4B RID: 2635 RVA: 0x0001EDB4 File Offset: 0x0001CFB4
		public event PlayFabEvents.PlayFabResultEvent<RemoveContactEmailResult> OnRemoveContactEmailResultEvent;

		// Token: 0x140000E7 RID: 231
		// (add) Token: 0x06000A4C RID: 2636 RVA: 0x0001EDEC File Offset: 0x0001CFEC
		// (remove) Token: 0x06000A4D RID: 2637 RVA: 0x0001EE24 File Offset: 0x0001D024
		public event PlayFabEvents.PlayFabRequestEvent<RemoveFriendRequest> OnRemoveFriendRequestEvent;

		// Token: 0x140000E8 RID: 232
		// (add) Token: 0x06000A4E RID: 2638 RVA: 0x0001EE5C File Offset: 0x0001D05C
		// (remove) Token: 0x06000A4F RID: 2639 RVA: 0x0001EE94 File Offset: 0x0001D094
		public event PlayFabEvents.PlayFabResultEvent<RemoveFriendResult> OnRemoveFriendResultEvent;

		// Token: 0x140000E9 RID: 233
		// (add) Token: 0x06000A50 RID: 2640 RVA: 0x0001EECC File Offset: 0x0001D0CC
		// (remove) Token: 0x06000A51 RID: 2641 RVA: 0x0001EF04 File Offset: 0x0001D104
		public event PlayFabEvents.PlayFabRequestEvent<RemoveGenericIDRequest> OnRemoveGenericIDRequestEvent;

		// Token: 0x140000EA RID: 234
		// (add) Token: 0x06000A52 RID: 2642 RVA: 0x0001EF3C File Offset: 0x0001D13C
		// (remove) Token: 0x06000A53 RID: 2643 RVA: 0x0001EF74 File Offset: 0x0001D174
		public event PlayFabEvents.PlayFabResultEvent<RemoveGenericIDResult> OnRemoveGenericIDResultEvent;

		// Token: 0x140000EB RID: 235
		// (add) Token: 0x06000A54 RID: 2644 RVA: 0x0001EFAC File Offset: 0x0001D1AC
		// (remove) Token: 0x06000A55 RID: 2645 RVA: 0x0001EFE4 File Offset: 0x0001D1E4
		public event PlayFabEvents.PlayFabRequestEvent<RemoveSharedGroupMembersRequest> OnRemoveSharedGroupMembersRequestEvent;

		// Token: 0x140000EC RID: 236
		// (add) Token: 0x06000A56 RID: 2646 RVA: 0x0001F01C File Offset: 0x0001D21C
		// (remove) Token: 0x06000A57 RID: 2647 RVA: 0x0001F054 File Offset: 0x0001D254
		public event PlayFabEvents.PlayFabResultEvent<RemoveSharedGroupMembersResult> OnRemoveSharedGroupMembersResultEvent;

		// Token: 0x140000ED RID: 237
		// (add) Token: 0x06000A58 RID: 2648 RVA: 0x0001F08C File Offset: 0x0001D28C
		// (remove) Token: 0x06000A59 RID: 2649 RVA: 0x0001F0C4 File Offset: 0x0001D2C4
		public event PlayFabEvents.PlayFabRequestEvent<ReportAdActivityRequest> OnReportAdActivityRequestEvent;

		// Token: 0x140000EE RID: 238
		// (add) Token: 0x06000A5A RID: 2650 RVA: 0x0001F0FC File Offset: 0x0001D2FC
		// (remove) Token: 0x06000A5B RID: 2651 RVA: 0x0001F134 File Offset: 0x0001D334
		public event PlayFabEvents.PlayFabResultEvent<ReportAdActivityResult> OnReportAdActivityResultEvent;

		// Token: 0x140000EF RID: 239
		// (add) Token: 0x06000A5C RID: 2652 RVA: 0x0001F16C File Offset: 0x0001D36C
		// (remove) Token: 0x06000A5D RID: 2653 RVA: 0x0001F1A4 File Offset: 0x0001D3A4
		public event PlayFabEvents.PlayFabRequestEvent<DeviceInfoRequest> OnReportDeviceInfoRequestEvent;

		// Token: 0x140000F0 RID: 240
		// (add) Token: 0x06000A5E RID: 2654 RVA: 0x0001F1DC File Offset: 0x0001D3DC
		// (remove) Token: 0x06000A5F RID: 2655 RVA: 0x0001F214 File Offset: 0x0001D414
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResponse> OnReportDeviceInfoResultEvent;

		// Token: 0x140000F1 RID: 241
		// (add) Token: 0x06000A60 RID: 2656 RVA: 0x0001F24C File Offset: 0x0001D44C
		// (remove) Token: 0x06000A61 RID: 2657 RVA: 0x0001F284 File Offset: 0x0001D484
		public event PlayFabEvents.PlayFabRequestEvent<ReportPlayerClientRequest> OnReportPlayerRequestEvent;

		// Token: 0x140000F2 RID: 242
		// (add) Token: 0x06000A62 RID: 2658 RVA: 0x0001F2BC File Offset: 0x0001D4BC
		// (remove) Token: 0x06000A63 RID: 2659 RVA: 0x0001F2F4 File Offset: 0x0001D4F4
		public event PlayFabEvents.PlayFabResultEvent<ReportPlayerClientResult> OnReportPlayerResultEvent;

		// Token: 0x140000F3 RID: 243
		// (add) Token: 0x06000A64 RID: 2660 RVA: 0x0001F32C File Offset: 0x0001D52C
		// (remove) Token: 0x06000A65 RID: 2661 RVA: 0x0001F364 File Offset: 0x0001D564
		public event PlayFabEvents.PlayFabRequestEvent<RestoreIOSPurchasesRequest> OnRestoreIOSPurchasesRequestEvent;

		// Token: 0x140000F4 RID: 244
		// (add) Token: 0x06000A66 RID: 2662 RVA: 0x0001F39C File Offset: 0x0001D59C
		// (remove) Token: 0x06000A67 RID: 2663 RVA: 0x0001F3D4 File Offset: 0x0001D5D4
		public event PlayFabEvents.PlayFabResultEvent<RestoreIOSPurchasesResult> OnRestoreIOSPurchasesResultEvent;

		// Token: 0x140000F5 RID: 245
		// (add) Token: 0x06000A68 RID: 2664 RVA: 0x0001F40C File Offset: 0x0001D60C
		// (remove) Token: 0x06000A69 RID: 2665 RVA: 0x0001F444 File Offset: 0x0001D644
		public event PlayFabEvents.PlayFabRequestEvent<RewardAdActivityRequest> OnRewardAdActivityRequestEvent;

		// Token: 0x140000F6 RID: 246
		// (add) Token: 0x06000A6A RID: 2666 RVA: 0x0001F47C File Offset: 0x0001D67C
		// (remove) Token: 0x06000A6B RID: 2667 RVA: 0x0001F4B4 File Offset: 0x0001D6B4
		public event PlayFabEvents.PlayFabResultEvent<RewardAdActivityResult> OnRewardAdActivityResultEvent;

		// Token: 0x140000F7 RID: 247
		// (add) Token: 0x06000A6C RID: 2668 RVA: 0x0001F4EC File Offset: 0x0001D6EC
		// (remove) Token: 0x06000A6D RID: 2669 RVA: 0x0001F524 File Offset: 0x0001D724
		public event PlayFabEvents.PlayFabRequestEvent<SendAccountRecoveryEmailRequest> OnSendAccountRecoveryEmailRequestEvent;

		// Token: 0x140000F8 RID: 248
		// (add) Token: 0x06000A6E RID: 2670 RVA: 0x0001F55C File Offset: 0x0001D75C
		// (remove) Token: 0x06000A6F RID: 2671 RVA: 0x0001F594 File Offset: 0x0001D794
		public event PlayFabEvents.PlayFabResultEvent<SendAccountRecoveryEmailResult> OnSendAccountRecoveryEmailResultEvent;

		// Token: 0x140000F9 RID: 249
		// (add) Token: 0x06000A70 RID: 2672 RVA: 0x0001F5CC File Offset: 0x0001D7CC
		// (remove) Token: 0x06000A71 RID: 2673 RVA: 0x0001F604 File Offset: 0x0001D804
		public event PlayFabEvents.PlayFabRequestEvent<SetFriendTagsRequest> OnSetFriendTagsRequestEvent;

		// Token: 0x140000FA RID: 250
		// (add) Token: 0x06000A72 RID: 2674 RVA: 0x0001F63C File Offset: 0x0001D83C
		// (remove) Token: 0x06000A73 RID: 2675 RVA: 0x0001F674 File Offset: 0x0001D874
		public event PlayFabEvents.PlayFabResultEvent<SetFriendTagsResult> OnSetFriendTagsResultEvent;

		// Token: 0x140000FB RID: 251
		// (add) Token: 0x06000A74 RID: 2676 RVA: 0x0001F6AC File Offset: 0x0001D8AC
		// (remove) Token: 0x06000A75 RID: 2677 RVA: 0x0001F6E4 File Offset: 0x0001D8E4
		public event PlayFabEvents.PlayFabRequestEvent<SetPlayerSecretRequest> OnSetPlayerSecretRequestEvent;

		// Token: 0x140000FC RID: 252
		// (add) Token: 0x06000A76 RID: 2678 RVA: 0x0001F71C File Offset: 0x0001D91C
		// (remove) Token: 0x06000A77 RID: 2679 RVA: 0x0001F754 File Offset: 0x0001D954
		public event PlayFabEvents.PlayFabResultEvent<SetPlayerSecretResult> OnSetPlayerSecretResultEvent;

		// Token: 0x140000FD RID: 253
		// (add) Token: 0x06000A78 RID: 2680 RVA: 0x0001F78C File Offset: 0x0001D98C
		// (remove) Token: 0x06000A79 RID: 2681 RVA: 0x0001F7C4 File Offset: 0x0001D9C4
		public event PlayFabEvents.PlayFabRequestEvent<StartPurchaseRequest> OnStartPurchaseRequestEvent;

		// Token: 0x140000FE RID: 254
		// (add) Token: 0x06000A7A RID: 2682 RVA: 0x0001F7FC File Offset: 0x0001D9FC
		// (remove) Token: 0x06000A7B RID: 2683 RVA: 0x0001F834 File Offset: 0x0001DA34
		public event PlayFabEvents.PlayFabResultEvent<StartPurchaseResult> OnStartPurchaseResultEvent;

		// Token: 0x140000FF RID: 255
		// (add) Token: 0x06000A7C RID: 2684 RVA: 0x0001F86C File Offset: 0x0001DA6C
		// (remove) Token: 0x06000A7D RID: 2685 RVA: 0x0001F8A4 File Offset: 0x0001DAA4
		public event PlayFabEvents.PlayFabRequestEvent<SubtractUserVirtualCurrencyRequest> OnSubtractUserVirtualCurrencyRequestEvent;

		// Token: 0x14000100 RID: 256
		// (add) Token: 0x06000A7E RID: 2686 RVA: 0x0001F8DC File Offset: 0x0001DADC
		// (remove) Token: 0x06000A7F RID: 2687 RVA: 0x0001F914 File Offset: 0x0001DB14
		public event PlayFabEvents.PlayFabResultEvent<ModifyUserVirtualCurrencyResult> OnSubtractUserVirtualCurrencyResultEvent;

		// Token: 0x14000101 RID: 257
		// (add) Token: 0x06000A80 RID: 2688 RVA: 0x0001F94C File Offset: 0x0001DB4C
		// (remove) Token: 0x06000A81 RID: 2689 RVA: 0x0001F984 File Offset: 0x0001DB84
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkAndroidDeviceIDRequest> OnUnlinkAndroidDeviceIDRequestEvent;

		// Token: 0x14000102 RID: 258
		// (add) Token: 0x06000A82 RID: 2690 RVA: 0x0001F9BC File Offset: 0x0001DBBC
		// (remove) Token: 0x06000A83 RID: 2691 RVA: 0x0001F9F4 File Offset: 0x0001DBF4
		public event PlayFabEvents.PlayFabResultEvent<UnlinkAndroidDeviceIDResult> OnUnlinkAndroidDeviceIDResultEvent;

		// Token: 0x14000103 RID: 259
		// (add) Token: 0x06000A84 RID: 2692 RVA: 0x0001FA2C File Offset: 0x0001DC2C
		// (remove) Token: 0x06000A85 RID: 2693 RVA: 0x0001FA64 File Offset: 0x0001DC64
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkAppleRequest> OnUnlinkAppleRequestEvent;

		// Token: 0x14000104 RID: 260
		// (add) Token: 0x06000A86 RID: 2694 RVA: 0x0001FA9C File Offset: 0x0001DC9C
		// (remove) Token: 0x06000A87 RID: 2695 RVA: 0x0001FAD4 File Offset: 0x0001DCD4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResponse> OnUnlinkAppleResultEvent;

		// Token: 0x14000105 RID: 261
		// (add) Token: 0x06000A88 RID: 2696 RVA: 0x0001FB0C File Offset: 0x0001DD0C
		// (remove) Token: 0x06000A89 RID: 2697 RVA: 0x0001FB44 File Offset: 0x0001DD44
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkCustomIDRequest> OnUnlinkCustomIDRequestEvent;

		// Token: 0x14000106 RID: 262
		// (add) Token: 0x06000A8A RID: 2698 RVA: 0x0001FB7C File Offset: 0x0001DD7C
		// (remove) Token: 0x06000A8B RID: 2699 RVA: 0x0001FBB4 File Offset: 0x0001DDB4
		public event PlayFabEvents.PlayFabResultEvent<UnlinkCustomIDResult> OnUnlinkCustomIDResultEvent;

		// Token: 0x14000107 RID: 263
		// (add) Token: 0x06000A8C RID: 2700 RVA: 0x0001FBEC File Offset: 0x0001DDEC
		// (remove) Token: 0x06000A8D RID: 2701 RVA: 0x0001FC24 File Offset: 0x0001DE24
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkFacebookAccountRequest> OnUnlinkFacebookAccountRequestEvent;

		// Token: 0x14000108 RID: 264
		// (add) Token: 0x06000A8E RID: 2702 RVA: 0x0001FC5C File Offset: 0x0001DE5C
		// (remove) Token: 0x06000A8F RID: 2703 RVA: 0x0001FC94 File Offset: 0x0001DE94
		public event PlayFabEvents.PlayFabResultEvent<UnlinkFacebookAccountResult> OnUnlinkFacebookAccountResultEvent;

		// Token: 0x14000109 RID: 265
		// (add) Token: 0x06000A90 RID: 2704 RVA: 0x0001FCCC File Offset: 0x0001DECC
		// (remove) Token: 0x06000A91 RID: 2705 RVA: 0x0001FD04 File Offset: 0x0001DF04
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkFacebookInstantGamesIdRequest> OnUnlinkFacebookInstantGamesIdRequestEvent;

		// Token: 0x1400010A RID: 266
		// (add) Token: 0x06000A92 RID: 2706 RVA: 0x0001FD3C File Offset: 0x0001DF3C
		// (remove) Token: 0x06000A93 RID: 2707 RVA: 0x0001FD74 File Offset: 0x0001DF74
		public event PlayFabEvents.PlayFabResultEvent<UnlinkFacebookInstantGamesIdResult> OnUnlinkFacebookInstantGamesIdResultEvent;

		// Token: 0x1400010B RID: 267
		// (add) Token: 0x06000A94 RID: 2708 RVA: 0x0001FDAC File Offset: 0x0001DFAC
		// (remove) Token: 0x06000A95 RID: 2709 RVA: 0x0001FDE4 File Offset: 0x0001DFE4
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkGameCenterAccountRequest> OnUnlinkGameCenterAccountRequestEvent;

		// Token: 0x1400010C RID: 268
		// (add) Token: 0x06000A96 RID: 2710 RVA: 0x0001FE1C File Offset: 0x0001E01C
		// (remove) Token: 0x06000A97 RID: 2711 RVA: 0x0001FE54 File Offset: 0x0001E054
		public event PlayFabEvents.PlayFabResultEvent<UnlinkGameCenterAccountResult> OnUnlinkGameCenterAccountResultEvent;

		// Token: 0x1400010D RID: 269
		// (add) Token: 0x06000A98 RID: 2712 RVA: 0x0001FE8C File Offset: 0x0001E08C
		// (remove) Token: 0x06000A99 RID: 2713 RVA: 0x0001FEC4 File Offset: 0x0001E0C4
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkGoogleAccountRequest> OnUnlinkGoogleAccountRequestEvent;

		// Token: 0x1400010E RID: 270
		// (add) Token: 0x06000A9A RID: 2714 RVA: 0x0001FEFC File Offset: 0x0001E0FC
		// (remove) Token: 0x06000A9B RID: 2715 RVA: 0x0001FF34 File Offset: 0x0001E134
		public event PlayFabEvents.PlayFabResultEvent<UnlinkGoogleAccountResult> OnUnlinkGoogleAccountResultEvent;

		// Token: 0x1400010F RID: 271
		// (add) Token: 0x06000A9C RID: 2716 RVA: 0x0001FF6C File Offset: 0x0001E16C
		// (remove) Token: 0x06000A9D RID: 2717 RVA: 0x0001FFA4 File Offset: 0x0001E1A4
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkGooglePlayGamesServicesAccountRequest> OnUnlinkGooglePlayGamesServicesAccountRequestEvent;

		// Token: 0x14000110 RID: 272
		// (add) Token: 0x06000A9E RID: 2718 RVA: 0x0001FFDC File Offset: 0x0001E1DC
		// (remove) Token: 0x06000A9F RID: 2719 RVA: 0x00020014 File Offset: 0x0001E214
		public event PlayFabEvents.PlayFabResultEvent<UnlinkGooglePlayGamesServicesAccountResult> OnUnlinkGooglePlayGamesServicesAccountResultEvent;

		// Token: 0x14000111 RID: 273
		// (add) Token: 0x06000AA0 RID: 2720 RVA: 0x0002004C File Offset: 0x0001E24C
		// (remove) Token: 0x06000AA1 RID: 2721 RVA: 0x00020084 File Offset: 0x0001E284
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkIOSDeviceIDRequest> OnUnlinkIOSDeviceIDRequestEvent;

		// Token: 0x14000112 RID: 274
		// (add) Token: 0x06000AA2 RID: 2722 RVA: 0x000200BC File Offset: 0x0001E2BC
		// (remove) Token: 0x06000AA3 RID: 2723 RVA: 0x000200F4 File Offset: 0x0001E2F4
		public event PlayFabEvents.PlayFabResultEvent<UnlinkIOSDeviceIDResult> OnUnlinkIOSDeviceIDResultEvent;

		// Token: 0x14000113 RID: 275
		// (add) Token: 0x06000AA4 RID: 2724 RVA: 0x0002012C File Offset: 0x0001E32C
		// (remove) Token: 0x06000AA5 RID: 2725 RVA: 0x00020164 File Offset: 0x0001E364
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkKongregateAccountRequest> OnUnlinkKongregateRequestEvent;

		// Token: 0x14000114 RID: 276
		// (add) Token: 0x06000AA6 RID: 2726 RVA: 0x0002019C File Offset: 0x0001E39C
		// (remove) Token: 0x06000AA7 RID: 2727 RVA: 0x000201D4 File Offset: 0x0001E3D4
		public event PlayFabEvents.PlayFabResultEvent<UnlinkKongregateAccountResult> OnUnlinkKongregateResultEvent;

		// Token: 0x14000115 RID: 277
		// (add) Token: 0x06000AA8 RID: 2728 RVA: 0x0002020C File Offset: 0x0001E40C
		// (remove) Token: 0x06000AA9 RID: 2729 RVA: 0x00020244 File Offset: 0x0001E444
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkNintendoServiceAccountRequest> OnUnlinkNintendoServiceAccountRequestEvent;

		// Token: 0x14000116 RID: 278
		// (add) Token: 0x06000AAA RID: 2730 RVA: 0x0002027C File Offset: 0x0001E47C
		// (remove) Token: 0x06000AAB RID: 2731 RVA: 0x000202B4 File Offset: 0x0001E4B4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResponse> OnUnlinkNintendoServiceAccountResultEvent;

		// Token: 0x14000117 RID: 279
		// (add) Token: 0x06000AAC RID: 2732 RVA: 0x000202EC File Offset: 0x0001E4EC
		// (remove) Token: 0x06000AAD RID: 2733 RVA: 0x00020324 File Offset: 0x0001E524
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkNintendoSwitchDeviceIdRequest> OnUnlinkNintendoSwitchDeviceIdRequestEvent;

		// Token: 0x14000118 RID: 280
		// (add) Token: 0x06000AAE RID: 2734 RVA: 0x0002035C File Offset: 0x0001E55C
		// (remove) Token: 0x06000AAF RID: 2735 RVA: 0x00020394 File Offset: 0x0001E594
		public event PlayFabEvents.PlayFabResultEvent<UnlinkNintendoSwitchDeviceIdResult> OnUnlinkNintendoSwitchDeviceIdResultEvent;

		// Token: 0x14000119 RID: 281
		// (add) Token: 0x06000AB0 RID: 2736 RVA: 0x000203CC File Offset: 0x0001E5CC
		// (remove) Token: 0x06000AB1 RID: 2737 RVA: 0x00020404 File Offset: 0x0001E604
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkOpenIdConnectRequest> OnUnlinkOpenIdConnectRequestEvent;

		// Token: 0x1400011A RID: 282
		// (add) Token: 0x06000AB2 RID: 2738 RVA: 0x0002043C File Offset: 0x0001E63C
		// (remove) Token: 0x06000AB3 RID: 2739 RVA: 0x00020474 File Offset: 0x0001E674
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResponse> OnUnlinkOpenIdConnectResultEvent;

		// Token: 0x1400011B RID: 283
		// (add) Token: 0x06000AB4 RID: 2740 RVA: 0x000204AC File Offset: 0x0001E6AC
		// (remove) Token: 0x06000AB5 RID: 2741 RVA: 0x000204E4 File Offset: 0x0001E6E4
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkPSNAccountRequest> OnUnlinkPSNAccountRequestEvent;

		// Token: 0x1400011C RID: 284
		// (add) Token: 0x06000AB6 RID: 2742 RVA: 0x0002051C File Offset: 0x0001E71C
		// (remove) Token: 0x06000AB7 RID: 2743 RVA: 0x00020554 File Offset: 0x0001E754
		public event PlayFabEvents.PlayFabResultEvent<UnlinkPSNAccountResult> OnUnlinkPSNAccountResultEvent;

		// Token: 0x1400011D RID: 285
		// (add) Token: 0x06000AB8 RID: 2744 RVA: 0x0002058C File Offset: 0x0001E78C
		// (remove) Token: 0x06000AB9 RID: 2745 RVA: 0x000205C4 File Offset: 0x0001E7C4
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkSteamAccountRequest> OnUnlinkSteamAccountRequestEvent;

		// Token: 0x1400011E RID: 286
		// (add) Token: 0x06000ABA RID: 2746 RVA: 0x000205FC File Offset: 0x0001E7FC
		// (remove) Token: 0x06000ABB RID: 2747 RVA: 0x00020634 File Offset: 0x0001E834
		public event PlayFabEvents.PlayFabResultEvent<UnlinkSteamAccountResult> OnUnlinkSteamAccountResultEvent;

		// Token: 0x1400011F RID: 287
		// (add) Token: 0x06000ABC RID: 2748 RVA: 0x0002066C File Offset: 0x0001E86C
		// (remove) Token: 0x06000ABD RID: 2749 RVA: 0x000206A4 File Offset: 0x0001E8A4
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkTwitchAccountRequest> OnUnlinkTwitchRequestEvent;

		// Token: 0x14000120 RID: 288
		// (add) Token: 0x06000ABE RID: 2750 RVA: 0x000206DC File Offset: 0x0001E8DC
		// (remove) Token: 0x06000ABF RID: 2751 RVA: 0x00020714 File Offset: 0x0001E914
		public event PlayFabEvents.PlayFabResultEvent<UnlinkTwitchAccountResult> OnUnlinkTwitchResultEvent;

		// Token: 0x14000121 RID: 289
		// (add) Token: 0x06000AC0 RID: 2752 RVA: 0x0002074C File Offset: 0x0001E94C
		// (remove) Token: 0x06000AC1 RID: 2753 RVA: 0x00020784 File Offset: 0x0001E984
		public event PlayFabEvents.PlayFabRequestEvent<UnlinkXboxAccountRequest> OnUnlinkXboxAccountRequestEvent;

		// Token: 0x14000122 RID: 290
		// (add) Token: 0x06000AC2 RID: 2754 RVA: 0x000207BC File Offset: 0x0001E9BC
		// (remove) Token: 0x06000AC3 RID: 2755 RVA: 0x000207F4 File Offset: 0x0001E9F4
		public event PlayFabEvents.PlayFabResultEvent<UnlinkXboxAccountResult> OnUnlinkXboxAccountResultEvent;

		// Token: 0x14000123 RID: 291
		// (add) Token: 0x06000AC4 RID: 2756 RVA: 0x0002082C File Offset: 0x0001EA2C
		// (remove) Token: 0x06000AC5 RID: 2757 RVA: 0x00020864 File Offset: 0x0001EA64
		public event PlayFabEvents.PlayFabRequestEvent<UnlockContainerInstanceRequest> OnUnlockContainerInstanceRequestEvent;

		// Token: 0x14000124 RID: 292
		// (add) Token: 0x06000AC6 RID: 2758 RVA: 0x0002089C File Offset: 0x0001EA9C
		// (remove) Token: 0x06000AC7 RID: 2759 RVA: 0x000208D4 File Offset: 0x0001EAD4
		public event PlayFabEvents.PlayFabResultEvent<UnlockContainerItemResult> OnUnlockContainerInstanceResultEvent;

		// Token: 0x14000125 RID: 293
		// (add) Token: 0x06000AC8 RID: 2760 RVA: 0x0002090C File Offset: 0x0001EB0C
		// (remove) Token: 0x06000AC9 RID: 2761 RVA: 0x00020944 File Offset: 0x0001EB44
		public event PlayFabEvents.PlayFabRequestEvent<UnlockContainerItemRequest> OnUnlockContainerItemRequestEvent;

		// Token: 0x14000126 RID: 294
		// (add) Token: 0x06000ACA RID: 2762 RVA: 0x0002097C File Offset: 0x0001EB7C
		// (remove) Token: 0x06000ACB RID: 2763 RVA: 0x000209B4 File Offset: 0x0001EBB4
		public event PlayFabEvents.PlayFabResultEvent<UnlockContainerItemResult> OnUnlockContainerItemResultEvent;

		// Token: 0x14000127 RID: 295
		// (add) Token: 0x06000ACC RID: 2764 RVA: 0x000209EC File Offset: 0x0001EBEC
		// (remove) Token: 0x06000ACD RID: 2765 RVA: 0x00020A24 File Offset: 0x0001EC24
		public event PlayFabEvents.PlayFabRequestEvent<UpdateAvatarUrlRequest> OnUpdateAvatarUrlRequestEvent;

		// Token: 0x14000128 RID: 296
		// (add) Token: 0x06000ACE RID: 2766 RVA: 0x00020A5C File Offset: 0x0001EC5C
		// (remove) Token: 0x06000ACF RID: 2767 RVA: 0x00020A94 File Offset: 0x0001EC94
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResponse> OnUpdateAvatarUrlResultEvent;

		// Token: 0x14000129 RID: 297
		// (add) Token: 0x06000AD0 RID: 2768 RVA: 0x00020ACC File Offset: 0x0001ECCC
		// (remove) Token: 0x06000AD1 RID: 2769 RVA: 0x00020B04 File Offset: 0x0001ED04
		public event PlayFabEvents.PlayFabRequestEvent<UpdateCharacterDataRequest> OnUpdateCharacterDataRequestEvent;

		// Token: 0x1400012A RID: 298
		// (add) Token: 0x06000AD2 RID: 2770 RVA: 0x00020B3C File Offset: 0x0001ED3C
		// (remove) Token: 0x06000AD3 RID: 2771 RVA: 0x00020B74 File Offset: 0x0001ED74
		public event PlayFabEvents.PlayFabResultEvent<UpdateCharacterDataResult> OnUpdateCharacterDataResultEvent;

		// Token: 0x1400012B RID: 299
		// (add) Token: 0x06000AD4 RID: 2772 RVA: 0x00020BAC File Offset: 0x0001EDAC
		// (remove) Token: 0x06000AD5 RID: 2773 RVA: 0x00020BE4 File Offset: 0x0001EDE4
		public event PlayFabEvents.PlayFabRequestEvent<UpdateCharacterStatisticsRequest> OnUpdateCharacterStatisticsRequestEvent;

		// Token: 0x1400012C RID: 300
		// (add) Token: 0x06000AD6 RID: 2774 RVA: 0x00020C1C File Offset: 0x0001EE1C
		// (remove) Token: 0x06000AD7 RID: 2775 RVA: 0x00020C54 File Offset: 0x0001EE54
		public event PlayFabEvents.PlayFabResultEvent<UpdateCharacterStatisticsResult> OnUpdateCharacterStatisticsResultEvent;

		// Token: 0x1400012D RID: 301
		// (add) Token: 0x06000AD8 RID: 2776 RVA: 0x00020C8C File Offset: 0x0001EE8C
		// (remove) Token: 0x06000AD9 RID: 2777 RVA: 0x00020CC4 File Offset: 0x0001EEC4
		public event PlayFabEvents.PlayFabRequestEvent<UpdatePlayerStatisticsRequest> OnUpdatePlayerStatisticsRequestEvent;

		// Token: 0x1400012E RID: 302
		// (add) Token: 0x06000ADA RID: 2778 RVA: 0x00020CFC File Offset: 0x0001EEFC
		// (remove) Token: 0x06000ADB RID: 2779 RVA: 0x00020D34 File Offset: 0x0001EF34
		public event PlayFabEvents.PlayFabResultEvent<UpdatePlayerStatisticsResult> OnUpdatePlayerStatisticsResultEvent;

		// Token: 0x1400012F RID: 303
		// (add) Token: 0x06000ADC RID: 2780 RVA: 0x00020D6C File Offset: 0x0001EF6C
		// (remove) Token: 0x06000ADD RID: 2781 RVA: 0x00020DA4 File Offset: 0x0001EFA4
		public event PlayFabEvents.PlayFabRequestEvent<UpdateSharedGroupDataRequest> OnUpdateSharedGroupDataRequestEvent;

		// Token: 0x14000130 RID: 304
		// (add) Token: 0x06000ADE RID: 2782 RVA: 0x00020DDC File Offset: 0x0001EFDC
		// (remove) Token: 0x06000ADF RID: 2783 RVA: 0x00020E14 File Offset: 0x0001F014
		public event PlayFabEvents.PlayFabResultEvent<UpdateSharedGroupDataResult> OnUpdateSharedGroupDataResultEvent;

		// Token: 0x14000131 RID: 305
		// (add) Token: 0x06000AE0 RID: 2784 RVA: 0x00020E4C File Offset: 0x0001F04C
		// (remove) Token: 0x06000AE1 RID: 2785 RVA: 0x00020E84 File Offset: 0x0001F084
		public event PlayFabEvents.PlayFabRequestEvent<UpdateUserDataRequest> OnUpdateUserDataRequestEvent;

		// Token: 0x14000132 RID: 306
		// (add) Token: 0x06000AE2 RID: 2786 RVA: 0x00020EBC File Offset: 0x0001F0BC
		// (remove) Token: 0x06000AE3 RID: 2787 RVA: 0x00020EF4 File Offset: 0x0001F0F4
		public event PlayFabEvents.PlayFabResultEvent<UpdateUserDataResult> OnUpdateUserDataResultEvent;

		// Token: 0x14000133 RID: 307
		// (add) Token: 0x06000AE4 RID: 2788 RVA: 0x00020F2C File Offset: 0x0001F12C
		// (remove) Token: 0x06000AE5 RID: 2789 RVA: 0x00020F64 File Offset: 0x0001F164
		public event PlayFabEvents.PlayFabRequestEvent<UpdateUserDataRequest> OnUpdateUserPublisherDataRequestEvent;

		// Token: 0x14000134 RID: 308
		// (add) Token: 0x06000AE6 RID: 2790 RVA: 0x00020F9C File Offset: 0x0001F19C
		// (remove) Token: 0x06000AE7 RID: 2791 RVA: 0x00020FD4 File Offset: 0x0001F1D4
		public event PlayFabEvents.PlayFabResultEvent<UpdateUserDataResult> OnUpdateUserPublisherDataResultEvent;

		// Token: 0x14000135 RID: 309
		// (add) Token: 0x06000AE8 RID: 2792 RVA: 0x0002100C File Offset: 0x0001F20C
		// (remove) Token: 0x06000AE9 RID: 2793 RVA: 0x00021044 File Offset: 0x0001F244
		public event PlayFabEvents.PlayFabRequestEvent<UpdateUserTitleDisplayNameRequest> OnUpdateUserTitleDisplayNameRequestEvent;

		// Token: 0x14000136 RID: 310
		// (add) Token: 0x06000AEA RID: 2794 RVA: 0x0002107C File Offset: 0x0001F27C
		// (remove) Token: 0x06000AEB RID: 2795 RVA: 0x000210B4 File Offset: 0x0001F2B4
		public event PlayFabEvents.PlayFabResultEvent<UpdateUserTitleDisplayNameResult> OnUpdateUserTitleDisplayNameResultEvent;

		// Token: 0x14000137 RID: 311
		// (add) Token: 0x06000AEC RID: 2796 RVA: 0x000210EC File Offset: 0x0001F2EC
		// (remove) Token: 0x06000AED RID: 2797 RVA: 0x00021124 File Offset: 0x0001F324
		public event PlayFabEvents.PlayFabRequestEvent<ValidateAmazonReceiptRequest> OnValidateAmazonIAPReceiptRequestEvent;

		// Token: 0x14000138 RID: 312
		// (add) Token: 0x06000AEE RID: 2798 RVA: 0x0002115C File Offset: 0x0001F35C
		// (remove) Token: 0x06000AEF RID: 2799 RVA: 0x00021194 File Offset: 0x0001F394
		public event PlayFabEvents.PlayFabResultEvent<ValidateAmazonReceiptResult> OnValidateAmazonIAPReceiptResultEvent;

		// Token: 0x14000139 RID: 313
		// (add) Token: 0x06000AF0 RID: 2800 RVA: 0x000211CC File Offset: 0x0001F3CC
		// (remove) Token: 0x06000AF1 RID: 2801 RVA: 0x00021204 File Offset: 0x0001F404
		public event PlayFabEvents.PlayFabRequestEvent<ValidateGooglePlayPurchaseRequest> OnValidateGooglePlayPurchaseRequestEvent;

		// Token: 0x1400013A RID: 314
		// (add) Token: 0x06000AF2 RID: 2802 RVA: 0x0002123C File Offset: 0x0001F43C
		// (remove) Token: 0x06000AF3 RID: 2803 RVA: 0x00021274 File Offset: 0x0001F474
		public event PlayFabEvents.PlayFabResultEvent<ValidateGooglePlayPurchaseResult> OnValidateGooglePlayPurchaseResultEvent;

		// Token: 0x1400013B RID: 315
		// (add) Token: 0x06000AF4 RID: 2804 RVA: 0x000212AC File Offset: 0x0001F4AC
		// (remove) Token: 0x06000AF5 RID: 2805 RVA: 0x000212E4 File Offset: 0x0001F4E4
		public event PlayFabEvents.PlayFabRequestEvent<ValidateIOSReceiptRequest> OnValidateIOSReceiptRequestEvent;

		// Token: 0x1400013C RID: 316
		// (add) Token: 0x06000AF6 RID: 2806 RVA: 0x0002131C File Offset: 0x0001F51C
		// (remove) Token: 0x06000AF7 RID: 2807 RVA: 0x00021354 File Offset: 0x0001F554
		public event PlayFabEvents.PlayFabResultEvent<ValidateIOSReceiptResult> OnValidateIOSReceiptResultEvent;

		// Token: 0x1400013D RID: 317
		// (add) Token: 0x06000AF8 RID: 2808 RVA: 0x0002138C File Offset: 0x0001F58C
		// (remove) Token: 0x06000AF9 RID: 2809 RVA: 0x000213C4 File Offset: 0x0001F5C4
		public event PlayFabEvents.PlayFabRequestEvent<ValidateWindowsReceiptRequest> OnValidateWindowsStoreReceiptRequestEvent;

		// Token: 0x1400013E RID: 318
		// (add) Token: 0x06000AFA RID: 2810 RVA: 0x000213FC File Offset: 0x0001F5FC
		// (remove) Token: 0x06000AFB RID: 2811 RVA: 0x00021434 File Offset: 0x0001F634
		public event PlayFabEvents.PlayFabResultEvent<ValidateWindowsReceiptResult> OnValidateWindowsStoreReceiptResultEvent;

		// Token: 0x1400013F RID: 319
		// (add) Token: 0x06000AFC RID: 2812 RVA: 0x0002146C File Offset: 0x0001F66C
		// (remove) Token: 0x06000AFD RID: 2813 RVA: 0x000214A4 File Offset: 0x0001F6A4
		public event PlayFabEvents.PlayFabRequestEvent<WriteClientCharacterEventRequest> OnWriteCharacterEventRequestEvent;

		// Token: 0x14000140 RID: 320
		// (add) Token: 0x06000AFE RID: 2814 RVA: 0x000214DC File Offset: 0x0001F6DC
		// (remove) Token: 0x06000AFF RID: 2815 RVA: 0x00021514 File Offset: 0x0001F714
		public event PlayFabEvents.PlayFabResultEvent<WriteEventResponse> OnWriteCharacterEventResultEvent;

		// Token: 0x14000141 RID: 321
		// (add) Token: 0x06000B00 RID: 2816 RVA: 0x0002154C File Offset: 0x0001F74C
		// (remove) Token: 0x06000B01 RID: 2817 RVA: 0x00021584 File Offset: 0x0001F784
		public event PlayFabEvents.PlayFabRequestEvent<WriteClientPlayerEventRequest> OnWritePlayerEventRequestEvent;

		// Token: 0x14000142 RID: 322
		// (add) Token: 0x06000B02 RID: 2818 RVA: 0x000215BC File Offset: 0x0001F7BC
		// (remove) Token: 0x06000B03 RID: 2819 RVA: 0x000215F4 File Offset: 0x0001F7F4
		public event PlayFabEvents.PlayFabResultEvent<WriteEventResponse> OnWritePlayerEventResultEvent;

		// Token: 0x14000143 RID: 323
		// (add) Token: 0x06000B04 RID: 2820 RVA: 0x0002162C File Offset: 0x0001F82C
		// (remove) Token: 0x06000B05 RID: 2821 RVA: 0x00021664 File Offset: 0x0001F864
		public event PlayFabEvents.PlayFabRequestEvent<WriteTitleEventRequest> OnWriteTitleEventRequestEvent;

		// Token: 0x14000144 RID: 324
		// (add) Token: 0x06000B06 RID: 2822 RVA: 0x0002169C File Offset: 0x0001F89C
		// (remove) Token: 0x06000B07 RID: 2823 RVA: 0x000216D4 File Offset: 0x0001F8D4
		public event PlayFabEvents.PlayFabResultEvent<WriteEventResponse> OnWriteTitleEventResultEvent;

		// Token: 0x14000145 RID: 325
		// (add) Token: 0x06000B08 RID: 2824 RVA: 0x0002170C File Offset: 0x0001F90C
		// (remove) Token: 0x06000B09 RID: 2825 RVA: 0x00021744 File Offset: 0x0001F944
		public event PlayFabEvents.PlayFabRequestEvent<ExecuteEntityCloudScriptRequest> OnCloudScriptExecuteEntityCloudScriptRequestEvent;

		// Token: 0x14000146 RID: 326
		// (add) Token: 0x06000B0A RID: 2826 RVA: 0x0002177C File Offset: 0x0001F97C
		// (remove) Token: 0x06000B0B RID: 2827 RVA: 0x000217B4 File Offset: 0x0001F9B4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.ExecuteCloudScriptResult> OnCloudScriptExecuteEntityCloudScriptResultEvent;

		// Token: 0x14000147 RID: 327
		// (add) Token: 0x06000B0C RID: 2828 RVA: 0x000217EC File Offset: 0x0001F9EC
		// (remove) Token: 0x06000B0D RID: 2829 RVA: 0x00021824 File Offset: 0x0001FA24
		public event PlayFabEvents.PlayFabRequestEvent<ExecuteFunctionRequest> OnCloudScriptExecuteFunctionRequestEvent;

		// Token: 0x14000148 RID: 328
		// (add) Token: 0x06000B0E RID: 2830 RVA: 0x0002185C File Offset: 0x0001FA5C
		// (remove) Token: 0x06000B0F RID: 2831 RVA: 0x00021894 File Offset: 0x0001FA94
		public event PlayFabEvents.PlayFabResultEvent<ExecuteFunctionResult> OnCloudScriptExecuteFunctionResultEvent;

		// Token: 0x14000149 RID: 329
		// (add) Token: 0x06000B10 RID: 2832 RVA: 0x000218CC File Offset: 0x0001FACC
		// (remove) Token: 0x06000B11 RID: 2833 RVA: 0x00021904 File Offset: 0x0001FB04
		public event PlayFabEvents.PlayFabRequestEvent<GetFunctionRequest> OnCloudScriptGetFunctionRequestEvent;

		// Token: 0x1400014A RID: 330
		// (add) Token: 0x06000B12 RID: 2834 RVA: 0x0002193C File Offset: 0x0001FB3C
		// (remove) Token: 0x06000B13 RID: 2835 RVA: 0x00021974 File Offset: 0x0001FB74
		public event PlayFabEvents.PlayFabResultEvent<GetFunctionResult> OnCloudScriptGetFunctionResultEvent;

		// Token: 0x1400014B RID: 331
		// (add) Token: 0x06000B14 RID: 2836 RVA: 0x000219AC File Offset: 0x0001FBAC
		// (remove) Token: 0x06000B15 RID: 2837 RVA: 0x000219E4 File Offset: 0x0001FBE4
		public event PlayFabEvents.PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListFunctionsRequestEvent;

		// Token: 0x1400014C RID: 332
		// (add) Token: 0x06000B16 RID: 2838 RVA: 0x00021A1C File Offset: 0x0001FC1C
		// (remove) Token: 0x06000B17 RID: 2839 RVA: 0x00021A54 File Offset: 0x0001FC54
		public event PlayFabEvents.PlayFabResultEvent<ListFunctionsResult> OnCloudScriptListFunctionsResultEvent;

		// Token: 0x1400014D RID: 333
		// (add) Token: 0x06000B18 RID: 2840 RVA: 0x00021A8C File Offset: 0x0001FC8C
		// (remove) Token: 0x06000B19 RID: 2841 RVA: 0x00021AC4 File Offset: 0x0001FCC4
		public event PlayFabEvents.PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListHttpFunctionsRequestEvent;

		// Token: 0x1400014E RID: 334
		// (add) Token: 0x06000B1A RID: 2842 RVA: 0x00021AFC File Offset: 0x0001FCFC
		// (remove) Token: 0x06000B1B RID: 2843 RVA: 0x00021B34 File Offset: 0x0001FD34
		public event PlayFabEvents.PlayFabResultEvent<ListHttpFunctionsResult> OnCloudScriptListHttpFunctionsResultEvent;

		// Token: 0x1400014F RID: 335
		// (add) Token: 0x06000B1C RID: 2844 RVA: 0x00021B6C File Offset: 0x0001FD6C
		// (remove) Token: 0x06000B1D RID: 2845 RVA: 0x00021BA4 File Offset: 0x0001FDA4
		public event PlayFabEvents.PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListQueuedFunctionsRequestEvent;

		// Token: 0x14000150 RID: 336
		// (add) Token: 0x06000B1E RID: 2846 RVA: 0x00021BDC File Offset: 0x0001FDDC
		// (remove) Token: 0x06000B1F RID: 2847 RVA: 0x00021C14 File Offset: 0x0001FE14
		public event PlayFabEvents.PlayFabResultEvent<ListQueuedFunctionsResult> OnCloudScriptListQueuedFunctionsResultEvent;

		// Token: 0x14000151 RID: 337
		// (add) Token: 0x06000B20 RID: 2848 RVA: 0x00021C4C File Offset: 0x0001FE4C
		// (remove) Token: 0x06000B21 RID: 2849 RVA: 0x00021C84 File Offset: 0x0001FE84
		public event PlayFabEvents.PlayFabRequestEvent<PostFunctionResultForEntityTriggeredActionRequest> OnCloudScriptPostFunctionResultForEntityTriggeredActionRequestEvent;

		// Token: 0x14000152 RID: 338
		// (add) Token: 0x06000B22 RID: 2850 RVA: 0x00021CBC File Offset: 0x0001FEBC
		// (remove) Token: 0x06000B23 RID: 2851 RVA: 0x00021CF4 File Offset: 0x0001FEF4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.EmptyResult> OnCloudScriptPostFunctionResultForEntityTriggeredActionResultEvent;

		// Token: 0x14000153 RID: 339
		// (add) Token: 0x06000B24 RID: 2852 RVA: 0x00021D2C File Offset: 0x0001FF2C
		// (remove) Token: 0x06000B25 RID: 2853 RVA: 0x00021D64 File Offset: 0x0001FF64
		public event PlayFabEvents.PlayFabRequestEvent<PostFunctionResultForFunctionExecutionRequest> OnCloudScriptPostFunctionResultForFunctionExecutionRequestEvent;

		// Token: 0x14000154 RID: 340
		// (add) Token: 0x06000B26 RID: 2854 RVA: 0x00021D9C File Offset: 0x0001FF9C
		// (remove) Token: 0x06000B27 RID: 2855 RVA: 0x00021DD4 File Offset: 0x0001FFD4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.EmptyResult> OnCloudScriptPostFunctionResultForFunctionExecutionResultEvent;

		// Token: 0x14000155 RID: 341
		// (add) Token: 0x06000B28 RID: 2856 RVA: 0x00021E0C File Offset: 0x0002000C
		// (remove) Token: 0x06000B29 RID: 2857 RVA: 0x00021E44 File Offset: 0x00020044
		public event PlayFabEvents.PlayFabRequestEvent<PostFunctionResultForPlayerTriggeredActionRequest> OnCloudScriptPostFunctionResultForPlayerTriggeredActionRequestEvent;

		// Token: 0x14000156 RID: 342
		// (add) Token: 0x06000B2A RID: 2858 RVA: 0x00021E7C File Offset: 0x0002007C
		// (remove) Token: 0x06000B2B RID: 2859 RVA: 0x00021EB4 File Offset: 0x000200B4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.EmptyResult> OnCloudScriptPostFunctionResultForPlayerTriggeredActionResultEvent;

		// Token: 0x14000157 RID: 343
		// (add) Token: 0x06000B2C RID: 2860 RVA: 0x00021EEC File Offset: 0x000200EC
		// (remove) Token: 0x06000B2D RID: 2861 RVA: 0x00021F24 File Offset: 0x00020124
		public event PlayFabEvents.PlayFabRequestEvent<PostFunctionResultForScheduledTaskRequest> OnCloudScriptPostFunctionResultForScheduledTaskRequestEvent;

		// Token: 0x14000158 RID: 344
		// (add) Token: 0x06000B2E RID: 2862 RVA: 0x00021F5C File Offset: 0x0002015C
		// (remove) Token: 0x06000B2F RID: 2863 RVA: 0x00021F94 File Offset: 0x00020194
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.EmptyResult> OnCloudScriptPostFunctionResultForScheduledTaskResultEvent;

		// Token: 0x14000159 RID: 345
		// (add) Token: 0x06000B30 RID: 2864 RVA: 0x00021FCC File Offset: 0x000201CC
		// (remove) Token: 0x06000B31 RID: 2865 RVA: 0x00022004 File Offset: 0x00020204
		public event PlayFabEvents.PlayFabRequestEvent<RegisterHttpFunctionRequest> OnCloudScriptRegisterHttpFunctionRequestEvent;

		// Token: 0x1400015A RID: 346
		// (add) Token: 0x06000B32 RID: 2866 RVA: 0x0002203C File Offset: 0x0002023C
		// (remove) Token: 0x06000B33 RID: 2867 RVA: 0x00022074 File Offset: 0x00020274
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.EmptyResult> OnCloudScriptRegisterHttpFunctionResultEvent;

		// Token: 0x1400015B RID: 347
		// (add) Token: 0x06000B34 RID: 2868 RVA: 0x000220AC File Offset: 0x000202AC
		// (remove) Token: 0x06000B35 RID: 2869 RVA: 0x000220E4 File Offset: 0x000202E4
		public event PlayFabEvents.PlayFabRequestEvent<RegisterQueuedFunctionRequest> OnCloudScriptRegisterQueuedFunctionRequestEvent;

		// Token: 0x1400015C RID: 348
		// (add) Token: 0x06000B36 RID: 2870 RVA: 0x0002211C File Offset: 0x0002031C
		// (remove) Token: 0x06000B37 RID: 2871 RVA: 0x00022154 File Offset: 0x00020354
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.EmptyResult> OnCloudScriptRegisterQueuedFunctionResultEvent;

		// Token: 0x1400015D RID: 349
		// (add) Token: 0x06000B38 RID: 2872 RVA: 0x0002218C File Offset: 0x0002038C
		// (remove) Token: 0x06000B39 RID: 2873 RVA: 0x000221C4 File Offset: 0x000203C4
		public event PlayFabEvents.PlayFabRequestEvent<UnregisterFunctionRequest> OnCloudScriptUnregisterFunctionRequestEvent;

		// Token: 0x1400015E RID: 350
		// (add) Token: 0x06000B3A RID: 2874 RVA: 0x000221FC File Offset: 0x000203FC
		// (remove) Token: 0x06000B3B RID: 2875 RVA: 0x00022234 File Offset: 0x00020434
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.EmptyResult> OnCloudScriptUnregisterFunctionResultEvent;

		// Token: 0x1400015F RID: 351
		// (add) Token: 0x06000B3C RID: 2876 RVA: 0x0002226C File Offset: 0x0002046C
		// (remove) Token: 0x06000B3D RID: 2877 RVA: 0x000222A4 File Offset: 0x000204A4
		public event PlayFabEvents.PlayFabRequestEvent<AbortFileUploadsRequest> OnDataAbortFileUploadsRequestEvent;

		// Token: 0x14000160 RID: 352
		// (add) Token: 0x06000B3E RID: 2878 RVA: 0x000222DC File Offset: 0x000204DC
		// (remove) Token: 0x06000B3F RID: 2879 RVA: 0x00022314 File Offset: 0x00020514
		public event PlayFabEvents.PlayFabResultEvent<AbortFileUploadsResponse> OnDataAbortFileUploadsResultEvent;

		// Token: 0x14000161 RID: 353
		// (add) Token: 0x06000B40 RID: 2880 RVA: 0x0002234C File Offset: 0x0002054C
		// (remove) Token: 0x06000B41 RID: 2881 RVA: 0x00022384 File Offset: 0x00020584
		public event PlayFabEvents.PlayFabRequestEvent<DeleteFilesRequest> OnDataDeleteFilesRequestEvent;

		// Token: 0x14000162 RID: 354
		// (add) Token: 0x06000B42 RID: 2882 RVA: 0x000223BC File Offset: 0x000205BC
		// (remove) Token: 0x06000B43 RID: 2883 RVA: 0x000223F4 File Offset: 0x000205F4
		public event PlayFabEvents.PlayFabResultEvent<DeleteFilesResponse> OnDataDeleteFilesResultEvent;

		// Token: 0x14000163 RID: 355
		// (add) Token: 0x06000B44 RID: 2884 RVA: 0x0002242C File Offset: 0x0002062C
		// (remove) Token: 0x06000B45 RID: 2885 RVA: 0x00022464 File Offset: 0x00020664
		public event PlayFabEvents.PlayFabRequestEvent<FinalizeFileUploadsRequest> OnDataFinalizeFileUploadsRequestEvent;

		// Token: 0x14000164 RID: 356
		// (add) Token: 0x06000B46 RID: 2886 RVA: 0x0002249C File Offset: 0x0002069C
		// (remove) Token: 0x06000B47 RID: 2887 RVA: 0x000224D4 File Offset: 0x000206D4
		public event PlayFabEvents.PlayFabResultEvent<FinalizeFileUploadsResponse> OnDataFinalizeFileUploadsResultEvent;

		// Token: 0x14000165 RID: 357
		// (add) Token: 0x06000B48 RID: 2888 RVA: 0x0002250C File Offset: 0x0002070C
		// (remove) Token: 0x06000B49 RID: 2889 RVA: 0x00022544 File Offset: 0x00020744
		public event PlayFabEvents.PlayFabRequestEvent<GetFilesRequest> OnDataGetFilesRequestEvent;

		// Token: 0x14000166 RID: 358
		// (add) Token: 0x06000B4A RID: 2890 RVA: 0x0002257C File Offset: 0x0002077C
		// (remove) Token: 0x06000B4B RID: 2891 RVA: 0x000225B4 File Offset: 0x000207B4
		public event PlayFabEvents.PlayFabResultEvent<GetFilesResponse> OnDataGetFilesResultEvent;

		// Token: 0x14000167 RID: 359
		// (add) Token: 0x06000B4C RID: 2892 RVA: 0x000225EC File Offset: 0x000207EC
		// (remove) Token: 0x06000B4D RID: 2893 RVA: 0x00022624 File Offset: 0x00020824
		public event PlayFabEvents.PlayFabRequestEvent<GetObjectsRequest> OnDataGetObjectsRequestEvent;

		// Token: 0x14000168 RID: 360
		// (add) Token: 0x06000B4E RID: 2894 RVA: 0x0002265C File Offset: 0x0002085C
		// (remove) Token: 0x06000B4F RID: 2895 RVA: 0x00022694 File Offset: 0x00020894
		public event PlayFabEvents.PlayFabResultEvent<GetObjectsResponse> OnDataGetObjectsResultEvent;

		// Token: 0x14000169 RID: 361
		// (add) Token: 0x06000B50 RID: 2896 RVA: 0x000226CC File Offset: 0x000208CC
		// (remove) Token: 0x06000B51 RID: 2897 RVA: 0x00022704 File Offset: 0x00020904
		public event PlayFabEvents.PlayFabRequestEvent<InitiateFileUploadsRequest> OnDataInitiateFileUploadsRequestEvent;

		// Token: 0x1400016A RID: 362
		// (add) Token: 0x06000B52 RID: 2898 RVA: 0x0002273C File Offset: 0x0002093C
		// (remove) Token: 0x06000B53 RID: 2899 RVA: 0x00022774 File Offset: 0x00020974
		public event PlayFabEvents.PlayFabResultEvent<InitiateFileUploadsResponse> OnDataInitiateFileUploadsResultEvent;

		// Token: 0x1400016B RID: 363
		// (add) Token: 0x06000B54 RID: 2900 RVA: 0x000227AC File Offset: 0x000209AC
		// (remove) Token: 0x06000B55 RID: 2901 RVA: 0x000227E4 File Offset: 0x000209E4
		public event PlayFabEvents.PlayFabRequestEvent<SetObjectsRequest> OnDataSetObjectsRequestEvent;

		// Token: 0x1400016C RID: 364
		// (add) Token: 0x06000B56 RID: 2902 RVA: 0x0002281C File Offset: 0x00020A1C
		// (remove) Token: 0x06000B57 RID: 2903 RVA: 0x00022854 File Offset: 0x00020A54
		public event PlayFabEvents.PlayFabResultEvent<SetObjectsResponse> OnDataSetObjectsResultEvent;

		// Token: 0x1400016D RID: 365
		// (add) Token: 0x06000B58 RID: 2904 RVA: 0x0002288C File Offset: 0x00020A8C
		// (remove) Token: 0x06000B59 RID: 2905 RVA: 0x000228C4 File Offset: 0x00020AC4
		public event PlayFabEvents.PlayFabRequestEvent<AddInventoryItemsRequest> OnEconomyAddInventoryItemsRequestEvent;

		// Token: 0x1400016E RID: 366
		// (add) Token: 0x06000B5A RID: 2906 RVA: 0x000228FC File Offset: 0x00020AFC
		// (remove) Token: 0x06000B5B RID: 2907 RVA: 0x00022934 File Offset: 0x00020B34
		public event PlayFabEvents.PlayFabResultEvent<AddInventoryItemsResponse> OnEconomyAddInventoryItemsResultEvent;

		// Token: 0x1400016F RID: 367
		// (add) Token: 0x06000B5C RID: 2908 RVA: 0x0002296C File Offset: 0x00020B6C
		// (remove) Token: 0x06000B5D RID: 2909 RVA: 0x000229A4 File Offset: 0x00020BA4
		public event PlayFabEvents.PlayFabRequestEvent<CreateDraftItemRequest> OnEconomyCreateDraftItemRequestEvent;

		// Token: 0x14000170 RID: 368
		// (add) Token: 0x06000B5E RID: 2910 RVA: 0x000229DC File Offset: 0x00020BDC
		// (remove) Token: 0x06000B5F RID: 2911 RVA: 0x00022A14 File Offset: 0x00020C14
		public event PlayFabEvents.PlayFabResultEvent<CreateDraftItemResponse> OnEconomyCreateDraftItemResultEvent;

		// Token: 0x14000171 RID: 369
		// (add) Token: 0x06000B60 RID: 2912 RVA: 0x00022A4C File Offset: 0x00020C4C
		// (remove) Token: 0x06000B61 RID: 2913 RVA: 0x00022A84 File Offset: 0x00020C84
		public event PlayFabEvents.PlayFabRequestEvent<CreateUploadUrlsRequest> OnEconomyCreateUploadUrlsRequestEvent;

		// Token: 0x14000172 RID: 370
		// (add) Token: 0x06000B62 RID: 2914 RVA: 0x00022ABC File Offset: 0x00020CBC
		// (remove) Token: 0x06000B63 RID: 2915 RVA: 0x00022AF4 File Offset: 0x00020CF4
		public event PlayFabEvents.PlayFabResultEvent<CreateUploadUrlsResponse> OnEconomyCreateUploadUrlsResultEvent;

		// Token: 0x14000173 RID: 371
		// (add) Token: 0x06000B64 RID: 2916 RVA: 0x00022B2C File Offset: 0x00020D2C
		// (remove) Token: 0x06000B65 RID: 2917 RVA: 0x00022B64 File Offset: 0x00020D64
		public event PlayFabEvents.PlayFabRequestEvent<DeleteEntityItemReviewsRequest> OnEconomyDeleteEntityItemReviewsRequestEvent;

		// Token: 0x14000174 RID: 372
		// (add) Token: 0x06000B66 RID: 2918 RVA: 0x00022B9C File Offset: 0x00020D9C
		// (remove) Token: 0x06000B67 RID: 2919 RVA: 0x00022BD4 File Offset: 0x00020DD4
		public event PlayFabEvents.PlayFabResultEvent<DeleteEntityItemReviewsResponse> OnEconomyDeleteEntityItemReviewsResultEvent;

		// Token: 0x14000175 RID: 373
		// (add) Token: 0x06000B68 RID: 2920 RVA: 0x00022C0C File Offset: 0x00020E0C
		// (remove) Token: 0x06000B69 RID: 2921 RVA: 0x00022C44 File Offset: 0x00020E44
		public event PlayFabEvents.PlayFabRequestEvent<DeleteInventoryCollectionRequest> OnEconomyDeleteInventoryCollectionRequestEvent;

		// Token: 0x14000176 RID: 374
		// (add) Token: 0x06000B6A RID: 2922 RVA: 0x00022C7C File Offset: 0x00020E7C
		// (remove) Token: 0x06000B6B RID: 2923 RVA: 0x00022CB4 File Offset: 0x00020EB4
		public event PlayFabEvents.PlayFabResultEvent<DeleteInventoryCollectionResponse> OnEconomyDeleteInventoryCollectionResultEvent;

		// Token: 0x14000177 RID: 375
		// (add) Token: 0x06000B6C RID: 2924 RVA: 0x00022CEC File Offset: 0x00020EEC
		// (remove) Token: 0x06000B6D RID: 2925 RVA: 0x00022D24 File Offset: 0x00020F24
		public event PlayFabEvents.PlayFabRequestEvent<DeleteInventoryItemsRequest> OnEconomyDeleteInventoryItemsRequestEvent;

		// Token: 0x14000178 RID: 376
		// (add) Token: 0x06000B6E RID: 2926 RVA: 0x00022D5C File Offset: 0x00020F5C
		// (remove) Token: 0x06000B6F RID: 2927 RVA: 0x00022D94 File Offset: 0x00020F94
		public event PlayFabEvents.PlayFabResultEvent<DeleteInventoryItemsResponse> OnEconomyDeleteInventoryItemsResultEvent;

		// Token: 0x14000179 RID: 377
		// (add) Token: 0x06000B70 RID: 2928 RVA: 0x00022DCC File Offset: 0x00020FCC
		// (remove) Token: 0x06000B71 RID: 2929 RVA: 0x00022E04 File Offset: 0x00021004
		public event PlayFabEvents.PlayFabRequestEvent<DeleteItemRequest> OnEconomyDeleteItemRequestEvent;

		// Token: 0x1400017A RID: 378
		// (add) Token: 0x06000B72 RID: 2930 RVA: 0x00022E3C File Offset: 0x0002103C
		// (remove) Token: 0x06000B73 RID: 2931 RVA: 0x00022E74 File Offset: 0x00021074
		public event PlayFabEvents.PlayFabResultEvent<DeleteItemResponse> OnEconomyDeleteItemResultEvent;

		// Token: 0x1400017B RID: 379
		// (add) Token: 0x06000B74 RID: 2932 RVA: 0x00022EAC File Offset: 0x000210AC
		// (remove) Token: 0x06000B75 RID: 2933 RVA: 0x00022EE4 File Offset: 0x000210E4
		public event PlayFabEvents.PlayFabRequestEvent<ExecuteInventoryOperationsRequest> OnEconomyExecuteInventoryOperationsRequestEvent;

		// Token: 0x1400017C RID: 380
		// (add) Token: 0x06000B76 RID: 2934 RVA: 0x00022F1C File Offset: 0x0002111C
		// (remove) Token: 0x06000B77 RID: 2935 RVA: 0x00022F54 File Offset: 0x00021154
		public event PlayFabEvents.PlayFabResultEvent<ExecuteInventoryOperationsResponse> OnEconomyExecuteInventoryOperationsResultEvent;

		// Token: 0x1400017D RID: 381
		// (add) Token: 0x06000B78 RID: 2936 RVA: 0x00022F8C File Offset: 0x0002118C
		// (remove) Token: 0x06000B79 RID: 2937 RVA: 0x00022FC4 File Offset: 0x000211C4
		public event PlayFabEvents.PlayFabRequestEvent<GetCatalogConfigRequest> OnEconomyGetCatalogConfigRequestEvent;

		// Token: 0x1400017E RID: 382
		// (add) Token: 0x06000B7A RID: 2938 RVA: 0x00022FFC File Offset: 0x000211FC
		// (remove) Token: 0x06000B7B RID: 2939 RVA: 0x00023034 File Offset: 0x00021234
		public event PlayFabEvents.PlayFabResultEvent<GetCatalogConfigResponse> OnEconomyGetCatalogConfigResultEvent;

		// Token: 0x1400017F RID: 383
		// (add) Token: 0x06000B7C RID: 2940 RVA: 0x0002306C File Offset: 0x0002126C
		// (remove) Token: 0x06000B7D RID: 2941 RVA: 0x000230A4 File Offset: 0x000212A4
		public event PlayFabEvents.PlayFabRequestEvent<GetDraftItemRequest> OnEconomyGetDraftItemRequestEvent;

		// Token: 0x14000180 RID: 384
		// (add) Token: 0x06000B7E RID: 2942 RVA: 0x000230DC File Offset: 0x000212DC
		// (remove) Token: 0x06000B7F RID: 2943 RVA: 0x00023114 File Offset: 0x00021314
		public event PlayFabEvents.PlayFabResultEvent<GetDraftItemResponse> OnEconomyGetDraftItemResultEvent;

		// Token: 0x14000181 RID: 385
		// (add) Token: 0x06000B80 RID: 2944 RVA: 0x0002314C File Offset: 0x0002134C
		// (remove) Token: 0x06000B81 RID: 2945 RVA: 0x00023184 File Offset: 0x00021384
		public event PlayFabEvents.PlayFabRequestEvent<GetDraftItemsRequest> OnEconomyGetDraftItemsRequestEvent;

		// Token: 0x14000182 RID: 386
		// (add) Token: 0x06000B82 RID: 2946 RVA: 0x000231BC File Offset: 0x000213BC
		// (remove) Token: 0x06000B83 RID: 2947 RVA: 0x000231F4 File Offset: 0x000213F4
		public event PlayFabEvents.PlayFabResultEvent<GetDraftItemsResponse> OnEconomyGetDraftItemsResultEvent;

		// Token: 0x14000183 RID: 387
		// (add) Token: 0x06000B84 RID: 2948 RVA: 0x0002322C File Offset: 0x0002142C
		// (remove) Token: 0x06000B85 RID: 2949 RVA: 0x00023264 File Offset: 0x00021464
		public event PlayFabEvents.PlayFabRequestEvent<GetEntityDraftItemsRequest> OnEconomyGetEntityDraftItemsRequestEvent;

		// Token: 0x14000184 RID: 388
		// (add) Token: 0x06000B86 RID: 2950 RVA: 0x0002329C File Offset: 0x0002149C
		// (remove) Token: 0x06000B87 RID: 2951 RVA: 0x000232D4 File Offset: 0x000214D4
		public event PlayFabEvents.PlayFabResultEvent<GetEntityDraftItemsResponse> OnEconomyGetEntityDraftItemsResultEvent;

		// Token: 0x14000185 RID: 389
		// (add) Token: 0x06000B88 RID: 2952 RVA: 0x0002330C File Offset: 0x0002150C
		// (remove) Token: 0x06000B89 RID: 2953 RVA: 0x00023344 File Offset: 0x00021544
		public event PlayFabEvents.PlayFabRequestEvent<GetEntityItemReviewRequest> OnEconomyGetEntityItemReviewRequestEvent;

		// Token: 0x14000186 RID: 390
		// (add) Token: 0x06000B8A RID: 2954 RVA: 0x0002337C File Offset: 0x0002157C
		// (remove) Token: 0x06000B8B RID: 2955 RVA: 0x000233B4 File Offset: 0x000215B4
		public event PlayFabEvents.PlayFabResultEvent<GetEntityItemReviewResponse> OnEconomyGetEntityItemReviewResultEvent;

		// Token: 0x14000187 RID: 391
		// (add) Token: 0x06000B8C RID: 2956 RVA: 0x000233EC File Offset: 0x000215EC
		// (remove) Token: 0x06000B8D RID: 2957 RVA: 0x00023424 File Offset: 0x00021624
		public event PlayFabEvents.PlayFabRequestEvent<GetInventoryCollectionIdsRequest> OnEconomyGetInventoryCollectionIdsRequestEvent;

		// Token: 0x14000188 RID: 392
		// (add) Token: 0x06000B8E RID: 2958 RVA: 0x0002345C File Offset: 0x0002165C
		// (remove) Token: 0x06000B8F RID: 2959 RVA: 0x00023494 File Offset: 0x00021694
		public event PlayFabEvents.PlayFabResultEvent<GetInventoryCollectionIdsResponse> OnEconomyGetInventoryCollectionIdsResultEvent;

		// Token: 0x14000189 RID: 393
		// (add) Token: 0x06000B90 RID: 2960 RVA: 0x000234CC File Offset: 0x000216CC
		// (remove) Token: 0x06000B91 RID: 2961 RVA: 0x00023504 File Offset: 0x00021704
		public event PlayFabEvents.PlayFabRequestEvent<GetInventoryItemsRequest> OnEconomyGetInventoryItemsRequestEvent;

		// Token: 0x1400018A RID: 394
		// (add) Token: 0x06000B92 RID: 2962 RVA: 0x0002353C File Offset: 0x0002173C
		// (remove) Token: 0x06000B93 RID: 2963 RVA: 0x00023574 File Offset: 0x00021774
		public event PlayFabEvents.PlayFabResultEvent<GetInventoryItemsResponse> OnEconomyGetInventoryItemsResultEvent;

		// Token: 0x1400018B RID: 395
		// (add) Token: 0x06000B94 RID: 2964 RVA: 0x000235AC File Offset: 0x000217AC
		// (remove) Token: 0x06000B95 RID: 2965 RVA: 0x000235E4 File Offset: 0x000217E4
		public event PlayFabEvents.PlayFabRequestEvent<GetItemRequest> OnEconomyGetItemRequestEvent;

		// Token: 0x1400018C RID: 396
		// (add) Token: 0x06000B96 RID: 2966 RVA: 0x0002361C File Offset: 0x0002181C
		// (remove) Token: 0x06000B97 RID: 2967 RVA: 0x00023654 File Offset: 0x00021854
		public event PlayFabEvents.PlayFabResultEvent<GetItemResponse> OnEconomyGetItemResultEvent;

		// Token: 0x1400018D RID: 397
		// (add) Token: 0x06000B98 RID: 2968 RVA: 0x0002368C File Offset: 0x0002188C
		// (remove) Token: 0x06000B99 RID: 2969 RVA: 0x000236C4 File Offset: 0x000218C4
		public event PlayFabEvents.PlayFabRequestEvent<GetItemContainersRequest> OnEconomyGetItemContainersRequestEvent;

		// Token: 0x1400018E RID: 398
		// (add) Token: 0x06000B9A RID: 2970 RVA: 0x000236FC File Offset: 0x000218FC
		// (remove) Token: 0x06000B9B RID: 2971 RVA: 0x00023734 File Offset: 0x00021934
		public event PlayFabEvents.PlayFabResultEvent<GetItemContainersResponse> OnEconomyGetItemContainersResultEvent;

		// Token: 0x1400018F RID: 399
		// (add) Token: 0x06000B9C RID: 2972 RVA: 0x0002376C File Offset: 0x0002196C
		// (remove) Token: 0x06000B9D RID: 2973 RVA: 0x000237A4 File Offset: 0x000219A4
		public event PlayFabEvents.PlayFabRequestEvent<GetItemModerationStateRequest> OnEconomyGetItemModerationStateRequestEvent;

		// Token: 0x14000190 RID: 400
		// (add) Token: 0x06000B9E RID: 2974 RVA: 0x000237DC File Offset: 0x000219DC
		// (remove) Token: 0x06000B9F RID: 2975 RVA: 0x00023814 File Offset: 0x00021A14
		public event PlayFabEvents.PlayFabResultEvent<GetItemModerationStateResponse> OnEconomyGetItemModerationStateResultEvent;

		// Token: 0x14000191 RID: 401
		// (add) Token: 0x06000BA0 RID: 2976 RVA: 0x0002384C File Offset: 0x00021A4C
		// (remove) Token: 0x06000BA1 RID: 2977 RVA: 0x00023884 File Offset: 0x00021A84
		public event PlayFabEvents.PlayFabRequestEvent<GetItemPublishStatusRequest> OnEconomyGetItemPublishStatusRequestEvent;

		// Token: 0x14000192 RID: 402
		// (add) Token: 0x06000BA2 RID: 2978 RVA: 0x000238BC File Offset: 0x00021ABC
		// (remove) Token: 0x06000BA3 RID: 2979 RVA: 0x000238F4 File Offset: 0x00021AF4
		public event PlayFabEvents.PlayFabResultEvent<GetItemPublishStatusResponse> OnEconomyGetItemPublishStatusResultEvent;

		// Token: 0x14000193 RID: 403
		// (add) Token: 0x06000BA4 RID: 2980 RVA: 0x0002392C File Offset: 0x00021B2C
		// (remove) Token: 0x06000BA5 RID: 2981 RVA: 0x00023964 File Offset: 0x00021B64
		public event PlayFabEvents.PlayFabRequestEvent<GetItemReviewsRequest> OnEconomyGetItemReviewsRequestEvent;

		// Token: 0x14000194 RID: 404
		// (add) Token: 0x06000BA6 RID: 2982 RVA: 0x0002399C File Offset: 0x00021B9C
		// (remove) Token: 0x06000BA7 RID: 2983 RVA: 0x000239D4 File Offset: 0x00021BD4
		public event PlayFabEvents.PlayFabResultEvent<GetItemReviewsResponse> OnEconomyGetItemReviewsResultEvent;

		// Token: 0x14000195 RID: 405
		// (add) Token: 0x06000BA8 RID: 2984 RVA: 0x00023A0C File Offset: 0x00021C0C
		// (remove) Token: 0x06000BA9 RID: 2985 RVA: 0x00023A44 File Offset: 0x00021C44
		public event PlayFabEvents.PlayFabRequestEvent<GetItemReviewSummaryRequest> OnEconomyGetItemReviewSummaryRequestEvent;

		// Token: 0x14000196 RID: 406
		// (add) Token: 0x06000BAA RID: 2986 RVA: 0x00023A7C File Offset: 0x00021C7C
		// (remove) Token: 0x06000BAB RID: 2987 RVA: 0x00023AB4 File Offset: 0x00021CB4
		public event PlayFabEvents.PlayFabResultEvent<GetItemReviewSummaryResponse> OnEconomyGetItemReviewSummaryResultEvent;

		// Token: 0x14000197 RID: 407
		// (add) Token: 0x06000BAC RID: 2988 RVA: 0x00023AEC File Offset: 0x00021CEC
		// (remove) Token: 0x06000BAD RID: 2989 RVA: 0x00023B24 File Offset: 0x00021D24
		public event PlayFabEvents.PlayFabRequestEvent<GetItemsRequest> OnEconomyGetItemsRequestEvent;

		// Token: 0x14000198 RID: 408
		// (add) Token: 0x06000BAE RID: 2990 RVA: 0x00023B5C File Offset: 0x00021D5C
		// (remove) Token: 0x06000BAF RID: 2991 RVA: 0x00023B94 File Offset: 0x00021D94
		public event PlayFabEvents.PlayFabResultEvent<GetItemsResponse> OnEconomyGetItemsResultEvent;

		// Token: 0x14000199 RID: 409
		// (add) Token: 0x06000BB0 RID: 2992 RVA: 0x00023BCC File Offset: 0x00021DCC
		// (remove) Token: 0x06000BB1 RID: 2993 RVA: 0x00023C04 File Offset: 0x00021E04
		public event PlayFabEvents.PlayFabRequestEvent<GetMicrosoftStoreAccessTokensRequest> OnEconomyGetMicrosoftStoreAccessTokensRequestEvent;

		// Token: 0x1400019A RID: 410
		// (add) Token: 0x06000BB2 RID: 2994 RVA: 0x00023C3C File Offset: 0x00021E3C
		// (remove) Token: 0x06000BB3 RID: 2995 RVA: 0x00023C74 File Offset: 0x00021E74
		public event PlayFabEvents.PlayFabResultEvent<GetMicrosoftStoreAccessTokensResponse> OnEconomyGetMicrosoftStoreAccessTokensResultEvent;

		// Token: 0x1400019B RID: 411
		// (add) Token: 0x06000BB4 RID: 2996 RVA: 0x00023CAC File Offset: 0x00021EAC
		// (remove) Token: 0x06000BB5 RID: 2997 RVA: 0x00023CE4 File Offset: 0x00021EE4
		public event PlayFabEvents.PlayFabRequestEvent<PublishDraftItemRequest> OnEconomyPublishDraftItemRequestEvent;

		// Token: 0x1400019C RID: 412
		// (add) Token: 0x06000BB6 RID: 2998 RVA: 0x00023D1C File Offset: 0x00021F1C
		// (remove) Token: 0x06000BB7 RID: 2999 RVA: 0x00023D54 File Offset: 0x00021F54
		public event PlayFabEvents.PlayFabResultEvent<PublishDraftItemResponse> OnEconomyPublishDraftItemResultEvent;

		// Token: 0x1400019D RID: 413
		// (add) Token: 0x06000BB8 RID: 3000 RVA: 0x00023D8C File Offset: 0x00021F8C
		// (remove) Token: 0x06000BB9 RID: 3001 RVA: 0x00023DC4 File Offset: 0x00021FC4
		public event PlayFabEvents.PlayFabRequestEvent<PurchaseInventoryItemsRequest> OnEconomyPurchaseInventoryItemsRequestEvent;

		// Token: 0x1400019E RID: 414
		// (add) Token: 0x06000BBA RID: 3002 RVA: 0x00023DFC File Offset: 0x00021FFC
		// (remove) Token: 0x06000BBB RID: 3003 RVA: 0x00023E34 File Offset: 0x00022034
		public event PlayFabEvents.PlayFabResultEvent<PurchaseInventoryItemsResponse> OnEconomyPurchaseInventoryItemsResultEvent;

		// Token: 0x1400019F RID: 415
		// (add) Token: 0x06000BBC RID: 3004 RVA: 0x00023E6C File Offset: 0x0002206C
		// (remove) Token: 0x06000BBD RID: 3005 RVA: 0x00023EA4 File Offset: 0x000220A4
		public event PlayFabEvents.PlayFabRequestEvent<RedeemAppleAppStoreInventoryItemsRequest> OnEconomyRedeemAppleAppStoreInventoryItemsRequestEvent;

		// Token: 0x140001A0 RID: 416
		// (add) Token: 0x06000BBE RID: 3006 RVA: 0x00023EDC File Offset: 0x000220DC
		// (remove) Token: 0x06000BBF RID: 3007 RVA: 0x00023F14 File Offset: 0x00022114
		public event PlayFabEvents.PlayFabResultEvent<RedeemAppleAppStoreInventoryItemsResponse> OnEconomyRedeemAppleAppStoreInventoryItemsResultEvent;

		// Token: 0x140001A1 RID: 417
		// (add) Token: 0x06000BC0 RID: 3008 RVA: 0x00023F4C File Offset: 0x0002214C
		// (remove) Token: 0x06000BC1 RID: 3009 RVA: 0x00023F84 File Offset: 0x00022184
		public event PlayFabEvents.PlayFabRequestEvent<RedeemGooglePlayInventoryItemsRequest> OnEconomyRedeemGooglePlayInventoryItemsRequestEvent;

		// Token: 0x140001A2 RID: 418
		// (add) Token: 0x06000BC2 RID: 3010 RVA: 0x00023FBC File Offset: 0x000221BC
		// (remove) Token: 0x06000BC3 RID: 3011 RVA: 0x00023FF4 File Offset: 0x000221F4
		public event PlayFabEvents.PlayFabResultEvent<RedeemGooglePlayInventoryItemsResponse> OnEconomyRedeemGooglePlayInventoryItemsResultEvent;

		// Token: 0x140001A3 RID: 419
		// (add) Token: 0x06000BC4 RID: 3012 RVA: 0x0002402C File Offset: 0x0002222C
		// (remove) Token: 0x06000BC5 RID: 3013 RVA: 0x00024064 File Offset: 0x00022264
		public event PlayFabEvents.PlayFabRequestEvent<RedeemMicrosoftStoreInventoryItemsRequest> OnEconomyRedeemMicrosoftStoreInventoryItemsRequestEvent;

		// Token: 0x140001A4 RID: 420
		// (add) Token: 0x06000BC6 RID: 3014 RVA: 0x0002409C File Offset: 0x0002229C
		// (remove) Token: 0x06000BC7 RID: 3015 RVA: 0x000240D4 File Offset: 0x000222D4
		public event PlayFabEvents.PlayFabResultEvent<RedeemMicrosoftStoreInventoryItemsResponse> OnEconomyRedeemMicrosoftStoreInventoryItemsResultEvent;

		// Token: 0x140001A5 RID: 421
		// (add) Token: 0x06000BC8 RID: 3016 RVA: 0x0002410C File Offset: 0x0002230C
		// (remove) Token: 0x06000BC9 RID: 3017 RVA: 0x00024144 File Offset: 0x00022344
		public event PlayFabEvents.PlayFabRequestEvent<RedeemNintendoEShopInventoryItemsRequest> OnEconomyRedeemNintendoEShopInventoryItemsRequestEvent;

		// Token: 0x140001A6 RID: 422
		// (add) Token: 0x06000BCA RID: 3018 RVA: 0x0002417C File Offset: 0x0002237C
		// (remove) Token: 0x06000BCB RID: 3019 RVA: 0x000241B4 File Offset: 0x000223B4
		public event PlayFabEvents.PlayFabResultEvent<RedeemNintendoEShopInventoryItemsResponse> OnEconomyRedeemNintendoEShopInventoryItemsResultEvent;

		// Token: 0x140001A7 RID: 423
		// (add) Token: 0x06000BCC RID: 3020 RVA: 0x000241EC File Offset: 0x000223EC
		// (remove) Token: 0x06000BCD RID: 3021 RVA: 0x00024224 File Offset: 0x00022424
		public event PlayFabEvents.PlayFabRequestEvent<RedeemPlayStationStoreInventoryItemsRequest> OnEconomyRedeemPlayStationStoreInventoryItemsRequestEvent;

		// Token: 0x140001A8 RID: 424
		// (add) Token: 0x06000BCE RID: 3022 RVA: 0x0002425C File Offset: 0x0002245C
		// (remove) Token: 0x06000BCF RID: 3023 RVA: 0x00024294 File Offset: 0x00022494
		public event PlayFabEvents.PlayFabResultEvent<RedeemPlayStationStoreInventoryItemsResponse> OnEconomyRedeemPlayStationStoreInventoryItemsResultEvent;

		// Token: 0x140001A9 RID: 425
		// (add) Token: 0x06000BD0 RID: 3024 RVA: 0x000242CC File Offset: 0x000224CC
		// (remove) Token: 0x06000BD1 RID: 3025 RVA: 0x00024304 File Offset: 0x00022504
		public event PlayFabEvents.PlayFabRequestEvent<RedeemSteamInventoryItemsRequest> OnEconomyRedeemSteamInventoryItemsRequestEvent;

		// Token: 0x140001AA RID: 426
		// (add) Token: 0x06000BD2 RID: 3026 RVA: 0x0002433C File Offset: 0x0002253C
		// (remove) Token: 0x06000BD3 RID: 3027 RVA: 0x00024374 File Offset: 0x00022574
		public event PlayFabEvents.PlayFabResultEvent<RedeemSteamInventoryItemsResponse> OnEconomyRedeemSteamInventoryItemsResultEvent;

		// Token: 0x140001AB RID: 427
		// (add) Token: 0x06000BD4 RID: 3028 RVA: 0x000243AC File Offset: 0x000225AC
		// (remove) Token: 0x06000BD5 RID: 3029 RVA: 0x000243E4 File Offset: 0x000225E4
		public event PlayFabEvents.PlayFabRequestEvent<ReportItemRequest> OnEconomyReportItemRequestEvent;

		// Token: 0x140001AC RID: 428
		// (add) Token: 0x06000BD6 RID: 3030 RVA: 0x0002441C File Offset: 0x0002261C
		// (remove) Token: 0x06000BD7 RID: 3031 RVA: 0x00024454 File Offset: 0x00022654
		public event PlayFabEvents.PlayFabResultEvent<ReportItemResponse> OnEconomyReportItemResultEvent;

		// Token: 0x140001AD RID: 429
		// (add) Token: 0x06000BD8 RID: 3032 RVA: 0x0002448C File Offset: 0x0002268C
		// (remove) Token: 0x06000BD9 RID: 3033 RVA: 0x000244C4 File Offset: 0x000226C4
		public event PlayFabEvents.PlayFabRequestEvent<ReportItemReviewRequest> OnEconomyReportItemReviewRequestEvent;

		// Token: 0x140001AE RID: 430
		// (add) Token: 0x06000BDA RID: 3034 RVA: 0x000244FC File Offset: 0x000226FC
		// (remove) Token: 0x06000BDB RID: 3035 RVA: 0x00024534 File Offset: 0x00022734
		public event PlayFabEvents.PlayFabResultEvent<ReportItemReviewResponse> OnEconomyReportItemReviewResultEvent;

		// Token: 0x140001AF RID: 431
		// (add) Token: 0x06000BDC RID: 3036 RVA: 0x0002456C File Offset: 0x0002276C
		// (remove) Token: 0x06000BDD RID: 3037 RVA: 0x000245A4 File Offset: 0x000227A4
		public event PlayFabEvents.PlayFabRequestEvent<ReviewItemRequest> OnEconomyReviewItemRequestEvent;

		// Token: 0x140001B0 RID: 432
		// (add) Token: 0x06000BDE RID: 3038 RVA: 0x000245DC File Offset: 0x000227DC
		// (remove) Token: 0x06000BDF RID: 3039 RVA: 0x00024614 File Offset: 0x00022814
		public event PlayFabEvents.PlayFabResultEvent<ReviewItemResponse> OnEconomyReviewItemResultEvent;

		// Token: 0x140001B1 RID: 433
		// (add) Token: 0x06000BE0 RID: 3040 RVA: 0x0002464C File Offset: 0x0002284C
		// (remove) Token: 0x06000BE1 RID: 3041 RVA: 0x00024684 File Offset: 0x00022884
		public event PlayFabEvents.PlayFabRequestEvent<SearchItemsRequest> OnEconomySearchItemsRequestEvent;

		// Token: 0x140001B2 RID: 434
		// (add) Token: 0x06000BE2 RID: 3042 RVA: 0x000246BC File Offset: 0x000228BC
		// (remove) Token: 0x06000BE3 RID: 3043 RVA: 0x000246F4 File Offset: 0x000228F4
		public event PlayFabEvents.PlayFabResultEvent<SearchItemsResponse> OnEconomySearchItemsResultEvent;

		// Token: 0x140001B3 RID: 435
		// (add) Token: 0x06000BE4 RID: 3044 RVA: 0x0002472C File Offset: 0x0002292C
		// (remove) Token: 0x06000BE5 RID: 3045 RVA: 0x00024764 File Offset: 0x00022964
		public event PlayFabEvents.PlayFabRequestEvent<SetItemModerationStateRequest> OnEconomySetItemModerationStateRequestEvent;

		// Token: 0x140001B4 RID: 436
		// (add) Token: 0x06000BE6 RID: 3046 RVA: 0x0002479C File Offset: 0x0002299C
		// (remove) Token: 0x06000BE7 RID: 3047 RVA: 0x000247D4 File Offset: 0x000229D4
		public event PlayFabEvents.PlayFabResultEvent<SetItemModerationStateResponse> OnEconomySetItemModerationStateResultEvent;

		// Token: 0x140001B5 RID: 437
		// (add) Token: 0x06000BE8 RID: 3048 RVA: 0x0002480C File Offset: 0x00022A0C
		// (remove) Token: 0x06000BE9 RID: 3049 RVA: 0x00024844 File Offset: 0x00022A44
		public event PlayFabEvents.PlayFabRequestEvent<SubmitItemReviewVoteRequest> OnEconomySubmitItemReviewVoteRequestEvent;

		// Token: 0x140001B6 RID: 438
		// (add) Token: 0x06000BEA RID: 3050 RVA: 0x0002487C File Offset: 0x00022A7C
		// (remove) Token: 0x06000BEB RID: 3051 RVA: 0x000248B4 File Offset: 0x00022AB4
		public event PlayFabEvents.PlayFabResultEvent<SubmitItemReviewVoteResponse> OnEconomySubmitItemReviewVoteResultEvent;

		// Token: 0x140001B7 RID: 439
		// (add) Token: 0x06000BEC RID: 3052 RVA: 0x000248EC File Offset: 0x00022AEC
		// (remove) Token: 0x06000BED RID: 3053 RVA: 0x00024924 File Offset: 0x00022B24
		public event PlayFabEvents.PlayFabRequestEvent<SubtractInventoryItemsRequest> OnEconomySubtractInventoryItemsRequestEvent;

		// Token: 0x140001B8 RID: 440
		// (add) Token: 0x06000BEE RID: 3054 RVA: 0x0002495C File Offset: 0x00022B5C
		// (remove) Token: 0x06000BEF RID: 3055 RVA: 0x00024994 File Offset: 0x00022B94
		public event PlayFabEvents.PlayFabResultEvent<SubtractInventoryItemsResponse> OnEconomySubtractInventoryItemsResultEvent;

		// Token: 0x140001B9 RID: 441
		// (add) Token: 0x06000BF0 RID: 3056 RVA: 0x000249CC File Offset: 0x00022BCC
		// (remove) Token: 0x06000BF1 RID: 3057 RVA: 0x00024A04 File Offset: 0x00022C04
		public event PlayFabEvents.PlayFabRequestEvent<TakedownItemReviewsRequest> OnEconomyTakedownItemReviewsRequestEvent;

		// Token: 0x140001BA RID: 442
		// (add) Token: 0x06000BF2 RID: 3058 RVA: 0x00024A3C File Offset: 0x00022C3C
		// (remove) Token: 0x06000BF3 RID: 3059 RVA: 0x00024A74 File Offset: 0x00022C74
		public event PlayFabEvents.PlayFabResultEvent<TakedownItemReviewsResponse> OnEconomyTakedownItemReviewsResultEvent;

		// Token: 0x140001BB RID: 443
		// (add) Token: 0x06000BF4 RID: 3060 RVA: 0x00024AAC File Offset: 0x00022CAC
		// (remove) Token: 0x06000BF5 RID: 3061 RVA: 0x00024AE4 File Offset: 0x00022CE4
		public event PlayFabEvents.PlayFabRequestEvent<TransferInventoryItemsRequest> OnEconomyTransferInventoryItemsRequestEvent;

		// Token: 0x140001BC RID: 444
		// (add) Token: 0x06000BF6 RID: 3062 RVA: 0x00024B1C File Offset: 0x00022D1C
		// (remove) Token: 0x06000BF7 RID: 3063 RVA: 0x00024B54 File Offset: 0x00022D54
		public event PlayFabEvents.PlayFabResultEvent<TransferInventoryItemsResponse> OnEconomyTransferInventoryItemsResultEvent;

		// Token: 0x140001BD RID: 445
		// (add) Token: 0x06000BF8 RID: 3064 RVA: 0x00024B8C File Offset: 0x00022D8C
		// (remove) Token: 0x06000BF9 RID: 3065 RVA: 0x00024BC4 File Offset: 0x00022DC4
		public event PlayFabEvents.PlayFabRequestEvent<UpdateCatalogConfigRequest> OnEconomyUpdateCatalogConfigRequestEvent;

		// Token: 0x140001BE RID: 446
		// (add) Token: 0x06000BFA RID: 3066 RVA: 0x00024BFC File Offset: 0x00022DFC
		// (remove) Token: 0x06000BFB RID: 3067 RVA: 0x00024C34 File Offset: 0x00022E34
		public event PlayFabEvents.PlayFabResultEvent<UpdateCatalogConfigResponse> OnEconomyUpdateCatalogConfigResultEvent;

		// Token: 0x140001BF RID: 447
		// (add) Token: 0x06000BFC RID: 3068 RVA: 0x00024C6C File Offset: 0x00022E6C
		// (remove) Token: 0x06000BFD RID: 3069 RVA: 0x00024CA4 File Offset: 0x00022EA4
		public event PlayFabEvents.PlayFabRequestEvent<UpdateDraftItemRequest> OnEconomyUpdateDraftItemRequestEvent;

		// Token: 0x140001C0 RID: 448
		// (add) Token: 0x06000BFE RID: 3070 RVA: 0x00024CDC File Offset: 0x00022EDC
		// (remove) Token: 0x06000BFF RID: 3071 RVA: 0x00024D14 File Offset: 0x00022F14
		public event PlayFabEvents.PlayFabResultEvent<UpdateDraftItemResponse> OnEconomyUpdateDraftItemResultEvent;

		// Token: 0x140001C1 RID: 449
		// (add) Token: 0x06000C00 RID: 3072 RVA: 0x00024D4C File Offset: 0x00022F4C
		// (remove) Token: 0x06000C01 RID: 3073 RVA: 0x00024D84 File Offset: 0x00022F84
		public event PlayFabEvents.PlayFabRequestEvent<UpdateInventoryItemsRequest> OnEconomyUpdateInventoryItemsRequestEvent;

		// Token: 0x140001C2 RID: 450
		// (add) Token: 0x06000C02 RID: 3074 RVA: 0x00024DBC File Offset: 0x00022FBC
		// (remove) Token: 0x06000C03 RID: 3075 RVA: 0x00024DF4 File Offset: 0x00022FF4
		public event PlayFabEvents.PlayFabResultEvent<UpdateInventoryItemsResponse> OnEconomyUpdateInventoryItemsResultEvent;

		// Token: 0x140001C3 RID: 451
		// (add) Token: 0x06000C04 RID: 3076 RVA: 0x00024E2C File Offset: 0x0002302C
		// (remove) Token: 0x06000C05 RID: 3077 RVA: 0x00024E64 File Offset: 0x00023064
		public event PlayFabEvents.PlayFabRequestEvent<WriteEventsRequest> OnEventsWriteEventsRequestEvent;

		// Token: 0x140001C4 RID: 452
		// (add) Token: 0x06000C06 RID: 3078 RVA: 0x00024E9C File Offset: 0x0002309C
		// (remove) Token: 0x06000C07 RID: 3079 RVA: 0x00024ED4 File Offset: 0x000230D4
		public event PlayFabEvents.PlayFabResultEvent<WriteEventsResponse> OnEventsWriteEventsResultEvent;

		// Token: 0x140001C5 RID: 453
		// (add) Token: 0x06000C08 RID: 3080 RVA: 0x00024F0C File Offset: 0x0002310C
		// (remove) Token: 0x06000C09 RID: 3081 RVA: 0x00024F44 File Offset: 0x00023144
		public event PlayFabEvents.PlayFabRequestEvent<WriteEventsRequest> OnEventsWriteTelemetryEventsRequestEvent;

		// Token: 0x140001C6 RID: 454
		// (add) Token: 0x06000C0A RID: 3082 RVA: 0x00024F7C File Offset: 0x0002317C
		// (remove) Token: 0x06000C0B RID: 3083 RVA: 0x00024FB4 File Offset: 0x000231B4
		public event PlayFabEvents.PlayFabResultEvent<WriteEventsResponse> OnEventsWriteTelemetryEventsResultEvent;

		// Token: 0x140001C7 RID: 455
		// (add) Token: 0x06000C0C RID: 3084 RVA: 0x00024FEC File Offset: 0x000231EC
		// (remove) Token: 0x06000C0D RID: 3085 RVA: 0x00025024 File Offset: 0x00023224
		public event PlayFabEvents.PlayFabRequestEvent<CreateExclusionGroupRequest> OnExperimentationCreateExclusionGroupRequestEvent;

		// Token: 0x140001C8 RID: 456
		// (add) Token: 0x06000C0E RID: 3086 RVA: 0x0002505C File Offset: 0x0002325C
		// (remove) Token: 0x06000C0F RID: 3087 RVA: 0x00025094 File Offset: 0x00023294
		public event PlayFabEvents.PlayFabResultEvent<CreateExclusionGroupResult> OnExperimentationCreateExclusionGroupResultEvent;

		// Token: 0x140001C9 RID: 457
		// (add) Token: 0x06000C10 RID: 3088 RVA: 0x000250CC File Offset: 0x000232CC
		// (remove) Token: 0x06000C11 RID: 3089 RVA: 0x00025104 File Offset: 0x00023304
		public event PlayFabEvents.PlayFabRequestEvent<CreateExperimentRequest> OnExperimentationCreateExperimentRequestEvent;

		// Token: 0x140001CA RID: 458
		// (add) Token: 0x06000C12 RID: 3090 RVA: 0x0002513C File Offset: 0x0002333C
		// (remove) Token: 0x06000C13 RID: 3091 RVA: 0x00025174 File Offset: 0x00023374
		public event PlayFabEvents.PlayFabResultEvent<CreateExperimentResult> OnExperimentationCreateExperimentResultEvent;

		// Token: 0x140001CB RID: 459
		// (add) Token: 0x06000C14 RID: 3092 RVA: 0x000251AC File Offset: 0x000233AC
		// (remove) Token: 0x06000C15 RID: 3093 RVA: 0x000251E4 File Offset: 0x000233E4
		public event PlayFabEvents.PlayFabRequestEvent<DeleteExclusionGroupRequest> OnExperimentationDeleteExclusionGroupRequestEvent;

		// Token: 0x140001CC RID: 460
		// (add) Token: 0x06000C16 RID: 3094 RVA: 0x0002521C File Offset: 0x0002341C
		// (remove) Token: 0x06000C17 RID: 3095 RVA: 0x00025254 File Offset: 0x00023454
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ExperimentationModels.EmptyResponse> OnExperimentationDeleteExclusionGroupResultEvent;

		// Token: 0x140001CD RID: 461
		// (add) Token: 0x06000C18 RID: 3096 RVA: 0x0002528C File Offset: 0x0002348C
		// (remove) Token: 0x06000C19 RID: 3097 RVA: 0x000252C4 File Offset: 0x000234C4
		public event PlayFabEvents.PlayFabRequestEvent<DeleteExperimentRequest> OnExperimentationDeleteExperimentRequestEvent;

		// Token: 0x140001CE RID: 462
		// (add) Token: 0x06000C1A RID: 3098 RVA: 0x000252FC File Offset: 0x000234FC
		// (remove) Token: 0x06000C1B RID: 3099 RVA: 0x00025334 File Offset: 0x00023534
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ExperimentationModels.EmptyResponse> OnExperimentationDeleteExperimentResultEvent;

		// Token: 0x140001CF RID: 463
		// (add) Token: 0x06000C1C RID: 3100 RVA: 0x0002536C File Offset: 0x0002356C
		// (remove) Token: 0x06000C1D RID: 3101 RVA: 0x000253A4 File Offset: 0x000235A4
		public event PlayFabEvents.PlayFabRequestEvent<GetExclusionGroupsRequest> OnExperimentationGetExclusionGroupsRequestEvent;

		// Token: 0x140001D0 RID: 464
		// (add) Token: 0x06000C1E RID: 3102 RVA: 0x000253DC File Offset: 0x000235DC
		// (remove) Token: 0x06000C1F RID: 3103 RVA: 0x00025414 File Offset: 0x00023614
		public event PlayFabEvents.PlayFabResultEvent<GetExclusionGroupsResult> OnExperimentationGetExclusionGroupsResultEvent;

		// Token: 0x140001D1 RID: 465
		// (add) Token: 0x06000C20 RID: 3104 RVA: 0x0002544C File Offset: 0x0002364C
		// (remove) Token: 0x06000C21 RID: 3105 RVA: 0x00025484 File Offset: 0x00023684
		public event PlayFabEvents.PlayFabRequestEvent<GetExclusionGroupTrafficRequest> OnExperimentationGetExclusionGroupTrafficRequestEvent;

		// Token: 0x140001D2 RID: 466
		// (add) Token: 0x06000C22 RID: 3106 RVA: 0x000254BC File Offset: 0x000236BC
		// (remove) Token: 0x06000C23 RID: 3107 RVA: 0x000254F4 File Offset: 0x000236F4
		public event PlayFabEvents.PlayFabResultEvent<GetExclusionGroupTrafficResult> OnExperimentationGetExclusionGroupTrafficResultEvent;

		// Token: 0x140001D3 RID: 467
		// (add) Token: 0x06000C24 RID: 3108 RVA: 0x0002552C File Offset: 0x0002372C
		// (remove) Token: 0x06000C25 RID: 3109 RVA: 0x00025564 File Offset: 0x00023764
		public event PlayFabEvents.PlayFabRequestEvent<GetExperimentsRequest> OnExperimentationGetExperimentsRequestEvent;

		// Token: 0x140001D4 RID: 468
		// (add) Token: 0x06000C26 RID: 3110 RVA: 0x0002559C File Offset: 0x0002379C
		// (remove) Token: 0x06000C27 RID: 3111 RVA: 0x000255D4 File Offset: 0x000237D4
		public event PlayFabEvents.PlayFabResultEvent<GetExperimentsResult> OnExperimentationGetExperimentsResultEvent;

		// Token: 0x140001D5 RID: 469
		// (add) Token: 0x06000C28 RID: 3112 RVA: 0x0002560C File Offset: 0x0002380C
		// (remove) Token: 0x06000C29 RID: 3113 RVA: 0x00025644 File Offset: 0x00023844
		public event PlayFabEvents.PlayFabRequestEvent<GetLatestScorecardRequest> OnExperimentationGetLatestScorecardRequestEvent;

		// Token: 0x140001D6 RID: 470
		// (add) Token: 0x06000C2A RID: 3114 RVA: 0x0002567C File Offset: 0x0002387C
		// (remove) Token: 0x06000C2B RID: 3115 RVA: 0x000256B4 File Offset: 0x000238B4
		public event PlayFabEvents.PlayFabResultEvent<GetLatestScorecardResult> OnExperimentationGetLatestScorecardResultEvent;

		// Token: 0x140001D7 RID: 471
		// (add) Token: 0x06000C2C RID: 3116 RVA: 0x000256EC File Offset: 0x000238EC
		// (remove) Token: 0x06000C2D RID: 3117 RVA: 0x00025724 File Offset: 0x00023924
		public event PlayFabEvents.PlayFabRequestEvent<GetTreatmentAssignmentRequest> OnExperimentationGetTreatmentAssignmentRequestEvent;

		// Token: 0x140001D8 RID: 472
		// (add) Token: 0x06000C2E RID: 3118 RVA: 0x0002575C File Offset: 0x0002395C
		// (remove) Token: 0x06000C2F RID: 3119 RVA: 0x00025794 File Offset: 0x00023994
		public event PlayFabEvents.PlayFabResultEvent<GetTreatmentAssignmentResult> OnExperimentationGetTreatmentAssignmentResultEvent;

		// Token: 0x140001D9 RID: 473
		// (add) Token: 0x06000C30 RID: 3120 RVA: 0x000257CC File Offset: 0x000239CC
		// (remove) Token: 0x06000C31 RID: 3121 RVA: 0x00025804 File Offset: 0x00023A04
		public event PlayFabEvents.PlayFabRequestEvent<StartExperimentRequest> OnExperimentationStartExperimentRequestEvent;

		// Token: 0x140001DA RID: 474
		// (add) Token: 0x06000C32 RID: 3122 RVA: 0x0002583C File Offset: 0x00023A3C
		// (remove) Token: 0x06000C33 RID: 3123 RVA: 0x00025874 File Offset: 0x00023A74
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ExperimentationModels.EmptyResponse> OnExperimentationStartExperimentResultEvent;

		// Token: 0x140001DB RID: 475
		// (add) Token: 0x06000C34 RID: 3124 RVA: 0x000258AC File Offset: 0x00023AAC
		// (remove) Token: 0x06000C35 RID: 3125 RVA: 0x000258E4 File Offset: 0x00023AE4
		public event PlayFabEvents.PlayFabRequestEvent<StopExperimentRequest> OnExperimentationStopExperimentRequestEvent;

		// Token: 0x140001DC RID: 476
		// (add) Token: 0x06000C36 RID: 3126 RVA: 0x0002591C File Offset: 0x00023B1C
		// (remove) Token: 0x06000C37 RID: 3127 RVA: 0x00025954 File Offset: 0x00023B54
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ExperimentationModels.EmptyResponse> OnExperimentationStopExperimentResultEvent;

		// Token: 0x140001DD RID: 477
		// (add) Token: 0x06000C38 RID: 3128 RVA: 0x0002598C File Offset: 0x00023B8C
		// (remove) Token: 0x06000C39 RID: 3129 RVA: 0x000259C4 File Offset: 0x00023BC4
		public event PlayFabEvents.PlayFabRequestEvent<UpdateExclusionGroupRequest> OnExperimentationUpdateExclusionGroupRequestEvent;

		// Token: 0x140001DE RID: 478
		// (add) Token: 0x06000C3A RID: 3130 RVA: 0x000259FC File Offset: 0x00023BFC
		// (remove) Token: 0x06000C3B RID: 3131 RVA: 0x00025A34 File Offset: 0x00023C34
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ExperimentationModels.EmptyResponse> OnExperimentationUpdateExclusionGroupResultEvent;

		// Token: 0x140001DF RID: 479
		// (add) Token: 0x06000C3C RID: 3132 RVA: 0x00025A6C File Offset: 0x00023C6C
		// (remove) Token: 0x06000C3D RID: 3133 RVA: 0x00025AA4 File Offset: 0x00023CA4
		public event PlayFabEvents.PlayFabRequestEvent<UpdateExperimentRequest> OnExperimentationUpdateExperimentRequestEvent;

		// Token: 0x140001E0 RID: 480
		// (add) Token: 0x06000C3E RID: 3134 RVA: 0x00025ADC File Offset: 0x00023CDC
		// (remove) Token: 0x06000C3F RID: 3135 RVA: 0x00025B14 File Offset: 0x00023D14
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.ExperimentationModels.EmptyResponse> OnExperimentationUpdateExperimentResultEvent;

		// Token: 0x140001E1 RID: 481
		// (add) Token: 0x06000C40 RID: 3136 RVA: 0x00025B4C File Offset: 0x00023D4C
		// (remove) Token: 0x06000C41 RID: 3137 RVA: 0x00025B84 File Offset: 0x00023D84
		public event PlayFabEvents.PlayFabRequestEvent<AcceptGroupApplicationRequest> OnGroupsAcceptGroupApplicationRequestEvent;

		// Token: 0x140001E2 RID: 482
		// (add) Token: 0x06000C42 RID: 3138 RVA: 0x00025BBC File Offset: 0x00023DBC
		// (remove) Token: 0x06000C43 RID: 3139 RVA: 0x00025BF4 File Offset: 0x00023DF4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse> OnGroupsAcceptGroupApplicationResultEvent;

		// Token: 0x140001E3 RID: 483
		// (add) Token: 0x06000C44 RID: 3140 RVA: 0x00025C2C File Offset: 0x00023E2C
		// (remove) Token: 0x06000C45 RID: 3141 RVA: 0x00025C64 File Offset: 0x00023E64
		public event PlayFabEvents.PlayFabRequestEvent<AcceptGroupInvitationRequest> OnGroupsAcceptGroupInvitationRequestEvent;

		// Token: 0x140001E4 RID: 484
		// (add) Token: 0x06000C46 RID: 3142 RVA: 0x00025C9C File Offset: 0x00023E9C
		// (remove) Token: 0x06000C47 RID: 3143 RVA: 0x00025CD4 File Offset: 0x00023ED4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse> OnGroupsAcceptGroupInvitationResultEvent;

		// Token: 0x140001E5 RID: 485
		// (add) Token: 0x06000C48 RID: 3144 RVA: 0x00025D0C File Offset: 0x00023F0C
		// (remove) Token: 0x06000C49 RID: 3145 RVA: 0x00025D44 File Offset: 0x00023F44
		public event PlayFabEvents.PlayFabRequestEvent<AddMembersRequest> OnGroupsAddMembersRequestEvent;

		// Token: 0x140001E6 RID: 486
		// (add) Token: 0x06000C4A RID: 3146 RVA: 0x00025D7C File Offset: 0x00023F7C
		// (remove) Token: 0x06000C4B RID: 3147 RVA: 0x00025DB4 File Offset: 0x00023FB4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse> OnGroupsAddMembersResultEvent;

		// Token: 0x140001E7 RID: 487
		// (add) Token: 0x06000C4C RID: 3148 RVA: 0x00025DEC File Offset: 0x00023FEC
		// (remove) Token: 0x06000C4D RID: 3149 RVA: 0x00025E24 File Offset: 0x00024024
		public event PlayFabEvents.PlayFabRequestEvent<ApplyToGroupRequest> OnGroupsApplyToGroupRequestEvent;

		// Token: 0x140001E8 RID: 488
		// (add) Token: 0x06000C4E RID: 3150 RVA: 0x00025E5C File Offset: 0x0002405C
		// (remove) Token: 0x06000C4F RID: 3151 RVA: 0x00025E94 File Offset: 0x00024094
		public event PlayFabEvents.PlayFabResultEvent<ApplyToGroupResponse> OnGroupsApplyToGroupResultEvent;

		// Token: 0x140001E9 RID: 489
		// (add) Token: 0x06000C50 RID: 3152 RVA: 0x00025ECC File Offset: 0x000240CC
		// (remove) Token: 0x06000C51 RID: 3153 RVA: 0x00025F04 File Offset: 0x00024104
		public event PlayFabEvents.PlayFabRequestEvent<BlockEntityRequest> OnGroupsBlockEntityRequestEvent;

		// Token: 0x140001EA RID: 490
		// (add) Token: 0x06000C52 RID: 3154 RVA: 0x00025F3C File Offset: 0x0002413C
		// (remove) Token: 0x06000C53 RID: 3155 RVA: 0x00025F74 File Offset: 0x00024174
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse> OnGroupsBlockEntityResultEvent;

		// Token: 0x140001EB RID: 491
		// (add) Token: 0x06000C54 RID: 3156 RVA: 0x00025FAC File Offset: 0x000241AC
		// (remove) Token: 0x06000C55 RID: 3157 RVA: 0x00025FE4 File Offset: 0x000241E4
		public event PlayFabEvents.PlayFabRequestEvent<ChangeMemberRoleRequest> OnGroupsChangeMemberRoleRequestEvent;

		// Token: 0x140001EC RID: 492
		// (add) Token: 0x06000C56 RID: 3158 RVA: 0x0002601C File Offset: 0x0002421C
		// (remove) Token: 0x06000C57 RID: 3159 RVA: 0x00026054 File Offset: 0x00024254
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse> OnGroupsChangeMemberRoleResultEvent;

		// Token: 0x140001ED RID: 493
		// (add) Token: 0x06000C58 RID: 3160 RVA: 0x0002608C File Offset: 0x0002428C
		// (remove) Token: 0x06000C59 RID: 3161 RVA: 0x000260C4 File Offset: 0x000242C4
		public event PlayFabEvents.PlayFabRequestEvent<CreateGroupRequest> OnGroupsCreateGroupRequestEvent;

		// Token: 0x140001EE RID: 494
		// (add) Token: 0x06000C5A RID: 3162 RVA: 0x000260FC File Offset: 0x000242FC
		// (remove) Token: 0x06000C5B RID: 3163 RVA: 0x00026134 File Offset: 0x00024334
		public event PlayFabEvents.PlayFabResultEvent<CreateGroupResponse> OnGroupsCreateGroupResultEvent;

		// Token: 0x140001EF RID: 495
		// (add) Token: 0x06000C5C RID: 3164 RVA: 0x0002616C File Offset: 0x0002436C
		// (remove) Token: 0x06000C5D RID: 3165 RVA: 0x000261A4 File Offset: 0x000243A4
		public event PlayFabEvents.PlayFabRequestEvent<CreateGroupRoleRequest> OnGroupsCreateRoleRequestEvent;

		// Token: 0x140001F0 RID: 496
		// (add) Token: 0x06000C5E RID: 3166 RVA: 0x000261DC File Offset: 0x000243DC
		// (remove) Token: 0x06000C5F RID: 3167 RVA: 0x00026214 File Offset: 0x00024414
		public event PlayFabEvents.PlayFabResultEvent<CreateGroupRoleResponse> OnGroupsCreateRoleResultEvent;

		// Token: 0x140001F1 RID: 497
		// (add) Token: 0x06000C60 RID: 3168 RVA: 0x0002624C File Offset: 0x0002444C
		// (remove) Token: 0x06000C61 RID: 3169 RVA: 0x00026284 File Offset: 0x00024484
		public event PlayFabEvents.PlayFabRequestEvent<DeleteGroupRequest> OnGroupsDeleteGroupRequestEvent;

		// Token: 0x140001F2 RID: 498
		// (add) Token: 0x06000C62 RID: 3170 RVA: 0x000262BC File Offset: 0x000244BC
		// (remove) Token: 0x06000C63 RID: 3171 RVA: 0x000262F4 File Offset: 0x000244F4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse> OnGroupsDeleteGroupResultEvent;

		// Token: 0x140001F3 RID: 499
		// (add) Token: 0x06000C64 RID: 3172 RVA: 0x0002632C File Offset: 0x0002452C
		// (remove) Token: 0x06000C65 RID: 3173 RVA: 0x00026364 File Offset: 0x00024564
		public event PlayFabEvents.PlayFabRequestEvent<DeleteRoleRequest> OnGroupsDeleteRoleRequestEvent;

		// Token: 0x140001F4 RID: 500
		// (add) Token: 0x06000C66 RID: 3174 RVA: 0x0002639C File Offset: 0x0002459C
		// (remove) Token: 0x06000C67 RID: 3175 RVA: 0x000263D4 File Offset: 0x000245D4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse> OnGroupsDeleteRoleResultEvent;

		// Token: 0x140001F5 RID: 501
		// (add) Token: 0x06000C68 RID: 3176 RVA: 0x0002640C File Offset: 0x0002460C
		// (remove) Token: 0x06000C69 RID: 3177 RVA: 0x00026444 File Offset: 0x00024644
		public event PlayFabEvents.PlayFabRequestEvent<GetGroupRequest> OnGroupsGetGroupRequestEvent;

		// Token: 0x140001F6 RID: 502
		// (add) Token: 0x06000C6A RID: 3178 RVA: 0x0002647C File Offset: 0x0002467C
		// (remove) Token: 0x06000C6B RID: 3179 RVA: 0x000264B4 File Offset: 0x000246B4
		public event PlayFabEvents.PlayFabResultEvent<GetGroupResponse> OnGroupsGetGroupResultEvent;

		// Token: 0x140001F7 RID: 503
		// (add) Token: 0x06000C6C RID: 3180 RVA: 0x000264EC File Offset: 0x000246EC
		// (remove) Token: 0x06000C6D RID: 3181 RVA: 0x00026524 File Offset: 0x00024724
		public event PlayFabEvents.PlayFabRequestEvent<InviteToGroupRequest> OnGroupsInviteToGroupRequestEvent;

		// Token: 0x140001F8 RID: 504
		// (add) Token: 0x06000C6E RID: 3182 RVA: 0x0002655C File Offset: 0x0002475C
		// (remove) Token: 0x06000C6F RID: 3183 RVA: 0x00026594 File Offset: 0x00024794
		public event PlayFabEvents.PlayFabResultEvent<InviteToGroupResponse> OnGroupsInviteToGroupResultEvent;

		// Token: 0x140001F9 RID: 505
		// (add) Token: 0x06000C70 RID: 3184 RVA: 0x000265CC File Offset: 0x000247CC
		// (remove) Token: 0x06000C71 RID: 3185 RVA: 0x00026604 File Offset: 0x00024804
		public event PlayFabEvents.PlayFabRequestEvent<IsMemberRequest> OnGroupsIsMemberRequestEvent;

		// Token: 0x140001FA RID: 506
		// (add) Token: 0x06000C72 RID: 3186 RVA: 0x0002663C File Offset: 0x0002483C
		// (remove) Token: 0x06000C73 RID: 3187 RVA: 0x00026674 File Offset: 0x00024874
		public event PlayFabEvents.PlayFabResultEvent<IsMemberResponse> OnGroupsIsMemberResultEvent;

		// Token: 0x140001FB RID: 507
		// (add) Token: 0x06000C74 RID: 3188 RVA: 0x000266AC File Offset: 0x000248AC
		// (remove) Token: 0x06000C75 RID: 3189 RVA: 0x000266E4 File Offset: 0x000248E4
		public event PlayFabEvents.PlayFabRequestEvent<ListGroupApplicationsRequest> OnGroupsListGroupApplicationsRequestEvent;

		// Token: 0x140001FC RID: 508
		// (add) Token: 0x06000C76 RID: 3190 RVA: 0x0002671C File Offset: 0x0002491C
		// (remove) Token: 0x06000C77 RID: 3191 RVA: 0x00026754 File Offset: 0x00024954
		public event PlayFabEvents.PlayFabResultEvent<ListGroupApplicationsResponse> OnGroupsListGroupApplicationsResultEvent;

		// Token: 0x140001FD RID: 509
		// (add) Token: 0x06000C78 RID: 3192 RVA: 0x0002678C File Offset: 0x0002498C
		// (remove) Token: 0x06000C79 RID: 3193 RVA: 0x000267C4 File Offset: 0x000249C4
		public event PlayFabEvents.PlayFabRequestEvent<ListGroupBlocksRequest> OnGroupsListGroupBlocksRequestEvent;

		// Token: 0x140001FE RID: 510
		// (add) Token: 0x06000C7A RID: 3194 RVA: 0x000267FC File Offset: 0x000249FC
		// (remove) Token: 0x06000C7B RID: 3195 RVA: 0x00026834 File Offset: 0x00024A34
		public event PlayFabEvents.PlayFabResultEvent<ListGroupBlocksResponse> OnGroupsListGroupBlocksResultEvent;

		// Token: 0x140001FF RID: 511
		// (add) Token: 0x06000C7C RID: 3196 RVA: 0x0002686C File Offset: 0x00024A6C
		// (remove) Token: 0x06000C7D RID: 3197 RVA: 0x000268A4 File Offset: 0x00024AA4
		public event PlayFabEvents.PlayFabRequestEvent<ListGroupInvitationsRequest> OnGroupsListGroupInvitationsRequestEvent;

		// Token: 0x14000200 RID: 512
		// (add) Token: 0x06000C7E RID: 3198 RVA: 0x000268DC File Offset: 0x00024ADC
		// (remove) Token: 0x06000C7F RID: 3199 RVA: 0x00026914 File Offset: 0x00024B14
		public event PlayFabEvents.PlayFabResultEvent<ListGroupInvitationsResponse> OnGroupsListGroupInvitationsResultEvent;

		// Token: 0x14000201 RID: 513
		// (add) Token: 0x06000C80 RID: 3200 RVA: 0x0002694C File Offset: 0x00024B4C
		// (remove) Token: 0x06000C81 RID: 3201 RVA: 0x00026984 File Offset: 0x00024B84
		public event PlayFabEvents.PlayFabRequestEvent<ListGroupMembersRequest> OnGroupsListGroupMembersRequestEvent;

		// Token: 0x14000202 RID: 514
		// (add) Token: 0x06000C82 RID: 3202 RVA: 0x000269BC File Offset: 0x00024BBC
		// (remove) Token: 0x06000C83 RID: 3203 RVA: 0x000269F4 File Offset: 0x00024BF4
		public event PlayFabEvents.PlayFabResultEvent<ListGroupMembersResponse> OnGroupsListGroupMembersResultEvent;

		// Token: 0x14000203 RID: 515
		// (add) Token: 0x06000C84 RID: 3204 RVA: 0x00026A2C File Offset: 0x00024C2C
		// (remove) Token: 0x06000C85 RID: 3205 RVA: 0x00026A64 File Offset: 0x00024C64
		public event PlayFabEvents.PlayFabRequestEvent<ListMembershipRequest> OnGroupsListMembershipRequestEvent;

		// Token: 0x14000204 RID: 516
		// (add) Token: 0x06000C86 RID: 3206 RVA: 0x00026A9C File Offset: 0x00024C9C
		// (remove) Token: 0x06000C87 RID: 3207 RVA: 0x00026AD4 File Offset: 0x00024CD4
		public event PlayFabEvents.PlayFabResultEvent<ListMembershipResponse> OnGroupsListMembershipResultEvent;

		// Token: 0x14000205 RID: 517
		// (add) Token: 0x06000C88 RID: 3208 RVA: 0x00026B0C File Offset: 0x00024D0C
		// (remove) Token: 0x06000C89 RID: 3209 RVA: 0x00026B44 File Offset: 0x00024D44
		public event PlayFabEvents.PlayFabRequestEvent<ListMembershipOpportunitiesRequest> OnGroupsListMembershipOpportunitiesRequestEvent;

		// Token: 0x14000206 RID: 518
		// (add) Token: 0x06000C8A RID: 3210 RVA: 0x00026B7C File Offset: 0x00024D7C
		// (remove) Token: 0x06000C8B RID: 3211 RVA: 0x00026BB4 File Offset: 0x00024DB4
		public event PlayFabEvents.PlayFabResultEvent<ListMembershipOpportunitiesResponse> OnGroupsListMembershipOpportunitiesResultEvent;

		// Token: 0x14000207 RID: 519
		// (add) Token: 0x06000C8C RID: 3212 RVA: 0x00026BEC File Offset: 0x00024DEC
		// (remove) Token: 0x06000C8D RID: 3213 RVA: 0x00026C24 File Offset: 0x00024E24
		public event PlayFabEvents.PlayFabRequestEvent<RemoveGroupApplicationRequest> OnGroupsRemoveGroupApplicationRequestEvent;

		// Token: 0x14000208 RID: 520
		// (add) Token: 0x06000C8E RID: 3214 RVA: 0x00026C5C File Offset: 0x00024E5C
		// (remove) Token: 0x06000C8F RID: 3215 RVA: 0x00026C94 File Offset: 0x00024E94
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse> OnGroupsRemoveGroupApplicationResultEvent;

		// Token: 0x14000209 RID: 521
		// (add) Token: 0x06000C90 RID: 3216 RVA: 0x00026CCC File Offset: 0x00024ECC
		// (remove) Token: 0x06000C91 RID: 3217 RVA: 0x00026D04 File Offset: 0x00024F04
		public event PlayFabEvents.PlayFabRequestEvent<RemoveGroupInvitationRequest> OnGroupsRemoveGroupInvitationRequestEvent;

		// Token: 0x1400020A RID: 522
		// (add) Token: 0x06000C92 RID: 3218 RVA: 0x00026D3C File Offset: 0x00024F3C
		// (remove) Token: 0x06000C93 RID: 3219 RVA: 0x00026D74 File Offset: 0x00024F74
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse> OnGroupsRemoveGroupInvitationResultEvent;

		// Token: 0x1400020B RID: 523
		// (add) Token: 0x06000C94 RID: 3220 RVA: 0x00026DAC File Offset: 0x00024FAC
		// (remove) Token: 0x06000C95 RID: 3221 RVA: 0x00026DE4 File Offset: 0x00024FE4
		public event PlayFabEvents.PlayFabRequestEvent<RemoveMembersRequest> OnGroupsRemoveMembersRequestEvent;

		// Token: 0x1400020C RID: 524
		// (add) Token: 0x06000C96 RID: 3222 RVA: 0x00026E1C File Offset: 0x0002501C
		// (remove) Token: 0x06000C97 RID: 3223 RVA: 0x00026E54 File Offset: 0x00025054
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse> OnGroupsRemoveMembersResultEvent;

		// Token: 0x1400020D RID: 525
		// (add) Token: 0x06000C98 RID: 3224 RVA: 0x00026E8C File Offset: 0x0002508C
		// (remove) Token: 0x06000C99 RID: 3225 RVA: 0x00026EC4 File Offset: 0x000250C4
		public event PlayFabEvents.PlayFabRequestEvent<UnblockEntityRequest> OnGroupsUnblockEntityRequestEvent;

		// Token: 0x1400020E RID: 526
		// (add) Token: 0x06000C9A RID: 3226 RVA: 0x00026EFC File Offset: 0x000250FC
		// (remove) Token: 0x06000C9B RID: 3227 RVA: 0x00026F34 File Offset: 0x00025134
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse> OnGroupsUnblockEntityResultEvent;

		// Token: 0x1400020F RID: 527
		// (add) Token: 0x06000C9C RID: 3228 RVA: 0x00026F6C File Offset: 0x0002516C
		// (remove) Token: 0x06000C9D RID: 3229 RVA: 0x00026FA4 File Offset: 0x000251A4
		public event PlayFabEvents.PlayFabRequestEvent<UpdateGroupRequest> OnGroupsUpdateGroupRequestEvent;

		// Token: 0x14000210 RID: 528
		// (add) Token: 0x06000C9E RID: 3230 RVA: 0x00026FDC File Offset: 0x000251DC
		// (remove) Token: 0x06000C9F RID: 3231 RVA: 0x00027014 File Offset: 0x00025214
		public event PlayFabEvents.PlayFabResultEvent<UpdateGroupResponse> OnGroupsUpdateGroupResultEvent;

		// Token: 0x14000211 RID: 529
		// (add) Token: 0x06000CA0 RID: 3232 RVA: 0x0002704C File Offset: 0x0002524C
		// (remove) Token: 0x06000CA1 RID: 3233 RVA: 0x00027084 File Offset: 0x00025284
		public event PlayFabEvents.PlayFabRequestEvent<UpdateGroupRoleRequest> OnGroupsUpdateRoleRequestEvent;

		// Token: 0x14000212 RID: 530
		// (add) Token: 0x06000CA2 RID: 3234 RVA: 0x000270BC File Offset: 0x000252BC
		// (remove) Token: 0x06000CA3 RID: 3235 RVA: 0x000270F4 File Offset: 0x000252F4
		public event PlayFabEvents.PlayFabResultEvent<UpdateGroupRoleResponse> OnGroupsUpdateRoleResultEvent;

		// Token: 0x14000213 RID: 531
		// (add) Token: 0x06000CA4 RID: 3236 RVA: 0x0002712C File Offset: 0x0002532C
		// (remove) Token: 0x06000CA5 RID: 3237 RVA: 0x00027164 File Offset: 0x00025364
		public event PlayFabEvents.PlayFabRequestEvent<InsightsEmptyRequest> OnInsightsGetDetailsRequestEvent;

		// Token: 0x14000214 RID: 532
		// (add) Token: 0x06000CA6 RID: 3238 RVA: 0x0002719C File Offset: 0x0002539C
		// (remove) Token: 0x06000CA7 RID: 3239 RVA: 0x000271D4 File Offset: 0x000253D4
		public event PlayFabEvents.PlayFabResultEvent<InsightsGetDetailsResponse> OnInsightsGetDetailsResultEvent;

		// Token: 0x14000215 RID: 533
		// (add) Token: 0x06000CA8 RID: 3240 RVA: 0x0002720C File Offset: 0x0002540C
		// (remove) Token: 0x06000CA9 RID: 3241 RVA: 0x00027244 File Offset: 0x00025444
		public event PlayFabEvents.PlayFabRequestEvent<InsightsEmptyRequest> OnInsightsGetLimitsRequestEvent;

		// Token: 0x14000216 RID: 534
		// (add) Token: 0x06000CAA RID: 3242 RVA: 0x0002727C File Offset: 0x0002547C
		// (remove) Token: 0x06000CAB RID: 3243 RVA: 0x000272B4 File Offset: 0x000254B4
		public event PlayFabEvents.PlayFabResultEvent<InsightsGetLimitsResponse> OnInsightsGetLimitsResultEvent;

		// Token: 0x14000217 RID: 535
		// (add) Token: 0x06000CAC RID: 3244 RVA: 0x000272EC File Offset: 0x000254EC
		// (remove) Token: 0x06000CAD RID: 3245 RVA: 0x00027324 File Offset: 0x00025524
		public event PlayFabEvents.PlayFabRequestEvent<InsightsGetOperationStatusRequest> OnInsightsGetOperationStatusRequestEvent;

		// Token: 0x14000218 RID: 536
		// (add) Token: 0x06000CAE RID: 3246 RVA: 0x0002735C File Offset: 0x0002555C
		// (remove) Token: 0x06000CAF RID: 3247 RVA: 0x00027394 File Offset: 0x00025594
		public event PlayFabEvents.PlayFabResultEvent<InsightsGetOperationStatusResponse> OnInsightsGetOperationStatusResultEvent;

		// Token: 0x14000219 RID: 537
		// (add) Token: 0x06000CB0 RID: 3248 RVA: 0x000273CC File Offset: 0x000255CC
		// (remove) Token: 0x06000CB1 RID: 3249 RVA: 0x00027404 File Offset: 0x00025604
		public event PlayFabEvents.PlayFabRequestEvent<InsightsGetPendingOperationsRequest> OnInsightsGetPendingOperationsRequestEvent;

		// Token: 0x1400021A RID: 538
		// (add) Token: 0x06000CB2 RID: 3250 RVA: 0x0002743C File Offset: 0x0002563C
		// (remove) Token: 0x06000CB3 RID: 3251 RVA: 0x00027474 File Offset: 0x00025674
		public event PlayFabEvents.PlayFabResultEvent<InsightsGetPendingOperationsResponse> OnInsightsGetPendingOperationsResultEvent;

		// Token: 0x1400021B RID: 539
		// (add) Token: 0x06000CB4 RID: 3252 RVA: 0x000274AC File Offset: 0x000256AC
		// (remove) Token: 0x06000CB5 RID: 3253 RVA: 0x000274E4 File Offset: 0x000256E4
		public event PlayFabEvents.PlayFabRequestEvent<InsightsSetPerformanceRequest> OnInsightsSetPerformanceRequestEvent;

		// Token: 0x1400021C RID: 540
		// (add) Token: 0x06000CB6 RID: 3254 RVA: 0x0002751C File Offset: 0x0002571C
		// (remove) Token: 0x06000CB7 RID: 3255 RVA: 0x00027554 File Offset: 0x00025754
		public event PlayFabEvents.PlayFabResultEvent<InsightsOperationResponse> OnInsightsSetPerformanceResultEvent;

		// Token: 0x1400021D RID: 541
		// (add) Token: 0x06000CB8 RID: 3256 RVA: 0x0002758C File Offset: 0x0002578C
		// (remove) Token: 0x06000CB9 RID: 3257 RVA: 0x000275C4 File Offset: 0x000257C4
		public event PlayFabEvents.PlayFabRequestEvent<InsightsSetStorageRetentionRequest> OnInsightsSetStorageRetentionRequestEvent;

		// Token: 0x1400021E RID: 542
		// (add) Token: 0x06000CBA RID: 3258 RVA: 0x000275FC File Offset: 0x000257FC
		// (remove) Token: 0x06000CBB RID: 3259 RVA: 0x00027634 File Offset: 0x00025834
		public event PlayFabEvents.PlayFabResultEvent<InsightsOperationResponse> OnInsightsSetStorageRetentionResultEvent;

		// Token: 0x1400021F RID: 543
		// (add) Token: 0x06000CBC RID: 3260 RVA: 0x0002766C File Offset: 0x0002586C
		// (remove) Token: 0x06000CBD RID: 3261 RVA: 0x000276A4 File Offset: 0x000258A4
		public event PlayFabEvents.PlayFabRequestEvent<GetLanguageListRequest> OnLocalizationGetLanguageListRequestEvent;

		// Token: 0x14000220 RID: 544
		// (add) Token: 0x06000CBE RID: 3262 RVA: 0x000276DC File Offset: 0x000258DC
		// (remove) Token: 0x06000CBF RID: 3263 RVA: 0x00027714 File Offset: 0x00025914
		public event PlayFabEvents.PlayFabResultEvent<GetLanguageListResponse> OnLocalizationGetLanguageListResultEvent;

		// Token: 0x14000221 RID: 545
		// (add) Token: 0x06000CC0 RID: 3264 RVA: 0x0002774C File Offset: 0x0002594C
		// (remove) Token: 0x06000CC1 RID: 3265 RVA: 0x00027784 File Offset: 0x00025984
		public event PlayFabEvents.PlayFabRequestEvent<CancelAllMatchmakingTicketsForPlayerRequest> OnMultiplayerCancelAllMatchmakingTicketsForPlayerRequestEvent;

		// Token: 0x14000222 RID: 546
		// (add) Token: 0x06000CC2 RID: 3266 RVA: 0x000277BC File Offset: 0x000259BC
		// (remove) Token: 0x06000CC3 RID: 3267 RVA: 0x000277F4 File Offset: 0x000259F4
		public event PlayFabEvents.PlayFabResultEvent<CancelAllMatchmakingTicketsForPlayerResult> OnMultiplayerCancelAllMatchmakingTicketsForPlayerResultEvent;

		// Token: 0x14000223 RID: 547
		// (add) Token: 0x06000CC4 RID: 3268 RVA: 0x0002782C File Offset: 0x00025A2C
		// (remove) Token: 0x06000CC5 RID: 3269 RVA: 0x00027864 File Offset: 0x00025A64
		public event PlayFabEvents.PlayFabRequestEvent<CancelAllServerBackfillTicketsForPlayerRequest> OnMultiplayerCancelAllServerBackfillTicketsForPlayerRequestEvent;

		// Token: 0x14000224 RID: 548
		// (add) Token: 0x06000CC6 RID: 3270 RVA: 0x0002789C File Offset: 0x00025A9C
		// (remove) Token: 0x06000CC7 RID: 3271 RVA: 0x000278D4 File Offset: 0x00025AD4
		public event PlayFabEvents.PlayFabResultEvent<CancelAllServerBackfillTicketsForPlayerResult> OnMultiplayerCancelAllServerBackfillTicketsForPlayerResultEvent;

		// Token: 0x14000225 RID: 549
		// (add) Token: 0x06000CC8 RID: 3272 RVA: 0x0002790C File Offset: 0x00025B0C
		// (remove) Token: 0x06000CC9 RID: 3273 RVA: 0x00027944 File Offset: 0x00025B44
		public event PlayFabEvents.PlayFabRequestEvent<CancelMatchmakingTicketRequest> OnMultiplayerCancelMatchmakingTicketRequestEvent;

		// Token: 0x14000226 RID: 550
		// (add) Token: 0x06000CCA RID: 3274 RVA: 0x0002797C File Offset: 0x00025B7C
		// (remove) Token: 0x06000CCB RID: 3275 RVA: 0x000279B4 File Offset: 0x00025BB4
		public event PlayFabEvents.PlayFabResultEvent<CancelMatchmakingTicketResult> OnMultiplayerCancelMatchmakingTicketResultEvent;

		// Token: 0x14000227 RID: 551
		// (add) Token: 0x06000CCC RID: 3276 RVA: 0x000279EC File Offset: 0x00025BEC
		// (remove) Token: 0x06000CCD RID: 3277 RVA: 0x00027A24 File Offset: 0x00025C24
		public event PlayFabEvents.PlayFabRequestEvent<CancelServerBackfillTicketRequest> OnMultiplayerCancelServerBackfillTicketRequestEvent;

		// Token: 0x14000228 RID: 552
		// (add) Token: 0x06000CCE RID: 3278 RVA: 0x00027A5C File Offset: 0x00025C5C
		// (remove) Token: 0x06000CCF RID: 3279 RVA: 0x00027A94 File Offset: 0x00025C94
		public event PlayFabEvents.PlayFabResultEvent<CancelServerBackfillTicketResult> OnMultiplayerCancelServerBackfillTicketResultEvent;

		// Token: 0x14000229 RID: 553
		// (add) Token: 0x06000CD0 RID: 3280 RVA: 0x00027ACC File Offset: 0x00025CCC
		// (remove) Token: 0x06000CD1 RID: 3281 RVA: 0x00027B04 File Offset: 0x00025D04
		public event PlayFabEvents.PlayFabRequestEvent<CreateBuildAliasRequest> OnMultiplayerCreateBuildAliasRequestEvent;

		// Token: 0x1400022A RID: 554
		// (add) Token: 0x06000CD2 RID: 3282 RVA: 0x00027B3C File Offset: 0x00025D3C
		// (remove) Token: 0x06000CD3 RID: 3283 RVA: 0x00027B74 File Offset: 0x00025D74
		public event PlayFabEvents.PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerCreateBuildAliasResultEvent;

		// Token: 0x1400022B RID: 555
		// (add) Token: 0x06000CD4 RID: 3284 RVA: 0x00027BAC File Offset: 0x00025DAC
		// (remove) Token: 0x06000CD5 RID: 3285 RVA: 0x00027BE4 File Offset: 0x00025DE4
		public event PlayFabEvents.PlayFabRequestEvent<CreateBuildWithCustomContainerRequest> OnMultiplayerCreateBuildWithCustomContainerRequestEvent;

		// Token: 0x1400022C RID: 556
		// (add) Token: 0x06000CD6 RID: 3286 RVA: 0x00027C1C File Offset: 0x00025E1C
		// (remove) Token: 0x06000CD7 RID: 3287 RVA: 0x00027C54 File Offset: 0x00025E54
		public event PlayFabEvents.PlayFabResultEvent<CreateBuildWithCustomContainerResponse> OnMultiplayerCreateBuildWithCustomContainerResultEvent;

		// Token: 0x1400022D RID: 557
		// (add) Token: 0x06000CD8 RID: 3288 RVA: 0x00027C8C File Offset: 0x00025E8C
		// (remove) Token: 0x06000CD9 RID: 3289 RVA: 0x00027CC4 File Offset: 0x00025EC4
		public event PlayFabEvents.PlayFabRequestEvent<CreateBuildWithManagedContainerRequest> OnMultiplayerCreateBuildWithManagedContainerRequestEvent;

		// Token: 0x1400022E RID: 558
		// (add) Token: 0x06000CDA RID: 3290 RVA: 0x00027CFC File Offset: 0x00025EFC
		// (remove) Token: 0x06000CDB RID: 3291 RVA: 0x00027D34 File Offset: 0x00025F34
		public event PlayFabEvents.PlayFabResultEvent<CreateBuildWithManagedContainerResponse> OnMultiplayerCreateBuildWithManagedContainerResultEvent;

		// Token: 0x1400022F RID: 559
		// (add) Token: 0x06000CDC RID: 3292 RVA: 0x00027D6C File Offset: 0x00025F6C
		// (remove) Token: 0x06000CDD RID: 3293 RVA: 0x00027DA4 File Offset: 0x00025FA4
		public event PlayFabEvents.PlayFabRequestEvent<CreateBuildWithProcessBasedServerRequest> OnMultiplayerCreateBuildWithProcessBasedServerRequestEvent;

		// Token: 0x14000230 RID: 560
		// (add) Token: 0x06000CDE RID: 3294 RVA: 0x00027DDC File Offset: 0x00025FDC
		// (remove) Token: 0x06000CDF RID: 3295 RVA: 0x00027E14 File Offset: 0x00026014
		public event PlayFabEvents.PlayFabResultEvent<CreateBuildWithProcessBasedServerResponse> OnMultiplayerCreateBuildWithProcessBasedServerResultEvent;

		// Token: 0x14000231 RID: 561
		// (add) Token: 0x06000CE0 RID: 3296 RVA: 0x00027E4C File Offset: 0x0002604C
		// (remove) Token: 0x06000CE1 RID: 3297 RVA: 0x00027E84 File Offset: 0x00026084
		public event PlayFabEvents.PlayFabRequestEvent<CreateLobbyRequest> OnMultiplayerCreateLobbyRequestEvent;

		// Token: 0x14000232 RID: 562
		// (add) Token: 0x06000CE2 RID: 3298 RVA: 0x00027EBC File Offset: 0x000260BC
		// (remove) Token: 0x06000CE3 RID: 3299 RVA: 0x00027EF4 File Offset: 0x000260F4
		public event PlayFabEvents.PlayFabResultEvent<CreateLobbyResult> OnMultiplayerCreateLobbyResultEvent;

		// Token: 0x14000233 RID: 563
		// (add) Token: 0x06000CE4 RID: 3300 RVA: 0x00027F2C File Offset: 0x0002612C
		// (remove) Token: 0x06000CE5 RID: 3301 RVA: 0x00027F64 File Offset: 0x00026164
		public event PlayFabEvents.PlayFabRequestEvent<CreateMatchmakingTicketRequest> OnMultiplayerCreateMatchmakingTicketRequestEvent;

		// Token: 0x14000234 RID: 564
		// (add) Token: 0x06000CE6 RID: 3302 RVA: 0x00027F9C File Offset: 0x0002619C
		// (remove) Token: 0x06000CE7 RID: 3303 RVA: 0x00027FD4 File Offset: 0x000261D4
		public event PlayFabEvents.PlayFabResultEvent<CreateMatchmakingTicketResult> OnMultiplayerCreateMatchmakingTicketResultEvent;

		// Token: 0x14000235 RID: 565
		// (add) Token: 0x06000CE8 RID: 3304 RVA: 0x0002800C File Offset: 0x0002620C
		// (remove) Token: 0x06000CE9 RID: 3305 RVA: 0x00028044 File Offset: 0x00026244
		public event PlayFabEvents.PlayFabRequestEvent<CreateRemoteUserRequest> OnMultiplayerCreateRemoteUserRequestEvent;

		// Token: 0x14000236 RID: 566
		// (add) Token: 0x06000CEA RID: 3306 RVA: 0x0002807C File Offset: 0x0002627C
		// (remove) Token: 0x06000CEB RID: 3307 RVA: 0x000280B4 File Offset: 0x000262B4
		public event PlayFabEvents.PlayFabResultEvent<CreateRemoteUserResponse> OnMultiplayerCreateRemoteUserResultEvent;

		// Token: 0x14000237 RID: 567
		// (add) Token: 0x06000CEC RID: 3308 RVA: 0x000280EC File Offset: 0x000262EC
		// (remove) Token: 0x06000CED RID: 3309 RVA: 0x00028124 File Offset: 0x00026324
		public event PlayFabEvents.PlayFabRequestEvent<CreateServerBackfillTicketRequest> OnMultiplayerCreateServerBackfillTicketRequestEvent;

		// Token: 0x14000238 RID: 568
		// (add) Token: 0x06000CEE RID: 3310 RVA: 0x0002815C File Offset: 0x0002635C
		// (remove) Token: 0x06000CEF RID: 3311 RVA: 0x00028194 File Offset: 0x00026394
		public event PlayFabEvents.PlayFabResultEvent<CreateServerBackfillTicketResult> OnMultiplayerCreateServerBackfillTicketResultEvent;

		// Token: 0x14000239 RID: 569
		// (add) Token: 0x06000CF0 RID: 3312 RVA: 0x000281CC File Offset: 0x000263CC
		// (remove) Token: 0x06000CF1 RID: 3313 RVA: 0x00028204 File Offset: 0x00026404
		public event PlayFabEvents.PlayFabRequestEvent<CreateServerMatchmakingTicketRequest> OnMultiplayerCreateServerMatchmakingTicketRequestEvent;

		// Token: 0x1400023A RID: 570
		// (add) Token: 0x06000CF2 RID: 3314 RVA: 0x0002823C File Offset: 0x0002643C
		// (remove) Token: 0x06000CF3 RID: 3315 RVA: 0x00028274 File Offset: 0x00026474
		public event PlayFabEvents.PlayFabResultEvent<CreateMatchmakingTicketResult> OnMultiplayerCreateServerMatchmakingTicketResultEvent;

		// Token: 0x1400023B RID: 571
		// (add) Token: 0x06000CF4 RID: 3316 RVA: 0x000282AC File Offset: 0x000264AC
		// (remove) Token: 0x06000CF5 RID: 3317 RVA: 0x000282E4 File Offset: 0x000264E4
		public event PlayFabEvents.PlayFabRequestEvent<CreateTitleMultiplayerServersQuotaChangeRequest> OnMultiplayerCreateTitleMultiplayerServersQuotaChangeRequestEvent;

		// Token: 0x1400023C RID: 572
		// (add) Token: 0x06000CF6 RID: 3318 RVA: 0x0002831C File Offset: 0x0002651C
		// (remove) Token: 0x06000CF7 RID: 3319 RVA: 0x00028354 File Offset: 0x00026554
		public event PlayFabEvents.PlayFabResultEvent<CreateTitleMultiplayerServersQuotaChangeResponse> OnMultiplayerCreateTitleMultiplayerServersQuotaChangeResultEvent;

		// Token: 0x1400023D RID: 573
		// (add) Token: 0x06000CF8 RID: 3320 RVA: 0x0002838C File Offset: 0x0002658C
		// (remove) Token: 0x06000CF9 RID: 3321 RVA: 0x000283C4 File Offset: 0x000265C4
		public event PlayFabEvents.PlayFabRequestEvent<DeleteAssetRequest> OnMultiplayerDeleteAssetRequestEvent;

		// Token: 0x1400023E RID: 574
		// (add) Token: 0x06000CFA RID: 3322 RVA: 0x000283FC File Offset: 0x000265FC
		// (remove) Token: 0x06000CFB RID: 3323 RVA: 0x00028434 File Offset: 0x00026634
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse> OnMultiplayerDeleteAssetResultEvent;

		// Token: 0x1400023F RID: 575
		// (add) Token: 0x06000CFC RID: 3324 RVA: 0x0002846C File Offset: 0x0002666C
		// (remove) Token: 0x06000CFD RID: 3325 RVA: 0x000284A4 File Offset: 0x000266A4
		public event PlayFabEvents.PlayFabRequestEvent<DeleteBuildRequest> OnMultiplayerDeleteBuildRequestEvent;

		// Token: 0x14000240 RID: 576
		// (add) Token: 0x06000CFE RID: 3326 RVA: 0x000284DC File Offset: 0x000266DC
		// (remove) Token: 0x06000CFF RID: 3327 RVA: 0x00028514 File Offset: 0x00026714
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse> OnMultiplayerDeleteBuildResultEvent;

		// Token: 0x14000241 RID: 577
		// (add) Token: 0x06000D00 RID: 3328 RVA: 0x0002854C File Offset: 0x0002674C
		// (remove) Token: 0x06000D01 RID: 3329 RVA: 0x00028584 File Offset: 0x00026784
		public event PlayFabEvents.PlayFabRequestEvent<DeleteBuildAliasRequest> OnMultiplayerDeleteBuildAliasRequestEvent;

		// Token: 0x14000242 RID: 578
		// (add) Token: 0x06000D02 RID: 3330 RVA: 0x000285BC File Offset: 0x000267BC
		// (remove) Token: 0x06000D03 RID: 3331 RVA: 0x000285F4 File Offset: 0x000267F4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse> OnMultiplayerDeleteBuildAliasResultEvent;

		// Token: 0x14000243 RID: 579
		// (add) Token: 0x06000D04 RID: 3332 RVA: 0x0002862C File Offset: 0x0002682C
		// (remove) Token: 0x06000D05 RID: 3333 RVA: 0x00028664 File Offset: 0x00026864
		public event PlayFabEvents.PlayFabRequestEvent<DeleteBuildRegionRequest> OnMultiplayerDeleteBuildRegionRequestEvent;

		// Token: 0x14000244 RID: 580
		// (add) Token: 0x06000D06 RID: 3334 RVA: 0x0002869C File Offset: 0x0002689C
		// (remove) Token: 0x06000D07 RID: 3335 RVA: 0x000286D4 File Offset: 0x000268D4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse> OnMultiplayerDeleteBuildRegionResultEvent;

		// Token: 0x14000245 RID: 581
		// (add) Token: 0x06000D08 RID: 3336 RVA: 0x0002870C File Offset: 0x0002690C
		// (remove) Token: 0x06000D09 RID: 3337 RVA: 0x00028744 File Offset: 0x00026944
		public event PlayFabEvents.PlayFabRequestEvent<DeleteCertificateRequest> OnMultiplayerDeleteCertificateRequestEvent;

		// Token: 0x14000246 RID: 582
		// (add) Token: 0x06000D0A RID: 3338 RVA: 0x0002877C File Offset: 0x0002697C
		// (remove) Token: 0x06000D0B RID: 3339 RVA: 0x000287B4 File Offset: 0x000269B4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse> OnMultiplayerDeleteCertificateResultEvent;

		// Token: 0x14000247 RID: 583
		// (add) Token: 0x06000D0C RID: 3340 RVA: 0x000287EC File Offset: 0x000269EC
		// (remove) Token: 0x06000D0D RID: 3341 RVA: 0x00028824 File Offset: 0x00026A24
		public event PlayFabEvents.PlayFabRequestEvent<DeleteContainerImageRequest> OnMultiplayerDeleteContainerImageRepositoryRequestEvent;

		// Token: 0x14000248 RID: 584
		// (add) Token: 0x06000D0E RID: 3342 RVA: 0x0002885C File Offset: 0x00026A5C
		// (remove) Token: 0x06000D0F RID: 3343 RVA: 0x00028894 File Offset: 0x00026A94
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse> OnMultiplayerDeleteContainerImageRepositoryResultEvent;

		// Token: 0x14000249 RID: 585
		// (add) Token: 0x06000D10 RID: 3344 RVA: 0x000288CC File Offset: 0x00026ACC
		// (remove) Token: 0x06000D11 RID: 3345 RVA: 0x00028904 File Offset: 0x00026B04
		public event PlayFabEvents.PlayFabRequestEvent<DeleteLobbyRequest> OnMultiplayerDeleteLobbyRequestEvent;

		// Token: 0x1400024A RID: 586
		// (add) Token: 0x06000D12 RID: 3346 RVA: 0x0002893C File Offset: 0x00026B3C
		// (remove) Token: 0x06000D13 RID: 3347 RVA: 0x00028974 File Offset: 0x00026B74
		public event PlayFabEvents.PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerDeleteLobbyResultEvent;

		// Token: 0x1400024B RID: 587
		// (add) Token: 0x06000D14 RID: 3348 RVA: 0x000289AC File Offset: 0x00026BAC
		// (remove) Token: 0x06000D15 RID: 3349 RVA: 0x000289E4 File Offset: 0x00026BE4
		public event PlayFabEvents.PlayFabRequestEvent<DeleteRemoteUserRequest> OnMultiplayerDeleteRemoteUserRequestEvent;

		// Token: 0x1400024C RID: 588
		// (add) Token: 0x06000D16 RID: 3350 RVA: 0x00028A1C File Offset: 0x00026C1C
		// (remove) Token: 0x06000D17 RID: 3351 RVA: 0x00028A54 File Offset: 0x00026C54
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse> OnMultiplayerDeleteRemoteUserResultEvent;

		// Token: 0x1400024D RID: 589
		// (add) Token: 0x06000D18 RID: 3352 RVA: 0x00028A8C File Offset: 0x00026C8C
		// (remove) Token: 0x06000D19 RID: 3353 RVA: 0x00028AC4 File Offset: 0x00026CC4
		public event PlayFabEvents.PlayFabRequestEvent<EnableMultiplayerServersForTitleRequest> OnMultiplayerEnableMultiplayerServersForTitleRequestEvent;

		// Token: 0x1400024E RID: 590
		// (add) Token: 0x06000D1A RID: 3354 RVA: 0x00028AFC File Offset: 0x00026CFC
		// (remove) Token: 0x06000D1B RID: 3355 RVA: 0x00028B34 File Offset: 0x00026D34
		public event PlayFabEvents.PlayFabResultEvent<EnableMultiplayerServersForTitleResponse> OnMultiplayerEnableMultiplayerServersForTitleResultEvent;

		// Token: 0x1400024F RID: 591
		// (add) Token: 0x06000D1C RID: 3356 RVA: 0x00028B6C File Offset: 0x00026D6C
		// (remove) Token: 0x06000D1D RID: 3357 RVA: 0x00028BA4 File Offset: 0x00026DA4
		public event PlayFabEvents.PlayFabRequestEvent<FindFriendLobbiesRequest> OnMultiplayerFindFriendLobbiesRequestEvent;

		// Token: 0x14000250 RID: 592
		// (add) Token: 0x06000D1E RID: 3358 RVA: 0x00028BDC File Offset: 0x00026DDC
		// (remove) Token: 0x06000D1F RID: 3359 RVA: 0x00028C14 File Offset: 0x00026E14
		public event PlayFabEvents.PlayFabResultEvent<FindFriendLobbiesResult> OnMultiplayerFindFriendLobbiesResultEvent;

		// Token: 0x14000251 RID: 593
		// (add) Token: 0x06000D20 RID: 3360 RVA: 0x00028C4C File Offset: 0x00026E4C
		// (remove) Token: 0x06000D21 RID: 3361 RVA: 0x00028C84 File Offset: 0x00026E84
		public event PlayFabEvents.PlayFabRequestEvent<FindLobbiesRequest> OnMultiplayerFindLobbiesRequestEvent;

		// Token: 0x14000252 RID: 594
		// (add) Token: 0x06000D22 RID: 3362 RVA: 0x00028CBC File Offset: 0x00026EBC
		// (remove) Token: 0x06000D23 RID: 3363 RVA: 0x00028CF4 File Offset: 0x00026EF4
		public event PlayFabEvents.PlayFabResultEvent<FindLobbiesResult> OnMultiplayerFindLobbiesResultEvent;

		// Token: 0x14000253 RID: 595
		// (add) Token: 0x06000D24 RID: 3364 RVA: 0x00028D2C File Offset: 0x00026F2C
		// (remove) Token: 0x06000D25 RID: 3365 RVA: 0x00028D64 File Offset: 0x00026F64
		public event PlayFabEvents.PlayFabRequestEvent<GetAssetDownloadUrlRequest> OnMultiplayerGetAssetDownloadUrlRequestEvent;

		// Token: 0x14000254 RID: 596
		// (add) Token: 0x06000D26 RID: 3366 RVA: 0x00028D9C File Offset: 0x00026F9C
		// (remove) Token: 0x06000D27 RID: 3367 RVA: 0x00028DD4 File Offset: 0x00026FD4
		public event PlayFabEvents.PlayFabResultEvent<GetAssetDownloadUrlResponse> OnMultiplayerGetAssetDownloadUrlResultEvent;

		// Token: 0x14000255 RID: 597
		// (add) Token: 0x06000D28 RID: 3368 RVA: 0x00028E0C File Offset: 0x0002700C
		// (remove) Token: 0x06000D29 RID: 3369 RVA: 0x00028E44 File Offset: 0x00027044
		public event PlayFabEvents.PlayFabRequestEvent<GetAssetUploadUrlRequest> OnMultiplayerGetAssetUploadUrlRequestEvent;

		// Token: 0x14000256 RID: 598
		// (add) Token: 0x06000D2A RID: 3370 RVA: 0x00028E7C File Offset: 0x0002707C
		// (remove) Token: 0x06000D2B RID: 3371 RVA: 0x00028EB4 File Offset: 0x000270B4
		public event PlayFabEvents.PlayFabResultEvent<GetAssetUploadUrlResponse> OnMultiplayerGetAssetUploadUrlResultEvent;

		// Token: 0x14000257 RID: 599
		// (add) Token: 0x06000D2C RID: 3372 RVA: 0x00028EEC File Offset: 0x000270EC
		// (remove) Token: 0x06000D2D RID: 3373 RVA: 0x00028F24 File Offset: 0x00027124
		public event PlayFabEvents.PlayFabRequestEvent<GetBuildRequest> OnMultiplayerGetBuildRequestEvent;

		// Token: 0x14000258 RID: 600
		// (add) Token: 0x06000D2E RID: 3374 RVA: 0x00028F5C File Offset: 0x0002715C
		// (remove) Token: 0x06000D2F RID: 3375 RVA: 0x00028F94 File Offset: 0x00027194
		public event PlayFabEvents.PlayFabResultEvent<GetBuildResponse> OnMultiplayerGetBuildResultEvent;

		// Token: 0x14000259 RID: 601
		// (add) Token: 0x06000D30 RID: 3376 RVA: 0x00028FCC File Offset: 0x000271CC
		// (remove) Token: 0x06000D31 RID: 3377 RVA: 0x00029004 File Offset: 0x00027204
		public event PlayFabEvents.PlayFabRequestEvent<GetBuildAliasRequest> OnMultiplayerGetBuildAliasRequestEvent;

		// Token: 0x1400025A RID: 602
		// (add) Token: 0x06000D32 RID: 3378 RVA: 0x0002903C File Offset: 0x0002723C
		// (remove) Token: 0x06000D33 RID: 3379 RVA: 0x00029074 File Offset: 0x00027274
		public event PlayFabEvents.PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerGetBuildAliasResultEvent;

		// Token: 0x1400025B RID: 603
		// (add) Token: 0x06000D34 RID: 3380 RVA: 0x000290AC File Offset: 0x000272AC
		// (remove) Token: 0x06000D35 RID: 3381 RVA: 0x000290E4 File Offset: 0x000272E4
		public event PlayFabEvents.PlayFabRequestEvent<GetContainerRegistryCredentialsRequest> OnMultiplayerGetContainerRegistryCredentialsRequestEvent;

		// Token: 0x1400025C RID: 604
		// (add) Token: 0x06000D36 RID: 3382 RVA: 0x0002911C File Offset: 0x0002731C
		// (remove) Token: 0x06000D37 RID: 3383 RVA: 0x00029154 File Offset: 0x00027354
		public event PlayFabEvents.PlayFabResultEvent<GetContainerRegistryCredentialsResponse> OnMultiplayerGetContainerRegistryCredentialsResultEvent;

		// Token: 0x1400025D RID: 605
		// (add) Token: 0x06000D38 RID: 3384 RVA: 0x0002918C File Offset: 0x0002738C
		// (remove) Token: 0x06000D39 RID: 3385 RVA: 0x000291C4 File Offset: 0x000273C4
		public event PlayFabEvents.PlayFabRequestEvent<GetLobbyRequest> OnMultiplayerGetLobbyRequestEvent;

		// Token: 0x1400025E RID: 606
		// (add) Token: 0x06000D3A RID: 3386 RVA: 0x000291FC File Offset: 0x000273FC
		// (remove) Token: 0x06000D3B RID: 3387 RVA: 0x00029234 File Offset: 0x00027434
		public event PlayFabEvents.PlayFabResultEvent<GetLobbyResult> OnMultiplayerGetLobbyResultEvent;

		// Token: 0x1400025F RID: 607
		// (add) Token: 0x06000D3C RID: 3388 RVA: 0x0002926C File Offset: 0x0002746C
		// (remove) Token: 0x06000D3D RID: 3389 RVA: 0x000292A4 File Offset: 0x000274A4
		public event PlayFabEvents.PlayFabRequestEvent<GetMatchRequest> OnMultiplayerGetMatchRequestEvent;

		// Token: 0x14000260 RID: 608
		// (add) Token: 0x06000D3E RID: 3390 RVA: 0x000292DC File Offset: 0x000274DC
		// (remove) Token: 0x06000D3F RID: 3391 RVA: 0x00029314 File Offset: 0x00027514
		public event PlayFabEvents.PlayFabResultEvent<GetMatchResult> OnMultiplayerGetMatchResultEvent;

		// Token: 0x14000261 RID: 609
		// (add) Token: 0x06000D40 RID: 3392 RVA: 0x0002934C File Offset: 0x0002754C
		// (remove) Token: 0x06000D41 RID: 3393 RVA: 0x00029384 File Offset: 0x00027584
		public event PlayFabEvents.PlayFabRequestEvent<GetMatchmakingQueueRequest> OnMultiplayerGetMatchmakingQueueRequestEvent;

		// Token: 0x14000262 RID: 610
		// (add) Token: 0x06000D42 RID: 3394 RVA: 0x000293BC File Offset: 0x000275BC
		// (remove) Token: 0x06000D43 RID: 3395 RVA: 0x000293F4 File Offset: 0x000275F4
		public event PlayFabEvents.PlayFabResultEvent<GetMatchmakingQueueResult> OnMultiplayerGetMatchmakingQueueResultEvent;

		// Token: 0x14000263 RID: 611
		// (add) Token: 0x06000D44 RID: 3396 RVA: 0x0002942C File Offset: 0x0002762C
		// (remove) Token: 0x06000D45 RID: 3397 RVA: 0x00029464 File Offset: 0x00027664
		public event PlayFabEvents.PlayFabRequestEvent<GetMatchmakingTicketRequest> OnMultiplayerGetMatchmakingTicketRequestEvent;

		// Token: 0x14000264 RID: 612
		// (add) Token: 0x06000D46 RID: 3398 RVA: 0x0002949C File Offset: 0x0002769C
		// (remove) Token: 0x06000D47 RID: 3399 RVA: 0x000294D4 File Offset: 0x000276D4
		public event PlayFabEvents.PlayFabResultEvent<GetMatchmakingTicketResult> OnMultiplayerGetMatchmakingTicketResultEvent;

		// Token: 0x14000265 RID: 613
		// (add) Token: 0x06000D48 RID: 3400 RVA: 0x0002950C File Offset: 0x0002770C
		// (remove) Token: 0x06000D49 RID: 3401 RVA: 0x00029544 File Offset: 0x00027744
		public event PlayFabEvents.PlayFabRequestEvent<GetMultiplayerServerDetailsRequest> OnMultiplayerGetMultiplayerServerDetailsRequestEvent;

		// Token: 0x14000266 RID: 614
		// (add) Token: 0x06000D4A RID: 3402 RVA: 0x0002957C File Offset: 0x0002777C
		// (remove) Token: 0x06000D4B RID: 3403 RVA: 0x000295B4 File Offset: 0x000277B4
		public event PlayFabEvents.PlayFabResultEvent<GetMultiplayerServerDetailsResponse> OnMultiplayerGetMultiplayerServerDetailsResultEvent;

		// Token: 0x14000267 RID: 615
		// (add) Token: 0x06000D4C RID: 3404 RVA: 0x000295EC File Offset: 0x000277EC
		// (remove) Token: 0x06000D4D RID: 3405 RVA: 0x00029624 File Offset: 0x00027824
		public event PlayFabEvents.PlayFabRequestEvent<GetMultiplayerServerLogsRequest> OnMultiplayerGetMultiplayerServerLogsRequestEvent;

		// Token: 0x14000268 RID: 616
		// (add) Token: 0x06000D4E RID: 3406 RVA: 0x0002965C File Offset: 0x0002785C
		// (remove) Token: 0x06000D4F RID: 3407 RVA: 0x00029694 File Offset: 0x00027894
		public event PlayFabEvents.PlayFabResultEvent<GetMultiplayerServerLogsResponse> OnMultiplayerGetMultiplayerServerLogsResultEvent;

		// Token: 0x14000269 RID: 617
		// (add) Token: 0x06000D50 RID: 3408 RVA: 0x000296CC File Offset: 0x000278CC
		// (remove) Token: 0x06000D51 RID: 3409 RVA: 0x00029704 File Offset: 0x00027904
		public event PlayFabEvents.PlayFabRequestEvent<GetMultiplayerSessionLogsBySessionIdRequest> OnMultiplayerGetMultiplayerSessionLogsBySessionIdRequestEvent;

		// Token: 0x1400026A RID: 618
		// (add) Token: 0x06000D52 RID: 3410 RVA: 0x0002973C File Offset: 0x0002793C
		// (remove) Token: 0x06000D53 RID: 3411 RVA: 0x00029774 File Offset: 0x00027974
		public event PlayFabEvents.PlayFabResultEvent<GetMultiplayerServerLogsResponse> OnMultiplayerGetMultiplayerSessionLogsBySessionIdResultEvent;

		// Token: 0x1400026B RID: 619
		// (add) Token: 0x06000D54 RID: 3412 RVA: 0x000297AC File Offset: 0x000279AC
		// (remove) Token: 0x06000D55 RID: 3413 RVA: 0x000297E4 File Offset: 0x000279E4
		public event PlayFabEvents.PlayFabRequestEvent<GetQueueStatisticsRequest> OnMultiplayerGetQueueStatisticsRequestEvent;

		// Token: 0x1400026C RID: 620
		// (add) Token: 0x06000D56 RID: 3414 RVA: 0x0002981C File Offset: 0x00027A1C
		// (remove) Token: 0x06000D57 RID: 3415 RVA: 0x00029854 File Offset: 0x00027A54
		public event PlayFabEvents.PlayFabResultEvent<GetQueueStatisticsResult> OnMultiplayerGetQueueStatisticsResultEvent;

		// Token: 0x1400026D RID: 621
		// (add) Token: 0x06000D58 RID: 3416 RVA: 0x0002988C File Offset: 0x00027A8C
		// (remove) Token: 0x06000D59 RID: 3417 RVA: 0x000298C4 File Offset: 0x00027AC4
		public event PlayFabEvents.PlayFabRequestEvent<GetRemoteLoginEndpointRequest> OnMultiplayerGetRemoteLoginEndpointRequestEvent;

		// Token: 0x1400026E RID: 622
		// (add) Token: 0x06000D5A RID: 3418 RVA: 0x000298FC File Offset: 0x00027AFC
		// (remove) Token: 0x06000D5B RID: 3419 RVA: 0x00029934 File Offset: 0x00027B34
		public event PlayFabEvents.PlayFabResultEvent<GetRemoteLoginEndpointResponse> OnMultiplayerGetRemoteLoginEndpointResultEvent;

		// Token: 0x1400026F RID: 623
		// (add) Token: 0x06000D5C RID: 3420 RVA: 0x0002996C File Offset: 0x00027B6C
		// (remove) Token: 0x06000D5D RID: 3421 RVA: 0x000299A4 File Offset: 0x00027BA4
		public event PlayFabEvents.PlayFabRequestEvent<GetServerBackfillTicketRequest> OnMultiplayerGetServerBackfillTicketRequestEvent;

		// Token: 0x14000270 RID: 624
		// (add) Token: 0x06000D5E RID: 3422 RVA: 0x000299DC File Offset: 0x00027BDC
		// (remove) Token: 0x06000D5F RID: 3423 RVA: 0x00029A14 File Offset: 0x00027C14
		public event PlayFabEvents.PlayFabResultEvent<GetServerBackfillTicketResult> OnMultiplayerGetServerBackfillTicketResultEvent;

		// Token: 0x14000271 RID: 625
		// (add) Token: 0x06000D60 RID: 3424 RVA: 0x00029A4C File Offset: 0x00027C4C
		// (remove) Token: 0x06000D61 RID: 3425 RVA: 0x00029A84 File Offset: 0x00027C84
		public event PlayFabEvents.PlayFabRequestEvent<GetTitleEnabledForMultiplayerServersStatusRequest> OnMultiplayerGetTitleEnabledForMultiplayerServersStatusRequestEvent;

		// Token: 0x14000272 RID: 626
		// (add) Token: 0x06000D62 RID: 3426 RVA: 0x00029ABC File Offset: 0x00027CBC
		// (remove) Token: 0x06000D63 RID: 3427 RVA: 0x00029AF4 File Offset: 0x00027CF4
		public event PlayFabEvents.PlayFabResultEvent<GetTitleEnabledForMultiplayerServersStatusResponse> OnMultiplayerGetTitleEnabledForMultiplayerServersStatusResultEvent;

		// Token: 0x14000273 RID: 627
		// (add) Token: 0x06000D64 RID: 3428 RVA: 0x00029B2C File Offset: 0x00027D2C
		// (remove) Token: 0x06000D65 RID: 3429 RVA: 0x00029B64 File Offset: 0x00027D64
		public event PlayFabEvents.PlayFabRequestEvent<GetTitleMultiplayerServersQuotaChangeRequest> OnMultiplayerGetTitleMultiplayerServersQuotaChangeRequestEvent;

		// Token: 0x14000274 RID: 628
		// (add) Token: 0x06000D66 RID: 3430 RVA: 0x00029B9C File Offset: 0x00027D9C
		// (remove) Token: 0x06000D67 RID: 3431 RVA: 0x00029BD4 File Offset: 0x00027DD4
		public event PlayFabEvents.PlayFabResultEvent<GetTitleMultiplayerServersQuotaChangeResponse> OnMultiplayerGetTitleMultiplayerServersQuotaChangeResultEvent;

		// Token: 0x14000275 RID: 629
		// (add) Token: 0x06000D68 RID: 3432 RVA: 0x00029C0C File Offset: 0x00027E0C
		// (remove) Token: 0x06000D69 RID: 3433 RVA: 0x00029C44 File Offset: 0x00027E44
		public event PlayFabEvents.PlayFabRequestEvent<GetTitleMultiplayerServersQuotasRequest> OnMultiplayerGetTitleMultiplayerServersQuotasRequestEvent;

		// Token: 0x14000276 RID: 630
		// (add) Token: 0x06000D6A RID: 3434 RVA: 0x00029C7C File Offset: 0x00027E7C
		// (remove) Token: 0x06000D6B RID: 3435 RVA: 0x00029CB4 File Offset: 0x00027EB4
		public event PlayFabEvents.PlayFabResultEvent<GetTitleMultiplayerServersQuotasResponse> OnMultiplayerGetTitleMultiplayerServersQuotasResultEvent;

		// Token: 0x14000277 RID: 631
		// (add) Token: 0x06000D6C RID: 3436 RVA: 0x00029CEC File Offset: 0x00027EEC
		// (remove) Token: 0x06000D6D RID: 3437 RVA: 0x00029D24 File Offset: 0x00027F24
		public event PlayFabEvents.PlayFabRequestEvent<InviteToLobbyRequest> OnMultiplayerInviteToLobbyRequestEvent;

		// Token: 0x14000278 RID: 632
		// (add) Token: 0x06000D6E RID: 3438 RVA: 0x00029D5C File Offset: 0x00027F5C
		// (remove) Token: 0x06000D6F RID: 3439 RVA: 0x00029D94 File Offset: 0x00027F94
		public event PlayFabEvents.PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerInviteToLobbyResultEvent;

		// Token: 0x14000279 RID: 633
		// (add) Token: 0x06000D70 RID: 3440 RVA: 0x00029DCC File Offset: 0x00027FCC
		// (remove) Token: 0x06000D71 RID: 3441 RVA: 0x00029E04 File Offset: 0x00028004
		public event PlayFabEvents.PlayFabRequestEvent<JoinArrangedLobbyRequest> OnMultiplayerJoinArrangedLobbyRequestEvent;

		// Token: 0x1400027A RID: 634
		// (add) Token: 0x06000D72 RID: 3442 RVA: 0x00029E3C File Offset: 0x0002803C
		// (remove) Token: 0x06000D73 RID: 3443 RVA: 0x00029E74 File Offset: 0x00028074
		public event PlayFabEvents.PlayFabResultEvent<JoinLobbyResult> OnMultiplayerJoinArrangedLobbyResultEvent;

		// Token: 0x1400027B RID: 635
		// (add) Token: 0x06000D74 RID: 3444 RVA: 0x00029EAC File Offset: 0x000280AC
		// (remove) Token: 0x06000D75 RID: 3445 RVA: 0x00029EE4 File Offset: 0x000280E4
		public event PlayFabEvents.PlayFabRequestEvent<JoinLobbyRequest> OnMultiplayerJoinLobbyRequestEvent;

		// Token: 0x1400027C RID: 636
		// (add) Token: 0x06000D76 RID: 3446 RVA: 0x00029F1C File Offset: 0x0002811C
		// (remove) Token: 0x06000D77 RID: 3447 RVA: 0x00029F54 File Offset: 0x00028154
		public event PlayFabEvents.PlayFabResultEvent<JoinLobbyResult> OnMultiplayerJoinLobbyResultEvent;

		// Token: 0x1400027D RID: 637
		// (add) Token: 0x06000D78 RID: 3448 RVA: 0x00029F8C File Offset: 0x0002818C
		// (remove) Token: 0x06000D79 RID: 3449 RVA: 0x00029FC4 File Offset: 0x000281C4
		public event PlayFabEvents.PlayFabRequestEvent<JoinMatchmakingTicketRequest> OnMultiplayerJoinMatchmakingTicketRequestEvent;

		// Token: 0x1400027E RID: 638
		// (add) Token: 0x06000D7A RID: 3450 RVA: 0x00029FFC File Offset: 0x000281FC
		// (remove) Token: 0x06000D7B RID: 3451 RVA: 0x0002A034 File Offset: 0x00028234
		public event PlayFabEvents.PlayFabResultEvent<JoinMatchmakingTicketResult> OnMultiplayerJoinMatchmakingTicketResultEvent;

		// Token: 0x1400027F RID: 639
		// (add) Token: 0x06000D7C RID: 3452 RVA: 0x0002A06C File Offset: 0x0002826C
		// (remove) Token: 0x06000D7D RID: 3453 RVA: 0x0002A0A4 File Offset: 0x000282A4
		public event PlayFabEvents.PlayFabRequestEvent<LeaveLobbyRequest> OnMultiplayerLeaveLobbyRequestEvent;

		// Token: 0x14000280 RID: 640
		// (add) Token: 0x06000D7E RID: 3454 RVA: 0x0002A0DC File Offset: 0x000282DC
		// (remove) Token: 0x06000D7F RID: 3455 RVA: 0x0002A114 File Offset: 0x00028314
		public event PlayFabEvents.PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerLeaveLobbyResultEvent;

		// Token: 0x14000281 RID: 641
		// (add) Token: 0x06000D80 RID: 3456 RVA: 0x0002A14C File Offset: 0x0002834C
		// (remove) Token: 0x06000D81 RID: 3457 RVA: 0x0002A184 File Offset: 0x00028384
		public event PlayFabEvents.PlayFabRequestEvent<ListMultiplayerServersRequest> OnMultiplayerListArchivedMultiplayerServersRequestEvent;

		// Token: 0x14000282 RID: 642
		// (add) Token: 0x06000D82 RID: 3458 RVA: 0x0002A1BC File Offset: 0x000283BC
		// (remove) Token: 0x06000D83 RID: 3459 RVA: 0x0002A1F4 File Offset: 0x000283F4
		public event PlayFabEvents.PlayFabResultEvent<ListMultiplayerServersResponse> OnMultiplayerListArchivedMultiplayerServersResultEvent;

		// Token: 0x14000283 RID: 643
		// (add) Token: 0x06000D84 RID: 3460 RVA: 0x0002A22C File Offset: 0x0002842C
		// (remove) Token: 0x06000D85 RID: 3461 RVA: 0x0002A264 File Offset: 0x00028464
		public event PlayFabEvents.PlayFabRequestEvent<ListAssetSummariesRequest> OnMultiplayerListAssetSummariesRequestEvent;

		// Token: 0x14000284 RID: 644
		// (add) Token: 0x06000D86 RID: 3462 RVA: 0x0002A29C File Offset: 0x0002849C
		// (remove) Token: 0x06000D87 RID: 3463 RVA: 0x0002A2D4 File Offset: 0x000284D4
		public event PlayFabEvents.PlayFabResultEvent<ListAssetSummariesResponse> OnMultiplayerListAssetSummariesResultEvent;

		// Token: 0x14000285 RID: 645
		// (add) Token: 0x06000D88 RID: 3464 RVA: 0x0002A30C File Offset: 0x0002850C
		// (remove) Token: 0x06000D89 RID: 3465 RVA: 0x0002A344 File Offset: 0x00028544
		public event PlayFabEvents.PlayFabRequestEvent<ListBuildAliasesRequest> OnMultiplayerListBuildAliasesRequestEvent;

		// Token: 0x14000286 RID: 646
		// (add) Token: 0x06000D8A RID: 3466 RVA: 0x0002A37C File Offset: 0x0002857C
		// (remove) Token: 0x06000D8B RID: 3467 RVA: 0x0002A3B4 File Offset: 0x000285B4
		public event PlayFabEvents.PlayFabResultEvent<ListBuildAliasesResponse> OnMultiplayerListBuildAliasesResultEvent;

		// Token: 0x14000287 RID: 647
		// (add) Token: 0x06000D8C RID: 3468 RVA: 0x0002A3EC File Offset: 0x000285EC
		// (remove) Token: 0x06000D8D RID: 3469 RVA: 0x0002A424 File Offset: 0x00028624
		public event PlayFabEvents.PlayFabRequestEvent<ListBuildSummariesRequest> OnMultiplayerListBuildSummariesV2RequestEvent;

		// Token: 0x14000288 RID: 648
		// (add) Token: 0x06000D8E RID: 3470 RVA: 0x0002A45C File Offset: 0x0002865C
		// (remove) Token: 0x06000D8F RID: 3471 RVA: 0x0002A494 File Offset: 0x00028694
		public event PlayFabEvents.PlayFabResultEvent<ListBuildSummariesResponse> OnMultiplayerListBuildSummariesV2ResultEvent;

		// Token: 0x14000289 RID: 649
		// (add) Token: 0x06000D90 RID: 3472 RVA: 0x0002A4CC File Offset: 0x000286CC
		// (remove) Token: 0x06000D91 RID: 3473 RVA: 0x0002A504 File Offset: 0x00028704
		public event PlayFabEvents.PlayFabRequestEvent<ListCertificateSummariesRequest> OnMultiplayerListCertificateSummariesRequestEvent;

		// Token: 0x1400028A RID: 650
		// (add) Token: 0x06000D92 RID: 3474 RVA: 0x0002A53C File Offset: 0x0002873C
		// (remove) Token: 0x06000D93 RID: 3475 RVA: 0x0002A574 File Offset: 0x00028774
		public event PlayFabEvents.PlayFabResultEvent<ListCertificateSummariesResponse> OnMultiplayerListCertificateSummariesResultEvent;

		// Token: 0x1400028B RID: 651
		// (add) Token: 0x06000D94 RID: 3476 RVA: 0x0002A5AC File Offset: 0x000287AC
		// (remove) Token: 0x06000D95 RID: 3477 RVA: 0x0002A5E4 File Offset: 0x000287E4
		public event PlayFabEvents.PlayFabRequestEvent<ListContainerImagesRequest> OnMultiplayerListContainerImagesRequestEvent;

		// Token: 0x1400028C RID: 652
		// (add) Token: 0x06000D96 RID: 3478 RVA: 0x0002A61C File Offset: 0x0002881C
		// (remove) Token: 0x06000D97 RID: 3479 RVA: 0x0002A654 File Offset: 0x00028854
		public event PlayFabEvents.PlayFabResultEvent<ListContainerImagesResponse> OnMultiplayerListContainerImagesResultEvent;

		// Token: 0x1400028D RID: 653
		// (add) Token: 0x06000D98 RID: 3480 RVA: 0x0002A68C File Offset: 0x0002888C
		// (remove) Token: 0x06000D99 RID: 3481 RVA: 0x0002A6C4 File Offset: 0x000288C4
		public event PlayFabEvents.PlayFabRequestEvent<ListContainerImageTagsRequest> OnMultiplayerListContainerImageTagsRequestEvent;

		// Token: 0x1400028E RID: 654
		// (add) Token: 0x06000D9A RID: 3482 RVA: 0x0002A6FC File Offset: 0x000288FC
		// (remove) Token: 0x06000D9B RID: 3483 RVA: 0x0002A734 File Offset: 0x00028934
		public event PlayFabEvents.PlayFabResultEvent<ListContainerImageTagsResponse> OnMultiplayerListContainerImageTagsResultEvent;

		// Token: 0x1400028F RID: 655
		// (add) Token: 0x06000D9C RID: 3484 RVA: 0x0002A76C File Offset: 0x0002896C
		// (remove) Token: 0x06000D9D RID: 3485 RVA: 0x0002A7A4 File Offset: 0x000289A4
		public event PlayFabEvents.PlayFabRequestEvent<ListMatchmakingQueuesRequest> OnMultiplayerListMatchmakingQueuesRequestEvent;

		// Token: 0x14000290 RID: 656
		// (add) Token: 0x06000D9E RID: 3486 RVA: 0x0002A7DC File Offset: 0x000289DC
		// (remove) Token: 0x06000D9F RID: 3487 RVA: 0x0002A814 File Offset: 0x00028A14
		public event PlayFabEvents.PlayFabResultEvent<ListMatchmakingQueuesResult> OnMultiplayerListMatchmakingQueuesResultEvent;

		// Token: 0x14000291 RID: 657
		// (add) Token: 0x06000DA0 RID: 3488 RVA: 0x0002A84C File Offset: 0x00028A4C
		// (remove) Token: 0x06000DA1 RID: 3489 RVA: 0x0002A884 File Offset: 0x00028A84
		public event PlayFabEvents.PlayFabRequestEvent<ListMatchmakingTicketsForPlayerRequest> OnMultiplayerListMatchmakingTicketsForPlayerRequestEvent;

		// Token: 0x14000292 RID: 658
		// (add) Token: 0x06000DA2 RID: 3490 RVA: 0x0002A8BC File Offset: 0x00028ABC
		// (remove) Token: 0x06000DA3 RID: 3491 RVA: 0x0002A8F4 File Offset: 0x00028AF4
		public event PlayFabEvents.PlayFabResultEvent<ListMatchmakingTicketsForPlayerResult> OnMultiplayerListMatchmakingTicketsForPlayerResultEvent;

		// Token: 0x14000293 RID: 659
		// (add) Token: 0x06000DA4 RID: 3492 RVA: 0x0002A92C File Offset: 0x00028B2C
		// (remove) Token: 0x06000DA5 RID: 3493 RVA: 0x0002A964 File Offset: 0x00028B64
		public event PlayFabEvents.PlayFabRequestEvent<ListMultiplayerServersRequest> OnMultiplayerListMultiplayerServersRequestEvent;

		// Token: 0x14000294 RID: 660
		// (add) Token: 0x06000DA6 RID: 3494 RVA: 0x0002A99C File Offset: 0x00028B9C
		// (remove) Token: 0x06000DA7 RID: 3495 RVA: 0x0002A9D4 File Offset: 0x00028BD4
		public event PlayFabEvents.PlayFabResultEvent<ListMultiplayerServersResponse> OnMultiplayerListMultiplayerServersResultEvent;

		// Token: 0x14000295 RID: 661
		// (add) Token: 0x06000DA8 RID: 3496 RVA: 0x0002AA0C File Offset: 0x00028C0C
		// (remove) Token: 0x06000DA9 RID: 3497 RVA: 0x0002AA44 File Offset: 0x00028C44
		public event PlayFabEvents.PlayFabRequestEvent<ListPartyQosServersRequest> OnMultiplayerListPartyQosServersRequestEvent;

		// Token: 0x14000296 RID: 662
		// (add) Token: 0x06000DAA RID: 3498 RVA: 0x0002AA7C File Offset: 0x00028C7C
		// (remove) Token: 0x06000DAB RID: 3499 RVA: 0x0002AAB4 File Offset: 0x00028CB4
		public event PlayFabEvents.PlayFabResultEvent<ListPartyQosServersResponse> OnMultiplayerListPartyQosServersResultEvent;

		// Token: 0x14000297 RID: 663
		// (add) Token: 0x06000DAC RID: 3500 RVA: 0x0002AAEC File Offset: 0x00028CEC
		// (remove) Token: 0x06000DAD RID: 3501 RVA: 0x0002AB24 File Offset: 0x00028D24
		public event PlayFabEvents.PlayFabRequestEvent<ListQosServersForTitleRequest> OnMultiplayerListQosServersForTitleRequestEvent;

		// Token: 0x14000298 RID: 664
		// (add) Token: 0x06000DAE RID: 3502 RVA: 0x0002AB5C File Offset: 0x00028D5C
		// (remove) Token: 0x06000DAF RID: 3503 RVA: 0x0002AB94 File Offset: 0x00028D94
		public event PlayFabEvents.PlayFabResultEvent<ListQosServersForTitleResponse> OnMultiplayerListQosServersForTitleResultEvent;

		// Token: 0x14000299 RID: 665
		// (add) Token: 0x06000DB0 RID: 3504 RVA: 0x0002ABCC File Offset: 0x00028DCC
		// (remove) Token: 0x06000DB1 RID: 3505 RVA: 0x0002AC04 File Offset: 0x00028E04
		public event PlayFabEvents.PlayFabRequestEvent<ListServerBackfillTicketsForPlayerRequest> OnMultiplayerListServerBackfillTicketsForPlayerRequestEvent;

		// Token: 0x1400029A RID: 666
		// (add) Token: 0x06000DB2 RID: 3506 RVA: 0x0002AC3C File Offset: 0x00028E3C
		// (remove) Token: 0x06000DB3 RID: 3507 RVA: 0x0002AC74 File Offset: 0x00028E74
		public event PlayFabEvents.PlayFabResultEvent<ListServerBackfillTicketsForPlayerResult> OnMultiplayerListServerBackfillTicketsForPlayerResultEvent;

		// Token: 0x1400029B RID: 667
		// (add) Token: 0x06000DB4 RID: 3508 RVA: 0x0002ACAC File Offset: 0x00028EAC
		// (remove) Token: 0x06000DB5 RID: 3509 RVA: 0x0002ACE4 File Offset: 0x00028EE4
		public event PlayFabEvents.PlayFabRequestEvent<ListTitleMultiplayerServersQuotaChangesRequest> OnMultiplayerListTitleMultiplayerServersQuotaChangesRequestEvent;

		// Token: 0x1400029C RID: 668
		// (add) Token: 0x06000DB6 RID: 3510 RVA: 0x0002AD1C File Offset: 0x00028F1C
		// (remove) Token: 0x06000DB7 RID: 3511 RVA: 0x0002AD54 File Offset: 0x00028F54
		public event PlayFabEvents.PlayFabResultEvent<ListTitleMultiplayerServersQuotaChangesResponse> OnMultiplayerListTitleMultiplayerServersQuotaChangesResultEvent;

		// Token: 0x1400029D RID: 669
		// (add) Token: 0x06000DB8 RID: 3512 RVA: 0x0002AD8C File Offset: 0x00028F8C
		// (remove) Token: 0x06000DB9 RID: 3513 RVA: 0x0002ADC4 File Offset: 0x00028FC4
		public event PlayFabEvents.PlayFabRequestEvent<ListVirtualMachineSummariesRequest> OnMultiplayerListVirtualMachineSummariesRequestEvent;

		// Token: 0x1400029E RID: 670
		// (add) Token: 0x06000DBA RID: 3514 RVA: 0x0002ADFC File Offset: 0x00028FFC
		// (remove) Token: 0x06000DBB RID: 3515 RVA: 0x0002AE34 File Offset: 0x00029034
		public event PlayFabEvents.PlayFabResultEvent<ListVirtualMachineSummariesResponse> OnMultiplayerListVirtualMachineSummariesResultEvent;

		// Token: 0x1400029F RID: 671
		// (add) Token: 0x06000DBC RID: 3516 RVA: 0x0002AE6C File Offset: 0x0002906C
		// (remove) Token: 0x06000DBD RID: 3517 RVA: 0x0002AEA4 File Offset: 0x000290A4
		public event PlayFabEvents.PlayFabRequestEvent<RemoveMatchmakingQueueRequest> OnMultiplayerRemoveMatchmakingQueueRequestEvent;

		// Token: 0x140002A0 RID: 672
		// (add) Token: 0x06000DBE RID: 3518 RVA: 0x0002AEDC File Offset: 0x000290DC
		// (remove) Token: 0x06000DBF RID: 3519 RVA: 0x0002AF14 File Offset: 0x00029114
		public event PlayFabEvents.PlayFabResultEvent<RemoveMatchmakingQueueResult> OnMultiplayerRemoveMatchmakingQueueResultEvent;

		// Token: 0x140002A1 RID: 673
		// (add) Token: 0x06000DC0 RID: 3520 RVA: 0x0002AF4C File Offset: 0x0002914C
		// (remove) Token: 0x06000DC1 RID: 3521 RVA: 0x0002AF84 File Offset: 0x00029184
		public event PlayFabEvents.PlayFabRequestEvent<RemoveMemberFromLobbyRequest> OnMultiplayerRemoveMemberRequestEvent;

		// Token: 0x140002A2 RID: 674
		// (add) Token: 0x06000DC2 RID: 3522 RVA: 0x0002AFBC File Offset: 0x000291BC
		// (remove) Token: 0x06000DC3 RID: 3523 RVA: 0x0002AFF4 File Offset: 0x000291F4
		public event PlayFabEvents.PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerRemoveMemberResultEvent;

		// Token: 0x140002A3 RID: 675
		// (add) Token: 0x06000DC4 RID: 3524 RVA: 0x0002B02C File Offset: 0x0002922C
		// (remove) Token: 0x06000DC5 RID: 3525 RVA: 0x0002B064 File Offset: 0x00029264
		public event PlayFabEvents.PlayFabRequestEvent<RequestMultiplayerServerRequest> OnMultiplayerRequestMultiplayerServerRequestEvent;

		// Token: 0x140002A4 RID: 676
		// (add) Token: 0x06000DC6 RID: 3526 RVA: 0x0002B09C File Offset: 0x0002929C
		// (remove) Token: 0x06000DC7 RID: 3527 RVA: 0x0002B0D4 File Offset: 0x000292D4
		public event PlayFabEvents.PlayFabResultEvent<RequestMultiplayerServerResponse> OnMultiplayerRequestMultiplayerServerResultEvent;

		// Token: 0x140002A5 RID: 677
		// (add) Token: 0x06000DC8 RID: 3528 RVA: 0x0002B10C File Offset: 0x0002930C
		// (remove) Token: 0x06000DC9 RID: 3529 RVA: 0x0002B144 File Offset: 0x00029344
		public event PlayFabEvents.PlayFabRequestEvent<RolloverContainerRegistryCredentialsRequest> OnMultiplayerRolloverContainerRegistryCredentialsRequestEvent;

		// Token: 0x140002A6 RID: 678
		// (add) Token: 0x06000DCA RID: 3530 RVA: 0x0002B17C File Offset: 0x0002937C
		// (remove) Token: 0x06000DCB RID: 3531 RVA: 0x0002B1B4 File Offset: 0x000293B4
		public event PlayFabEvents.PlayFabResultEvent<RolloverContainerRegistryCredentialsResponse> OnMultiplayerRolloverContainerRegistryCredentialsResultEvent;

		// Token: 0x140002A7 RID: 679
		// (add) Token: 0x06000DCC RID: 3532 RVA: 0x0002B1EC File Offset: 0x000293EC
		// (remove) Token: 0x06000DCD RID: 3533 RVA: 0x0002B224 File Offset: 0x00029424
		public event PlayFabEvents.PlayFabRequestEvent<SetMatchmakingQueueRequest> OnMultiplayerSetMatchmakingQueueRequestEvent;

		// Token: 0x140002A8 RID: 680
		// (add) Token: 0x06000DCE RID: 3534 RVA: 0x0002B25C File Offset: 0x0002945C
		// (remove) Token: 0x06000DCF RID: 3535 RVA: 0x0002B294 File Offset: 0x00029494
		public event PlayFabEvents.PlayFabResultEvent<SetMatchmakingQueueResult> OnMultiplayerSetMatchmakingQueueResultEvent;

		// Token: 0x140002A9 RID: 681
		// (add) Token: 0x06000DD0 RID: 3536 RVA: 0x0002B2CC File Offset: 0x000294CC
		// (remove) Token: 0x06000DD1 RID: 3537 RVA: 0x0002B304 File Offset: 0x00029504
		public event PlayFabEvents.PlayFabRequestEvent<ShutdownMultiplayerServerRequest> OnMultiplayerShutdownMultiplayerServerRequestEvent;

		// Token: 0x140002AA RID: 682
		// (add) Token: 0x06000DD2 RID: 3538 RVA: 0x0002B33C File Offset: 0x0002953C
		// (remove) Token: 0x06000DD3 RID: 3539 RVA: 0x0002B374 File Offset: 0x00029574
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse> OnMultiplayerShutdownMultiplayerServerResultEvent;

		// Token: 0x140002AB RID: 683
		// (add) Token: 0x06000DD4 RID: 3540 RVA: 0x0002B3AC File Offset: 0x000295AC
		// (remove) Token: 0x06000DD5 RID: 3541 RVA: 0x0002B3E4 File Offset: 0x000295E4
		public event PlayFabEvents.PlayFabRequestEvent<SubscribeToLobbyResourceRequest> OnMultiplayerSubscribeToLobbyResourceRequestEvent;

		// Token: 0x140002AC RID: 684
		// (add) Token: 0x06000DD6 RID: 3542 RVA: 0x0002B41C File Offset: 0x0002961C
		// (remove) Token: 0x06000DD7 RID: 3543 RVA: 0x0002B454 File Offset: 0x00029654
		public event PlayFabEvents.PlayFabResultEvent<SubscribeToLobbyResourceResult> OnMultiplayerSubscribeToLobbyResourceResultEvent;

		// Token: 0x140002AD RID: 685
		// (add) Token: 0x06000DD8 RID: 3544 RVA: 0x0002B48C File Offset: 0x0002968C
		// (remove) Token: 0x06000DD9 RID: 3545 RVA: 0x0002B4C4 File Offset: 0x000296C4
		public event PlayFabEvents.PlayFabRequestEvent<SubscribeToMatchResourceRequest> OnMultiplayerSubscribeToMatchmakingResourceRequestEvent;

		// Token: 0x140002AE RID: 686
		// (add) Token: 0x06000DDA RID: 3546 RVA: 0x0002B4FC File Offset: 0x000296FC
		// (remove) Token: 0x06000DDB RID: 3547 RVA: 0x0002B534 File Offset: 0x00029734
		public event PlayFabEvents.PlayFabResultEvent<SubscribeToMatchResourceResult> OnMultiplayerSubscribeToMatchmakingResourceResultEvent;

		// Token: 0x140002AF RID: 687
		// (add) Token: 0x06000DDC RID: 3548 RVA: 0x0002B56C File Offset: 0x0002976C
		// (remove) Token: 0x06000DDD RID: 3549 RVA: 0x0002B5A4 File Offset: 0x000297A4
		public event PlayFabEvents.PlayFabRequestEvent<UnsubscribeFromLobbyResourceRequest> OnMultiplayerUnsubscribeFromLobbyResourceRequestEvent;

		// Token: 0x140002B0 RID: 688
		// (add) Token: 0x06000DDE RID: 3550 RVA: 0x0002B5DC File Offset: 0x000297DC
		// (remove) Token: 0x06000DDF RID: 3551 RVA: 0x0002B614 File Offset: 0x00029814
		public event PlayFabEvents.PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerUnsubscribeFromLobbyResourceResultEvent;

		// Token: 0x140002B1 RID: 689
		// (add) Token: 0x06000DE0 RID: 3552 RVA: 0x0002B64C File Offset: 0x0002984C
		// (remove) Token: 0x06000DE1 RID: 3553 RVA: 0x0002B684 File Offset: 0x00029884
		public event PlayFabEvents.PlayFabRequestEvent<UnsubscribeFromMatchResourceRequest> OnMultiplayerUnsubscribeFromMatchmakingResourceRequestEvent;

		// Token: 0x140002B2 RID: 690
		// (add) Token: 0x06000DE2 RID: 3554 RVA: 0x0002B6BC File Offset: 0x000298BC
		// (remove) Token: 0x06000DE3 RID: 3555 RVA: 0x0002B6F4 File Offset: 0x000298F4
		public event PlayFabEvents.PlayFabResultEvent<UnsubscribeFromMatchResourceResult> OnMultiplayerUnsubscribeFromMatchmakingResourceResultEvent;

		// Token: 0x140002B3 RID: 691
		// (add) Token: 0x06000DE4 RID: 3556 RVA: 0x0002B72C File Offset: 0x0002992C
		// (remove) Token: 0x06000DE5 RID: 3557 RVA: 0x0002B764 File Offset: 0x00029964
		public event PlayFabEvents.PlayFabRequestEvent<UntagContainerImageRequest> OnMultiplayerUntagContainerImageRequestEvent;

		// Token: 0x140002B4 RID: 692
		// (add) Token: 0x06000DE6 RID: 3558 RVA: 0x0002B79C File Offset: 0x0002999C
		// (remove) Token: 0x06000DE7 RID: 3559 RVA: 0x0002B7D4 File Offset: 0x000299D4
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse> OnMultiplayerUntagContainerImageResultEvent;

		// Token: 0x140002B5 RID: 693
		// (add) Token: 0x06000DE8 RID: 3560 RVA: 0x0002B80C File Offset: 0x00029A0C
		// (remove) Token: 0x06000DE9 RID: 3561 RVA: 0x0002B844 File Offset: 0x00029A44
		public event PlayFabEvents.PlayFabRequestEvent<UpdateBuildAliasRequest> OnMultiplayerUpdateBuildAliasRequestEvent;

		// Token: 0x140002B6 RID: 694
		// (add) Token: 0x06000DEA RID: 3562 RVA: 0x0002B87C File Offset: 0x00029A7C
		// (remove) Token: 0x06000DEB RID: 3563 RVA: 0x0002B8B4 File Offset: 0x00029AB4
		public event PlayFabEvents.PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerUpdateBuildAliasResultEvent;

		// Token: 0x140002B7 RID: 695
		// (add) Token: 0x06000DEC RID: 3564 RVA: 0x0002B8EC File Offset: 0x00029AEC
		// (remove) Token: 0x06000DED RID: 3565 RVA: 0x0002B924 File Offset: 0x00029B24
		public event PlayFabEvents.PlayFabRequestEvent<UpdateBuildNameRequest> OnMultiplayerUpdateBuildNameRequestEvent;

		// Token: 0x140002B8 RID: 696
		// (add) Token: 0x06000DEE RID: 3566 RVA: 0x0002B95C File Offset: 0x00029B5C
		// (remove) Token: 0x06000DEF RID: 3567 RVA: 0x0002B994 File Offset: 0x00029B94
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse> OnMultiplayerUpdateBuildNameResultEvent;

		// Token: 0x140002B9 RID: 697
		// (add) Token: 0x06000DF0 RID: 3568 RVA: 0x0002B9CC File Offset: 0x00029BCC
		// (remove) Token: 0x06000DF1 RID: 3569 RVA: 0x0002BA04 File Offset: 0x00029C04
		public event PlayFabEvents.PlayFabRequestEvent<UpdateBuildRegionRequest> OnMultiplayerUpdateBuildRegionRequestEvent;

		// Token: 0x140002BA RID: 698
		// (add) Token: 0x06000DF2 RID: 3570 RVA: 0x0002BA3C File Offset: 0x00029C3C
		// (remove) Token: 0x06000DF3 RID: 3571 RVA: 0x0002BA74 File Offset: 0x00029C74
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse> OnMultiplayerUpdateBuildRegionResultEvent;

		// Token: 0x140002BB RID: 699
		// (add) Token: 0x06000DF4 RID: 3572 RVA: 0x0002BAAC File Offset: 0x00029CAC
		// (remove) Token: 0x06000DF5 RID: 3573 RVA: 0x0002BAE4 File Offset: 0x00029CE4
		public event PlayFabEvents.PlayFabRequestEvent<UpdateBuildRegionsRequest> OnMultiplayerUpdateBuildRegionsRequestEvent;

		// Token: 0x140002BC RID: 700
		// (add) Token: 0x06000DF6 RID: 3574 RVA: 0x0002BB1C File Offset: 0x00029D1C
		// (remove) Token: 0x06000DF7 RID: 3575 RVA: 0x0002BB54 File Offset: 0x00029D54
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse> OnMultiplayerUpdateBuildRegionsResultEvent;

		// Token: 0x140002BD RID: 701
		// (add) Token: 0x06000DF8 RID: 3576 RVA: 0x0002BB8C File Offset: 0x00029D8C
		// (remove) Token: 0x06000DF9 RID: 3577 RVA: 0x0002BBC4 File Offset: 0x00029DC4
		public event PlayFabEvents.PlayFabRequestEvent<UpdateLobbyRequest> OnMultiplayerUpdateLobbyRequestEvent;

		// Token: 0x140002BE RID: 702
		// (add) Token: 0x06000DFA RID: 3578 RVA: 0x0002BBFC File Offset: 0x00029DFC
		// (remove) Token: 0x06000DFB RID: 3579 RVA: 0x0002BC34 File Offset: 0x00029E34
		public event PlayFabEvents.PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerUpdateLobbyResultEvent;

		// Token: 0x140002BF RID: 703
		// (add) Token: 0x06000DFC RID: 3580 RVA: 0x0002BC6C File Offset: 0x00029E6C
		// (remove) Token: 0x06000DFD RID: 3581 RVA: 0x0002BCA4 File Offset: 0x00029EA4
		public event PlayFabEvents.PlayFabRequestEvent<UploadCertificateRequest> OnMultiplayerUploadCertificateRequestEvent;

		// Token: 0x140002C0 RID: 704
		// (add) Token: 0x06000DFE RID: 3582 RVA: 0x0002BCDC File Offset: 0x00029EDC
		// (remove) Token: 0x06000DFF RID: 3583 RVA: 0x0002BD14 File Offset: 0x00029F14
		public event PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse> OnMultiplayerUploadCertificateResultEvent;

		// Token: 0x140002C1 RID: 705
		// (add) Token: 0x06000E00 RID: 3584 RVA: 0x0002BD4C File Offset: 0x00029F4C
		// (remove) Token: 0x06000E01 RID: 3585 RVA: 0x0002BD84 File Offset: 0x00029F84
		public event PlayFabEvents.PlayFabRequestEvent<GetGlobalPolicyRequest> OnProfilesGetGlobalPolicyRequestEvent;

		// Token: 0x140002C2 RID: 706
		// (add) Token: 0x06000E02 RID: 3586 RVA: 0x0002BDBC File Offset: 0x00029FBC
		// (remove) Token: 0x06000E03 RID: 3587 RVA: 0x0002BDF4 File Offset: 0x00029FF4
		public event PlayFabEvents.PlayFabResultEvent<GetGlobalPolicyResponse> OnProfilesGetGlobalPolicyResultEvent;

		// Token: 0x140002C3 RID: 707
		// (add) Token: 0x06000E04 RID: 3588 RVA: 0x0002BE2C File Offset: 0x0002A02C
		// (remove) Token: 0x06000E05 RID: 3589 RVA: 0x0002BE64 File Offset: 0x0002A064
		public event PlayFabEvents.PlayFabRequestEvent<GetEntityProfileRequest> OnProfilesGetProfileRequestEvent;

		// Token: 0x140002C4 RID: 708
		// (add) Token: 0x06000E06 RID: 3590 RVA: 0x0002BE9C File Offset: 0x0002A09C
		// (remove) Token: 0x06000E07 RID: 3591 RVA: 0x0002BED4 File Offset: 0x0002A0D4
		public event PlayFabEvents.PlayFabResultEvent<GetEntityProfileResponse> OnProfilesGetProfileResultEvent;

		// Token: 0x140002C5 RID: 709
		// (add) Token: 0x06000E08 RID: 3592 RVA: 0x0002BF0C File Offset: 0x0002A10C
		// (remove) Token: 0x06000E09 RID: 3593 RVA: 0x0002BF44 File Offset: 0x0002A144
		public event PlayFabEvents.PlayFabRequestEvent<GetEntityProfilesRequest> OnProfilesGetProfilesRequestEvent;

		// Token: 0x140002C6 RID: 710
		// (add) Token: 0x06000E0A RID: 3594 RVA: 0x0002BF7C File Offset: 0x0002A17C
		// (remove) Token: 0x06000E0B RID: 3595 RVA: 0x0002BFB4 File Offset: 0x0002A1B4
		public event PlayFabEvents.PlayFabResultEvent<GetEntityProfilesResponse> OnProfilesGetProfilesResultEvent;

		// Token: 0x140002C7 RID: 711
		// (add) Token: 0x06000E0C RID: 3596 RVA: 0x0002BFEC File Offset: 0x0002A1EC
		// (remove) Token: 0x06000E0D RID: 3597 RVA: 0x0002C024 File Offset: 0x0002A224
		public event PlayFabEvents.PlayFabRequestEvent<GetTitlePlayersFromMasterPlayerAccountIdsRequest> OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsRequestEvent;

		// Token: 0x140002C8 RID: 712
		// (add) Token: 0x06000E0E RID: 3598 RVA: 0x0002C05C File Offset: 0x0002A25C
		// (remove) Token: 0x06000E0F RID: 3599 RVA: 0x0002C094 File Offset: 0x0002A294
		public event PlayFabEvents.PlayFabResultEvent<GetTitlePlayersFromMasterPlayerAccountIdsResponse> OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsResultEvent;

		// Token: 0x140002C9 RID: 713
		// (add) Token: 0x06000E10 RID: 3600 RVA: 0x0002C0CC File Offset: 0x0002A2CC
		// (remove) Token: 0x06000E11 RID: 3601 RVA: 0x0002C104 File Offset: 0x0002A304
		public event PlayFabEvents.PlayFabRequestEvent<SetGlobalPolicyRequest> OnProfilesSetGlobalPolicyRequestEvent;

		// Token: 0x140002CA RID: 714
		// (add) Token: 0x06000E12 RID: 3602 RVA: 0x0002C13C File Offset: 0x0002A33C
		// (remove) Token: 0x06000E13 RID: 3603 RVA: 0x0002C174 File Offset: 0x0002A374
		public event PlayFabEvents.PlayFabResultEvent<SetGlobalPolicyResponse> OnProfilesSetGlobalPolicyResultEvent;

		// Token: 0x140002CB RID: 715
		// (add) Token: 0x06000E14 RID: 3604 RVA: 0x0002C1AC File Offset: 0x0002A3AC
		// (remove) Token: 0x06000E15 RID: 3605 RVA: 0x0002C1E4 File Offset: 0x0002A3E4
		public event PlayFabEvents.PlayFabRequestEvent<SetProfileLanguageRequest> OnProfilesSetProfileLanguageRequestEvent;

		// Token: 0x140002CC RID: 716
		// (add) Token: 0x06000E16 RID: 3606 RVA: 0x0002C21C File Offset: 0x0002A41C
		// (remove) Token: 0x06000E17 RID: 3607 RVA: 0x0002C254 File Offset: 0x0002A454
		public event PlayFabEvents.PlayFabResultEvent<SetProfileLanguageResponse> OnProfilesSetProfileLanguageResultEvent;

		// Token: 0x140002CD RID: 717
		// (add) Token: 0x06000E18 RID: 3608 RVA: 0x0002C28C File Offset: 0x0002A48C
		// (remove) Token: 0x06000E19 RID: 3609 RVA: 0x0002C2C4 File Offset: 0x0002A4C4
		public event PlayFabEvents.PlayFabRequestEvent<SetEntityProfilePolicyRequest> OnProfilesSetProfilePolicyRequestEvent;

		// Token: 0x140002CE RID: 718
		// (add) Token: 0x06000E1A RID: 3610 RVA: 0x0002C2FC File Offset: 0x0002A4FC
		// (remove) Token: 0x06000E1B RID: 3611 RVA: 0x0002C334 File Offset: 0x0002A534
		public event PlayFabEvents.PlayFabResultEvent<SetEntityProfilePolicyResponse> OnProfilesSetProfilePolicyResultEvent;

		// Token: 0x140002CF RID: 719
		// (add) Token: 0x06000E1C RID: 3612 RVA: 0x0002C36C File Offset: 0x0002A56C
		// (remove) Token: 0x06000E1D RID: 3613 RVA: 0x0002C3A4 File Offset: 0x0002A5A4
		public event PlayFabEvents.PlayFabErrorEvent OnGlobalErrorEvent;

		// Token: 0x06000E1E RID: 3614 RVA: 0x000020FB File Offset: 0x000002FB
		private PlayFabEvents()
		{
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0002C3DC File Offset: 0x0002A5DC
		public static PlayFabEvents Init()
		{
			if (PlayFabEvents._instance == null)
			{
				PlayFabEvents._instance = new PlayFabEvents();
			}
			PlayFabHttp.ApiProcessingEventHandler += PlayFabEvents._instance.OnProcessingEvent;
			PlayFabHttp.ApiProcessingErrorEventHandler += PlayFabEvents._instance.OnProcessingErrorEvent;
			return PlayFabEvents._instance;
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0002C42C File Offset: 0x0002A62C
		public void UnregisterInstance(object instance)
		{
			if (this.OnLoginResultEvent != null)
			{
				foreach (Delegate @delegate in this.OnLoginResultEvent.GetInvocationList())
				{
					if (@delegate.Target == instance)
					{
						this.OnLoginResultEvent -= (PlayFabEvents.PlayFabResultEvent<LoginResult>)@delegate;
					}
				}
			}
			if (this.OnAcceptTradeRequestEvent != null)
			{
				foreach (Delegate delegate2 in this.OnAcceptTradeRequestEvent.GetInvocationList())
				{
					if (delegate2.Target == instance)
					{
						this.OnAcceptTradeRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AcceptTradeRequest>)delegate2;
					}
				}
			}
			if (this.OnAcceptTradeResultEvent != null)
			{
				foreach (Delegate delegate3 in this.OnAcceptTradeResultEvent.GetInvocationList())
				{
					if (delegate3.Target == instance)
					{
						this.OnAcceptTradeResultEvent -= (PlayFabEvents.PlayFabResultEvent<AcceptTradeResponse>)delegate3;
					}
				}
			}
			if (this.OnAddFriendRequestEvent != null)
			{
				foreach (Delegate delegate4 in this.OnAddFriendRequestEvent.GetInvocationList())
				{
					if (delegate4.Target == instance)
					{
						this.OnAddFriendRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AddFriendRequest>)delegate4;
					}
				}
			}
			if (this.OnAddFriendResultEvent != null)
			{
				foreach (Delegate delegate5 in this.OnAddFriendResultEvent.GetInvocationList())
				{
					if (delegate5.Target == instance)
					{
						this.OnAddFriendResultEvent -= (PlayFabEvents.PlayFabResultEvent<AddFriendResult>)delegate5;
					}
				}
			}
			if (this.OnAddGenericIDRequestEvent != null)
			{
				foreach (Delegate delegate6 in this.OnAddGenericIDRequestEvent.GetInvocationList())
				{
					if (delegate6.Target == instance)
					{
						this.OnAddGenericIDRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AddGenericIDRequest>)delegate6;
					}
				}
			}
			if (this.OnAddGenericIDResultEvent != null)
			{
				foreach (Delegate delegate7 in this.OnAddGenericIDResultEvent.GetInvocationList())
				{
					if (delegate7.Target == instance)
					{
						this.OnAddGenericIDResultEvent -= (PlayFabEvents.PlayFabResultEvent<AddGenericIDResult>)delegate7;
					}
				}
			}
			if (this.OnAddOrUpdateContactEmailRequestEvent != null)
			{
				foreach (Delegate delegate8 in this.OnAddOrUpdateContactEmailRequestEvent.GetInvocationList())
				{
					if (delegate8.Target == instance)
					{
						this.OnAddOrUpdateContactEmailRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AddOrUpdateContactEmailRequest>)delegate8;
					}
				}
			}
			if (this.OnAddOrUpdateContactEmailResultEvent != null)
			{
				foreach (Delegate delegate9 in this.OnAddOrUpdateContactEmailResultEvent.GetInvocationList())
				{
					if (delegate9.Target == instance)
					{
						this.OnAddOrUpdateContactEmailResultEvent -= (PlayFabEvents.PlayFabResultEvent<AddOrUpdateContactEmailResult>)delegate9;
					}
				}
			}
			if (this.OnAddSharedGroupMembersRequestEvent != null)
			{
				foreach (Delegate delegate10 in this.OnAddSharedGroupMembersRequestEvent.GetInvocationList())
				{
					if (delegate10.Target == instance)
					{
						this.OnAddSharedGroupMembersRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AddSharedGroupMembersRequest>)delegate10;
					}
				}
			}
			if (this.OnAddSharedGroupMembersResultEvent != null)
			{
				foreach (Delegate delegate11 in this.OnAddSharedGroupMembersResultEvent.GetInvocationList())
				{
					if (delegate11.Target == instance)
					{
						this.OnAddSharedGroupMembersResultEvent -= (PlayFabEvents.PlayFabResultEvent<AddSharedGroupMembersResult>)delegate11;
					}
				}
			}
			if (this.OnAddUsernamePasswordRequestEvent != null)
			{
				foreach (Delegate delegate12 in this.OnAddUsernamePasswordRequestEvent.GetInvocationList())
				{
					if (delegate12.Target == instance)
					{
						this.OnAddUsernamePasswordRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AddUsernamePasswordRequest>)delegate12;
					}
				}
			}
			if (this.OnAddUsernamePasswordResultEvent != null)
			{
				foreach (Delegate delegate13 in this.OnAddUsernamePasswordResultEvent.GetInvocationList())
				{
					if (delegate13.Target == instance)
					{
						this.OnAddUsernamePasswordResultEvent -= (PlayFabEvents.PlayFabResultEvent<AddUsernamePasswordResult>)delegate13;
					}
				}
			}
			if (this.OnAddUserVirtualCurrencyRequestEvent != null)
			{
				foreach (Delegate delegate14 in this.OnAddUserVirtualCurrencyRequestEvent.GetInvocationList())
				{
					if (delegate14.Target == instance)
					{
						this.OnAddUserVirtualCurrencyRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AddUserVirtualCurrencyRequest>)delegate14;
					}
				}
			}
			if (this.OnAddUserVirtualCurrencyResultEvent != null)
			{
				foreach (Delegate delegate15 in this.OnAddUserVirtualCurrencyResultEvent.GetInvocationList())
				{
					if (delegate15.Target == instance)
					{
						this.OnAddUserVirtualCurrencyResultEvent -= (PlayFabEvents.PlayFabResultEvent<ModifyUserVirtualCurrencyResult>)delegate15;
					}
				}
			}
			if (this.OnAndroidDevicePushNotificationRegistrationRequestEvent != null)
			{
				foreach (Delegate delegate16 in this.OnAndroidDevicePushNotificationRegistrationRequestEvent.GetInvocationList())
				{
					if (delegate16.Target == instance)
					{
						this.OnAndroidDevicePushNotificationRegistrationRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AndroidDevicePushNotificationRegistrationRequest>)delegate16;
					}
				}
			}
			if (this.OnAndroidDevicePushNotificationRegistrationResultEvent != null)
			{
				foreach (Delegate delegate17 in this.OnAndroidDevicePushNotificationRegistrationResultEvent.GetInvocationList())
				{
					if (delegate17.Target == instance)
					{
						this.OnAndroidDevicePushNotificationRegistrationResultEvent -= (PlayFabEvents.PlayFabResultEvent<AndroidDevicePushNotificationRegistrationResult>)delegate17;
					}
				}
			}
			if (this.OnAttributeInstallRequestEvent != null)
			{
				foreach (Delegate delegate18 in this.OnAttributeInstallRequestEvent.GetInvocationList())
				{
					if (delegate18.Target == instance)
					{
						this.OnAttributeInstallRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AttributeInstallRequest>)delegate18;
					}
				}
			}
			if (this.OnAttributeInstallResultEvent != null)
			{
				foreach (Delegate delegate19 in this.OnAttributeInstallResultEvent.GetInvocationList())
				{
					if (delegate19.Target == instance)
					{
						this.OnAttributeInstallResultEvent -= (PlayFabEvents.PlayFabResultEvent<AttributeInstallResult>)delegate19;
					}
				}
			}
			if (this.OnCancelTradeRequestEvent != null)
			{
				foreach (Delegate delegate20 in this.OnCancelTradeRequestEvent.GetInvocationList())
				{
					if (delegate20.Target == instance)
					{
						this.OnCancelTradeRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CancelTradeRequest>)delegate20;
					}
				}
			}
			if (this.OnCancelTradeResultEvent != null)
			{
				foreach (Delegate delegate21 in this.OnCancelTradeResultEvent.GetInvocationList())
				{
					if (delegate21.Target == instance)
					{
						this.OnCancelTradeResultEvent -= (PlayFabEvents.PlayFabResultEvent<CancelTradeResponse>)delegate21;
					}
				}
			}
			if (this.OnConfirmPurchaseRequestEvent != null)
			{
				foreach (Delegate delegate22 in this.OnConfirmPurchaseRequestEvent.GetInvocationList())
				{
					if (delegate22.Target == instance)
					{
						this.OnConfirmPurchaseRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ConfirmPurchaseRequest>)delegate22;
					}
				}
			}
			if (this.OnConfirmPurchaseResultEvent != null)
			{
				foreach (Delegate delegate23 in this.OnConfirmPurchaseResultEvent.GetInvocationList())
				{
					if (delegate23.Target == instance)
					{
						this.OnConfirmPurchaseResultEvent -= (PlayFabEvents.PlayFabResultEvent<ConfirmPurchaseResult>)delegate23;
					}
				}
			}
			if (this.OnConsumeItemRequestEvent != null)
			{
				foreach (Delegate delegate24 in this.OnConsumeItemRequestEvent.GetInvocationList())
				{
					if (delegate24.Target == instance)
					{
						this.OnConsumeItemRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ConsumeItemRequest>)delegate24;
					}
				}
			}
			if (this.OnConsumeItemResultEvent != null)
			{
				foreach (Delegate delegate25 in this.OnConsumeItemResultEvent.GetInvocationList())
				{
					if (delegate25.Target == instance)
					{
						this.OnConsumeItemResultEvent -= (PlayFabEvents.PlayFabResultEvent<ConsumeItemResult>)delegate25;
					}
				}
			}
			if (this.OnConsumeMicrosoftStoreEntitlementsRequestEvent != null)
			{
				foreach (Delegate delegate26 in this.OnConsumeMicrosoftStoreEntitlementsRequestEvent.GetInvocationList())
				{
					if (delegate26.Target == instance)
					{
						this.OnConsumeMicrosoftStoreEntitlementsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ConsumeMicrosoftStoreEntitlementsRequest>)delegate26;
					}
				}
			}
			if (this.OnConsumeMicrosoftStoreEntitlementsResultEvent != null)
			{
				foreach (Delegate delegate27 in this.OnConsumeMicrosoftStoreEntitlementsResultEvent.GetInvocationList())
				{
					if (delegate27.Target == instance)
					{
						this.OnConsumeMicrosoftStoreEntitlementsResultEvent -= (PlayFabEvents.PlayFabResultEvent<ConsumeMicrosoftStoreEntitlementsResponse>)delegate27;
					}
				}
			}
			if (this.OnConsumePS5EntitlementsRequestEvent != null)
			{
				foreach (Delegate delegate28 in this.OnConsumePS5EntitlementsRequestEvent.GetInvocationList())
				{
					if (delegate28.Target == instance)
					{
						this.OnConsumePS5EntitlementsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ConsumePS5EntitlementsRequest>)delegate28;
					}
				}
			}
			if (this.OnConsumePS5EntitlementsResultEvent != null)
			{
				foreach (Delegate delegate29 in this.OnConsumePS5EntitlementsResultEvent.GetInvocationList())
				{
					if (delegate29.Target == instance)
					{
						this.OnConsumePS5EntitlementsResultEvent -= (PlayFabEvents.PlayFabResultEvent<ConsumePS5EntitlementsResult>)delegate29;
					}
				}
			}
			if (this.OnConsumePSNEntitlementsRequestEvent != null)
			{
				foreach (Delegate delegate30 in this.OnConsumePSNEntitlementsRequestEvent.GetInvocationList())
				{
					if (delegate30.Target == instance)
					{
						this.OnConsumePSNEntitlementsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ConsumePSNEntitlementsRequest>)delegate30;
					}
				}
			}
			if (this.OnConsumePSNEntitlementsResultEvent != null)
			{
				foreach (Delegate delegate31 in this.OnConsumePSNEntitlementsResultEvent.GetInvocationList())
				{
					if (delegate31.Target == instance)
					{
						this.OnConsumePSNEntitlementsResultEvent -= (PlayFabEvents.PlayFabResultEvent<ConsumePSNEntitlementsResult>)delegate31;
					}
				}
			}
			if (this.OnConsumeXboxEntitlementsRequestEvent != null)
			{
				foreach (Delegate delegate32 in this.OnConsumeXboxEntitlementsRequestEvent.GetInvocationList())
				{
					if (delegate32.Target == instance)
					{
						this.OnConsumeXboxEntitlementsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ConsumeXboxEntitlementsRequest>)delegate32;
					}
				}
			}
			if (this.OnConsumeXboxEntitlementsResultEvent != null)
			{
				foreach (Delegate delegate33 in this.OnConsumeXboxEntitlementsResultEvent.GetInvocationList())
				{
					if (delegate33.Target == instance)
					{
						this.OnConsumeXboxEntitlementsResultEvent -= (PlayFabEvents.PlayFabResultEvent<ConsumeXboxEntitlementsResult>)delegate33;
					}
				}
			}
			if (this.OnCreateSharedGroupRequestEvent != null)
			{
				foreach (Delegate delegate34 in this.OnCreateSharedGroupRequestEvent.GetInvocationList())
				{
					if (delegate34.Target == instance)
					{
						this.OnCreateSharedGroupRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateSharedGroupRequest>)delegate34;
					}
				}
			}
			if (this.OnCreateSharedGroupResultEvent != null)
			{
				foreach (Delegate delegate35 in this.OnCreateSharedGroupResultEvent.GetInvocationList())
				{
					if (delegate35.Target == instance)
					{
						this.OnCreateSharedGroupResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateSharedGroupResult>)delegate35;
					}
				}
			}
			if (this.OnExecuteCloudScriptRequestEvent != null)
			{
				foreach (Delegate delegate36 in this.OnExecuteCloudScriptRequestEvent.GetInvocationList())
				{
					if (delegate36.Target == instance)
					{
						this.OnExecuteCloudScriptRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ExecuteCloudScriptRequest>)delegate36;
					}
				}
			}
			if (this.OnExecuteCloudScriptResultEvent != null)
			{
				foreach (Delegate delegate37 in this.OnExecuteCloudScriptResultEvent.GetInvocationList())
				{
					if (delegate37.Target == instance)
					{
						this.OnExecuteCloudScriptResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.ExecuteCloudScriptResult>)delegate37;
					}
				}
			}
			if (this.OnGetAccountInfoRequestEvent != null)
			{
				foreach (Delegate delegate38 in this.OnGetAccountInfoRequestEvent.GetInvocationList())
				{
					if (delegate38.Target == instance)
					{
						this.OnGetAccountInfoRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetAccountInfoRequest>)delegate38;
					}
				}
			}
			if (this.OnGetAccountInfoResultEvent != null)
			{
				foreach (Delegate delegate39 in this.OnGetAccountInfoResultEvent.GetInvocationList())
				{
					if (delegate39.Target == instance)
					{
						this.OnGetAccountInfoResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetAccountInfoResult>)delegate39;
					}
				}
			}
			if (this.OnGetAdPlacementsRequestEvent != null)
			{
				foreach (Delegate delegate40 in this.OnGetAdPlacementsRequestEvent.GetInvocationList())
				{
					if (delegate40.Target == instance)
					{
						this.OnGetAdPlacementsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetAdPlacementsRequest>)delegate40;
					}
				}
			}
			if (this.OnGetAdPlacementsResultEvent != null)
			{
				foreach (Delegate delegate41 in this.OnGetAdPlacementsResultEvent.GetInvocationList())
				{
					if (delegate41.Target == instance)
					{
						this.OnGetAdPlacementsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetAdPlacementsResult>)delegate41;
					}
				}
			}
			if (this.OnGetAllUsersCharactersRequestEvent != null)
			{
				foreach (Delegate delegate42 in this.OnGetAllUsersCharactersRequestEvent.GetInvocationList())
				{
					if (delegate42.Target == instance)
					{
						this.OnGetAllUsersCharactersRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListUsersCharactersRequest>)delegate42;
					}
				}
			}
			if (this.OnGetAllUsersCharactersResultEvent != null)
			{
				foreach (Delegate delegate43 in this.OnGetAllUsersCharactersResultEvent.GetInvocationList())
				{
					if (delegate43.Target == instance)
					{
						this.OnGetAllUsersCharactersResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListUsersCharactersResult>)delegate43;
					}
				}
			}
			if (this.OnGetCatalogItemsRequestEvent != null)
			{
				foreach (Delegate delegate44 in this.OnGetCatalogItemsRequestEvent.GetInvocationList())
				{
					if (delegate44.Target == instance)
					{
						this.OnGetCatalogItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetCatalogItemsRequest>)delegate44;
					}
				}
			}
			if (this.OnGetCatalogItemsResultEvent != null)
			{
				foreach (Delegate delegate45 in this.OnGetCatalogItemsResultEvent.GetInvocationList())
				{
					if (delegate45.Target == instance)
					{
						this.OnGetCatalogItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetCatalogItemsResult>)delegate45;
					}
				}
			}
			if (this.OnGetCharacterDataRequestEvent != null)
			{
				foreach (Delegate delegate46 in this.OnGetCharacterDataRequestEvent.GetInvocationList())
				{
					if (delegate46.Target == instance)
					{
						this.OnGetCharacterDataRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetCharacterDataRequest>)delegate46;
					}
				}
			}
			if (this.OnGetCharacterDataResultEvent != null)
			{
				foreach (Delegate delegate47 in this.OnGetCharacterDataResultEvent.GetInvocationList())
				{
					if (delegate47.Target == instance)
					{
						this.OnGetCharacterDataResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetCharacterDataResult>)delegate47;
					}
				}
			}
			if (this.OnGetCharacterInventoryRequestEvent != null)
			{
				foreach (Delegate delegate48 in this.OnGetCharacterInventoryRequestEvent.GetInvocationList())
				{
					if (delegate48.Target == instance)
					{
						this.OnGetCharacterInventoryRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetCharacterInventoryRequest>)delegate48;
					}
				}
			}
			if (this.OnGetCharacterInventoryResultEvent != null)
			{
				foreach (Delegate delegate49 in this.OnGetCharacterInventoryResultEvent.GetInvocationList())
				{
					if (delegate49.Target == instance)
					{
						this.OnGetCharacterInventoryResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetCharacterInventoryResult>)delegate49;
					}
				}
			}
			if (this.OnGetCharacterLeaderboardRequestEvent != null)
			{
				foreach (Delegate delegate50 in this.OnGetCharacterLeaderboardRequestEvent.GetInvocationList())
				{
					if (delegate50.Target == instance)
					{
						this.OnGetCharacterLeaderboardRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetCharacterLeaderboardRequest>)delegate50;
					}
				}
			}
			if (this.OnGetCharacterLeaderboardResultEvent != null)
			{
				foreach (Delegate delegate51 in this.OnGetCharacterLeaderboardResultEvent.GetInvocationList())
				{
					if (delegate51.Target == instance)
					{
						this.OnGetCharacterLeaderboardResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetCharacterLeaderboardResult>)delegate51;
					}
				}
			}
			if (this.OnGetCharacterReadOnlyDataRequestEvent != null)
			{
				foreach (Delegate delegate52 in this.OnGetCharacterReadOnlyDataRequestEvent.GetInvocationList())
				{
					if (delegate52.Target == instance)
					{
						this.OnGetCharacterReadOnlyDataRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetCharacterDataRequest>)delegate52;
					}
				}
			}
			if (this.OnGetCharacterReadOnlyDataResultEvent != null)
			{
				foreach (Delegate delegate53 in this.OnGetCharacterReadOnlyDataResultEvent.GetInvocationList())
				{
					if (delegate53.Target == instance)
					{
						this.OnGetCharacterReadOnlyDataResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetCharacterDataResult>)delegate53;
					}
				}
			}
			if (this.OnGetCharacterStatisticsRequestEvent != null)
			{
				foreach (Delegate delegate54 in this.OnGetCharacterStatisticsRequestEvent.GetInvocationList())
				{
					if (delegate54.Target == instance)
					{
						this.OnGetCharacterStatisticsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetCharacterStatisticsRequest>)delegate54;
					}
				}
			}
			if (this.OnGetCharacterStatisticsResultEvent != null)
			{
				foreach (Delegate delegate55 in this.OnGetCharacterStatisticsResultEvent.GetInvocationList())
				{
					if (delegate55.Target == instance)
					{
						this.OnGetCharacterStatisticsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetCharacterStatisticsResult>)delegate55;
					}
				}
			}
			if (this.OnGetContentDownloadUrlRequestEvent != null)
			{
				foreach (Delegate delegate56 in this.OnGetContentDownloadUrlRequestEvent.GetInvocationList())
				{
					if (delegate56.Target == instance)
					{
						this.OnGetContentDownloadUrlRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetContentDownloadUrlRequest>)delegate56;
					}
				}
			}
			if (this.OnGetContentDownloadUrlResultEvent != null)
			{
				foreach (Delegate delegate57 in this.OnGetContentDownloadUrlResultEvent.GetInvocationList())
				{
					if (delegate57.Target == instance)
					{
						this.OnGetContentDownloadUrlResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetContentDownloadUrlResult>)delegate57;
					}
				}
			}
			if (this.OnGetCurrentGamesRequestEvent != null)
			{
				foreach (Delegate delegate58 in this.OnGetCurrentGamesRequestEvent.GetInvocationList())
				{
					if (delegate58.Target == instance)
					{
						this.OnGetCurrentGamesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CurrentGamesRequest>)delegate58;
					}
				}
			}
			if (this.OnGetCurrentGamesResultEvent != null)
			{
				foreach (Delegate delegate59 in this.OnGetCurrentGamesResultEvent.GetInvocationList())
				{
					if (delegate59.Target == instance)
					{
						this.OnGetCurrentGamesResultEvent -= (PlayFabEvents.PlayFabResultEvent<CurrentGamesResult>)delegate59;
					}
				}
			}
			if (this.OnGetFriendLeaderboardRequestEvent != null)
			{
				foreach (Delegate delegate60 in this.OnGetFriendLeaderboardRequestEvent.GetInvocationList())
				{
					if (delegate60.Target == instance)
					{
						this.OnGetFriendLeaderboardRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetFriendLeaderboardRequest>)delegate60;
					}
				}
			}
			if (this.OnGetFriendLeaderboardResultEvent != null)
			{
				foreach (Delegate delegate61 in this.OnGetFriendLeaderboardResultEvent.GetInvocationList())
				{
					if (delegate61.Target == instance)
					{
						this.OnGetFriendLeaderboardResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetLeaderboardResult>)delegate61;
					}
				}
			}
			if (this.OnGetFriendLeaderboardAroundPlayerRequestEvent != null)
			{
				foreach (Delegate delegate62 in this.OnGetFriendLeaderboardAroundPlayerRequestEvent.GetInvocationList())
				{
					if (delegate62.Target == instance)
					{
						this.OnGetFriendLeaderboardAroundPlayerRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetFriendLeaderboardAroundPlayerRequest>)delegate62;
					}
				}
			}
			if (this.OnGetFriendLeaderboardAroundPlayerResultEvent != null)
			{
				foreach (Delegate delegate63 in this.OnGetFriendLeaderboardAroundPlayerResultEvent.GetInvocationList())
				{
					if (delegate63.Target == instance)
					{
						this.OnGetFriendLeaderboardAroundPlayerResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetFriendLeaderboardAroundPlayerResult>)delegate63;
					}
				}
			}
			if (this.OnGetFriendsListRequestEvent != null)
			{
				foreach (Delegate delegate64 in this.OnGetFriendsListRequestEvent.GetInvocationList())
				{
					if (delegate64.Target == instance)
					{
						this.OnGetFriendsListRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetFriendsListRequest>)delegate64;
					}
				}
			}
			if (this.OnGetFriendsListResultEvent != null)
			{
				foreach (Delegate delegate65 in this.OnGetFriendsListResultEvent.GetInvocationList())
				{
					if (delegate65.Target == instance)
					{
						this.OnGetFriendsListResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetFriendsListResult>)delegate65;
					}
				}
			}
			if (this.OnGetGameServerRegionsRequestEvent != null)
			{
				foreach (Delegate delegate66 in this.OnGetGameServerRegionsRequestEvent.GetInvocationList())
				{
					if (delegate66.Target == instance)
					{
						this.OnGetGameServerRegionsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GameServerRegionsRequest>)delegate66;
					}
				}
			}
			if (this.OnGetGameServerRegionsResultEvent != null)
			{
				foreach (Delegate delegate67 in this.OnGetGameServerRegionsResultEvent.GetInvocationList())
				{
					if (delegate67.Target == instance)
					{
						this.OnGetGameServerRegionsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GameServerRegionsResult>)delegate67;
					}
				}
			}
			if (this.OnGetLeaderboardRequestEvent != null)
			{
				foreach (Delegate delegate68 in this.OnGetLeaderboardRequestEvent.GetInvocationList())
				{
					if (delegate68.Target == instance)
					{
						this.OnGetLeaderboardRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetLeaderboardRequest>)delegate68;
					}
				}
			}
			if (this.OnGetLeaderboardResultEvent != null)
			{
				foreach (Delegate delegate69 in this.OnGetLeaderboardResultEvent.GetInvocationList())
				{
					if (delegate69.Target == instance)
					{
						this.OnGetLeaderboardResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetLeaderboardResult>)delegate69;
					}
				}
			}
			if (this.OnGetLeaderboardAroundCharacterRequestEvent != null)
			{
				foreach (Delegate delegate70 in this.OnGetLeaderboardAroundCharacterRequestEvent.GetInvocationList())
				{
					if (delegate70.Target == instance)
					{
						this.OnGetLeaderboardAroundCharacterRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetLeaderboardAroundCharacterRequest>)delegate70;
					}
				}
			}
			if (this.OnGetLeaderboardAroundCharacterResultEvent != null)
			{
				foreach (Delegate delegate71 in this.OnGetLeaderboardAroundCharacterResultEvent.GetInvocationList())
				{
					if (delegate71.Target == instance)
					{
						this.OnGetLeaderboardAroundCharacterResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetLeaderboardAroundCharacterResult>)delegate71;
					}
				}
			}
			if (this.OnGetLeaderboardAroundPlayerRequestEvent != null)
			{
				foreach (Delegate delegate72 in this.OnGetLeaderboardAroundPlayerRequestEvent.GetInvocationList())
				{
					if (delegate72.Target == instance)
					{
						this.OnGetLeaderboardAroundPlayerRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetLeaderboardAroundPlayerRequest>)delegate72;
					}
				}
			}
			if (this.OnGetLeaderboardAroundPlayerResultEvent != null)
			{
				foreach (Delegate delegate73 in this.OnGetLeaderboardAroundPlayerResultEvent.GetInvocationList())
				{
					if (delegate73.Target == instance)
					{
						this.OnGetLeaderboardAroundPlayerResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetLeaderboardAroundPlayerResult>)delegate73;
					}
				}
			}
			if (this.OnGetLeaderboardForUserCharactersRequestEvent != null)
			{
				foreach (Delegate delegate74 in this.OnGetLeaderboardForUserCharactersRequestEvent.GetInvocationList())
				{
					if (delegate74.Target == instance)
					{
						this.OnGetLeaderboardForUserCharactersRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetLeaderboardForUsersCharactersRequest>)delegate74;
					}
				}
			}
			if (this.OnGetLeaderboardForUserCharactersResultEvent != null)
			{
				foreach (Delegate delegate75 in this.OnGetLeaderboardForUserCharactersResultEvent.GetInvocationList())
				{
					if (delegate75.Target == instance)
					{
						this.OnGetLeaderboardForUserCharactersResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetLeaderboardForUsersCharactersResult>)delegate75;
					}
				}
			}
			if (this.OnGetPaymentTokenRequestEvent != null)
			{
				foreach (Delegate delegate76 in this.OnGetPaymentTokenRequestEvent.GetInvocationList())
				{
					if (delegate76.Target == instance)
					{
						this.OnGetPaymentTokenRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPaymentTokenRequest>)delegate76;
					}
				}
			}
			if (this.OnGetPaymentTokenResultEvent != null)
			{
				foreach (Delegate delegate77 in this.OnGetPaymentTokenResultEvent.GetInvocationList())
				{
					if (delegate77.Target == instance)
					{
						this.OnGetPaymentTokenResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPaymentTokenResult>)delegate77;
					}
				}
			}
			if (this.OnGetPhotonAuthenticationTokenRequestEvent != null)
			{
				foreach (Delegate delegate78 in this.OnGetPhotonAuthenticationTokenRequestEvent.GetInvocationList())
				{
					if (delegate78.Target == instance)
					{
						this.OnGetPhotonAuthenticationTokenRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPhotonAuthenticationTokenRequest>)delegate78;
					}
				}
			}
			if (this.OnGetPhotonAuthenticationTokenResultEvent != null)
			{
				foreach (Delegate delegate79 in this.OnGetPhotonAuthenticationTokenResultEvent.GetInvocationList())
				{
					if (delegate79.Target == instance)
					{
						this.OnGetPhotonAuthenticationTokenResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPhotonAuthenticationTokenResult>)delegate79;
					}
				}
			}
			if (this.OnGetPlayerCombinedInfoRequestEvent != null)
			{
				foreach (Delegate delegate80 in this.OnGetPlayerCombinedInfoRequestEvent.GetInvocationList())
				{
					if (delegate80.Target == instance)
					{
						this.OnGetPlayerCombinedInfoRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayerCombinedInfoRequest>)delegate80;
					}
				}
			}
			if (this.OnGetPlayerCombinedInfoResultEvent != null)
			{
				foreach (Delegate delegate81 in this.OnGetPlayerCombinedInfoResultEvent.GetInvocationList())
				{
					if (delegate81.Target == instance)
					{
						this.OnGetPlayerCombinedInfoResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayerCombinedInfoResult>)delegate81;
					}
				}
			}
			if (this.OnGetPlayerProfileRequestEvent != null)
			{
				foreach (Delegate delegate82 in this.OnGetPlayerProfileRequestEvent.GetInvocationList())
				{
					if (delegate82.Target == instance)
					{
						this.OnGetPlayerProfileRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayerProfileRequest>)delegate82;
					}
				}
			}
			if (this.OnGetPlayerProfileResultEvent != null)
			{
				foreach (Delegate delegate83 in this.OnGetPlayerProfileResultEvent.GetInvocationList())
				{
					if (delegate83.Target == instance)
					{
						this.OnGetPlayerProfileResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayerProfileResult>)delegate83;
					}
				}
			}
			if (this.OnGetPlayerSegmentsRequestEvent != null)
			{
				foreach (Delegate delegate84 in this.OnGetPlayerSegmentsRequestEvent.GetInvocationList())
				{
					if (delegate84.Target == instance)
					{
						this.OnGetPlayerSegmentsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayerSegmentsRequest>)delegate84;
					}
				}
			}
			if (this.OnGetPlayerSegmentsResultEvent != null)
			{
				foreach (Delegate delegate85 in this.OnGetPlayerSegmentsResultEvent.GetInvocationList())
				{
					if (delegate85.Target == instance)
					{
						this.OnGetPlayerSegmentsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayerSegmentsResult>)delegate85;
					}
				}
			}
			if (this.OnGetPlayerStatisticsRequestEvent != null)
			{
				foreach (Delegate delegate86 in this.OnGetPlayerStatisticsRequestEvent.GetInvocationList())
				{
					if (delegate86.Target == instance)
					{
						this.OnGetPlayerStatisticsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayerStatisticsRequest>)delegate86;
					}
				}
			}
			if (this.OnGetPlayerStatisticsResultEvent != null)
			{
				foreach (Delegate delegate87 in this.OnGetPlayerStatisticsResultEvent.GetInvocationList())
				{
					if (delegate87.Target == instance)
					{
						this.OnGetPlayerStatisticsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayerStatisticsResult>)delegate87;
					}
				}
			}
			if (this.OnGetPlayerStatisticVersionsRequestEvent != null)
			{
				foreach (Delegate delegate88 in this.OnGetPlayerStatisticVersionsRequestEvent.GetInvocationList())
				{
					if (delegate88.Target == instance)
					{
						this.OnGetPlayerStatisticVersionsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayerStatisticVersionsRequest>)delegate88;
					}
				}
			}
			if (this.OnGetPlayerStatisticVersionsResultEvent != null)
			{
				foreach (Delegate delegate89 in this.OnGetPlayerStatisticVersionsResultEvent.GetInvocationList())
				{
					if (delegate89.Target == instance)
					{
						this.OnGetPlayerStatisticVersionsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayerStatisticVersionsResult>)delegate89;
					}
				}
			}
			if (this.OnGetPlayerTagsRequestEvent != null)
			{
				foreach (Delegate delegate90 in this.OnGetPlayerTagsRequestEvent.GetInvocationList())
				{
					if (delegate90.Target == instance)
					{
						this.OnGetPlayerTagsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayerTagsRequest>)delegate90;
					}
				}
			}
			if (this.OnGetPlayerTagsResultEvent != null)
			{
				foreach (Delegate delegate91 in this.OnGetPlayerTagsResultEvent.GetInvocationList())
				{
					if (delegate91.Target == instance)
					{
						this.OnGetPlayerTagsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayerTagsResult>)delegate91;
					}
				}
			}
			if (this.OnGetPlayerTradesRequestEvent != null)
			{
				foreach (Delegate delegate92 in this.OnGetPlayerTradesRequestEvent.GetInvocationList())
				{
					if (delegate92.Target == instance)
					{
						this.OnGetPlayerTradesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayerTradesRequest>)delegate92;
					}
				}
			}
			if (this.OnGetPlayerTradesResultEvent != null)
			{
				foreach (Delegate delegate93 in this.OnGetPlayerTradesResultEvent.GetInvocationList())
				{
					if (delegate93.Target == instance)
					{
						this.OnGetPlayerTradesResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayerTradesResponse>)delegate93;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromFacebookIDsRequestEvent != null)
			{
				foreach (Delegate delegate94 in this.OnGetPlayFabIDsFromFacebookIDsRequestEvent.GetInvocationList())
				{
					if (delegate94.Target == instance)
					{
						this.OnGetPlayFabIDsFromFacebookIDsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromFacebookIDsRequest>)delegate94;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromFacebookIDsResultEvent != null)
			{
				foreach (Delegate delegate95 in this.OnGetPlayFabIDsFromFacebookIDsResultEvent.GetInvocationList())
				{
					if (delegate95.Target == instance)
					{
						this.OnGetPlayFabIDsFromFacebookIDsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromFacebookIDsResult>)delegate95;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromFacebookInstantGamesIdsRequestEvent != null)
			{
				foreach (Delegate delegate96 in this.OnGetPlayFabIDsFromFacebookInstantGamesIdsRequestEvent.GetInvocationList())
				{
					if (delegate96.Target == instance)
					{
						this.OnGetPlayFabIDsFromFacebookInstantGamesIdsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromFacebookInstantGamesIdsRequest>)delegate96;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromFacebookInstantGamesIdsResultEvent != null)
			{
				foreach (Delegate delegate97 in this.OnGetPlayFabIDsFromFacebookInstantGamesIdsResultEvent.GetInvocationList())
				{
					if (delegate97.Target == instance)
					{
						this.OnGetPlayFabIDsFromFacebookInstantGamesIdsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromFacebookInstantGamesIdsResult>)delegate97;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromGameCenterIDsRequestEvent != null)
			{
				foreach (Delegate delegate98 in this.OnGetPlayFabIDsFromGameCenterIDsRequestEvent.GetInvocationList())
				{
					if (delegate98.Target == instance)
					{
						this.OnGetPlayFabIDsFromGameCenterIDsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromGameCenterIDsRequest>)delegate98;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromGameCenterIDsResultEvent != null)
			{
				foreach (Delegate delegate99 in this.OnGetPlayFabIDsFromGameCenterIDsResultEvent.GetInvocationList())
				{
					if (delegate99.Target == instance)
					{
						this.OnGetPlayFabIDsFromGameCenterIDsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromGameCenterIDsResult>)delegate99;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromGenericIDsRequestEvent != null)
			{
				foreach (Delegate delegate100 in this.OnGetPlayFabIDsFromGenericIDsRequestEvent.GetInvocationList())
				{
					if (delegate100.Target == instance)
					{
						this.OnGetPlayFabIDsFromGenericIDsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromGenericIDsRequest>)delegate100;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromGenericIDsResultEvent != null)
			{
				foreach (Delegate delegate101 in this.OnGetPlayFabIDsFromGenericIDsResultEvent.GetInvocationList())
				{
					if (delegate101.Target == instance)
					{
						this.OnGetPlayFabIDsFromGenericIDsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromGenericIDsResult>)delegate101;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromGoogleIDsRequestEvent != null)
			{
				foreach (Delegate delegate102 in this.OnGetPlayFabIDsFromGoogleIDsRequestEvent.GetInvocationList())
				{
					if (delegate102.Target == instance)
					{
						this.OnGetPlayFabIDsFromGoogleIDsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromGoogleIDsRequest>)delegate102;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromGoogleIDsResultEvent != null)
			{
				foreach (Delegate delegate103 in this.OnGetPlayFabIDsFromGoogleIDsResultEvent.GetInvocationList())
				{
					if (delegate103.Target == instance)
					{
						this.OnGetPlayFabIDsFromGoogleIDsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromGoogleIDsResult>)delegate103;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsRequestEvent != null)
			{
				foreach (Delegate delegate104 in this.OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsRequestEvent.GetInvocationList())
				{
					if (delegate104.Target == instance)
					{
						this.OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest>)delegate104;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsResultEvent != null)
			{
				foreach (Delegate delegate105 in this.OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsResultEvent.GetInvocationList())
				{
					if (delegate105.Target == instance)
					{
						this.OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult>)delegate105;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromKongregateIDsRequestEvent != null)
			{
				foreach (Delegate delegate106 in this.OnGetPlayFabIDsFromKongregateIDsRequestEvent.GetInvocationList())
				{
					if (delegate106.Target == instance)
					{
						this.OnGetPlayFabIDsFromKongregateIDsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromKongregateIDsRequest>)delegate106;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromKongregateIDsResultEvent != null)
			{
				foreach (Delegate delegate107 in this.OnGetPlayFabIDsFromKongregateIDsResultEvent.GetInvocationList())
				{
					if (delegate107.Target == instance)
					{
						this.OnGetPlayFabIDsFromKongregateIDsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromKongregateIDsResult>)delegate107;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromNintendoServiceAccountIdsRequestEvent != null)
			{
				foreach (Delegate delegate108 in this.OnGetPlayFabIDsFromNintendoServiceAccountIdsRequestEvent.GetInvocationList())
				{
					if (delegate108.Target == instance)
					{
						this.OnGetPlayFabIDsFromNintendoServiceAccountIdsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromNintendoServiceAccountIdsRequest>)delegate108;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromNintendoServiceAccountIdsResultEvent != null)
			{
				foreach (Delegate delegate109 in this.OnGetPlayFabIDsFromNintendoServiceAccountIdsResultEvent.GetInvocationList())
				{
					if (delegate109.Target == instance)
					{
						this.OnGetPlayFabIDsFromNintendoServiceAccountIdsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromNintendoServiceAccountIdsResult>)delegate109;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromNintendoSwitchDeviceIdsRequestEvent != null)
			{
				foreach (Delegate delegate110 in this.OnGetPlayFabIDsFromNintendoSwitchDeviceIdsRequestEvent.GetInvocationList())
				{
					if (delegate110.Target == instance)
					{
						this.OnGetPlayFabIDsFromNintendoSwitchDeviceIdsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest>)delegate110;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromNintendoSwitchDeviceIdsResultEvent != null)
			{
				foreach (Delegate delegate111 in this.OnGetPlayFabIDsFromNintendoSwitchDeviceIdsResultEvent.GetInvocationList())
				{
					if (delegate111.Target == instance)
					{
						this.OnGetPlayFabIDsFromNintendoSwitchDeviceIdsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult>)delegate111;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromPSNAccountIDsRequestEvent != null)
			{
				foreach (Delegate delegate112 in this.OnGetPlayFabIDsFromPSNAccountIDsRequestEvent.GetInvocationList())
				{
					if (delegate112.Target == instance)
					{
						this.OnGetPlayFabIDsFromPSNAccountIDsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromPSNAccountIDsRequest>)delegate112;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromPSNAccountIDsResultEvent != null)
			{
				foreach (Delegate delegate113 in this.OnGetPlayFabIDsFromPSNAccountIDsResultEvent.GetInvocationList())
				{
					if (delegate113.Target == instance)
					{
						this.OnGetPlayFabIDsFromPSNAccountIDsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromPSNAccountIDsResult>)delegate113;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromSteamIDsRequestEvent != null)
			{
				foreach (Delegate delegate114 in this.OnGetPlayFabIDsFromSteamIDsRequestEvent.GetInvocationList())
				{
					if (delegate114.Target == instance)
					{
						this.OnGetPlayFabIDsFromSteamIDsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromSteamIDsRequest>)delegate114;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromSteamIDsResultEvent != null)
			{
				foreach (Delegate delegate115 in this.OnGetPlayFabIDsFromSteamIDsResultEvent.GetInvocationList())
				{
					if (delegate115.Target == instance)
					{
						this.OnGetPlayFabIDsFromSteamIDsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromSteamIDsResult>)delegate115;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromTwitchIDsRequestEvent != null)
			{
				foreach (Delegate delegate116 in this.OnGetPlayFabIDsFromTwitchIDsRequestEvent.GetInvocationList())
				{
					if (delegate116.Target == instance)
					{
						this.OnGetPlayFabIDsFromTwitchIDsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromTwitchIDsRequest>)delegate116;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromTwitchIDsResultEvent != null)
			{
				foreach (Delegate delegate117 in this.OnGetPlayFabIDsFromTwitchIDsResultEvent.GetInvocationList())
				{
					if (delegate117.Target == instance)
					{
						this.OnGetPlayFabIDsFromTwitchIDsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromTwitchIDsResult>)delegate117;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromXboxLiveIDsRequestEvent != null)
			{
				foreach (Delegate delegate118 in this.OnGetPlayFabIDsFromXboxLiveIDsRequestEvent.GetInvocationList())
				{
					if (delegate118.Target == instance)
					{
						this.OnGetPlayFabIDsFromXboxLiveIDsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPlayFabIDsFromXboxLiveIDsRequest>)delegate118;
					}
				}
			}
			if (this.OnGetPlayFabIDsFromXboxLiveIDsResultEvent != null)
			{
				foreach (Delegate delegate119 in this.OnGetPlayFabIDsFromXboxLiveIDsResultEvent.GetInvocationList())
				{
					if (delegate119.Target == instance)
					{
						this.OnGetPlayFabIDsFromXboxLiveIDsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPlayFabIDsFromXboxLiveIDsResult>)delegate119;
					}
				}
			}
			if (this.OnGetPublisherDataRequestEvent != null)
			{
				foreach (Delegate delegate120 in this.OnGetPublisherDataRequestEvent.GetInvocationList())
				{
					if (delegate120.Target == instance)
					{
						this.OnGetPublisherDataRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPublisherDataRequest>)delegate120;
					}
				}
			}
			if (this.OnGetPublisherDataResultEvent != null)
			{
				foreach (Delegate delegate121 in this.OnGetPublisherDataResultEvent.GetInvocationList())
				{
					if (delegate121.Target == instance)
					{
						this.OnGetPublisherDataResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPublisherDataResult>)delegate121;
					}
				}
			}
			if (this.OnGetPurchaseRequestEvent != null)
			{
				foreach (Delegate delegate122 in this.OnGetPurchaseRequestEvent.GetInvocationList())
				{
					if (delegate122.Target == instance)
					{
						this.OnGetPurchaseRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetPurchaseRequest>)delegate122;
					}
				}
			}
			if (this.OnGetPurchaseResultEvent != null)
			{
				foreach (Delegate delegate123 in this.OnGetPurchaseResultEvent.GetInvocationList())
				{
					if (delegate123.Target == instance)
					{
						this.OnGetPurchaseResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetPurchaseResult>)delegate123;
					}
				}
			}
			if (this.OnGetSharedGroupDataRequestEvent != null)
			{
				foreach (Delegate delegate124 in this.OnGetSharedGroupDataRequestEvent.GetInvocationList())
				{
					if (delegate124.Target == instance)
					{
						this.OnGetSharedGroupDataRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetSharedGroupDataRequest>)delegate124;
					}
				}
			}
			if (this.OnGetSharedGroupDataResultEvent != null)
			{
				foreach (Delegate delegate125 in this.OnGetSharedGroupDataResultEvent.GetInvocationList())
				{
					if (delegate125.Target == instance)
					{
						this.OnGetSharedGroupDataResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetSharedGroupDataResult>)delegate125;
					}
				}
			}
			if (this.OnGetStoreItemsRequestEvent != null)
			{
				foreach (Delegate delegate126 in this.OnGetStoreItemsRequestEvent.GetInvocationList())
				{
					if (delegate126.Target == instance)
					{
						this.OnGetStoreItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetStoreItemsRequest>)delegate126;
					}
				}
			}
			if (this.OnGetStoreItemsResultEvent != null)
			{
				foreach (Delegate delegate127 in this.OnGetStoreItemsResultEvent.GetInvocationList())
				{
					if (delegate127.Target == instance)
					{
						this.OnGetStoreItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetStoreItemsResult>)delegate127;
					}
				}
			}
			if (this.OnGetTimeRequestEvent != null)
			{
				foreach (Delegate delegate128 in this.OnGetTimeRequestEvent.GetInvocationList())
				{
					if (delegate128.Target == instance)
					{
						this.OnGetTimeRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetTimeRequest>)delegate128;
					}
				}
			}
			if (this.OnGetTimeResultEvent != null)
			{
				foreach (Delegate delegate129 in this.OnGetTimeResultEvent.GetInvocationList())
				{
					if (delegate129.Target == instance)
					{
						this.OnGetTimeResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetTimeResult>)delegate129;
					}
				}
			}
			if (this.OnGetTitleDataRequestEvent != null)
			{
				foreach (Delegate delegate130 in this.OnGetTitleDataRequestEvent.GetInvocationList())
				{
					if (delegate130.Target == instance)
					{
						this.OnGetTitleDataRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetTitleDataRequest>)delegate130;
					}
				}
			}
			if (this.OnGetTitleDataResultEvent != null)
			{
				foreach (Delegate delegate131 in this.OnGetTitleDataResultEvent.GetInvocationList())
				{
					if (delegate131.Target == instance)
					{
						this.OnGetTitleDataResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetTitleDataResult>)delegate131;
					}
				}
			}
			if (this.OnGetTitleNewsRequestEvent != null)
			{
				foreach (Delegate delegate132 in this.OnGetTitleNewsRequestEvent.GetInvocationList())
				{
					if (delegate132.Target == instance)
					{
						this.OnGetTitleNewsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetTitleNewsRequest>)delegate132;
					}
				}
			}
			if (this.OnGetTitleNewsResultEvent != null)
			{
				foreach (Delegate delegate133 in this.OnGetTitleNewsResultEvent.GetInvocationList())
				{
					if (delegate133.Target == instance)
					{
						this.OnGetTitleNewsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetTitleNewsResult>)delegate133;
					}
				}
			}
			if (this.OnGetTitlePublicKeyRequestEvent != null)
			{
				foreach (Delegate delegate134 in this.OnGetTitlePublicKeyRequestEvent.GetInvocationList())
				{
					if (delegate134.Target == instance)
					{
						this.OnGetTitlePublicKeyRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetTitlePublicKeyRequest>)delegate134;
					}
				}
			}
			if (this.OnGetTitlePublicKeyResultEvent != null)
			{
				foreach (Delegate delegate135 in this.OnGetTitlePublicKeyResultEvent.GetInvocationList())
				{
					if (delegate135.Target == instance)
					{
						this.OnGetTitlePublicKeyResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetTitlePublicKeyResult>)delegate135;
					}
				}
			}
			if (this.OnGetTradeStatusRequestEvent != null)
			{
				foreach (Delegate delegate136 in this.OnGetTradeStatusRequestEvent.GetInvocationList())
				{
					if (delegate136.Target == instance)
					{
						this.OnGetTradeStatusRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetTradeStatusRequest>)delegate136;
					}
				}
			}
			if (this.OnGetTradeStatusResultEvent != null)
			{
				foreach (Delegate delegate137 in this.OnGetTradeStatusResultEvent.GetInvocationList())
				{
					if (delegate137.Target == instance)
					{
						this.OnGetTradeStatusResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetTradeStatusResponse>)delegate137;
					}
				}
			}
			if (this.OnGetUserDataRequestEvent != null)
			{
				foreach (Delegate delegate138 in this.OnGetUserDataRequestEvent.GetInvocationList())
				{
					if (delegate138.Target == instance)
					{
						this.OnGetUserDataRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetUserDataRequest>)delegate138;
					}
				}
			}
			if (this.OnGetUserDataResultEvent != null)
			{
				foreach (Delegate delegate139 in this.OnGetUserDataResultEvent.GetInvocationList())
				{
					if (delegate139.Target == instance)
					{
						this.OnGetUserDataResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetUserDataResult>)delegate139;
					}
				}
			}
			if (this.OnGetUserInventoryRequestEvent != null)
			{
				foreach (Delegate delegate140 in this.OnGetUserInventoryRequestEvent.GetInvocationList())
				{
					if (delegate140.Target == instance)
					{
						this.OnGetUserInventoryRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetUserInventoryRequest>)delegate140;
					}
				}
			}
			if (this.OnGetUserInventoryResultEvent != null)
			{
				foreach (Delegate delegate141 in this.OnGetUserInventoryResultEvent.GetInvocationList())
				{
					if (delegate141.Target == instance)
					{
						this.OnGetUserInventoryResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetUserInventoryResult>)delegate141;
					}
				}
			}
			if (this.OnGetUserPublisherDataRequestEvent != null)
			{
				foreach (Delegate delegate142 in this.OnGetUserPublisherDataRequestEvent.GetInvocationList())
				{
					if (delegate142.Target == instance)
					{
						this.OnGetUserPublisherDataRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetUserDataRequest>)delegate142;
					}
				}
			}
			if (this.OnGetUserPublisherDataResultEvent != null)
			{
				foreach (Delegate delegate143 in this.OnGetUserPublisherDataResultEvent.GetInvocationList())
				{
					if (delegate143.Target == instance)
					{
						this.OnGetUserPublisherDataResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetUserDataResult>)delegate143;
					}
				}
			}
			if (this.OnGetUserPublisherReadOnlyDataRequestEvent != null)
			{
				foreach (Delegate delegate144 in this.OnGetUserPublisherReadOnlyDataRequestEvent.GetInvocationList())
				{
					if (delegate144.Target == instance)
					{
						this.OnGetUserPublisherReadOnlyDataRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetUserDataRequest>)delegate144;
					}
				}
			}
			if (this.OnGetUserPublisherReadOnlyDataResultEvent != null)
			{
				foreach (Delegate delegate145 in this.OnGetUserPublisherReadOnlyDataResultEvent.GetInvocationList())
				{
					if (delegate145.Target == instance)
					{
						this.OnGetUserPublisherReadOnlyDataResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetUserDataResult>)delegate145;
					}
				}
			}
			if (this.OnGetUserReadOnlyDataRequestEvent != null)
			{
				foreach (Delegate delegate146 in this.OnGetUserReadOnlyDataRequestEvent.GetInvocationList())
				{
					if (delegate146.Target == instance)
					{
						this.OnGetUserReadOnlyDataRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetUserDataRequest>)delegate146;
					}
				}
			}
			if (this.OnGetUserReadOnlyDataResultEvent != null)
			{
				foreach (Delegate delegate147 in this.OnGetUserReadOnlyDataResultEvent.GetInvocationList())
				{
					if (delegate147.Target == instance)
					{
						this.OnGetUserReadOnlyDataResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetUserDataResult>)delegate147;
					}
				}
			}
			if (this.OnGrantCharacterToUserRequestEvent != null)
			{
				foreach (Delegate delegate148 in this.OnGrantCharacterToUserRequestEvent.GetInvocationList())
				{
					if (delegate148.Target == instance)
					{
						this.OnGrantCharacterToUserRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GrantCharacterToUserRequest>)delegate148;
					}
				}
			}
			if (this.OnGrantCharacterToUserResultEvent != null)
			{
				foreach (Delegate delegate149 in this.OnGrantCharacterToUserResultEvent.GetInvocationList())
				{
					if (delegate149.Target == instance)
					{
						this.OnGrantCharacterToUserResultEvent -= (PlayFabEvents.PlayFabResultEvent<GrantCharacterToUserResult>)delegate149;
					}
				}
			}
			if (this.OnLinkAndroidDeviceIDRequestEvent != null)
			{
				foreach (Delegate delegate150 in this.OnLinkAndroidDeviceIDRequestEvent.GetInvocationList())
				{
					if (delegate150.Target == instance)
					{
						this.OnLinkAndroidDeviceIDRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkAndroidDeviceIDRequest>)delegate150;
					}
				}
			}
			if (this.OnLinkAndroidDeviceIDResultEvent != null)
			{
				foreach (Delegate delegate151 in this.OnLinkAndroidDeviceIDResultEvent.GetInvocationList())
				{
					if (delegate151.Target == instance)
					{
						this.OnLinkAndroidDeviceIDResultEvent -= (PlayFabEvents.PlayFabResultEvent<LinkAndroidDeviceIDResult>)delegate151;
					}
				}
			}
			if (this.OnLinkAppleRequestEvent != null)
			{
				foreach (Delegate delegate152 in this.OnLinkAppleRequestEvent.GetInvocationList())
				{
					if (delegate152.Target == instance)
					{
						this.OnLinkAppleRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkAppleRequest>)delegate152;
					}
				}
			}
			if (this.OnLinkAppleResultEvent != null)
			{
				foreach (Delegate delegate153 in this.OnLinkAppleResultEvent.GetInvocationList())
				{
					if (delegate153.Target == instance)
					{
						this.OnLinkAppleResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResult>)delegate153;
					}
				}
			}
			if (this.OnLinkCustomIDRequestEvent != null)
			{
				foreach (Delegate delegate154 in this.OnLinkCustomIDRequestEvent.GetInvocationList())
				{
					if (delegate154.Target == instance)
					{
						this.OnLinkCustomIDRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkCustomIDRequest>)delegate154;
					}
				}
			}
			if (this.OnLinkCustomIDResultEvent != null)
			{
				foreach (Delegate delegate155 in this.OnLinkCustomIDResultEvent.GetInvocationList())
				{
					if (delegate155.Target == instance)
					{
						this.OnLinkCustomIDResultEvent -= (PlayFabEvents.PlayFabResultEvent<LinkCustomIDResult>)delegate155;
					}
				}
			}
			if (this.OnLinkFacebookAccountRequestEvent != null)
			{
				foreach (Delegate delegate156 in this.OnLinkFacebookAccountRequestEvent.GetInvocationList())
				{
					if (delegate156.Target == instance)
					{
						this.OnLinkFacebookAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkFacebookAccountRequest>)delegate156;
					}
				}
			}
			if (this.OnLinkFacebookAccountResultEvent != null)
			{
				foreach (Delegate delegate157 in this.OnLinkFacebookAccountResultEvent.GetInvocationList())
				{
					if (delegate157.Target == instance)
					{
						this.OnLinkFacebookAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<LinkFacebookAccountResult>)delegate157;
					}
				}
			}
			if (this.OnLinkFacebookInstantGamesIdRequestEvent != null)
			{
				foreach (Delegate delegate158 in this.OnLinkFacebookInstantGamesIdRequestEvent.GetInvocationList())
				{
					if (delegate158.Target == instance)
					{
						this.OnLinkFacebookInstantGamesIdRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkFacebookInstantGamesIdRequest>)delegate158;
					}
				}
			}
			if (this.OnLinkFacebookInstantGamesIdResultEvent != null)
			{
				foreach (Delegate delegate159 in this.OnLinkFacebookInstantGamesIdResultEvent.GetInvocationList())
				{
					if (delegate159.Target == instance)
					{
						this.OnLinkFacebookInstantGamesIdResultEvent -= (PlayFabEvents.PlayFabResultEvent<LinkFacebookInstantGamesIdResult>)delegate159;
					}
				}
			}
			if (this.OnLinkGameCenterAccountRequestEvent != null)
			{
				foreach (Delegate delegate160 in this.OnLinkGameCenterAccountRequestEvent.GetInvocationList())
				{
					if (delegate160.Target == instance)
					{
						this.OnLinkGameCenterAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkGameCenterAccountRequest>)delegate160;
					}
				}
			}
			if (this.OnLinkGameCenterAccountResultEvent != null)
			{
				foreach (Delegate delegate161 in this.OnLinkGameCenterAccountResultEvent.GetInvocationList())
				{
					if (delegate161.Target == instance)
					{
						this.OnLinkGameCenterAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<LinkGameCenterAccountResult>)delegate161;
					}
				}
			}
			if (this.OnLinkGoogleAccountRequestEvent != null)
			{
				foreach (Delegate delegate162 in this.OnLinkGoogleAccountRequestEvent.GetInvocationList())
				{
					if (delegate162.Target == instance)
					{
						this.OnLinkGoogleAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkGoogleAccountRequest>)delegate162;
					}
				}
			}
			if (this.OnLinkGoogleAccountResultEvent != null)
			{
				foreach (Delegate delegate163 in this.OnLinkGoogleAccountResultEvent.GetInvocationList())
				{
					if (delegate163.Target == instance)
					{
						this.OnLinkGoogleAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<LinkGoogleAccountResult>)delegate163;
					}
				}
			}
			if (this.OnLinkGooglePlayGamesServicesAccountRequestEvent != null)
			{
				foreach (Delegate delegate164 in this.OnLinkGooglePlayGamesServicesAccountRequestEvent.GetInvocationList())
				{
					if (delegate164.Target == instance)
					{
						this.OnLinkGooglePlayGamesServicesAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkGooglePlayGamesServicesAccountRequest>)delegate164;
					}
				}
			}
			if (this.OnLinkGooglePlayGamesServicesAccountResultEvent != null)
			{
				foreach (Delegate delegate165 in this.OnLinkGooglePlayGamesServicesAccountResultEvent.GetInvocationList())
				{
					if (delegate165.Target == instance)
					{
						this.OnLinkGooglePlayGamesServicesAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<LinkGooglePlayGamesServicesAccountResult>)delegate165;
					}
				}
			}
			if (this.OnLinkIOSDeviceIDRequestEvent != null)
			{
				foreach (Delegate delegate166 in this.OnLinkIOSDeviceIDRequestEvent.GetInvocationList())
				{
					if (delegate166.Target == instance)
					{
						this.OnLinkIOSDeviceIDRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkIOSDeviceIDRequest>)delegate166;
					}
				}
			}
			if (this.OnLinkIOSDeviceIDResultEvent != null)
			{
				foreach (Delegate delegate167 in this.OnLinkIOSDeviceIDResultEvent.GetInvocationList())
				{
					if (delegate167.Target == instance)
					{
						this.OnLinkIOSDeviceIDResultEvent -= (PlayFabEvents.PlayFabResultEvent<LinkIOSDeviceIDResult>)delegate167;
					}
				}
			}
			if (this.OnLinkKongregateRequestEvent != null)
			{
				foreach (Delegate delegate168 in this.OnLinkKongregateRequestEvent.GetInvocationList())
				{
					if (delegate168.Target == instance)
					{
						this.OnLinkKongregateRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkKongregateAccountRequest>)delegate168;
					}
				}
			}
			if (this.OnLinkKongregateResultEvent != null)
			{
				foreach (Delegate delegate169 in this.OnLinkKongregateResultEvent.GetInvocationList())
				{
					if (delegate169.Target == instance)
					{
						this.OnLinkKongregateResultEvent -= (PlayFabEvents.PlayFabResultEvent<LinkKongregateAccountResult>)delegate169;
					}
				}
			}
			if (this.OnLinkNintendoServiceAccountRequestEvent != null)
			{
				foreach (Delegate delegate170 in this.OnLinkNintendoServiceAccountRequestEvent.GetInvocationList())
				{
					if (delegate170.Target == instance)
					{
						this.OnLinkNintendoServiceAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkNintendoServiceAccountRequest>)delegate170;
					}
				}
			}
			if (this.OnLinkNintendoServiceAccountResultEvent != null)
			{
				foreach (Delegate delegate171 in this.OnLinkNintendoServiceAccountResultEvent.GetInvocationList())
				{
					if (delegate171.Target == instance)
					{
						this.OnLinkNintendoServiceAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResult>)delegate171;
					}
				}
			}
			if (this.OnLinkNintendoSwitchDeviceIdRequestEvent != null)
			{
				foreach (Delegate delegate172 in this.OnLinkNintendoSwitchDeviceIdRequestEvent.GetInvocationList())
				{
					if (delegate172.Target == instance)
					{
						this.OnLinkNintendoSwitchDeviceIdRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkNintendoSwitchDeviceIdRequest>)delegate172;
					}
				}
			}
			if (this.OnLinkNintendoSwitchDeviceIdResultEvent != null)
			{
				foreach (Delegate delegate173 in this.OnLinkNintendoSwitchDeviceIdResultEvent.GetInvocationList())
				{
					if (delegate173.Target == instance)
					{
						this.OnLinkNintendoSwitchDeviceIdResultEvent -= (PlayFabEvents.PlayFabResultEvent<LinkNintendoSwitchDeviceIdResult>)delegate173;
					}
				}
			}
			if (this.OnLinkOpenIdConnectRequestEvent != null)
			{
				foreach (Delegate delegate174 in this.OnLinkOpenIdConnectRequestEvent.GetInvocationList())
				{
					if (delegate174.Target == instance)
					{
						this.OnLinkOpenIdConnectRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkOpenIdConnectRequest>)delegate174;
					}
				}
			}
			if (this.OnLinkOpenIdConnectResultEvent != null)
			{
				foreach (Delegate delegate175 in this.OnLinkOpenIdConnectResultEvent.GetInvocationList())
				{
					if (delegate175.Target == instance)
					{
						this.OnLinkOpenIdConnectResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResult>)delegate175;
					}
				}
			}
			if (this.OnLinkPSNAccountRequestEvent != null)
			{
				foreach (Delegate delegate176 in this.OnLinkPSNAccountRequestEvent.GetInvocationList())
				{
					if (delegate176.Target == instance)
					{
						this.OnLinkPSNAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkPSNAccountRequest>)delegate176;
					}
				}
			}
			if (this.OnLinkPSNAccountResultEvent != null)
			{
				foreach (Delegate delegate177 in this.OnLinkPSNAccountResultEvent.GetInvocationList())
				{
					if (delegate177.Target == instance)
					{
						this.OnLinkPSNAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<LinkPSNAccountResult>)delegate177;
					}
				}
			}
			if (this.OnLinkSteamAccountRequestEvent != null)
			{
				foreach (Delegate delegate178 in this.OnLinkSteamAccountRequestEvent.GetInvocationList())
				{
					if (delegate178.Target == instance)
					{
						this.OnLinkSteamAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkSteamAccountRequest>)delegate178;
					}
				}
			}
			if (this.OnLinkSteamAccountResultEvent != null)
			{
				foreach (Delegate delegate179 in this.OnLinkSteamAccountResultEvent.GetInvocationList())
				{
					if (delegate179.Target == instance)
					{
						this.OnLinkSteamAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<LinkSteamAccountResult>)delegate179;
					}
				}
			}
			if (this.OnLinkTwitchRequestEvent != null)
			{
				foreach (Delegate delegate180 in this.OnLinkTwitchRequestEvent.GetInvocationList())
				{
					if (delegate180.Target == instance)
					{
						this.OnLinkTwitchRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkTwitchAccountRequest>)delegate180;
					}
				}
			}
			if (this.OnLinkTwitchResultEvent != null)
			{
				foreach (Delegate delegate181 in this.OnLinkTwitchResultEvent.GetInvocationList())
				{
					if (delegate181.Target == instance)
					{
						this.OnLinkTwitchResultEvent -= (PlayFabEvents.PlayFabResultEvent<LinkTwitchAccountResult>)delegate181;
					}
				}
			}
			if (this.OnLinkXboxAccountRequestEvent != null)
			{
				foreach (Delegate delegate182 in this.OnLinkXboxAccountRequestEvent.GetInvocationList())
				{
					if (delegate182.Target == instance)
					{
						this.OnLinkXboxAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LinkXboxAccountRequest>)delegate182;
					}
				}
			}
			if (this.OnLinkXboxAccountResultEvent != null)
			{
				foreach (Delegate delegate183 in this.OnLinkXboxAccountResultEvent.GetInvocationList())
				{
					if (delegate183.Target == instance)
					{
						this.OnLinkXboxAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<LinkXboxAccountResult>)delegate183;
					}
				}
			}
			if (this.OnLoginWithAndroidDeviceIDRequestEvent != null)
			{
				foreach (Delegate delegate184 in this.OnLoginWithAndroidDeviceIDRequestEvent.GetInvocationList())
				{
					if (delegate184.Target == instance)
					{
						this.OnLoginWithAndroidDeviceIDRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithAndroidDeviceIDRequest>)delegate184;
					}
				}
			}
			if (this.OnLoginWithAppleRequestEvent != null)
			{
				foreach (Delegate delegate185 in this.OnLoginWithAppleRequestEvent.GetInvocationList())
				{
					if (delegate185.Target == instance)
					{
						this.OnLoginWithAppleRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithAppleRequest>)delegate185;
					}
				}
			}
			if (this.OnLoginWithCustomIDRequestEvent != null)
			{
				foreach (Delegate delegate186 in this.OnLoginWithCustomIDRequestEvent.GetInvocationList())
				{
					if (delegate186.Target == instance)
					{
						this.OnLoginWithCustomIDRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithCustomIDRequest>)delegate186;
					}
				}
			}
			if (this.OnLoginWithEmailAddressRequestEvent != null)
			{
				foreach (Delegate delegate187 in this.OnLoginWithEmailAddressRequestEvent.GetInvocationList())
				{
					if (delegate187.Target == instance)
					{
						this.OnLoginWithEmailAddressRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithEmailAddressRequest>)delegate187;
					}
				}
			}
			if (this.OnLoginWithFacebookRequestEvent != null)
			{
				foreach (Delegate delegate188 in this.OnLoginWithFacebookRequestEvent.GetInvocationList())
				{
					if (delegate188.Target == instance)
					{
						this.OnLoginWithFacebookRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithFacebookRequest>)delegate188;
					}
				}
			}
			if (this.OnLoginWithFacebookInstantGamesIdRequestEvent != null)
			{
				foreach (Delegate delegate189 in this.OnLoginWithFacebookInstantGamesIdRequestEvent.GetInvocationList())
				{
					if (delegate189.Target == instance)
					{
						this.OnLoginWithFacebookInstantGamesIdRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithFacebookInstantGamesIdRequest>)delegate189;
					}
				}
			}
			if (this.OnLoginWithGameCenterRequestEvent != null)
			{
				foreach (Delegate delegate190 in this.OnLoginWithGameCenterRequestEvent.GetInvocationList())
				{
					if (delegate190.Target == instance)
					{
						this.OnLoginWithGameCenterRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithGameCenterRequest>)delegate190;
					}
				}
			}
			if (this.OnLoginWithGoogleAccountRequestEvent != null)
			{
				foreach (Delegate delegate191 in this.OnLoginWithGoogleAccountRequestEvent.GetInvocationList())
				{
					if (delegate191.Target == instance)
					{
						this.OnLoginWithGoogleAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithGoogleAccountRequest>)delegate191;
					}
				}
			}
			if (this.OnLoginWithGooglePlayGamesServicesRequestEvent != null)
			{
				foreach (Delegate delegate192 in this.OnLoginWithGooglePlayGamesServicesRequestEvent.GetInvocationList())
				{
					if (delegate192.Target == instance)
					{
						this.OnLoginWithGooglePlayGamesServicesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithGooglePlayGamesServicesRequest>)delegate192;
					}
				}
			}
			if (this.OnLoginWithIOSDeviceIDRequestEvent != null)
			{
				foreach (Delegate delegate193 in this.OnLoginWithIOSDeviceIDRequestEvent.GetInvocationList())
				{
					if (delegate193.Target == instance)
					{
						this.OnLoginWithIOSDeviceIDRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithIOSDeviceIDRequest>)delegate193;
					}
				}
			}
			if (this.OnLoginWithKongregateRequestEvent != null)
			{
				foreach (Delegate delegate194 in this.OnLoginWithKongregateRequestEvent.GetInvocationList())
				{
					if (delegate194.Target == instance)
					{
						this.OnLoginWithKongregateRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithKongregateRequest>)delegate194;
					}
				}
			}
			if (this.OnLoginWithNintendoServiceAccountRequestEvent != null)
			{
				foreach (Delegate delegate195 in this.OnLoginWithNintendoServiceAccountRequestEvent.GetInvocationList())
				{
					if (delegate195.Target == instance)
					{
						this.OnLoginWithNintendoServiceAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithNintendoServiceAccountRequest>)delegate195;
					}
				}
			}
			if (this.OnLoginWithNintendoSwitchDeviceIdRequestEvent != null)
			{
				foreach (Delegate delegate196 in this.OnLoginWithNintendoSwitchDeviceIdRequestEvent.GetInvocationList())
				{
					if (delegate196.Target == instance)
					{
						this.OnLoginWithNintendoSwitchDeviceIdRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithNintendoSwitchDeviceIdRequest>)delegate196;
					}
				}
			}
			if (this.OnLoginWithOpenIdConnectRequestEvent != null)
			{
				foreach (Delegate delegate197 in this.OnLoginWithOpenIdConnectRequestEvent.GetInvocationList())
				{
					if (delegate197.Target == instance)
					{
						this.OnLoginWithOpenIdConnectRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithOpenIdConnectRequest>)delegate197;
					}
				}
			}
			if (this.OnLoginWithPlayFabRequestEvent != null)
			{
				foreach (Delegate delegate198 in this.OnLoginWithPlayFabRequestEvent.GetInvocationList())
				{
					if (delegate198.Target == instance)
					{
						this.OnLoginWithPlayFabRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithPlayFabRequest>)delegate198;
					}
				}
			}
			if (this.OnLoginWithPSNRequestEvent != null)
			{
				foreach (Delegate delegate199 in this.OnLoginWithPSNRequestEvent.GetInvocationList())
				{
					if (delegate199.Target == instance)
					{
						this.OnLoginWithPSNRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithPSNRequest>)delegate199;
					}
				}
			}
			if (this.OnLoginWithSteamRequestEvent != null)
			{
				foreach (Delegate delegate200 in this.OnLoginWithSteamRequestEvent.GetInvocationList())
				{
					if (delegate200.Target == instance)
					{
						this.OnLoginWithSteamRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithSteamRequest>)delegate200;
					}
				}
			}
			if (this.OnLoginWithTwitchRequestEvent != null)
			{
				foreach (Delegate delegate201 in this.OnLoginWithTwitchRequestEvent.GetInvocationList())
				{
					if (delegate201.Target == instance)
					{
						this.OnLoginWithTwitchRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithTwitchRequest>)delegate201;
					}
				}
			}
			if (this.OnLoginWithXboxRequestEvent != null)
			{
				foreach (Delegate delegate202 in this.OnLoginWithXboxRequestEvent.GetInvocationList())
				{
					if (delegate202.Target == instance)
					{
						this.OnLoginWithXboxRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LoginWithXboxRequest>)delegate202;
					}
				}
			}
			if (this.OnMatchmakeRequestEvent != null)
			{
				foreach (Delegate delegate203 in this.OnMatchmakeRequestEvent.GetInvocationList())
				{
					if (delegate203.Target == instance)
					{
						this.OnMatchmakeRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<MatchmakeRequest>)delegate203;
					}
				}
			}
			if (this.OnMatchmakeResultEvent != null)
			{
				foreach (Delegate delegate204 in this.OnMatchmakeResultEvent.GetInvocationList())
				{
					if (delegate204.Target == instance)
					{
						this.OnMatchmakeResultEvent -= (PlayFabEvents.PlayFabResultEvent<MatchmakeResult>)delegate204;
					}
				}
			}
			if (this.OnOpenTradeRequestEvent != null)
			{
				foreach (Delegate delegate205 in this.OnOpenTradeRequestEvent.GetInvocationList())
				{
					if (delegate205.Target == instance)
					{
						this.OnOpenTradeRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<OpenTradeRequest>)delegate205;
					}
				}
			}
			if (this.OnOpenTradeResultEvent != null)
			{
				foreach (Delegate delegate206 in this.OnOpenTradeResultEvent.GetInvocationList())
				{
					if (delegate206.Target == instance)
					{
						this.OnOpenTradeResultEvent -= (PlayFabEvents.PlayFabResultEvent<OpenTradeResponse>)delegate206;
					}
				}
			}
			if (this.OnPayForPurchaseRequestEvent != null)
			{
				foreach (Delegate delegate207 in this.OnPayForPurchaseRequestEvent.GetInvocationList())
				{
					if (delegate207.Target == instance)
					{
						this.OnPayForPurchaseRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<PayForPurchaseRequest>)delegate207;
					}
				}
			}
			if (this.OnPayForPurchaseResultEvent != null)
			{
				foreach (Delegate delegate208 in this.OnPayForPurchaseResultEvent.GetInvocationList())
				{
					if (delegate208.Target == instance)
					{
						this.OnPayForPurchaseResultEvent -= (PlayFabEvents.PlayFabResultEvent<PayForPurchaseResult>)delegate208;
					}
				}
			}
			if (this.OnPurchaseItemRequestEvent != null)
			{
				foreach (Delegate delegate209 in this.OnPurchaseItemRequestEvent.GetInvocationList())
				{
					if (delegate209.Target == instance)
					{
						this.OnPurchaseItemRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<PurchaseItemRequest>)delegate209;
					}
				}
			}
			if (this.OnPurchaseItemResultEvent != null)
			{
				foreach (Delegate delegate210 in this.OnPurchaseItemResultEvent.GetInvocationList())
				{
					if (delegate210.Target == instance)
					{
						this.OnPurchaseItemResultEvent -= (PlayFabEvents.PlayFabResultEvent<PurchaseItemResult>)delegate210;
					}
				}
			}
			if (this.OnRedeemCouponRequestEvent != null)
			{
				foreach (Delegate delegate211 in this.OnRedeemCouponRequestEvent.GetInvocationList())
				{
					if (delegate211.Target == instance)
					{
						this.OnRedeemCouponRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RedeemCouponRequest>)delegate211;
					}
				}
			}
			if (this.OnRedeemCouponResultEvent != null)
			{
				foreach (Delegate delegate212 in this.OnRedeemCouponResultEvent.GetInvocationList())
				{
					if (delegate212.Target == instance)
					{
						this.OnRedeemCouponResultEvent -= (PlayFabEvents.PlayFabResultEvent<RedeemCouponResult>)delegate212;
					}
				}
			}
			if (this.OnRefreshPSNAuthTokenRequestEvent != null)
			{
				foreach (Delegate delegate213 in this.OnRefreshPSNAuthTokenRequestEvent.GetInvocationList())
				{
					if (delegate213.Target == instance)
					{
						this.OnRefreshPSNAuthTokenRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RefreshPSNAuthTokenRequest>)delegate213;
					}
				}
			}
			if (this.OnRefreshPSNAuthTokenResultEvent != null)
			{
				foreach (Delegate delegate214 in this.OnRefreshPSNAuthTokenResultEvent.GetInvocationList())
				{
					if (delegate214.Target == instance)
					{
						this.OnRefreshPSNAuthTokenResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResponse>)delegate214;
					}
				}
			}
			if (this.OnRegisterForIOSPushNotificationRequestEvent != null)
			{
				foreach (Delegate delegate215 in this.OnRegisterForIOSPushNotificationRequestEvent.GetInvocationList())
				{
					if (delegate215.Target == instance)
					{
						this.OnRegisterForIOSPushNotificationRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RegisterForIOSPushNotificationRequest>)delegate215;
					}
				}
			}
			if (this.OnRegisterForIOSPushNotificationResultEvent != null)
			{
				foreach (Delegate delegate216 in this.OnRegisterForIOSPushNotificationResultEvent.GetInvocationList())
				{
					if (delegate216.Target == instance)
					{
						this.OnRegisterForIOSPushNotificationResultEvent -= (PlayFabEvents.PlayFabResultEvent<RegisterForIOSPushNotificationResult>)delegate216;
					}
				}
			}
			if (this.OnRegisterPlayFabUserRequestEvent != null)
			{
				foreach (Delegate delegate217 in this.OnRegisterPlayFabUserRequestEvent.GetInvocationList())
				{
					if (delegate217.Target == instance)
					{
						this.OnRegisterPlayFabUserRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RegisterPlayFabUserRequest>)delegate217;
					}
				}
			}
			if (this.OnRegisterPlayFabUserResultEvent != null)
			{
				foreach (Delegate delegate218 in this.OnRegisterPlayFabUserResultEvent.GetInvocationList())
				{
					if (delegate218.Target == instance)
					{
						this.OnRegisterPlayFabUserResultEvent -= (PlayFabEvents.PlayFabResultEvent<RegisterPlayFabUserResult>)delegate218;
					}
				}
			}
			if (this.OnRemoveContactEmailRequestEvent != null)
			{
				foreach (Delegate delegate219 in this.OnRemoveContactEmailRequestEvent.GetInvocationList())
				{
					if (delegate219.Target == instance)
					{
						this.OnRemoveContactEmailRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RemoveContactEmailRequest>)delegate219;
					}
				}
			}
			if (this.OnRemoveContactEmailResultEvent != null)
			{
				foreach (Delegate delegate220 in this.OnRemoveContactEmailResultEvent.GetInvocationList())
				{
					if (delegate220.Target == instance)
					{
						this.OnRemoveContactEmailResultEvent -= (PlayFabEvents.PlayFabResultEvent<RemoveContactEmailResult>)delegate220;
					}
				}
			}
			if (this.OnRemoveFriendRequestEvent != null)
			{
				foreach (Delegate delegate221 in this.OnRemoveFriendRequestEvent.GetInvocationList())
				{
					if (delegate221.Target == instance)
					{
						this.OnRemoveFriendRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RemoveFriendRequest>)delegate221;
					}
				}
			}
			if (this.OnRemoveFriendResultEvent != null)
			{
				foreach (Delegate delegate222 in this.OnRemoveFriendResultEvent.GetInvocationList())
				{
					if (delegate222.Target == instance)
					{
						this.OnRemoveFriendResultEvent -= (PlayFabEvents.PlayFabResultEvent<RemoveFriendResult>)delegate222;
					}
				}
			}
			if (this.OnRemoveGenericIDRequestEvent != null)
			{
				foreach (Delegate delegate223 in this.OnRemoveGenericIDRequestEvent.GetInvocationList())
				{
					if (delegate223.Target == instance)
					{
						this.OnRemoveGenericIDRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RemoveGenericIDRequest>)delegate223;
					}
				}
			}
			if (this.OnRemoveGenericIDResultEvent != null)
			{
				foreach (Delegate delegate224 in this.OnRemoveGenericIDResultEvent.GetInvocationList())
				{
					if (delegate224.Target == instance)
					{
						this.OnRemoveGenericIDResultEvent -= (PlayFabEvents.PlayFabResultEvent<RemoveGenericIDResult>)delegate224;
					}
				}
			}
			if (this.OnRemoveSharedGroupMembersRequestEvent != null)
			{
				foreach (Delegate delegate225 in this.OnRemoveSharedGroupMembersRequestEvent.GetInvocationList())
				{
					if (delegate225.Target == instance)
					{
						this.OnRemoveSharedGroupMembersRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RemoveSharedGroupMembersRequest>)delegate225;
					}
				}
			}
			if (this.OnRemoveSharedGroupMembersResultEvent != null)
			{
				foreach (Delegate delegate226 in this.OnRemoveSharedGroupMembersResultEvent.GetInvocationList())
				{
					if (delegate226.Target == instance)
					{
						this.OnRemoveSharedGroupMembersResultEvent -= (PlayFabEvents.PlayFabResultEvent<RemoveSharedGroupMembersResult>)delegate226;
					}
				}
			}
			if (this.OnReportAdActivityRequestEvent != null)
			{
				foreach (Delegate delegate227 in this.OnReportAdActivityRequestEvent.GetInvocationList())
				{
					if (delegate227.Target == instance)
					{
						this.OnReportAdActivityRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ReportAdActivityRequest>)delegate227;
					}
				}
			}
			if (this.OnReportAdActivityResultEvent != null)
			{
				foreach (Delegate delegate228 in this.OnReportAdActivityResultEvent.GetInvocationList())
				{
					if (delegate228.Target == instance)
					{
						this.OnReportAdActivityResultEvent -= (PlayFabEvents.PlayFabResultEvent<ReportAdActivityResult>)delegate228;
					}
				}
			}
			if (this.OnReportDeviceInfoRequestEvent != null)
			{
				foreach (Delegate delegate229 in this.OnReportDeviceInfoRequestEvent.GetInvocationList())
				{
					if (delegate229.Target == instance)
					{
						this.OnReportDeviceInfoRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeviceInfoRequest>)delegate229;
					}
				}
			}
			if (this.OnReportDeviceInfoResultEvent != null)
			{
				foreach (Delegate delegate230 in this.OnReportDeviceInfoResultEvent.GetInvocationList())
				{
					if (delegate230.Target == instance)
					{
						this.OnReportDeviceInfoResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResponse>)delegate230;
					}
				}
			}
			if (this.OnReportPlayerRequestEvent != null)
			{
				foreach (Delegate delegate231 in this.OnReportPlayerRequestEvent.GetInvocationList())
				{
					if (delegate231.Target == instance)
					{
						this.OnReportPlayerRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ReportPlayerClientRequest>)delegate231;
					}
				}
			}
			if (this.OnReportPlayerResultEvent != null)
			{
				foreach (Delegate delegate232 in this.OnReportPlayerResultEvent.GetInvocationList())
				{
					if (delegate232.Target == instance)
					{
						this.OnReportPlayerResultEvent -= (PlayFabEvents.PlayFabResultEvent<ReportPlayerClientResult>)delegate232;
					}
				}
			}
			if (this.OnRestoreIOSPurchasesRequestEvent != null)
			{
				foreach (Delegate delegate233 in this.OnRestoreIOSPurchasesRequestEvent.GetInvocationList())
				{
					if (delegate233.Target == instance)
					{
						this.OnRestoreIOSPurchasesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RestoreIOSPurchasesRequest>)delegate233;
					}
				}
			}
			if (this.OnRestoreIOSPurchasesResultEvent != null)
			{
				foreach (Delegate delegate234 in this.OnRestoreIOSPurchasesResultEvent.GetInvocationList())
				{
					if (delegate234.Target == instance)
					{
						this.OnRestoreIOSPurchasesResultEvent -= (PlayFabEvents.PlayFabResultEvent<RestoreIOSPurchasesResult>)delegate234;
					}
				}
			}
			if (this.OnRewardAdActivityRequestEvent != null)
			{
				foreach (Delegate delegate235 in this.OnRewardAdActivityRequestEvent.GetInvocationList())
				{
					if (delegate235.Target == instance)
					{
						this.OnRewardAdActivityRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RewardAdActivityRequest>)delegate235;
					}
				}
			}
			if (this.OnRewardAdActivityResultEvent != null)
			{
				foreach (Delegate delegate236 in this.OnRewardAdActivityResultEvent.GetInvocationList())
				{
					if (delegate236.Target == instance)
					{
						this.OnRewardAdActivityResultEvent -= (PlayFabEvents.PlayFabResultEvent<RewardAdActivityResult>)delegate236;
					}
				}
			}
			if (this.OnSendAccountRecoveryEmailRequestEvent != null)
			{
				foreach (Delegate delegate237 in this.OnSendAccountRecoveryEmailRequestEvent.GetInvocationList())
				{
					if (delegate237.Target == instance)
					{
						this.OnSendAccountRecoveryEmailRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SendAccountRecoveryEmailRequest>)delegate237;
					}
				}
			}
			if (this.OnSendAccountRecoveryEmailResultEvent != null)
			{
				foreach (Delegate delegate238 in this.OnSendAccountRecoveryEmailResultEvent.GetInvocationList())
				{
					if (delegate238.Target == instance)
					{
						this.OnSendAccountRecoveryEmailResultEvent -= (PlayFabEvents.PlayFabResultEvent<SendAccountRecoveryEmailResult>)delegate238;
					}
				}
			}
			if (this.OnSetFriendTagsRequestEvent != null)
			{
				foreach (Delegate delegate239 in this.OnSetFriendTagsRequestEvent.GetInvocationList())
				{
					if (delegate239.Target == instance)
					{
						this.OnSetFriendTagsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SetFriendTagsRequest>)delegate239;
					}
				}
			}
			if (this.OnSetFriendTagsResultEvent != null)
			{
				foreach (Delegate delegate240 in this.OnSetFriendTagsResultEvent.GetInvocationList())
				{
					if (delegate240.Target == instance)
					{
						this.OnSetFriendTagsResultEvent -= (PlayFabEvents.PlayFabResultEvent<SetFriendTagsResult>)delegate240;
					}
				}
			}
			if (this.OnSetPlayerSecretRequestEvent != null)
			{
				foreach (Delegate delegate241 in this.OnSetPlayerSecretRequestEvent.GetInvocationList())
				{
					if (delegate241.Target == instance)
					{
						this.OnSetPlayerSecretRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SetPlayerSecretRequest>)delegate241;
					}
				}
			}
			if (this.OnSetPlayerSecretResultEvent != null)
			{
				foreach (Delegate delegate242 in this.OnSetPlayerSecretResultEvent.GetInvocationList())
				{
					if (delegate242.Target == instance)
					{
						this.OnSetPlayerSecretResultEvent -= (PlayFabEvents.PlayFabResultEvent<SetPlayerSecretResult>)delegate242;
					}
				}
			}
			if (this.OnStartPurchaseRequestEvent != null)
			{
				foreach (Delegate delegate243 in this.OnStartPurchaseRequestEvent.GetInvocationList())
				{
					if (delegate243.Target == instance)
					{
						this.OnStartPurchaseRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<StartPurchaseRequest>)delegate243;
					}
				}
			}
			if (this.OnStartPurchaseResultEvent != null)
			{
				foreach (Delegate delegate244 in this.OnStartPurchaseResultEvent.GetInvocationList())
				{
					if (delegate244.Target == instance)
					{
						this.OnStartPurchaseResultEvent -= (PlayFabEvents.PlayFabResultEvent<StartPurchaseResult>)delegate244;
					}
				}
			}
			if (this.OnSubtractUserVirtualCurrencyRequestEvent != null)
			{
				foreach (Delegate delegate245 in this.OnSubtractUserVirtualCurrencyRequestEvent.GetInvocationList())
				{
					if (delegate245.Target == instance)
					{
						this.OnSubtractUserVirtualCurrencyRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SubtractUserVirtualCurrencyRequest>)delegate245;
					}
				}
			}
			if (this.OnSubtractUserVirtualCurrencyResultEvent != null)
			{
				foreach (Delegate delegate246 in this.OnSubtractUserVirtualCurrencyResultEvent.GetInvocationList())
				{
					if (delegate246.Target == instance)
					{
						this.OnSubtractUserVirtualCurrencyResultEvent -= (PlayFabEvents.PlayFabResultEvent<ModifyUserVirtualCurrencyResult>)delegate246;
					}
				}
			}
			if (this.OnUnlinkAndroidDeviceIDRequestEvent != null)
			{
				foreach (Delegate delegate247 in this.OnUnlinkAndroidDeviceIDRequestEvent.GetInvocationList())
				{
					if (delegate247.Target == instance)
					{
						this.OnUnlinkAndroidDeviceIDRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkAndroidDeviceIDRequest>)delegate247;
					}
				}
			}
			if (this.OnUnlinkAndroidDeviceIDResultEvent != null)
			{
				foreach (Delegate delegate248 in this.OnUnlinkAndroidDeviceIDResultEvent.GetInvocationList())
				{
					if (delegate248.Target == instance)
					{
						this.OnUnlinkAndroidDeviceIDResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlinkAndroidDeviceIDResult>)delegate248;
					}
				}
			}
			if (this.OnUnlinkAppleRequestEvent != null)
			{
				foreach (Delegate delegate249 in this.OnUnlinkAppleRequestEvent.GetInvocationList())
				{
					if (delegate249.Target == instance)
					{
						this.OnUnlinkAppleRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkAppleRequest>)delegate249;
					}
				}
			}
			if (this.OnUnlinkAppleResultEvent != null)
			{
				foreach (Delegate delegate250 in this.OnUnlinkAppleResultEvent.GetInvocationList())
				{
					if (delegate250.Target == instance)
					{
						this.OnUnlinkAppleResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResponse>)delegate250;
					}
				}
			}
			if (this.OnUnlinkCustomIDRequestEvent != null)
			{
				foreach (Delegate delegate251 in this.OnUnlinkCustomIDRequestEvent.GetInvocationList())
				{
					if (delegate251.Target == instance)
					{
						this.OnUnlinkCustomIDRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkCustomIDRequest>)delegate251;
					}
				}
			}
			if (this.OnUnlinkCustomIDResultEvent != null)
			{
				foreach (Delegate delegate252 in this.OnUnlinkCustomIDResultEvent.GetInvocationList())
				{
					if (delegate252.Target == instance)
					{
						this.OnUnlinkCustomIDResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlinkCustomIDResult>)delegate252;
					}
				}
			}
			if (this.OnUnlinkFacebookAccountRequestEvent != null)
			{
				foreach (Delegate delegate253 in this.OnUnlinkFacebookAccountRequestEvent.GetInvocationList())
				{
					if (delegate253.Target == instance)
					{
						this.OnUnlinkFacebookAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkFacebookAccountRequest>)delegate253;
					}
				}
			}
			if (this.OnUnlinkFacebookAccountResultEvent != null)
			{
				foreach (Delegate delegate254 in this.OnUnlinkFacebookAccountResultEvent.GetInvocationList())
				{
					if (delegate254.Target == instance)
					{
						this.OnUnlinkFacebookAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlinkFacebookAccountResult>)delegate254;
					}
				}
			}
			if (this.OnUnlinkFacebookInstantGamesIdRequestEvent != null)
			{
				foreach (Delegate delegate255 in this.OnUnlinkFacebookInstantGamesIdRequestEvent.GetInvocationList())
				{
					if (delegate255.Target == instance)
					{
						this.OnUnlinkFacebookInstantGamesIdRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkFacebookInstantGamesIdRequest>)delegate255;
					}
				}
			}
			if (this.OnUnlinkFacebookInstantGamesIdResultEvent != null)
			{
				foreach (Delegate delegate256 in this.OnUnlinkFacebookInstantGamesIdResultEvent.GetInvocationList())
				{
					if (delegate256.Target == instance)
					{
						this.OnUnlinkFacebookInstantGamesIdResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlinkFacebookInstantGamesIdResult>)delegate256;
					}
				}
			}
			if (this.OnUnlinkGameCenterAccountRequestEvent != null)
			{
				foreach (Delegate delegate257 in this.OnUnlinkGameCenterAccountRequestEvent.GetInvocationList())
				{
					if (delegate257.Target == instance)
					{
						this.OnUnlinkGameCenterAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkGameCenterAccountRequest>)delegate257;
					}
				}
			}
			if (this.OnUnlinkGameCenterAccountResultEvent != null)
			{
				foreach (Delegate delegate258 in this.OnUnlinkGameCenterAccountResultEvent.GetInvocationList())
				{
					if (delegate258.Target == instance)
					{
						this.OnUnlinkGameCenterAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlinkGameCenterAccountResult>)delegate258;
					}
				}
			}
			if (this.OnUnlinkGoogleAccountRequestEvent != null)
			{
				foreach (Delegate delegate259 in this.OnUnlinkGoogleAccountRequestEvent.GetInvocationList())
				{
					if (delegate259.Target == instance)
					{
						this.OnUnlinkGoogleAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkGoogleAccountRequest>)delegate259;
					}
				}
			}
			if (this.OnUnlinkGoogleAccountResultEvent != null)
			{
				foreach (Delegate delegate260 in this.OnUnlinkGoogleAccountResultEvent.GetInvocationList())
				{
					if (delegate260.Target == instance)
					{
						this.OnUnlinkGoogleAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlinkGoogleAccountResult>)delegate260;
					}
				}
			}
			if (this.OnUnlinkGooglePlayGamesServicesAccountRequestEvent != null)
			{
				foreach (Delegate delegate261 in this.OnUnlinkGooglePlayGamesServicesAccountRequestEvent.GetInvocationList())
				{
					if (delegate261.Target == instance)
					{
						this.OnUnlinkGooglePlayGamesServicesAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkGooglePlayGamesServicesAccountRequest>)delegate261;
					}
				}
			}
			if (this.OnUnlinkGooglePlayGamesServicesAccountResultEvent != null)
			{
				foreach (Delegate delegate262 in this.OnUnlinkGooglePlayGamesServicesAccountResultEvent.GetInvocationList())
				{
					if (delegate262.Target == instance)
					{
						this.OnUnlinkGooglePlayGamesServicesAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlinkGooglePlayGamesServicesAccountResult>)delegate262;
					}
				}
			}
			if (this.OnUnlinkIOSDeviceIDRequestEvent != null)
			{
				foreach (Delegate delegate263 in this.OnUnlinkIOSDeviceIDRequestEvent.GetInvocationList())
				{
					if (delegate263.Target == instance)
					{
						this.OnUnlinkIOSDeviceIDRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkIOSDeviceIDRequest>)delegate263;
					}
				}
			}
			if (this.OnUnlinkIOSDeviceIDResultEvent != null)
			{
				foreach (Delegate delegate264 in this.OnUnlinkIOSDeviceIDResultEvent.GetInvocationList())
				{
					if (delegate264.Target == instance)
					{
						this.OnUnlinkIOSDeviceIDResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlinkIOSDeviceIDResult>)delegate264;
					}
				}
			}
			if (this.OnUnlinkKongregateRequestEvent != null)
			{
				foreach (Delegate delegate265 in this.OnUnlinkKongregateRequestEvent.GetInvocationList())
				{
					if (delegate265.Target == instance)
					{
						this.OnUnlinkKongregateRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkKongregateAccountRequest>)delegate265;
					}
				}
			}
			if (this.OnUnlinkKongregateResultEvent != null)
			{
				foreach (Delegate delegate266 in this.OnUnlinkKongregateResultEvent.GetInvocationList())
				{
					if (delegate266.Target == instance)
					{
						this.OnUnlinkKongregateResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlinkKongregateAccountResult>)delegate266;
					}
				}
			}
			if (this.OnUnlinkNintendoServiceAccountRequestEvent != null)
			{
				foreach (Delegate delegate267 in this.OnUnlinkNintendoServiceAccountRequestEvent.GetInvocationList())
				{
					if (delegate267.Target == instance)
					{
						this.OnUnlinkNintendoServiceAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkNintendoServiceAccountRequest>)delegate267;
					}
				}
			}
			if (this.OnUnlinkNintendoServiceAccountResultEvent != null)
			{
				foreach (Delegate delegate268 in this.OnUnlinkNintendoServiceAccountResultEvent.GetInvocationList())
				{
					if (delegate268.Target == instance)
					{
						this.OnUnlinkNintendoServiceAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResponse>)delegate268;
					}
				}
			}
			if (this.OnUnlinkNintendoSwitchDeviceIdRequestEvent != null)
			{
				foreach (Delegate delegate269 in this.OnUnlinkNintendoSwitchDeviceIdRequestEvent.GetInvocationList())
				{
					if (delegate269.Target == instance)
					{
						this.OnUnlinkNintendoSwitchDeviceIdRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkNintendoSwitchDeviceIdRequest>)delegate269;
					}
				}
			}
			if (this.OnUnlinkNintendoSwitchDeviceIdResultEvent != null)
			{
				foreach (Delegate delegate270 in this.OnUnlinkNintendoSwitchDeviceIdResultEvent.GetInvocationList())
				{
					if (delegate270.Target == instance)
					{
						this.OnUnlinkNintendoSwitchDeviceIdResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlinkNintendoSwitchDeviceIdResult>)delegate270;
					}
				}
			}
			if (this.OnUnlinkOpenIdConnectRequestEvent != null)
			{
				foreach (Delegate delegate271 in this.OnUnlinkOpenIdConnectRequestEvent.GetInvocationList())
				{
					if (delegate271.Target == instance)
					{
						this.OnUnlinkOpenIdConnectRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkOpenIdConnectRequest>)delegate271;
					}
				}
			}
			if (this.OnUnlinkOpenIdConnectResultEvent != null)
			{
				foreach (Delegate delegate272 in this.OnUnlinkOpenIdConnectResultEvent.GetInvocationList())
				{
					if (delegate272.Target == instance)
					{
						this.OnUnlinkOpenIdConnectResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResponse>)delegate272;
					}
				}
			}
			if (this.OnUnlinkPSNAccountRequestEvent != null)
			{
				foreach (Delegate delegate273 in this.OnUnlinkPSNAccountRequestEvent.GetInvocationList())
				{
					if (delegate273.Target == instance)
					{
						this.OnUnlinkPSNAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkPSNAccountRequest>)delegate273;
					}
				}
			}
			if (this.OnUnlinkPSNAccountResultEvent != null)
			{
				foreach (Delegate delegate274 in this.OnUnlinkPSNAccountResultEvent.GetInvocationList())
				{
					if (delegate274.Target == instance)
					{
						this.OnUnlinkPSNAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlinkPSNAccountResult>)delegate274;
					}
				}
			}
			if (this.OnUnlinkSteamAccountRequestEvent != null)
			{
				foreach (Delegate delegate275 in this.OnUnlinkSteamAccountRequestEvent.GetInvocationList())
				{
					if (delegate275.Target == instance)
					{
						this.OnUnlinkSteamAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkSteamAccountRequest>)delegate275;
					}
				}
			}
			if (this.OnUnlinkSteamAccountResultEvent != null)
			{
				foreach (Delegate delegate276 in this.OnUnlinkSteamAccountResultEvent.GetInvocationList())
				{
					if (delegate276.Target == instance)
					{
						this.OnUnlinkSteamAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlinkSteamAccountResult>)delegate276;
					}
				}
			}
			if (this.OnUnlinkTwitchRequestEvent != null)
			{
				foreach (Delegate delegate277 in this.OnUnlinkTwitchRequestEvent.GetInvocationList())
				{
					if (delegate277.Target == instance)
					{
						this.OnUnlinkTwitchRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkTwitchAccountRequest>)delegate277;
					}
				}
			}
			if (this.OnUnlinkTwitchResultEvent != null)
			{
				foreach (Delegate delegate278 in this.OnUnlinkTwitchResultEvent.GetInvocationList())
				{
					if (delegate278.Target == instance)
					{
						this.OnUnlinkTwitchResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlinkTwitchAccountResult>)delegate278;
					}
				}
			}
			if (this.OnUnlinkXboxAccountRequestEvent != null)
			{
				foreach (Delegate delegate279 in this.OnUnlinkXboxAccountRequestEvent.GetInvocationList())
				{
					if (delegate279.Target == instance)
					{
						this.OnUnlinkXboxAccountRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlinkXboxAccountRequest>)delegate279;
					}
				}
			}
			if (this.OnUnlinkXboxAccountResultEvent != null)
			{
				foreach (Delegate delegate280 in this.OnUnlinkXboxAccountResultEvent.GetInvocationList())
				{
					if (delegate280.Target == instance)
					{
						this.OnUnlinkXboxAccountResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlinkXboxAccountResult>)delegate280;
					}
				}
			}
			if (this.OnUnlockContainerInstanceRequestEvent != null)
			{
				foreach (Delegate delegate281 in this.OnUnlockContainerInstanceRequestEvent.GetInvocationList())
				{
					if (delegate281.Target == instance)
					{
						this.OnUnlockContainerInstanceRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlockContainerInstanceRequest>)delegate281;
					}
				}
			}
			if (this.OnUnlockContainerInstanceResultEvent != null)
			{
				foreach (Delegate delegate282 in this.OnUnlockContainerInstanceResultEvent.GetInvocationList())
				{
					if (delegate282.Target == instance)
					{
						this.OnUnlockContainerInstanceResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlockContainerItemResult>)delegate282;
					}
				}
			}
			if (this.OnUnlockContainerItemRequestEvent != null)
			{
				foreach (Delegate delegate283 in this.OnUnlockContainerItemRequestEvent.GetInvocationList())
				{
					if (delegate283.Target == instance)
					{
						this.OnUnlockContainerItemRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnlockContainerItemRequest>)delegate283;
					}
				}
			}
			if (this.OnUnlockContainerItemResultEvent != null)
			{
				foreach (Delegate delegate284 in this.OnUnlockContainerItemResultEvent.GetInvocationList())
				{
					if (delegate284.Target == instance)
					{
						this.OnUnlockContainerItemResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnlockContainerItemResult>)delegate284;
					}
				}
			}
			if (this.OnUpdateAvatarUrlRequestEvent != null)
			{
				foreach (Delegate delegate285 in this.OnUpdateAvatarUrlRequestEvent.GetInvocationList())
				{
					if (delegate285.Target == instance)
					{
						this.OnUpdateAvatarUrlRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateAvatarUrlRequest>)delegate285;
					}
				}
			}
			if (this.OnUpdateAvatarUrlResultEvent != null)
			{
				foreach (Delegate delegate286 in this.OnUpdateAvatarUrlResultEvent.GetInvocationList())
				{
					if (delegate286.Target == instance)
					{
						this.OnUpdateAvatarUrlResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ClientModels.EmptyResponse>)delegate286;
					}
				}
			}
			if (this.OnUpdateCharacterDataRequestEvent != null)
			{
				foreach (Delegate delegate287 in this.OnUpdateCharacterDataRequestEvent.GetInvocationList())
				{
					if (delegate287.Target == instance)
					{
						this.OnUpdateCharacterDataRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateCharacterDataRequest>)delegate287;
					}
				}
			}
			if (this.OnUpdateCharacterDataResultEvent != null)
			{
				foreach (Delegate delegate288 in this.OnUpdateCharacterDataResultEvent.GetInvocationList())
				{
					if (delegate288.Target == instance)
					{
						this.OnUpdateCharacterDataResultEvent -= (PlayFabEvents.PlayFabResultEvent<UpdateCharacterDataResult>)delegate288;
					}
				}
			}
			if (this.OnUpdateCharacterStatisticsRequestEvent != null)
			{
				foreach (Delegate delegate289 in this.OnUpdateCharacterStatisticsRequestEvent.GetInvocationList())
				{
					if (delegate289.Target == instance)
					{
						this.OnUpdateCharacterStatisticsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateCharacterStatisticsRequest>)delegate289;
					}
				}
			}
			if (this.OnUpdateCharacterStatisticsResultEvent != null)
			{
				foreach (Delegate delegate290 in this.OnUpdateCharacterStatisticsResultEvent.GetInvocationList())
				{
					if (delegate290.Target == instance)
					{
						this.OnUpdateCharacterStatisticsResultEvent -= (PlayFabEvents.PlayFabResultEvent<UpdateCharacterStatisticsResult>)delegate290;
					}
				}
			}
			if (this.OnUpdatePlayerStatisticsRequestEvent != null)
			{
				foreach (Delegate delegate291 in this.OnUpdatePlayerStatisticsRequestEvent.GetInvocationList())
				{
					if (delegate291.Target == instance)
					{
						this.OnUpdatePlayerStatisticsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdatePlayerStatisticsRequest>)delegate291;
					}
				}
			}
			if (this.OnUpdatePlayerStatisticsResultEvent != null)
			{
				foreach (Delegate delegate292 in this.OnUpdatePlayerStatisticsResultEvent.GetInvocationList())
				{
					if (delegate292.Target == instance)
					{
						this.OnUpdatePlayerStatisticsResultEvent -= (PlayFabEvents.PlayFabResultEvent<UpdatePlayerStatisticsResult>)delegate292;
					}
				}
			}
			if (this.OnUpdateSharedGroupDataRequestEvent != null)
			{
				foreach (Delegate delegate293 in this.OnUpdateSharedGroupDataRequestEvent.GetInvocationList())
				{
					if (delegate293.Target == instance)
					{
						this.OnUpdateSharedGroupDataRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateSharedGroupDataRequest>)delegate293;
					}
				}
			}
			if (this.OnUpdateSharedGroupDataResultEvent != null)
			{
				foreach (Delegate delegate294 in this.OnUpdateSharedGroupDataResultEvent.GetInvocationList())
				{
					if (delegate294.Target == instance)
					{
						this.OnUpdateSharedGroupDataResultEvent -= (PlayFabEvents.PlayFabResultEvent<UpdateSharedGroupDataResult>)delegate294;
					}
				}
			}
			if (this.OnUpdateUserDataRequestEvent != null)
			{
				foreach (Delegate delegate295 in this.OnUpdateUserDataRequestEvent.GetInvocationList())
				{
					if (delegate295.Target == instance)
					{
						this.OnUpdateUserDataRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateUserDataRequest>)delegate295;
					}
				}
			}
			if (this.OnUpdateUserDataResultEvent != null)
			{
				foreach (Delegate delegate296 in this.OnUpdateUserDataResultEvent.GetInvocationList())
				{
					if (delegate296.Target == instance)
					{
						this.OnUpdateUserDataResultEvent -= (PlayFabEvents.PlayFabResultEvent<UpdateUserDataResult>)delegate296;
					}
				}
			}
			if (this.OnUpdateUserPublisherDataRequestEvent != null)
			{
				foreach (Delegate delegate297 in this.OnUpdateUserPublisherDataRequestEvent.GetInvocationList())
				{
					if (delegate297.Target == instance)
					{
						this.OnUpdateUserPublisherDataRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateUserDataRequest>)delegate297;
					}
				}
			}
			if (this.OnUpdateUserPublisherDataResultEvent != null)
			{
				foreach (Delegate delegate298 in this.OnUpdateUserPublisherDataResultEvent.GetInvocationList())
				{
					if (delegate298.Target == instance)
					{
						this.OnUpdateUserPublisherDataResultEvent -= (PlayFabEvents.PlayFabResultEvent<UpdateUserDataResult>)delegate298;
					}
				}
			}
			if (this.OnUpdateUserTitleDisplayNameRequestEvent != null)
			{
				foreach (Delegate delegate299 in this.OnUpdateUserTitleDisplayNameRequestEvent.GetInvocationList())
				{
					if (delegate299.Target == instance)
					{
						this.OnUpdateUserTitleDisplayNameRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateUserTitleDisplayNameRequest>)delegate299;
					}
				}
			}
			if (this.OnUpdateUserTitleDisplayNameResultEvent != null)
			{
				foreach (Delegate delegate300 in this.OnUpdateUserTitleDisplayNameResultEvent.GetInvocationList())
				{
					if (delegate300.Target == instance)
					{
						this.OnUpdateUserTitleDisplayNameResultEvent -= (PlayFabEvents.PlayFabResultEvent<UpdateUserTitleDisplayNameResult>)delegate300;
					}
				}
			}
			if (this.OnValidateAmazonIAPReceiptRequestEvent != null)
			{
				foreach (Delegate delegate301 in this.OnValidateAmazonIAPReceiptRequestEvent.GetInvocationList())
				{
					if (delegate301.Target == instance)
					{
						this.OnValidateAmazonIAPReceiptRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ValidateAmazonReceiptRequest>)delegate301;
					}
				}
			}
			if (this.OnValidateAmazonIAPReceiptResultEvent != null)
			{
				foreach (Delegate delegate302 in this.OnValidateAmazonIAPReceiptResultEvent.GetInvocationList())
				{
					if (delegate302.Target == instance)
					{
						this.OnValidateAmazonIAPReceiptResultEvent -= (PlayFabEvents.PlayFabResultEvent<ValidateAmazonReceiptResult>)delegate302;
					}
				}
			}
			if (this.OnValidateGooglePlayPurchaseRequestEvent != null)
			{
				foreach (Delegate delegate303 in this.OnValidateGooglePlayPurchaseRequestEvent.GetInvocationList())
				{
					if (delegate303.Target == instance)
					{
						this.OnValidateGooglePlayPurchaseRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ValidateGooglePlayPurchaseRequest>)delegate303;
					}
				}
			}
			if (this.OnValidateGooglePlayPurchaseResultEvent != null)
			{
				foreach (Delegate delegate304 in this.OnValidateGooglePlayPurchaseResultEvent.GetInvocationList())
				{
					if (delegate304.Target == instance)
					{
						this.OnValidateGooglePlayPurchaseResultEvent -= (PlayFabEvents.PlayFabResultEvent<ValidateGooglePlayPurchaseResult>)delegate304;
					}
				}
			}
			if (this.OnValidateIOSReceiptRequestEvent != null)
			{
				foreach (Delegate delegate305 in this.OnValidateIOSReceiptRequestEvent.GetInvocationList())
				{
					if (delegate305.Target == instance)
					{
						this.OnValidateIOSReceiptRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ValidateIOSReceiptRequest>)delegate305;
					}
				}
			}
			if (this.OnValidateIOSReceiptResultEvent != null)
			{
				foreach (Delegate delegate306 in this.OnValidateIOSReceiptResultEvent.GetInvocationList())
				{
					if (delegate306.Target == instance)
					{
						this.OnValidateIOSReceiptResultEvent -= (PlayFabEvents.PlayFabResultEvent<ValidateIOSReceiptResult>)delegate306;
					}
				}
			}
			if (this.OnValidateWindowsStoreReceiptRequestEvent != null)
			{
				foreach (Delegate delegate307 in this.OnValidateWindowsStoreReceiptRequestEvent.GetInvocationList())
				{
					if (delegate307.Target == instance)
					{
						this.OnValidateWindowsStoreReceiptRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ValidateWindowsReceiptRequest>)delegate307;
					}
				}
			}
			if (this.OnValidateWindowsStoreReceiptResultEvent != null)
			{
				foreach (Delegate delegate308 in this.OnValidateWindowsStoreReceiptResultEvent.GetInvocationList())
				{
					if (delegate308.Target == instance)
					{
						this.OnValidateWindowsStoreReceiptResultEvent -= (PlayFabEvents.PlayFabResultEvent<ValidateWindowsReceiptResult>)delegate308;
					}
				}
			}
			if (this.OnWriteCharacterEventRequestEvent != null)
			{
				foreach (Delegate delegate309 in this.OnWriteCharacterEventRequestEvent.GetInvocationList())
				{
					if (delegate309.Target == instance)
					{
						this.OnWriteCharacterEventRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<WriteClientCharacterEventRequest>)delegate309;
					}
				}
			}
			if (this.OnWriteCharacterEventResultEvent != null)
			{
				foreach (Delegate delegate310 in this.OnWriteCharacterEventResultEvent.GetInvocationList())
				{
					if (delegate310.Target == instance)
					{
						this.OnWriteCharacterEventResultEvent -= (PlayFabEvents.PlayFabResultEvent<WriteEventResponse>)delegate310;
					}
				}
			}
			if (this.OnWritePlayerEventRequestEvent != null)
			{
				foreach (Delegate delegate311 in this.OnWritePlayerEventRequestEvent.GetInvocationList())
				{
					if (delegate311.Target == instance)
					{
						this.OnWritePlayerEventRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<WriteClientPlayerEventRequest>)delegate311;
					}
				}
			}
			if (this.OnWritePlayerEventResultEvent != null)
			{
				foreach (Delegate delegate312 in this.OnWritePlayerEventResultEvent.GetInvocationList())
				{
					if (delegate312.Target == instance)
					{
						this.OnWritePlayerEventResultEvent -= (PlayFabEvents.PlayFabResultEvent<WriteEventResponse>)delegate312;
					}
				}
			}
			if (this.OnWriteTitleEventRequestEvent != null)
			{
				foreach (Delegate delegate313 in this.OnWriteTitleEventRequestEvent.GetInvocationList())
				{
					if (delegate313.Target == instance)
					{
						this.OnWriteTitleEventRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<WriteTitleEventRequest>)delegate313;
					}
				}
			}
			if (this.OnWriteTitleEventResultEvent != null)
			{
				foreach (Delegate delegate314 in this.OnWriteTitleEventResultEvent.GetInvocationList())
				{
					if (delegate314.Target == instance)
					{
						this.OnWriteTitleEventResultEvent -= (PlayFabEvents.PlayFabResultEvent<WriteEventResponse>)delegate314;
					}
				}
			}
			if (this.OnAuthenticationAuthenticateGameServerWithCustomIdRequestEvent != null)
			{
				foreach (Delegate delegate315 in this.OnAuthenticationAuthenticateGameServerWithCustomIdRequestEvent.GetInvocationList())
				{
					if (delegate315.Target == instance)
					{
						this.OnAuthenticationAuthenticateGameServerWithCustomIdRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AuthenticateCustomIdRequest>)delegate315;
					}
				}
			}
			if (this.OnAuthenticationAuthenticateGameServerWithCustomIdResultEvent != null)
			{
				foreach (Delegate delegate316 in this.OnAuthenticationAuthenticateGameServerWithCustomIdResultEvent.GetInvocationList())
				{
					if (delegate316.Target == instance)
					{
						this.OnAuthenticationAuthenticateGameServerWithCustomIdResultEvent -= (PlayFabEvents.PlayFabResultEvent<AuthenticateCustomIdResult>)delegate316;
					}
				}
			}
			if (this.OnAuthenticationDeleteRequestEvent != null)
			{
				foreach (Delegate delegate317 in this.OnAuthenticationDeleteRequestEvent.GetInvocationList())
				{
					if (delegate317.Target == instance)
					{
						this.OnAuthenticationDeleteRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteRequest>)delegate317;
					}
				}
			}
			if (this.OnAuthenticationDeleteResultEvent != null)
			{
				foreach (Delegate delegate318 in this.OnAuthenticationDeleteResultEvent.GetInvocationList())
				{
					if (delegate318.Target == instance)
					{
						this.OnAuthenticationDeleteResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.AuthenticationModels.EmptyResponse>)delegate318;
					}
				}
			}
			if (this.OnAuthenticationGetEntityTokenRequestEvent != null)
			{
				foreach (Delegate delegate319 in this.OnAuthenticationGetEntityTokenRequestEvent.GetInvocationList())
				{
					if (delegate319.Target == instance)
					{
						this.OnAuthenticationGetEntityTokenRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetEntityTokenRequest>)delegate319;
					}
				}
			}
			if (this.OnAuthenticationGetEntityTokenResultEvent != null)
			{
				foreach (Delegate delegate320 in this.OnAuthenticationGetEntityTokenResultEvent.GetInvocationList())
				{
					if (delegate320.Target == instance)
					{
						this.OnAuthenticationGetEntityTokenResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetEntityTokenResponse>)delegate320;
					}
				}
			}
			if (this.OnAuthenticationValidateEntityTokenRequestEvent != null)
			{
				foreach (Delegate delegate321 in this.OnAuthenticationValidateEntityTokenRequestEvent.GetInvocationList())
				{
					if (delegate321.Target == instance)
					{
						this.OnAuthenticationValidateEntityTokenRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ValidateEntityTokenRequest>)delegate321;
					}
				}
			}
			if (this.OnAuthenticationValidateEntityTokenResultEvent != null)
			{
				foreach (Delegate delegate322 in this.OnAuthenticationValidateEntityTokenResultEvent.GetInvocationList())
				{
					if (delegate322.Target == instance)
					{
						this.OnAuthenticationValidateEntityTokenResultEvent -= (PlayFabEvents.PlayFabResultEvent<ValidateEntityTokenResponse>)delegate322;
					}
				}
			}
			if (this.OnCloudScriptExecuteEntityCloudScriptRequestEvent != null)
			{
				foreach (Delegate delegate323 in this.OnCloudScriptExecuteEntityCloudScriptRequestEvent.GetInvocationList())
				{
					if (delegate323.Target == instance)
					{
						this.OnCloudScriptExecuteEntityCloudScriptRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ExecuteEntityCloudScriptRequest>)delegate323;
					}
				}
			}
			if (this.OnCloudScriptExecuteEntityCloudScriptResultEvent != null)
			{
				foreach (Delegate delegate324 in this.OnCloudScriptExecuteEntityCloudScriptResultEvent.GetInvocationList())
				{
					if (delegate324.Target == instance)
					{
						this.OnCloudScriptExecuteEntityCloudScriptResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.ExecuteCloudScriptResult>)delegate324;
					}
				}
			}
			if (this.OnCloudScriptExecuteFunctionRequestEvent != null)
			{
				foreach (Delegate delegate325 in this.OnCloudScriptExecuteFunctionRequestEvent.GetInvocationList())
				{
					if (delegate325.Target == instance)
					{
						this.OnCloudScriptExecuteFunctionRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ExecuteFunctionRequest>)delegate325;
					}
				}
			}
			if (this.OnCloudScriptExecuteFunctionResultEvent != null)
			{
				foreach (Delegate delegate326 in this.OnCloudScriptExecuteFunctionResultEvent.GetInvocationList())
				{
					if (delegate326.Target == instance)
					{
						this.OnCloudScriptExecuteFunctionResultEvent -= (PlayFabEvents.PlayFabResultEvent<ExecuteFunctionResult>)delegate326;
					}
				}
			}
			if (this.OnCloudScriptGetFunctionRequestEvent != null)
			{
				foreach (Delegate delegate327 in this.OnCloudScriptGetFunctionRequestEvent.GetInvocationList())
				{
					if (delegate327.Target == instance)
					{
						this.OnCloudScriptGetFunctionRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetFunctionRequest>)delegate327;
					}
				}
			}
			if (this.OnCloudScriptGetFunctionResultEvent != null)
			{
				foreach (Delegate delegate328 in this.OnCloudScriptGetFunctionResultEvent.GetInvocationList())
				{
					if (delegate328.Target == instance)
					{
						this.OnCloudScriptGetFunctionResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetFunctionResult>)delegate328;
					}
				}
			}
			if (this.OnCloudScriptListFunctionsRequestEvent != null)
			{
				foreach (Delegate delegate329 in this.OnCloudScriptListFunctionsRequestEvent.GetInvocationList())
				{
					if (delegate329.Target == instance)
					{
						this.OnCloudScriptListFunctionsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListFunctionsRequest>)delegate329;
					}
				}
			}
			if (this.OnCloudScriptListFunctionsResultEvent != null)
			{
				foreach (Delegate delegate330 in this.OnCloudScriptListFunctionsResultEvent.GetInvocationList())
				{
					if (delegate330.Target == instance)
					{
						this.OnCloudScriptListFunctionsResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListFunctionsResult>)delegate330;
					}
				}
			}
			if (this.OnCloudScriptListHttpFunctionsRequestEvent != null)
			{
				foreach (Delegate delegate331 in this.OnCloudScriptListHttpFunctionsRequestEvent.GetInvocationList())
				{
					if (delegate331.Target == instance)
					{
						this.OnCloudScriptListHttpFunctionsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListFunctionsRequest>)delegate331;
					}
				}
			}
			if (this.OnCloudScriptListHttpFunctionsResultEvent != null)
			{
				foreach (Delegate delegate332 in this.OnCloudScriptListHttpFunctionsResultEvent.GetInvocationList())
				{
					if (delegate332.Target == instance)
					{
						this.OnCloudScriptListHttpFunctionsResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListHttpFunctionsResult>)delegate332;
					}
				}
			}
			if (this.OnCloudScriptListQueuedFunctionsRequestEvent != null)
			{
				foreach (Delegate delegate333 in this.OnCloudScriptListQueuedFunctionsRequestEvent.GetInvocationList())
				{
					if (delegate333.Target == instance)
					{
						this.OnCloudScriptListQueuedFunctionsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListFunctionsRequest>)delegate333;
					}
				}
			}
			if (this.OnCloudScriptListQueuedFunctionsResultEvent != null)
			{
				foreach (Delegate delegate334 in this.OnCloudScriptListQueuedFunctionsResultEvent.GetInvocationList())
				{
					if (delegate334.Target == instance)
					{
						this.OnCloudScriptListQueuedFunctionsResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListQueuedFunctionsResult>)delegate334;
					}
				}
			}
			if (this.OnCloudScriptPostFunctionResultForEntityTriggeredActionRequestEvent != null)
			{
				foreach (Delegate delegate335 in this.OnCloudScriptPostFunctionResultForEntityTriggeredActionRequestEvent.GetInvocationList())
				{
					if (delegate335.Target == instance)
					{
						this.OnCloudScriptPostFunctionResultForEntityTriggeredActionRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<PostFunctionResultForEntityTriggeredActionRequest>)delegate335;
					}
				}
			}
			if (this.OnCloudScriptPostFunctionResultForEntityTriggeredActionResultEvent != null)
			{
				foreach (Delegate delegate336 in this.OnCloudScriptPostFunctionResultForEntityTriggeredActionResultEvent.GetInvocationList())
				{
					if (delegate336.Target == instance)
					{
						this.OnCloudScriptPostFunctionResultForEntityTriggeredActionResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.EmptyResult>)delegate336;
					}
				}
			}
			if (this.OnCloudScriptPostFunctionResultForFunctionExecutionRequestEvent != null)
			{
				foreach (Delegate delegate337 in this.OnCloudScriptPostFunctionResultForFunctionExecutionRequestEvent.GetInvocationList())
				{
					if (delegate337.Target == instance)
					{
						this.OnCloudScriptPostFunctionResultForFunctionExecutionRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<PostFunctionResultForFunctionExecutionRequest>)delegate337;
					}
				}
			}
			if (this.OnCloudScriptPostFunctionResultForFunctionExecutionResultEvent != null)
			{
				foreach (Delegate delegate338 in this.OnCloudScriptPostFunctionResultForFunctionExecutionResultEvent.GetInvocationList())
				{
					if (delegate338.Target == instance)
					{
						this.OnCloudScriptPostFunctionResultForFunctionExecutionResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.EmptyResult>)delegate338;
					}
				}
			}
			if (this.OnCloudScriptPostFunctionResultForPlayerTriggeredActionRequestEvent != null)
			{
				foreach (Delegate delegate339 in this.OnCloudScriptPostFunctionResultForPlayerTriggeredActionRequestEvent.GetInvocationList())
				{
					if (delegate339.Target == instance)
					{
						this.OnCloudScriptPostFunctionResultForPlayerTriggeredActionRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<PostFunctionResultForPlayerTriggeredActionRequest>)delegate339;
					}
				}
			}
			if (this.OnCloudScriptPostFunctionResultForPlayerTriggeredActionResultEvent != null)
			{
				foreach (Delegate delegate340 in this.OnCloudScriptPostFunctionResultForPlayerTriggeredActionResultEvent.GetInvocationList())
				{
					if (delegate340.Target == instance)
					{
						this.OnCloudScriptPostFunctionResultForPlayerTriggeredActionResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.EmptyResult>)delegate340;
					}
				}
			}
			if (this.OnCloudScriptPostFunctionResultForScheduledTaskRequestEvent != null)
			{
				foreach (Delegate delegate341 in this.OnCloudScriptPostFunctionResultForScheduledTaskRequestEvent.GetInvocationList())
				{
					if (delegate341.Target == instance)
					{
						this.OnCloudScriptPostFunctionResultForScheduledTaskRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<PostFunctionResultForScheduledTaskRequest>)delegate341;
					}
				}
			}
			if (this.OnCloudScriptPostFunctionResultForScheduledTaskResultEvent != null)
			{
				foreach (Delegate delegate342 in this.OnCloudScriptPostFunctionResultForScheduledTaskResultEvent.GetInvocationList())
				{
					if (delegate342.Target == instance)
					{
						this.OnCloudScriptPostFunctionResultForScheduledTaskResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.EmptyResult>)delegate342;
					}
				}
			}
			if (this.OnCloudScriptRegisterHttpFunctionRequestEvent != null)
			{
				foreach (Delegate delegate343 in this.OnCloudScriptRegisterHttpFunctionRequestEvent.GetInvocationList())
				{
					if (delegate343.Target == instance)
					{
						this.OnCloudScriptRegisterHttpFunctionRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RegisterHttpFunctionRequest>)delegate343;
					}
				}
			}
			if (this.OnCloudScriptRegisterHttpFunctionResultEvent != null)
			{
				foreach (Delegate delegate344 in this.OnCloudScriptRegisterHttpFunctionResultEvent.GetInvocationList())
				{
					if (delegate344.Target == instance)
					{
						this.OnCloudScriptRegisterHttpFunctionResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.EmptyResult>)delegate344;
					}
				}
			}
			if (this.OnCloudScriptRegisterQueuedFunctionRequestEvent != null)
			{
				foreach (Delegate delegate345 in this.OnCloudScriptRegisterQueuedFunctionRequestEvent.GetInvocationList())
				{
					if (delegate345.Target == instance)
					{
						this.OnCloudScriptRegisterQueuedFunctionRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RegisterQueuedFunctionRequest>)delegate345;
					}
				}
			}
			if (this.OnCloudScriptRegisterQueuedFunctionResultEvent != null)
			{
				foreach (Delegate delegate346 in this.OnCloudScriptRegisterQueuedFunctionResultEvent.GetInvocationList())
				{
					if (delegate346.Target == instance)
					{
						this.OnCloudScriptRegisterQueuedFunctionResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.EmptyResult>)delegate346;
					}
				}
			}
			if (this.OnCloudScriptUnregisterFunctionRequestEvent != null)
			{
				foreach (Delegate delegate347 in this.OnCloudScriptUnregisterFunctionRequestEvent.GetInvocationList())
				{
					if (delegate347.Target == instance)
					{
						this.OnCloudScriptUnregisterFunctionRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnregisterFunctionRequest>)delegate347;
					}
				}
			}
			if (this.OnCloudScriptUnregisterFunctionResultEvent != null)
			{
				foreach (Delegate delegate348 in this.OnCloudScriptUnregisterFunctionResultEvent.GetInvocationList())
				{
					if (delegate348.Target == instance)
					{
						this.OnCloudScriptUnregisterFunctionResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.CloudScriptModels.EmptyResult>)delegate348;
					}
				}
			}
			if (this.OnDataAbortFileUploadsRequestEvent != null)
			{
				foreach (Delegate delegate349 in this.OnDataAbortFileUploadsRequestEvent.GetInvocationList())
				{
					if (delegate349.Target == instance)
					{
						this.OnDataAbortFileUploadsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AbortFileUploadsRequest>)delegate349;
					}
				}
			}
			if (this.OnDataAbortFileUploadsResultEvent != null)
			{
				foreach (Delegate delegate350 in this.OnDataAbortFileUploadsResultEvent.GetInvocationList())
				{
					if (delegate350.Target == instance)
					{
						this.OnDataAbortFileUploadsResultEvent -= (PlayFabEvents.PlayFabResultEvent<AbortFileUploadsResponse>)delegate350;
					}
				}
			}
			if (this.OnDataDeleteFilesRequestEvent != null)
			{
				foreach (Delegate delegate351 in this.OnDataDeleteFilesRequestEvent.GetInvocationList())
				{
					if (delegate351.Target == instance)
					{
						this.OnDataDeleteFilesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteFilesRequest>)delegate351;
					}
				}
			}
			if (this.OnDataDeleteFilesResultEvent != null)
			{
				foreach (Delegate delegate352 in this.OnDataDeleteFilesResultEvent.GetInvocationList())
				{
					if (delegate352.Target == instance)
					{
						this.OnDataDeleteFilesResultEvent -= (PlayFabEvents.PlayFabResultEvent<DeleteFilesResponse>)delegate352;
					}
				}
			}
			if (this.OnDataFinalizeFileUploadsRequestEvent != null)
			{
				foreach (Delegate delegate353 in this.OnDataFinalizeFileUploadsRequestEvent.GetInvocationList())
				{
					if (delegate353.Target == instance)
					{
						this.OnDataFinalizeFileUploadsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<FinalizeFileUploadsRequest>)delegate353;
					}
				}
			}
			if (this.OnDataFinalizeFileUploadsResultEvent != null)
			{
				foreach (Delegate delegate354 in this.OnDataFinalizeFileUploadsResultEvent.GetInvocationList())
				{
					if (delegate354.Target == instance)
					{
						this.OnDataFinalizeFileUploadsResultEvent -= (PlayFabEvents.PlayFabResultEvent<FinalizeFileUploadsResponse>)delegate354;
					}
				}
			}
			if (this.OnDataGetFilesRequestEvent != null)
			{
				foreach (Delegate delegate355 in this.OnDataGetFilesRequestEvent.GetInvocationList())
				{
					if (delegate355.Target == instance)
					{
						this.OnDataGetFilesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetFilesRequest>)delegate355;
					}
				}
			}
			if (this.OnDataGetFilesResultEvent != null)
			{
				foreach (Delegate delegate356 in this.OnDataGetFilesResultEvent.GetInvocationList())
				{
					if (delegate356.Target == instance)
					{
						this.OnDataGetFilesResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetFilesResponse>)delegate356;
					}
				}
			}
			if (this.OnDataGetObjectsRequestEvent != null)
			{
				foreach (Delegate delegate357 in this.OnDataGetObjectsRequestEvent.GetInvocationList())
				{
					if (delegate357.Target == instance)
					{
						this.OnDataGetObjectsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetObjectsRequest>)delegate357;
					}
				}
			}
			if (this.OnDataGetObjectsResultEvent != null)
			{
				foreach (Delegate delegate358 in this.OnDataGetObjectsResultEvent.GetInvocationList())
				{
					if (delegate358.Target == instance)
					{
						this.OnDataGetObjectsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetObjectsResponse>)delegate358;
					}
				}
			}
			if (this.OnDataInitiateFileUploadsRequestEvent != null)
			{
				foreach (Delegate delegate359 in this.OnDataInitiateFileUploadsRequestEvent.GetInvocationList())
				{
					if (delegate359.Target == instance)
					{
						this.OnDataInitiateFileUploadsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<InitiateFileUploadsRequest>)delegate359;
					}
				}
			}
			if (this.OnDataInitiateFileUploadsResultEvent != null)
			{
				foreach (Delegate delegate360 in this.OnDataInitiateFileUploadsResultEvent.GetInvocationList())
				{
					if (delegate360.Target == instance)
					{
						this.OnDataInitiateFileUploadsResultEvent -= (PlayFabEvents.PlayFabResultEvent<InitiateFileUploadsResponse>)delegate360;
					}
				}
			}
			if (this.OnDataSetObjectsRequestEvent != null)
			{
				foreach (Delegate delegate361 in this.OnDataSetObjectsRequestEvent.GetInvocationList())
				{
					if (delegate361.Target == instance)
					{
						this.OnDataSetObjectsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SetObjectsRequest>)delegate361;
					}
				}
			}
			if (this.OnDataSetObjectsResultEvent != null)
			{
				foreach (Delegate delegate362 in this.OnDataSetObjectsResultEvent.GetInvocationList())
				{
					if (delegate362.Target == instance)
					{
						this.OnDataSetObjectsResultEvent -= (PlayFabEvents.PlayFabResultEvent<SetObjectsResponse>)delegate362;
					}
				}
			}
			if (this.OnEconomyAddInventoryItemsRequestEvent != null)
			{
				foreach (Delegate delegate363 in this.OnEconomyAddInventoryItemsRequestEvent.GetInvocationList())
				{
					if (delegate363.Target == instance)
					{
						this.OnEconomyAddInventoryItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AddInventoryItemsRequest>)delegate363;
					}
				}
			}
			if (this.OnEconomyAddInventoryItemsResultEvent != null)
			{
				foreach (Delegate delegate364 in this.OnEconomyAddInventoryItemsResultEvent.GetInvocationList())
				{
					if (delegate364.Target == instance)
					{
						this.OnEconomyAddInventoryItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<AddInventoryItemsResponse>)delegate364;
					}
				}
			}
			if (this.OnEconomyCreateDraftItemRequestEvent != null)
			{
				foreach (Delegate delegate365 in this.OnEconomyCreateDraftItemRequestEvent.GetInvocationList())
				{
					if (delegate365.Target == instance)
					{
						this.OnEconomyCreateDraftItemRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateDraftItemRequest>)delegate365;
					}
				}
			}
			if (this.OnEconomyCreateDraftItemResultEvent != null)
			{
				foreach (Delegate delegate366 in this.OnEconomyCreateDraftItemResultEvent.GetInvocationList())
				{
					if (delegate366.Target == instance)
					{
						this.OnEconomyCreateDraftItemResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateDraftItemResponse>)delegate366;
					}
				}
			}
			if (this.OnEconomyCreateUploadUrlsRequestEvent != null)
			{
				foreach (Delegate delegate367 in this.OnEconomyCreateUploadUrlsRequestEvent.GetInvocationList())
				{
					if (delegate367.Target == instance)
					{
						this.OnEconomyCreateUploadUrlsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateUploadUrlsRequest>)delegate367;
					}
				}
			}
			if (this.OnEconomyCreateUploadUrlsResultEvent != null)
			{
				foreach (Delegate delegate368 in this.OnEconomyCreateUploadUrlsResultEvent.GetInvocationList())
				{
					if (delegate368.Target == instance)
					{
						this.OnEconomyCreateUploadUrlsResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateUploadUrlsResponse>)delegate368;
					}
				}
			}
			if (this.OnEconomyDeleteEntityItemReviewsRequestEvent != null)
			{
				foreach (Delegate delegate369 in this.OnEconomyDeleteEntityItemReviewsRequestEvent.GetInvocationList())
				{
					if (delegate369.Target == instance)
					{
						this.OnEconomyDeleteEntityItemReviewsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteEntityItemReviewsRequest>)delegate369;
					}
				}
			}
			if (this.OnEconomyDeleteEntityItemReviewsResultEvent != null)
			{
				foreach (Delegate delegate370 in this.OnEconomyDeleteEntityItemReviewsResultEvent.GetInvocationList())
				{
					if (delegate370.Target == instance)
					{
						this.OnEconomyDeleteEntityItemReviewsResultEvent -= (PlayFabEvents.PlayFabResultEvent<DeleteEntityItemReviewsResponse>)delegate370;
					}
				}
			}
			if (this.OnEconomyDeleteInventoryCollectionRequestEvent != null)
			{
				foreach (Delegate delegate371 in this.OnEconomyDeleteInventoryCollectionRequestEvent.GetInvocationList())
				{
					if (delegate371.Target == instance)
					{
						this.OnEconomyDeleteInventoryCollectionRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteInventoryCollectionRequest>)delegate371;
					}
				}
			}
			if (this.OnEconomyDeleteInventoryCollectionResultEvent != null)
			{
				foreach (Delegate delegate372 in this.OnEconomyDeleteInventoryCollectionResultEvent.GetInvocationList())
				{
					if (delegate372.Target == instance)
					{
						this.OnEconomyDeleteInventoryCollectionResultEvent -= (PlayFabEvents.PlayFabResultEvent<DeleteInventoryCollectionResponse>)delegate372;
					}
				}
			}
			if (this.OnEconomyDeleteInventoryItemsRequestEvent != null)
			{
				foreach (Delegate delegate373 in this.OnEconomyDeleteInventoryItemsRequestEvent.GetInvocationList())
				{
					if (delegate373.Target == instance)
					{
						this.OnEconomyDeleteInventoryItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteInventoryItemsRequest>)delegate373;
					}
				}
			}
			if (this.OnEconomyDeleteInventoryItemsResultEvent != null)
			{
				foreach (Delegate delegate374 in this.OnEconomyDeleteInventoryItemsResultEvent.GetInvocationList())
				{
					if (delegate374.Target == instance)
					{
						this.OnEconomyDeleteInventoryItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<DeleteInventoryItemsResponse>)delegate374;
					}
				}
			}
			if (this.OnEconomyDeleteItemRequestEvent != null)
			{
				foreach (Delegate delegate375 in this.OnEconomyDeleteItemRequestEvent.GetInvocationList())
				{
					if (delegate375.Target == instance)
					{
						this.OnEconomyDeleteItemRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteItemRequest>)delegate375;
					}
				}
			}
			if (this.OnEconomyDeleteItemResultEvent != null)
			{
				foreach (Delegate delegate376 in this.OnEconomyDeleteItemResultEvent.GetInvocationList())
				{
					if (delegate376.Target == instance)
					{
						this.OnEconomyDeleteItemResultEvent -= (PlayFabEvents.PlayFabResultEvent<DeleteItemResponse>)delegate376;
					}
				}
			}
			if (this.OnEconomyExecuteInventoryOperationsRequestEvent != null)
			{
				foreach (Delegate delegate377 in this.OnEconomyExecuteInventoryOperationsRequestEvent.GetInvocationList())
				{
					if (delegate377.Target == instance)
					{
						this.OnEconomyExecuteInventoryOperationsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ExecuteInventoryOperationsRequest>)delegate377;
					}
				}
			}
			if (this.OnEconomyExecuteInventoryOperationsResultEvent != null)
			{
				foreach (Delegate delegate378 in this.OnEconomyExecuteInventoryOperationsResultEvent.GetInvocationList())
				{
					if (delegate378.Target == instance)
					{
						this.OnEconomyExecuteInventoryOperationsResultEvent -= (PlayFabEvents.PlayFabResultEvent<ExecuteInventoryOperationsResponse>)delegate378;
					}
				}
			}
			if (this.OnEconomyGetCatalogConfigRequestEvent != null)
			{
				foreach (Delegate delegate379 in this.OnEconomyGetCatalogConfigRequestEvent.GetInvocationList())
				{
					if (delegate379.Target == instance)
					{
						this.OnEconomyGetCatalogConfigRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetCatalogConfigRequest>)delegate379;
					}
				}
			}
			if (this.OnEconomyGetCatalogConfigResultEvent != null)
			{
				foreach (Delegate delegate380 in this.OnEconomyGetCatalogConfigResultEvent.GetInvocationList())
				{
					if (delegate380.Target == instance)
					{
						this.OnEconomyGetCatalogConfigResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetCatalogConfigResponse>)delegate380;
					}
				}
			}
			if (this.OnEconomyGetDraftItemRequestEvent != null)
			{
				foreach (Delegate delegate381 in this.OnEconomyGetDraftItemRequestEvent.GetInvocationList())
				{
					if (delegate381.Target == instance)
					{
						this.OnEconomyGetDraftItemRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetDraftItemRequest>)delegate381;
					}
				}
			}
			if (this.OnEconomyGetDraftItemResultEvent != null)
			{
				foreach (Delegate delegate382 in this.OnEconomyGetDraftItemResultEvent.GetInvocationList())
				{
					if (delegate382.Target == instance)
					{
						this.OnEconomyGetDraftItemResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetDraftItemResponse>)delegate382;
					}
				}
			}
			if (this.OnEconomyGetDraftItemsRequestEvent != null)
			{
				foreach (Delegate delegate383 in this.OnEconomyGetDraftItemsRequestEvent.GetInvocationList())
				{
					if (delegate383.Target == instance)
					{
						this.OnEconomyGetDraftItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetDraftItemsRequest>)delegate383;
					}
				}
			}
			if (this.OnEconomyGetDraftItemsResultEvent != null)
			{
				foreach (Delegate delegate384 in this.OnEconomyGetDraftItemsResultEvent.GetInvocationList())
				{
					if (delegate384.Target == instance)
					{
						this.OnEconomyGetDraftItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetDraftItemsResponse>)delegate384;
					}
				}
			}
			if (this.OnEconomyGetEntityDraftItemsRequestEvent != null)
			{
				foreach (Delegate delegate385 in this.OnEconomyGetEntityDraftItemsRequestEvent.GetInvocationList())
				{
					if (delegate385.Target == instance)
					{
						this.OnEconomyGetEntityDraftItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetEntityDraftItemsRequest>)delegate385;
					}
				}
			}
			if (this.OnEconomyGetEntityDraftItemsResultEvent != null)
			{
				foreach (Delegate delegate386 in this.OnEconomyGetEntityDraftItemsResultEvent.GetInvocationList())
				{
					if (delegate386.Target == instance)
					{
						this.OnEconomyGetEntityDraftItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetEntityDraftItemsResponse>)delegate386;
					}
				}
			}
			if (this.OnEconomyGetEntityItemReviewRequestEvent != null)
			{
				foreach (Delegate delegate387 in this.OnEconomyGetEntityItemReviewRequestEvent.GetInvocationList())
				{
					if (delegate387.Target == instance)
					{
						this.OnEconomyGetEntityItemReviewRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetEntityItemReviewRequest>)delegate387;
					}
				}
			}
			if (this.OnEconomyGetEntityItemReviewResultEvent != null)
			{
				foreach (Delegate delegate388 in this.OnEconomyGetEntityItemReviewResultEvent.GetInvocationList())
				{
					if (delegate388.Target == instance)
					{
						this.OnEconomyGetEntityItemReviewResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetEntityItemReviewResponse>)delegate388;
					}
				}
			}
			if (this.OnEconomyGetInventoryCollectionIdsRequestEvent != null)
			{
				foreach (Delegate delegate389 in this.OnEconomyGetInventoryCollectionIdsRequestEvent.GetInvocationList())
				{
					if (delegate389.Target == instance)
					{
						this.OnEconomyGetInventoryCollectionIdsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetInventoryCollectionIdsRequest>)delegate389;
					}
				}
			}
			if (this.OnEconomyGetInventoryCollectionIdsResultEvent != null)
			{
				foreach (Delegate delegate390 in this.OnEconomyGetInventoryCollectionIdsResultEvent.GetInvocationList())
				{
					if (delegate390.Target == instance)
					{
						this.OnEconomyGetInventoryCollectionIdsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetInventoryCollectionIdsResponse>)delegate390;
					}
				}
			}
			if (this.OnEconomyGetInventoryItemsRequestEvent != null)
			{
				foreach (Delegate delegate391 in this.OnEconomyGetInventoryItemsRequestEvent.GetInvocationList())
				{
					if (delegate391.Target == instance)
					{
						this.OnEconomyGetInventoryItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetInventoryItemsRequest>)delegate391;
					}
				}
			}
			if (this.OnEconomyGetInventoryItemsResultEvent != null)
			{
				foreach (Delegate delegate392 in this.OnEconomyGetInventoryItemsResultEvent.GetInvocationList())
				{
					if (delegate392.Target == instance)
					{
						this.OnEconomyGetInventoryItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetInventoryItemsResponse>)delegate392;
					}
				}
			}
			if (this.OnEconomyGetItemRequestEvent != null)
			{
				foreach (Delegate delegate393 in this.OnEconomyGetItemRequestEvent.GetInvocationList())
				{
					if (delegate393.Target == instance)
					{
						this.OnEconomyGetItemRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetItemRequest>)delegate393;
					}
				}
			}
			if (this.OnEconomyGetItemResultEvent != null)
			{
				foreach (Delegate delegate394 in this.OnEconomyGetItemResultEvent.GetInvocationList())
				{
					if (delegate394.Target == instance)
					{
						this.OnEconomyGetItemResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetItemResponse>)delegate394;
					}
				}
			}
			if (this.OnEconomyGetItemContainersRequestEvent != null)
			{
				foreach (Delegate delegate395 in this.OnEconomyGetItemContainersRequestEvent.GetInvocationList())
				{
					if (delegate395.Target == instance)
					{
						this.OnEconomyGetItemContainersRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetItemContainersRequest>)delegate395;
					}
				}
			}
			if (this.OnEconomyGetItemContainersResultEvent != null)
			{
				foreach (Delegate delegate396 in this.OnEconomyGetItemContainersResultEvent.GetInvocationList())
				{
					if (delegate396.Target == instance)
					{
						this.OnEconomyGetItemContainersResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetItemContainersResponse>)delegate396;
					}
				}
			}
			if (this.OnEconomyGetItemModerationStateRequestEvent != null)
			{
				foreach (Delegate delegate397 in this.OnEconomyGetItemModerationStateRequestEvent.GetInvocationList())
				{
					if (delegate397.Target == instance)
					{
						this.OnEconomyGetItemModerationStateRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetItemModerationStateRequest>)delegate397;
					}
				}
			}
			if (this.OnEconomyGetItemModerationStateResultEvent != null)
			{
				foreach (Delegate delegate398 in this.OnEconomyGetItemModerationStateResultEvent.GetInvocationList())
				{
					if (delegate398.Target == instance)
					{
						this.OnEconomyGetItemModerationStateResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetItemModerationStateResponse>)delegate398;
					}
				}
			}
			if (this.OnEconomyGetItemPublishStatusRequestEvent != null)
			{
				foreach (Delegate delegate399 in this.OnEconomyGetItemPublishStatusRequestEvent.GetInvocationList())
				{
					if (delegate399.Target == instance)
					{
						this.OnEconomyGetItemPublishStatusRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetItemPublishStatusRequest>)delegate399;
					}
				}
			}
			if (this.OnEconomyGetItemPublishStatusResultEvent != null)
			{
				foreach (Delegate delegate400 in this.OnEconomyGetItemPublishStatusResultEvent.GetInvocationList())
				{
					if (delegate400.Target == instance)
					{
						this.OnEconomyGetItemPublishStatusResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetItemPublishStatusResponse>)delegate400;
					}
				}
			}
			if (this.OnEconomyGetItemReviewsRequestEvent != null)
			{
				foreach (Delegate delegate401 in this.OnEconomyGetItemReviewsRequestEvent.GetInvocationList())
				{
					if (delegate401.Target == instance)
					{
						this.OnEconomyGetItemReviewsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetItemReviewsRequest>)delegate401;
					}
				}
			}
			if (this.OnEconomyGetItemReviewsResultEvent != null)
			{
				foreach (Delegate delegate402 in this.OnEconomyGetItemReviewsResultEvent.GetInvocationList())
				{
					if (delegate402.Target == instance)
					{
						this.OnEconomyGetItemReviewsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetItemReviewsResponse>)delegate402;
					}
				}
			}
			if (this.OnEconomyGetItemReviewSummaryRequestEvent != null)
			{
				foreach (Delegate delegate403 in this.OnEconomyGetItemReviewSummaryRequestEvent.GetInvocationList())
				{
					if (delegate403.Target == instance)
					{
						this.OnEconomyGetItemReviewSummaryRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetItemReviewSummaryRequest>)delegate403;
					}
				}
			}
			if (this.OnEconomyGetItemReviewSummaryResultEvent != null)
			{
				foreach (Delegate delegate404 in this.OnEconomyGetItemReviewSummaryResultEvent.GetInvocationList())
				{
					if (delegate404.Target == instance)
					{
						this.OnEconomyGetItemReviewSummaryResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetItemReviewSummaryResponse>)delegate404;
					}
				}
			}
			if (this.OnEconomyGetItemsRequestEvent != null)
			{
				foreach (Delegate delegate405 in this.OnEconomyGetItemsRequestEvent.GetInvocationList())
				{
					if (delegate405.Target == instance)
					{
						this.OnEconomyGetItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetItemsRequest>)delegate405;
					}
				}
			}
			if (this.OnEconomyGetItemsResultEvent != null)
			{
				foreach (Delegate delegate406 in this.OnEconomyGetItemsResultEvent.GetInvocationList())
				{
					if (delegate406.Target == instance)
					{
						this.OnEconomyGetItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetItemsResponse>)delegate406;
					}
				}
			}
			if (this.OnEconomyGetMicrosoftStoreAccessTokensRequestEvent != null)
			{
				foreach (Delegate delegate407 in this.OnEconomyGetMicrosoftStoreAccessTokensRequestEvent.GetInvocationList())
				{
					if (delegate407.Target == instance)
					{
						this.OnEconomyGetMicrosoftStoreAccessTokensRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetMicrosoftStoreAccessTokensRequest>)delegate407;
					}
				}
			}
			if (this.OnEconomyGetMicrosoftStoreAccessTokensResultEvent != null)
			{
				foreach (Delegate delegate408 in this.OnEconomyGetMicrosoftStoreAccessTokensResultEvent.GetInvocationList())
				{
					if (delegate408.Target == instance)
					{
						this.OnEconomyGetMicrosoftStoreAccessTokensResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetMicrosoftStoreAccessTokensResponse>)delegate408;
					}
				}
			}
			if (this.OnEconomyPublishDraftItemRequestEvent != null)
			{
				foreach (Delegate delegate409 in this.OnEconomyPublishDraftItemRequestEvent.GetInvocationList())
				{
					if (delegate409.Target == instance)
					{
						this.OnEconomyPublishDraftItemRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<PublishDraftItemRequest>)delegate409;
					}
				}
			}
			if (this.OnEconomyPublishDraftItemResultEvent != null)
			{
				foreach (Delegate delegate410 in this.OnEconomyPublishDraftItemResultEvent.GetInvocationList())
				{
					if (delegate410.Target == instance)
					{
						this.OnEconomyPublishDraftItemResultEvent -= (PlayFabEvents.PlayFabResultEvent<PublishDraftItemResponse>)delegate410;
					}
				}
			}
			if (this.OnEconomyPurchaseInventoryItemsRequestEvent != null)
			{
				foreach (Delegate delegate411 in this.OnEconomyPurchaseInventoryItemsRequestEvent.GetInvocationList())
				{
					if (delegate411.Target == instance)
					{
						this.OnEconomyPurchaseInventoryItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<PurchaseInventoryItemsRequest>)delegate411;
					}
				}
			}
			if (this.OnEconomyPurchaseInventoryItemsResultEvent != null)
			{
				foreach (Delegate delegate412 in this.OnEconomyPurchaseInventoryItemsResultEvent.GetInvocationList())
				{
					if (delegate412.Target == instance)
					{
						this.OnEconomyPurchaseInventoryItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<PurchaseInventoryItemsResponse>)delegate412;
					}
				}
			}
			if (this.OnEconomyRedeemAppleAppStoreInventoryItemsRequestEvent != null)
			{
				foreach (Delegate delegate413 in this.OnEconomyRedeemAppleAppStoreInventoryItemsRequestEvent.GetInvocationList())
				{
					if (delegate413.Target == instance)
					{
						this.OnEconomyRedeemAppleAppStoreInventoryItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RedeemAppleAppStoreInventoryItemsRequest>)delegate413;
					}
				}
			}
			if (this.OnEconomyRedeemAppleAppStoreInventoryItemsResultEvent != null)
			{
				foreach (Delegate delegate414 in this.OnEconomyRedeemAppleAppStoreInventoryItemsResultEvent.GetInvocationList())
				{
					if (delegate414.Target == instance)
					{
						this.OnEconomyRedeemAppleAppStoreInventoryItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<RedeemAppleAppStoreInventoryItemsResponse>)delegate414;
					}
				}
			}
			if (this.OnEconomyRedeemGooglePlayInventoryItemsRequestEvent != null)
			{
				foreach (Delegate delegate415 in this.OnEconomyRedeemGooglePlayInventoryItemsRequestEvent.GetInvocationList())
				{
					if (delegate415.Target == instance)
					{
						this.OnEconomyRedeemGooglePlayInventoryItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RedeemGooglePlayInventoryItemsRequest>)delegate415;
					}
				}
			}
			if (this.OnEconomyRedeemGooglePlayInventoryItemsResultEvent != null)
			{
				foreach (Delegate delegate416 in this.OnEconomyRedeemGooglePlayInventoryItemsResultEvent.GetInvocationList())
				{
					if (delegate416.Target == instance)
					{
						this.OnEconomyRedeemGooglePlayInventoryItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<RedeemGooglePlayInventoryItemsResponse>)delegate416;
					}
				}
			}
			if (this.OnEconomyRedeemMicrosoftStoreInventoryItemsRequestEvent != null)
			{
				foreach (Delegate delegate417 in this.OnEconomyRedeemMicrosoftStoreInventoryItemsRequestEvent.GetInvocationList())
				{
					if (delegate417.Target == instance)
					{
						this.OnEconomyRedeemMicrosoftStoreInventoryItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RedeemMicrosoftStoreInventoryItemsRequest>)delegate417;
					}
				}
			}
			if (this.OnEconomyRedeemMicrosoftStoreInventoryItemsResultEvent != null)
			{
				foreach (Delegate delegate418 in this.OnEconomyRedeemMicrosoftStoreInventoryItemsResultEvent.GetInvocationList())
				{
					if (delegate418.Target == instance)
					{
						this.OnEconomyRedeemMicrosoftStoreInventoryItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<RedeemMicrosoftStoreInventoryItemsResponse>)delegate418;
					}
				}
			}
			if (this.OnEconomyRedeemNintendoEShopInventoryItemsRequestEvent != null)
			{
				foreach (Delegate delegate419 in this.OnEconomyRedeemNintendoEShopInventoryItemsRequestEvent.GetInvocationList())
				{
					if (delegate419.Target == instance)
					{
						this.OnEconomyRedeemNintendoEShopInventoryItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RedeemNintendoEShopInventoryItemsRequest>)delegate419;
					}
				}
			}
			if (this.OnEconomyRedeemNintendoEShopInventoryItemsResultEvent != null)
			{
				foreach (Delegate delegate420 in this.OnEconomyRedeemNintendoEShopInventoryItemsResultEvent.GetInvocationList())
				{
					if (delegate420.Target == instance)
					{
						this.OnEconomyRedeemNintendoEShopInventoryItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<RedeemNintendoEShopInventoryItemsResponse>)delegate420;
					}
				}
			}
			if (this.OnEconomyRedeemPlayStationStoreInventoryItemsRequestEvent != null)
			{
				foreach (Delegate delegate421 in this.OnEconomyRedeemPlayStationStoreInventoryItemsRequestEvent.GetInvocationList())
				{
					if (delegate421.Target == instance)
					{
						this.OnEconomyRedeemPlayStationStoreInventoryItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RedeemPlayStationStoreInventoryItemsRequest>)delegate421;
					}
				}
			}
			if (this.OnEconomyRedeemPlayStationStoreInventoryItemsResultEvent != null)
			{
				foreach (Delegate delegate422 in this.OnEconomyRedeemPlayStationStoreInventoryItemsResultEvent.GetInvocationList())
				{
					if (delegate422.Target == instance)
					{
						this.OnEconomyRedeemPlayStationStoreInventoryItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<RedeemPlayStationStoreInventoryItemsResponse>)delegate422;
					}
				}
			}
			if (this.OnEconomyRedeemSteamInventoryItemsRequestEvent != null)
			{
				foreach (Delegate delegate423 in this.OnEconomyRedeemSteamInventoryItemsRequestEvent.GetInvocationList())
				{
					if (delegate423.Target == instance)
					{
						this.OnEconomyRedeemSteamInventoryItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RedeemSteamInventoryItemsRequest>)delegate423;
					}
				}
			}
			if (this.OnEconomyRedeemSteamInventoryItemsResultEvent != null)
			{
				foreach (Delegate delegate424 in this.OnEconomyRedeemSteamInventoryItemsResultEvent.GetInvocationList())
				{
					if (delegate424.Target == instance)
					{
						this.OnEconomyRedeemSteamInventoryItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<RedeemSteamInventoryItemsResponse>)delegate424;
					}
				}
			}
			if (this.OnEconomyReportItemRequestEvent != null)
			{
				foreach (Delegate delegate425 in this.OnEconomyReportItemRequestEvent.GetInvocationList())
				{
					if (delegate425.Target == instance)
					{
						this.OnEconomyReportItemRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ReportItemRequest>)delegate425;
					}
				}
			}
			if (this.OnEconomyReportItemResultEvent != null)
			{
				foreach (Delegate delegate426 in this.OnEconomyReportItemResultEvent.GetInvocationList())
				{
					if (delegate426.Target == instance)
					{
						this.OnEconomyReportItemResultEvent -= (PlayFabEvents.PlayFabResultEvent<ReportItemResponse>)delegate426;
					}
				}
			}
			if (this.OnEconomyReportItemReviewRequestEvent != null)
			{
				foreach (Delegate delegate427 in this.OnEconomyReportItemReviewRequestEvent.GetInvocationList())
				{
					if (delegate427.Target == instance)
					{
						this.OnEconomyReportItemReviewRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ReportItemReviewRequest>)delegate427;
					}
				}
			}
			if (this.OnEconomyReportItemReviewResultEvent != null)
			{
				foreach (Delegate delegate428 in this.OnEconomyReportItemReviewResultEvent.GetInvocationList())
				{
					if (delegate428.Target == instance)
					{
						this.OnEconomyReportItemReviewResultEvent -= (PlayFabEvents.PlayFabResultEvent<ReportItemReviewResponse>)delegate428;
					}
				}
			}
			if (this.OnEconomyReviewItemRequestEvent != null)
			{
				foreach (Delegate delegate429 in this.OnEconomyReviewItemRequestEvent.GetInvocationList())
				{
					if (delegate429.Target == instance)
					{
						this.OnEconomyReviewItemRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ReviewItemRequest>)delegate429;
					}
				}
			}
			if (this.OnEconomyReviewItemResultEvent != null)
			{
				foreach (Delegate delegate430 in this.OnEconomyReviewItemResultEvent.GetInvocationList())
				{
					if (delegate430.Target == instance)
					{
						this.OnEconomyReviewItemResultEvent -= (PlayFabEvents.PlayFabResultEvent<ReviewItemResponse>)delegate430;
					}
				}
			}
			if (this.OnEconomySearchItemsRequestEvent != null)
			{
				foreach (Delegate delegate431 in this.OnEconomySearchItemsRequestEvent.GetInvocationList())
				{
					if (delegate431.Target == instance)
					{
						this.OnEconomySearchItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SearchItemsRequest>)delegate431;
					}
				}
			}
			if (this.OnEconomySearchItemsResultEvent != null)
			{
				foreach (Delegate delegate432 in this.OnEconomySearchItemsResultEvent.GetInvocationList())
				{
					if (delegate432.Target == instance)
					{
						this.OnEconomySearchItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<SearchItemsResponse>)delegate432;
					}
				}
			}
			if (this.OnEconomySetItemModerationStateRequestEvent != null)
			{
				foreach (Delegate delegate433 in this.OnEconomySetItemModerationStateRequestEvent.GetInvocationList())
				{
					if (delegate433.Target == instance)
					{
						this.OnEconomySetItemModerationStateRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SetItemModerationStateRequest>)delegate433;
					}
				}
			}
			if (this.OnEconomySetItemModerationStateResultEvent != null)
			{
				foreach (Delegate delegate434 in this.OnEconomySetItemModerationStateResultEvent.GetInvocationList())
				{
					if (delegate434.Target == instance)
					{
						this.OnEconomySetItemModerationStateResultEvent -= (PlayFabEvents.PlayFabResultEvent<SetItemModerationStateResponse>)delegate434;
					}
				}
			}
			if (this.OnEconomySubmitItemReviewVoteRequestEvent != null)
			{
				foreach (Delegate delegate435 in this.OnEconomySubmitItemReviewVoteRequestEvent.GetInvocationList())
				{
					if (delegate435.Target == instance)
					{
						this.OnEconomySubmitItemReviewVoteRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SubmitItemReviewVoteRequest>)delegate435;
					}
				}
			}
			if (this.OnEconomySubmitItemReviewVoteResultEvent != null)
			{
				foreach (Delegate delegate436 in this.OnEconomySubmitItemReviewVoteResultEvent.GetInvocationList())
				{
					if (delegate436.Target == instance)
					{
						this.OnEconomySubmitItemReviewVoteResultEvent -= (PlayFabEvents.PlayFabResultEvent<SubmitItemReviewVoteResponse>)delegate436;
					}
				}
			}
			if (this.OnEconomySubtractInventoryItemsRequestEvent != null)
			{
				foreach (Delegate delegate437 in this.OnEconomySubtractInventoryItemsRequestEvent.GetInvocationList())
				{
					if (delegate437.Target == instance)
					{
						this.OnEconomySubtractInventoryItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SubtractInventoryItemsRequest>)delegate437;
					}
				}
			}
			if (this.OnEconomySubtractInventoryItemsResultEvent != null)
			{
				foreach (Delegate delegate438 in this.OnEconomySubtractInventoryItemsResultEvent.GetInvocationList())
				{
					if (delegate438.Target == instance)
					{
						this.OnEconomySubtractInventoryItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<SubtractInventoryItemsResponse>)delegate438;
					}
				}
			}
			if (this.OnEconomyTakedownItemReviewsRequestEvent != null)
			{
				foreach (Delegate delegate439 in this.OnEconomyTakedownItemReviewsRequestEvent.GetInvocationList())
				{
					if (delegate439.Target == instance)
					{
						this.OnEconomyTakedownItemReviewsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<TakedownItemReviewsRequest>)delegate439;
					}
				}
			}
			if (this.OnEconomyTakedownItemReviewsResultEvent != null)
			{
				foreach (Delegate delegate440 in this.OnEconomyTakedownItemReviewsResultEvent.GetInvocationList())
				{
					if (delegate440.Target == instance)
					{
						this.OnEconomyTakedownItemReviewsResultEvent -= (PlayFabEvents.PlayFabResultEvent<TakedownItemReviewsResponse>)delegate440;
					}
				}
			}
			if (this.OnEconomyTransferInventoryItemsRequestEvent != null)
			{
				foreach (Delegate delegate441 in this.OnEconomyTransferInventoryItemsRequestEvent.GetInvocationList())
				{
					if (delegate441.Target == instance)
					{
						this.OnEconomyTransferInventoryItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<TransferInventoryItemsRequest>)delegate441;
					}
				}
			}
			if (this.OnEconomyTransferInventoryItemsResultEvent != null)
			{
				foreach (Delegate delegate442 in this.OnEconomyTransferInventoryItemsResultEvent.GetInvocationList())
				{
					if (delegate442.Target == instance)
					{
						this.OnEconomyTransferInventoryItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<TransferInventoryItemsResponse>)delegate442;
					}
				}
			}
			if (this.OnEconomyUpdateCatalogConfigRequestEvent != null)
			{
				foreach (Delegate delegate443 in this.OnEconomyUpdateCatalogConfigRequestEvent.GetInvocationList())
				{
					if (delegate443.Target == instance)
					{
						this.OnEconomyUpdateCatalogConfigRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateCatalogConfigRequest>)delegate443;
					}
				}
			}
			if (this.OnEconomyUpdateCatalogConfigResultEvent != null)
			{
				foreach (Delegate delegate444 in this.OnEconomyUpdateCatalogConfigResultEvent.GetInvocationList())
				{
					if (delegate444.Target == instance)
					{
						this.OnEconomyUpdateCatalogConfigResultEvent -= (PlayFabEvents.PlayFabResultEvent<UpdateCatalogConfigResponse>)delegate444;
					}
				}
			}
			if (this.OnEconomyUpdateDraftItemRequestEvent != null)
			{
				foreach (Delegate delegate445 in this.OnEconomyUpdateDraftItemRequestEvent.GetInvocationList())
				{
					if (delegate445.Target == instance)
					{
						this.OnEconomyUpdateDraftItemRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateDraftItemRequest>)delegate445;
					}
				}
			}
			if (this.OnEconomyUpdateDraftItemResultEvent != null)
			{
				foreach (Delegate delegate446 in this.OnEconomyUpdateDraftItemResultEvent.GetInvocationList())
				{
					if (delegate446.Target == instance)
					{
						this.OnEconomyUpdateDraftItemResultEvent -= (PlayFabEvents.PlayFabResultEvent<UpdateDraftItemResponse>)delegate446;
					}
				}
			}
			if (this.OnEconomyUpdateInventoryItemsRequestEvent != null)
			{
				foreach (Delegate delegate447 in this.OnEconomyUpdateInventoryItemsRequestEvent.GetInvocationList())
				{
					if (delegate447.Target == instance)
					{
						this.OnEconomyUpdateInventoryItemsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateInventoryItemsRequest>)delegate447;
					}
				}
			}
			if (this.OnEconomyUpdateInventoryItemsResultEvent != null)
			{
				foreach (Delegate delegate448 in this.OnEconomyUpdateInventoryItemsResultEvent.GetInvocationList())
				{
					if (delegate448.Target == instance)
					{
						this.OnEconomyUpdateInventoryItemsResultEvent -= (PlayFabEvents.PlayFabResultEvent<UpdateInventoryItemsResponse>)delegate448;
					}
				}
			}
			if (this.OnEventsWriteEventsRequestEvent != null)
			{
				foreach (Delegate delegate449 in this.OnEventsWriteEventsRequestEvent.GetInvocationList())
				{
					if (delegate449.Target == instance)
					{
						this.OnEventsWriteEventsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<WriteEventsRequest>)delegate449;
					}
				}
			}
			if (this.OnEventsWriteEventsResultEvent != null)
			{
				foreach (Delegate delegate450 in this.OnEventsWriteEventsResultEvent.GetInvocationList())
				{
					if (delegate450.Target == instance)
					{
						this.OnEventsWriteEventsResultEvent -= (PlayFabEvents.PlayFabResultEvent<WriteEventsResponse>)delegate450;
					}
				}
			}
			if (this.OnEventsWriteTelemetryEventsRequestEvent != null)
			{
				foreach (Delegate delegate451 in this.OnEventsWriteTelemetryEventsRequestEvent.GetInvocationList())
				{
					if (delegate451.Target == instance)
					{
						this.OnEventsWriteTelemetryEventsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<WriteEventsRequest>)delegate451;
					}
				}
			}
			if (this.OnEventsWriteTelemetryEventsResultEvent != null)
			{
				foreach (Delegate delegate452 in this.OnEventsWriteTelemetryEventsResultEvent.GetInvocationList())
				{
					if (delegate452.Target == instance)
					{
						this.OnEventsWriteTelemetryEventsResultEvent -= (PlayFabEvents.PlayFabResultEvent<WriteEventsResponse>)delegate452;
					}
				}
			}
			if (this.OnExperimentationCreateExclusionGroupRequestEvent != null)
			{
				foreach (Delegate delegate453 in this.OnExperimentationCreateExclusionGroupRequestEvent.GetInvocationList())
				{
					if (delegate453.Target == instance)
					{
						this.OnExperimentationCreateExclusionGroupRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateExclusionGroupRequest>)delegate453;
					}
				}
			}
			if (this.OnExperimentationCreateExclusionGroupResultEvent != null)
			{
				foreach (Delegate delegate454 in this.OnExperimentationCreateExclusionGroupResultEvent.GetInvocationList())
				{
					if (delegate454.Target == instance)
					{
						this.OnExperimentationCreateExclusionGroupResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateExclusionGroupResult>)delegate454;
					}
				}
			}
			if (this.OnExperimentationCreateExperimentRequestEvent != null)
			{
				foreach (Delegate delegate455 in this.OnExperimentationCreateExperimentRequestEvent.GetInvocationList())
				{
					if (delegate455.Target == instance)
					{
						this.OnExperimentationCreateExperimentRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateExperimentRequest>)delegate455;
					}
				}
			}
			if (this.OnExperimentationCreateExperimentResultEvent != null)
			{
				foreach (Delegate delegate456 in this.OnExperimentationCreateExperimentResultEvent.GetInvocationList())
				{
					if (delegate456.Target == instance)
					{
						this.OnExperimentationCreateExperimentResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateExperimentResult>)delegate456;
					}
				}
			}
			if (this.OnExperimentationDeleteExclusionGroupRequestEvent != null)
			{
				foreach (Delegate delegate457 in this.OnExperimentationDeleteExclusionGroupRequestEvent.GetInvocationList())
				{
					if (delegate457.Target == instance)
					{
						this.OnExperimentationDeleteExclusionGroupRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteExclusionGroupRequest>)delegate457;
					}
				}
			}
			if (this.OnExperimentationDeleteExclusionGroupResultEvent != null)
			{
				foreach (Delegate delegate458 in this.OnExperimentationDeleteExclusionGroupResultEvent.GetInvocationList())
				{
					if (delegate458.Target == instance)
					{
						this.OnExperimentationDeleteExclusionGroupResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ExperimentationModels.EmptyResponse>)delegate458;
					}
				}
			}
			if (this.OnExperimentationDeleteExperimentRequestEvent != null)
			{
				foreach (Delegate delegate459 in this.OnExperimentationDeleteExperimentRequestEvent.GetInvocationList())
				{
					if (delegate459.Target == instance)
					{
						this.OnExperimentationDeleteExperimentRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteExperimentRequest>)delegate459;
					}
				}
			}
			if (this.OnExperimentationDeleteExperimentResultEvent != null)
			{
				foreach (Delegate delegate460 in this.OnExperimentationDeleteExperimentResultEvent.GetInvocationList())
				{
					if (delegate460.Target == instance)
					{
						this.OnExperimentationDeleteExperimentResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ExperimentationModels.EmptyResponse>)delegate460;
					}
				}
			}
			if (this.OnExperimentationGetExclusionGroupsRequestEvent != null)
			{
				foreach (Delegate delegate461 in this.OnExperimentationGetExclusionGroupsRequestEvent.GetInvocationList())
				{
					if (delegate461.Target == instance)
					{
						this.OnExperimentationGetExclusionGroupsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetExclusionGroupsRequest>)delegate461;
					}
				}
			}
			if (this.OnExperimentationGetExclusionGroupsResultEvent != null)
			{
				foreach (Delegate delegate462 in this.OnExperimentationGetExclusionGroupsResultEvent.GetInvocationList())
				{
					if (delegate462.Target == instance)
					{
						this.OnExperimentationGetExclusionGroupsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetExclusionGroupsResult>)delegate462;
					}
				}
			}
			if (this.OnExperimentationGetExclusionGroupTrafficRequestEvent != null)
			{
				foreach (Delegate delegate463 in this.OnExperimentationGetExclusionGroupTrafficRequestEvent.GetInvocationList())
				{
					if (delegate463.Target == instance)
					{
						this.OnExperimentationGetExclusionGroupTrafficRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetExclusionGroupTrafficRequest>)delegate463;
					}
				}
			}
			if (this.OnExperimentationGetExclusionGroupTrafficResultEvent != null)
			{
				foreach (Delegate delegate464 in this.OnExperimentationGetExclusionGroupTrafficResultEvent.GetInvocationList())
				{
					if (delegate464.Target == instance)
					{
						this.OnExperimentationGetExclusionGroupTrafficResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetExclusionGroupTrafficResult>)delegate464;
					}
				}
			}
			if (this.OnExperimentationGetExperimentsRequestEvent != null)
			{
				foreach (Delegate delegate465 in this.OnExperimentationGetExperimentsRequestEvent.GetInvocationList())
				{
					if (delegate465.Target == instance)
					{
						this.OnExperimentationGetExperimentsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetExperimentsRequest>)delegate465;
					}
				}
			}
			if (this.OnExperimentationGetExperimentsResultEvent != null)
			{
				foreach (Delegate delegate466 in this.OnExperimentationGetExperimentsResultEvent.GetInvocationList())
				{
					if (delegate466.Target == instance)
					{
						this.OnExperimentationGetExperimentsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetExperimentsResult>)delegate466;
					}
				}
			}
			if (this.OnExperimentationGetLatestScorecardRequestEvent != null)
			{
				foreach (Delegate delegate467 in this.OnExperimentationGetLatestScorecardRequestEvent.GetInvocationList())
				{
					if (delegate467.Target == instance)
					{
						this.OnExperimentationGetLatestScorecardRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetLatestScorecardRequest>)delegate467;
					}
				}
			}
			if (this.OnExperimentationGetLatestScorecardResultEvent != null)
			{
				foreach (Delegate delegate468 in this.OnExperimentationGetLatestScorecardResultEvent.GetInvocationList())
				{
					if (delegate468.Target == instance)
					{
						this.OnExperimentationGetLatestScorecardResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetLatestScorecardResult>)delegate468;
					}
				}
			}
			if (this.OnExperimentationGetTreatmentAssignmentRequestEvent != null)
			{
				foreach (Delegate delegate469 in this.OnExperimentationGetTreatmentAssignmentRequestEvent.GetInvocationList())
				{
					if (delegate469.Target == instance)
					{
						this.OnExperimentationGetTreatmentAssignmentRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetTreatmentAssignmentRequest>)delegate469;
					}
				}
			}
			if (this.OnExperimentationGetTreatmentAssignmentResultEvent != null)
			{
				foreach (Delegate delegate470 in this.OnExperimentationGetTreatmentAssignmentResultEvent.GetInvocationList())
				{
					if (delegate470.Target == instance)
					{
						this.OnExperimentationGetTreatmentAssignmentResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetTreatmentAssignmentResult>)delegate470;
					}
				}
			}
			if (this.OnExperimentationStartExperimentRequestEvent != null)
			{
				foreach (Delegate delegate471 in this.OnExperimentationStartExperimentRequestEvent.GetInvocationList())
				{
					if (delegate471.Target == instance)
					{
						this.OnExperimentationStartExperimentRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<StartExperimentRequest>)delegate471;
					}
				}
			}
			if (this.OnExperimentationStartExperimentResultEvent != null)
			{
				foreach (Delegate delegate472 in this.OnExperimentationStartExperimentResultEvent.GetInvocationList())
				{
					if (delegate472.Target == instance)
					{
						this.OnExperimentationStartExperimentResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ExperimentationModels.EmptyResponse>)delegate472;
					}
				}
			}
			if (this.OnExperimentationStopExperimentRequestEvent != null)
			{
				foreach (Delegate delegate473 in this.OnExperimentationStopExperimentRequestEvent.GetInvocationList())
				{
					if (delegate473.Target == instance)
					{
						this.OnExperimentationStopExperimentRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<StopExperimentRequest>)delegate473;
					}
				}
			}
			if (this.OnExperimentationStopExperimentResultEvent != null)
			{
				foreach (Delegate delegate474 in this.OnExperimentationStopExperimentResultEvent.GetInvocationList())
				{
					if (delegate474.Target == instance)
					{
						this.OnExperimentationStopExperimentResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ExperimentationModels.EmptyResponse>)delegate474;
					}
				}
			}
			if (this.OnExperimentationUpdateExclusionGroupRequestEvent != null)
			{
				foreach (Delegate delegate475 in this.OnExperimentationUpdateExclusionGroupRequestEvent.GetInvocationList())
				{
					if (delegate475.Target == instance)
					{
						this.OnExperimentationUpdateExclusionGroupRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateExclusionGroupRequest>)delegate475;
					}
				}
			}
			if (this.OnExperimentationUpdateExclusionGroupResultEvent != null)
			{
				foreach (Delegate delegate476 in this.OnExperimentationUpdateExclusionGroupResultEvent.GetInvocationList())
				{
					if (delegate476.Target == instance)
					{
						this.OnExperimentationUpdateExclusionGroupResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ExperimentationModels.EmptyResponse>)delegate476;
					}
				}
			}
			if (this.OnExperimentationUpdateExperimentRequestEvent != null)
			{
				foreach (Delegate delegate477 in this.OnExperimentationUpdateExperimentRequestEvent.GetInvocationList())
				{
					if (delegate477.Target == instance)
					{
						this.OnExperimentationUpdateExperimentRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateExperimentRequest>)delegate477;
					}
				}
			}
			if (this.OnExperimentationUpdateExperimentResultEvent != null)
			{
				foreach (Delegate delegate478 in this.OnExperimentationUpdateExperimentResultEvent.GetInvocationList())
				{
					if (delegate478.Target == instance)
					{
						this.OnExperimentationUpdateExperimentResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.ExperimentationModels.EmptyResponse>)delegate478;
					}
				}
			}
			if (this.OnInsightsGetDetailsRequestEvent != null)
			{
				foreach (Delegate delegate479 in this.OnInsightsGetDetailsRequestEvent.GetInvocationList())
				{
					if (delegate479.Target == instance)
					{
						this.OnInsightsGetDetailsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<InsightsEmptyRequest>)delegate479;
					}
				}
			}
			if (this.OnInsightsGetDetailsResultEvent != null)
			{
				foreach (Delegate delegate480 in this.OnInsightsGetDetailsResultEvent.GetInvocationList())
				{
					if (delegate480.Target == instance)
					{
						this.OnInsightsGetDetailsResultEvent -= (PlayFabEvents.PlayFabResultEvent<InsightsGetDetailsResponse>)delegate480;
					}
				}
			}
			if (this.OnInsightsGetLimitsRequestEvent != null)
			{
				foreach (Delegate delegate481 in this.OnInsightsGetLimitsRequestEvent.GetInvocationList())
				{
					if (delegate481.Target == instance)
					{
						this.OnInsightsGetLimitsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<InsightsEmptyRequest>)delegate481;
					}
				}
			}
			if (this.OnInsightsGetLimitsResultEvent != null)
			{
				foreach (Delegate delegate482 in this.OnInsightsGetLimitsResultEvent.GetInvocationList())
				{
					if (delegate482.Target == instance)
					{
						this.OnInsightsGetLimitsResultEvent -= (PlayFabEvents.PlayFabResultEvent<InsightsGetLimitsResponse>)delegate482;
					}
				}
			}
			if (this.OnInsightsGetOperationStatusRequestEvent != null)
			{
				foreach (Delegate delegate483 in this.OnInsightsGetOperationStatusRequestEvent.GetInvocationList())
				{
					if (delegate483.Target == instance)
					{
						this.OnInsightsGetOperationStatusRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<InsightsGetOperationStatusRequest>)delegate483;
					}
				}
			}
			if (this.OnInsightsGetOperationStatusResultEvent != null)
			{
				foreach (Delegate delegate484 in this.OnInsightsGetOperationStatusResultEvent.GetInvocationList())
				{
					if (delegate484.Target == instance)
					{
						this.OnInsightsGetOperationStatusResultEvent -= (PlayFabEvents.PlayFabResultEvent<InsightsGetOperationStatusResponse>)delegate484;
					}
				}
			}
			if (this.OnInsightsGetPendingOperationsRequestEvent != null)
			{
				foreach (Delegate delegate485 in this.OnInsightsGetPendingOperationsRequestEvent.GetInvocationList())
				{
					if (delegate485.Target == instance)
					{
						this.OnInsightsGetPendingOperationsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<InsightsGetPendingOperationsRequest>)delegate485;
					}
				}
			}
			if (this.OnInsightsGetPendingOperationsResultEvent != null)
			{
				foreach (Delegate delegate486 in this.OnInsightsGetPendingOperationsResultEvent.GetInvocationList())
				{
					if (delegate486.Target == instance)
					{
						this.OnInsightsGetPendingOperationsResultEvent -= (PlayFabEvents.PlayFabResultEvent<InsightsGetPendingOperationsResponse>)delegate486;
					}
				}
			}
			if (this.OnInsightsSetPerformanceRequestEvent != null)
			{
				foreach (Delegate delegate487 in this.OnInsightsSetPerformanceRequestEvent.GetInvocationList())
				{
					if (delegate487.Target == instance)
					{
						this.OnInsightsSetPerformanceRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<InsightsSetPerformanceRequest>)delegate487;
					}
				}
			}
			if (this.OnInsightsSetPerformanceResultEvent != null)
			{
				foreach (Delegate delegate488 in this.OnInsightsSetPerformanceResultEvent.GetInvocationList())
				{
					if (delegate488.Target == instance)
					{
						this.OnInsightsSetPerformanceResultEvent -= (PlayFabEvents.PlayFabResultEvent<InsightsOperationResponse>)delegate488;
					}
				}
			}
			if (this.OnInsightsSetStorageRetentionRequestEvent != null)
			{
				foreach (Delegate delegate489 in this.OnInsightsSetStorageRetentionRequestEvent.GetInvocationList())
				{
					if (delegate489.Target == instance)
					{
						this.OnInsightsSetStorageRetentionRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<InsightsSetStorageRetentionRequest>)delegate489;
					}
				}
			}
			if (this.OnInsightsSetStorageRetentionResultEvent != null)
			{
				foreach (Delegate delegate490 in this.OnInsightsSetStorageRetentionResultEvent.GetInvocationList())
				{
					if (delegate490.Target == instance)
					{
						this.OnInsightsSetStorageRetentionResultEvent -= (PlayFabEvents.PlayFabResultEvent<InsightsOperationResponse>)delegate490;
					}
				}
			}
			if (this.OnGroupsAcceptGroupApplicationRequestEvent != null)
			{
				foreach (Delegate delegate491 in this.OnGroupsAcceptGroupApplicationRequestEvent.GetInvocationList())
				{
					if (delegate491.Target == instance)
					{
						this.OnGroupsAcceptGroupApplicationRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AcceptGroupApplicationRequest>)delegate491;
					}
				}
			}
			if (this.OnGroupsAcceptGroupApplicationResultEvent != null)
			{
				foreach (Delegate delegate492 in this.OnGroupsAcceptGroupApplicationResultEvent.GetInvocationList())
				{
					if (delegate492.Target == instance)
					{
						this.OnGroupsAcceptGroupApplicationResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse>)delegate492;
					}
				}
			}
			if (this.OnGroupsAcceptGroupInvitationRequestEvent != null)
			{
				foreach (Delegate delegate493 in this.OnGroupsAcceptGroupInvitationRequestEvent.GetInvocationList())
				{
					if (delegate493.Target == instance)
					{
						this.OnGroupsAcceptGroupInvitationRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AcceptGroupInvitationRequest>)delegate493;
					}
				}
			}
			if (this.OnGroupsAcceptGroupInvitationResultEvent != null)
			{
				foreach (Delegate delegate494 in this.OnGroupsAcceptGroupInvitationResultEvent.GetInvocationList())
				{
					if (delegate494.Target == instance)
					{
						this.OnGroupsAcceptGroupInvitationResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse>)delegate494;
					}
				}
			}
			if (this.OnGroupsAddMembersRequestEvent != null)
			{
				foreach (Delegate delegate495 in this.OnGroupsAddMembersRequestEvent.GetInvocationList())
				{
					if (delegate495.Target == instance)
					{
						this.OnGroupsAddMembersRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<AddMembersRequest>)delegate495;
					}
				}
			}
			if (this.OnGroupsAddMembersResultEvent != null)
			{
				foreach (Delegate delegate496 in this.OnGroupsAddMembersResultEvent.GetInvocationList())
				{
					if (delegate496.Target == instance)
					{
						this.OnGroupsAddMembersResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse>)delegate496;
					}
				}
			}
			if (this.OnGroupsApplyToGroupRequestEvent != null)
			{
				foreach (Delegate delegate497 in this.OnGroupsApplyToGroupRequestEvent.GetInvocationList())
				{
					if (delegate497.Target == instance)
					{
						this.OnGroupsApplyToGroupRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ApplyToGroupRequest>)delegate497;
					}
				}
			}
			if (this.OnGroupsApplyToGroupResultEvent != null)
			{
				foreach (Delegate delegate498 in this.OnGroupsApplyToGroupResultEvent.GetInvocationList())
				{
					if (delegate498.Target == instance)
					{
						this.OnGroupsApplyToGroupResultEvent -= (PlayFabEvents.PlayFabResultEvent<ApplyToGroupResponse>)delegate498;
					}
				}
			}
			if (this.OnGroupsBlockEntityRequestEvent != null)
			{
				foreach (Delegate delegate499 in this.OnGroupsBlockEntityRequestEvent.GetInvocationList())
				{
					if (delegate499.Target == instance)
					{
						this.OnGroupsBlockEntityRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<BlockEntityRequest>)delegate499;
					}
				}
			}
			if (this.OnGroupsBlockEntityResultEvent != null)
			{
				foreach (Delegate delegate500 in this.OnGroupsBlockEntityResultEvent.GetInvocationList())
				{
					if (delegate500.Target == instance)
					{
						this.OnGroupsBlockEntityResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse>)delegate500;
					}
				}
			}
			if (this.OnGroupsChangeMemberRoleRequestEvent != null)
			{
				foreach (Delegate delegate501 in this.OnGroupsChangeMemberRoleRequestEvent.GetInvocationList())
				{
					if (delegate501.Target == instance)
					{
						this.OnGroupsChangeMemberRoleRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ChangeMemberRoleRequest>)delegate501;
					}
				}
			}
			if (this.OnGroupsChangeMemberRoleResultEvent != null)
			{
				foreach (Delegate delegate502 in this.OnGroupsChangeMemberRoleResultEvent.GetInvocationList())
				{
					if (delegate502.Target == instance)
					{
						this.OnGroupsChangeMemberRoleResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse>)delegate502;
					}
				}
			}
			if (this.OnGroupsCreateGroupRequestEvent != null)
			{
				foreach (Delegate delegate503 in this.OnGroupsCreateGroupRequestEvent.GetInvocationList())
				{
					if (delegate503.Target == instance)
					{
						this.OnGroupsCreateGroupRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateGroupRequest>)delegate503;
					}
				}
			}
			if (this.OnGroupsCreateGroupResultEvent != null)
			{
				foreach (Delegate delegate504 in this.OnGroupsCreateGroupResultEvent.GetInvocationList())
				{
					if (delegate504.Target == instance)
					{
						this.OnGroupsCreateGroupResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateGroupResponse>)delegate504;
					}
				}
			}
			if (this.OnGroupsCreateRoleRequestEvent != null)
			{
				foreach (Delegate delegate505 in this.OnGroupsCreateRoleRequestEvent.GetInvocationList())
				{
					if (delegate505.Target == instance)
					{
						this.OnGroupsCreateRoleRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateGroupRoleRequest>)delegate505;
					}
				}
			}
			if (this.OnGroupsCreateRoleResultEvent != null)
			{
				foreach (Delegate delegate506 in this.OnGroupsCreateRoleResultEvent.GetInvocationList())
				{
					if (delegate506.Target == instance)
					{
						this.OnGroupsCreateRoleResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateGroupRoleResponse>)delegate506;
					}
				}
			}
			if (this.OnGroupsDeleteGroupRequestEvent != null)
			{
				foreach (Delegate delegate507 in this.OnGroupsDeleteGroupRequestEvent.GetInvocationList())
				{
					if (delegate507.Target == instance)
					{
						this.OnGroupsDeleteGroupRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteGroupRequest>)delegate507;
					}
				}
			}
			if (this.OnGroupsDeleteGroupResultEvent != null)
			{
				foreach (Delegate delegate508 in this.OnGroupsDeleteGroupResultEvent.GetInvocationList())
				{
					if (delegate508.Target == instance)
					{
						this.OnGroupsDeleteGroupResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse>)delegate508;
					}
				}
			}
			if (this.OnGroupsDeleteRoleRequestEvent != null)
			{
				foreach (Delegate delegate509 in this.OnGroupsDeleteRoleRequestEvent.GetInvocationList())
				{
					if (delegate509.Target == instance)
					{
						this.OnGroupsDeleteRoleRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteRoleRequest>)delegate509;
					}
				}
			}
			if (this.OnGroupsDeleteRoleResultEvent != null)
			{
				foreach (Delegate delegate510 in this.OnGroupsDeleteRoleResultEvent.GetInvocationList())
				{
					if (delegate510.Target == instance)
					{
						this.OnGroupsDeleteRoleResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse>)delegate510;
					}
				}
			}
			if (this.OnGroupsGetGroupRequestEvent != null)
			{
				foreach (Delegate delegate511 in this.OnGroupsGetGroupRequestEvent.GetInvocationList())
				{
					if (delegate511.Target == instance)
					{
						this.OnGroupsGetGroupRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetGroupRequest>)delegate511;
					}
				}
			}
			if (this.OnGroupsGetGroupResultEvent != null)
			{
				foreach (Delegate delegate512 in this.OnGroupsGetGroupResultEvent.GetInvocationList())
				{
					if (delegate512.Target == instance)
					{
						this.OnGroupsGetGroupResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetGroupResponse>)delegate512;
					}
				}
			}
			if (this.OnGroupsInviteToGroupRequestEvent != null)
			{
				foreach (Delegate delegate513 in this.OnGroupsInviteToGroupRequestEvent.GetInvocationList())
				{
					if (delegate513.Target == instance)
					{
						this.OnGroupsInviteToGroupRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<InviteToGroupRequest>)delegate513;
					}
				}
			}
			if (this.OnGroupsInviteToGroupResultEvent != null)
			{
				foreach (Delegate delegate514 in this.OnGroupsInviteToGroupResultEvent.GetInvocationList())
				{
					if (delegate514.Target == instance)
					{
						this.OnGroupsInviteToGroupResultEvent -= (PlayFabEvents.PlayFabResultEvent<InviteToGroupResponse>)delegate514;
					}
				}
			}
			if (this.OnGroupsIsMemberRequestEvent != null)
			{
				foreach (Delegate delegate515 in this.OnGroupsIsMemberRequestEvent.GetInvocationList())
				{
					if (delegate515.Target == instance)
					{
						this.OnGroupsIsMemberRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<IsMemberRequest>)delegate515;
					}
				}
			}
			if (this.OnGroupsIsMemberResultEvent != null)
			{
				foreach (Delegate delegate516 in this.OnGroupsIsMemberResultEvent.GetInvocationList())
				{
					if (delegate516.Target == instance)
					{
						this.OnGroupsIsMemberResultEvent -= (PlayFabEvents.PlayFabResultEvent<IsMemberResponse>)delegate516;
					}
				}
			}
			if (this.OnGroupsListGroupApplicationsRequestEvent != null)
			{
				foreach (Delegate delegate517 in this.OnGroupsListGroupApplicationsRequestEvent.GetInvocationList())
				{
					if (delegate517.Target == instance)
					{
						this.OnGroupsListGroupApplicationsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListGroupApplicationsRequest>)delegate517;
					}
				}
			}
			if (this.OnGroupsListGroupApplicationsResultEvent != null)
			{
				foreach (Delegate delegate518 in this.OnGroupsListGroupApplicationsResultEvent.GetInvocationList())
				{
					if (delegate518.Target == instance)
					{
						this.OnGroupsListGroupApplicationsResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListGroupApplicationsResponse>)delegate518;
					}
				}
			}
			if (this.OnGroupsListGroupBlocksRequestEvent != null)
			{
				foreach (Delegate delegate519 in this.OnGroupsListGroupBlocksRequestEvent.GetInvocationList())
				{
					if (delegate519.Target == instance)
					{
						this.OnGroupsListGroupBlocksRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListGroupBlocksRequest>)delegate519;
					}
				}
			}
			if (this.OnGroupsListGroupBlocksResultEvent != null)
			{
				foreach (Delegate delegate520 in this.OnGroupsListGroupBlocksResultEvent.GetInvocationList())
				{
					if (delegate520.Target == instance)
					{
						this.OnGroupsListGroupBlocksResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListGroupBlocksResponse>)delegate520;
					}
				}
			}
			if (this.OnGroupsListGroupInvitationsRequestEvent != null)
			{
				foreach (Delegate delegate521 in this.OnGroupsListGroupInvitationsRequestEvent.GetInvocationList())
				{
					if (delegate521.Target == instance)
					{
						this.OnGroupsListGroupInvitationsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListGroupInvitationsRequest>)delegate521;
					}
				}
			}
			if (this.OnGroupsListGroupInvitationsResultEvent != null)
			{
				foreach (Delegate delegate522 in this.OnGroupsListGroupInvitationsResultEvent.GetInvocationList())
				{
					if (delegate522.Target == instance)
					{
						this.OnGroupsListGroupInvitationsResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListGroupInvitationsResponse>)delegate522;
					}
				}
			}
			if (this.OnGroupsListGroupMembersRequestEvent != null)
			{
				foreach (Delegate delegate523 in this.OnGroupsListGroupMembersRequestEvent.GetInvocationList())
				{
					if (delegate523.Target == instance)
					{
						this.OnGroupsListGroupMembersRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListGroupMembersRequest>)delegate523;
					}
				}
			}
			if (this.OnGroupsListGroupMembersResultEvent != null)
			{
				foreach (Delegate delegate524 in this.OnGroupsListGroupMembersResultEvent.GetInvocationList())
				{
					if (delegate524.Target == instance)
					{
						this.OnGroupsListGroupMembersResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListGroupMembersResponse>)delegate524;
					}
				}
			}
			if (this.OnGroupsListMembershipRequestEvent != null)
			{
				foreach (Delegate delegate525 in this.OnGroupsListMembershipRequestEvent.GetInvocationList())
				{
					if (delegate525.Target == instance)
					{
						this.OnGroupsListMembershipRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListMembershipRequest>)delegate525;
					}
				}
			}
			if (this.OnGroupsListMembershipResultEvent != null)
			{
				foreach (Delegate delegate526 in this.OnGroupsListMembershipResultEvent.GetInvocationList())
				{
					if (delegate526.Target == instance)
					{
						this.OnGroupsListMembershipResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListMembershipResponse>)delegate526;
					}
				}
			}
			if (this.OnGroupsListMembershipOpportunitiesRequestEvent != null)
			{
				foreach (Delegate delegate527 in this.OnGroupsListMembershipOpportunitiesRequestEvent.GetInvocationList())
				{
					if (delegate527.Target == instance)
					{
						this.OnGroupsListMembershipOpportunitiesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListMembershipOpportunitiesRequest>)delegate527;
					}
				}
			}
			if (this.OnGroupsListMembershipOpportunitiesResultEvent != null)
			{
				foreach (Delegate delegate528 in this.OnGroupsListMembershipOpportunitiesResultEvent.GetInvocationList())
				{
					if (delegate528.Target == instance)
					{
						this.OnGroupsListMembershipOpportunitiesResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListMembershipOpportunitiesResponse>)delegate528;
					}
				}
			}
			if (this.OnGroupsRemoveGroupApplicationRequestEvent != null)
			{
				foreach (Delegate delegate529 in this.OnGroupsRemoveGroupApplicationRequestEvent.GetInvocationList())
				{
					if (delegate529.Target == instance)
					{
						this.OnGroupsRemoveGroupApplicationRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RemoveGroupApplicationRequest>)delegate529;
					}
				}
			}
			if (this.OnGroupsRemoveGroupApplicationResultEvent != null)
			{
				foreach (Delegate delegate530 in this.OnGroupsRemoveGroupApplicationResultEvent.GetInvocationList())
				{
					if (delegate530.Target == instance)
					{
						this.OnGroupsRemoveGroupApplicationResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse>)delegate530;
					}
				}
			}
			if (this.OnGroupsRemoveGroupInvitationRequestEvent != null)
			{
				foreach (Delegate delegate531 in this.OnGroupsRemoveGroupInvitationRequestEvent.GetInvocationList())
				{
					if (delegate531.Target == instance)
					{
						this.OnGroupsRemoveGroupInvitationRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RemoveGroupInvitationRequest>)delegate531;
					}
				}
			}
			if (this.OnGroupsRemoveGroupInvitationResultEvent != null)
			{
				foreach (Delegate delegate532 in this.OnGroupsRemoveGroupInvitationResultEvent.GetInvocationList())
				{
					if (delegate532.Target == instance)
					{
						this.OnGroupsRemoveGroupInvitationResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse>)delegate532;
					}
				}
			}
			if (this.OnGroupsRemoveMembersRequestEvent != null)
			{
				foreach (Delegate delegate533 in this.OnGroupsRemoveMembersRequestEvent.GetInvocationList())
				{
					if (delegate533.Target == instance)
					{
						this.OnGroupsRemoveMembersRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RemoveMembersRequest>)delegate533;
					}
				}
			}
			if (this.OnGroupsRemoveMembersResultEvent != null)
			{
				foreach (Delegate delegate534 in this.OnGroupsRemoveMembersResultEvent.GetInvocationList())
				{
					if (delegate534.Target == instance)
					{
						this.OnGroupsRemoveMembersResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse>)delegate534;
					}
				}
			}
			if (this.OnGroupsUnblockEntityRequestEvent != null)
			{
				foreach (Delegate delegate535 in this.OnGroupsUnblockEntityRequestEvent.GetInvocationList())
				{
					if (delegate535.Target == instance)
					{
						this.OnGroupsUnblockEntityRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnblockEntityRequest>)delegate535;
					}
				}
			}
			if (this.OnGroupsUnblockEntityResultEvent != null)
			{
				foreach (Delegate delegate536 in this.OnGroupsUnblockEntityResultEvent.GetInvocationList())
				{
					if (delegate536.Target == instance)
					{
						this.OnGroupsUnblockEntityResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.GroupsModels.EmptyResponse>)delegate536;
					}
				}
			}
			if (this.OnGroupsUpdateGroupRequestEvent != null)
			{
				foreach (Delegate delegate537 in this.OnGroupsUpdateGroupRequestEvent.GetInvocationList())
				{
					if (delegate537.Target == instance)
					{
						this.OnGroupsUpdateGroupRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateGroupRequest>)delegate537;
					}
				}
			}
			if (this.OnGroupsUpdateGroupResultEvent != null)
			{
				foreach (Delegate delegate538 in this.OnGroupsUpdateGroupResultEvent.GetInvocationList())
				{
					if (delegate538.Target == instance)
					{
						this.OnGroupsUpdateGroupResultEvent -= (PlayFabEvents.PlayFabResultEvent<UpdateGroupResponse>)delegate538;
					}
				}
			}
			if (this.OnGroupsUpdateRoleRequestEvent != null)
			{
				foreach (Delegate delegate539 in this.OnGroupsUpdateRoleRequestEvent.GetInvocationList())
				{
					if (delegate539.Target == instance)
					{
						this.OnGroupsUpdateRoleRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateGroupRoleRequest>)delegate539;
					}
				}
			}
			if (this.OnGroupsUpdateRoleResultEvent != null)
			{
				foreach (Delegate delegate540 in this.OnGroupsUpdateRoleResultEvent.GetInvocationList())
				{
					if (delegate540.Target == instance)
					{
						this.OnGroupsUpdateRoleResultEvent -= (PlayFabEvents.PlayFabResultEvent<UpdateGroupRoleResponse>)delegate540;
					}
				}
			}
			if (this.OnLocalizationGetLanguageListRequestEvent != null)
			{
				foreach (Delegate delegate541 in this.OnLocalizationGetLanguageListRequestEvent.GetInvocationList())
				{
					if (delegate541.Target == instance)
					{
						this.OnLocalizationGetLanguageListRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetLanguageListRequest>)delegate541;
					}
				}
			}
			if (this.OnLocalizationGetLanguageListResultEvent != null)
			{
				foreach (Delegate delegate542 in this.OnLocalizationGetLanguageListResultEvent.GetInvocationList())
				{
					if (delegate542.Target == instance)
					{
						this.OnLocalizationGetLanguageListResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetLanguageListResponse>)delegate542;
					}
				}
			}
			if (this.OnMultiplayerCancelAllMatchmakingTicketsForPlayerRequestEvent != null)
			{
				foreach (Delegate delegate543 in this.OnMultiplayerCancelAllMatchmakingTicketsForPlayerRequestEvent.GetInvocationList())
				{
					if (delegate543.Target == instance)
					{
						this.OnMultiplayerCancelAllMatchmakingTicketsForPlayerRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CancelAllMatchmakingTicketsForPlayerRequest>)delegate543;
					}
				}
			}
			if (this.OnMultiplayerCancelAllMatchmakingTicketsForPlayerResultEvent != null)
			{
				foreach (Delegate delegate544 in this.OnMultiplayerCancelAllMatchmakingTicketsForPlayerResultEvent.GetInvocationList())
				{
					if (delegate544.Target == instance)
					{
						this.OnMultiplayerCancelAllMatchmakingTicketsForPlayerResultEvent -= (PlayFabEvents.PlayFabResultEvent<CancelAllMatchmakingTicketsForPlayerResult>)delegate544;
					}
				}
			}
			if (this.OnMultiplayerCancelAllServerBackfillTicketsForPlayerRequestEvent != null)
			{
				foreach (Delegate delegate545 in this.OnMultiplayerCancelAllServerBackfillTicketsForPlayerRequestEvent.GetInvocationList())
				{
					if (delegate545.Target == instance)
					{
						this.OnMultiplayerCancelAllServerBackfillTicketsForPlayerRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CancelAllServerBackfillTicketsForPlayerRequest>)delegate545;
					}
				}
			}
			if (this.OnMultiplayerCancelAllServerBackfillTicketsForPlayerResultEvent != null)
			{
				foreach (Delegate delegate546 in this.OnMultiplayerCancelAllServerBackfillTicketsForPlayerResultEvent.GetInvocationList())
				{
					if (delegate546.Target == instance)
					{
						this.OnMultiplayerCancelAllServerBackfillTicketsForPlayerResultEvent -= (PlayFabEvents.PlayFabResultEvent<CancelAllServerBackfillTicketsForPlayerResult>)delegate546;
					}
				}
			}
			if (this.OnMultiplayerCancelMatchmakingTicketRequestEvent != null)
			{
				foreach (Delegate delegate547 in this.OnMultiplayerCancelMatchmakingTicketRequestEvent.GetInvocationList())
				{
					if (delegate547.Target == instance)
					{
						this.OnMultiplayerCancelMatchmakingTicketRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CancelMatchmakingTicketRequest>)delegate547;
					}
				}
			}
			if (this.OnMultiplayerCancelMatchmakingTicketResultEvent != null)
			{
				foreach (Delegate delegate548 in this.OnMultiplayerCancelMatchmakingTicketResultEvent.GetInvocationList())
				{
					if (delegate548.Target == instance)
					{
						this.OnMultiplayerCancelMatchmakingTicketResultEvent -= (PlayFabEvents.PlayFabResultEvent<CancelMatchmakingTicketResult>)delegate548;
					}
				}
			}
			if (this.OnMultiplayerCancelServerBackfillTicketRequestEvent != null)
			{
				foreach (Delegate delegate549 in this.OnMultiplayerCancelServerBackfillTicketRequestEvent.GetInvocationList())
				{
					if (delegate549.Target == instance)
					{
						this.OnMultiplayerCancelServerBackfillTicketRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CancelServerBackfillTicketRequest>)delegate549;
					}
				}
			}
			if (this.OnMultiplayerCancelServerBackfillTicketResultEvent != null)
			{
				foreach (Delegate delegate550 in this.OnMultiplayerCancelServerBackfillTicketResultEvent.GetInvocationList())
				{
					if (delegate550.Target == instance)
					{
						this.OnMultiplayerCancelServerBackfillTicketResultEvent -= (PlayFabEvents.PlayFabResultEvent<CancelServerBackfillTicketResult>)delegate550;
					}
				}
			}
			if (this.OnMultiplayerCreateBuildAliasRequestEvent != null)
			{
				foreach (Delegate delegate551 in this.OnMultiplayerCreateBuildAliasRequestEvent.GetInvocationList())
				{
					if (delegate551.Target == instance)
					{
						this.OnMultiplayerCreateBuildAliasRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateBuildAliasRequest>)delegate551;
					}
				}
			}
			if (this.OnMultiplayerCreateBuildAliasResultEvent != null)
			{
				foreach (Delegate delegate552 in this.OnMultiplayerCreateBuildAliasResultEvent.GetInvocationList())
				{
					if (delegate552.Target == instance)
					{
						this.OnMultiplayerCreateBuildAliasResultEvent -= (PlayFabEvents.PlayFabResultEvent<BuildAliasDetailsResponse>)delegate552;
					}
				}
			}
			if (this.OnMultiplayerCreateBuildWithCustomContainerRequestEvent != null)
			{
				foreach (Delegate delegate553 in this.OnMultiplayerCreateBuildWithCustomContainerRequestEvent.GetInvocationList())
				{
					if (delegate553.Target == instance)
					{
						this.OnMultiplayerCreateBuildWithCustomContainerRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateBuildWithCustomContainerRequest>)delegate553;
					}
				}
			}
			if (this.OnMultiplayerCreateBuildWithCustomContainerResultEvent != null)
			{
				foreach (Delegate delegate554 in this.OnMultiplayerCreateBuildWithCustomContainerResultEvent.GetInvocationList())
				{
					if (delegate554.Target == instance)
					{
						this.OnMultiplayerCreateBuildWithCustomContainerResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateBuildWithCustomContainerResponse>)delegate554;
					}
				}
			}
			if (this.OnMultiplayerCreateBuildWithManagedContainerRequestEvent != null)
			{
				foreach (Delegate delegate555 in this.OnMultiplayerCreateBuildWithManagedContainerRequestEvent.GetInvocationList())
				{
					if (delegate555.Target == instance)
					{
						this.OnMultiplayerCreateBuildWithManagedContainerRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateBuildWithManagedContainerRequest>)delegate555;
					}
				}
			}
			if (this.OnMultiplayerCreateBuildWithManagedContainerResultEvent != null)
			{
				foreach (Delegate delegate556 in this.OnMultiplayerCreateBuildWithManagedContainerResultEvent.GetInvocationList())
				{
					if (delegate556.Target == instance)
					{
						this.OnMultiplayerCreateBuildWithManagedContainerResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateBuildWithManagedContainerResponse>)delegate556;
					}
				}
			}
			if (this.OnMultiplayerCreateBuildWithProcessBasedServerRequestEvent != null)
			{
				foreach (Delegate delegate557 in this.OnMultiplayerCreateBuildWithProcessBasedServerRequestEvent.GetInvocationList())
				{
					if (delegate557.Target == instance)
					{
						this.OnMultiplayerCreateBuildWithProcessBasedServerRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateBuildWithProcessBasedServerRequest>)delegate557;
					}
				}
			}
			if (this.OnMultiplayerCreateBuildWithProcessBasedServerResultEvent != null)
			{
				foreach (Delegate delegate558 in this.OnMultiplayerCreateBuildWithProcessBasedServerResultEvent.GetInvocationList())
				{
					if (delegate558.Target == instance)
					{
						this.OnMultiplayerCreateBuildWithProcessBasedServerResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateBuildWithProcessBasedServerResponse>)delegate558;
					}
				}
			}
			if (this.OnMultiplayerCreateLobbyRequestEvent != null)
			{
				foreach (Delegate delegate559 in this.OnMultiplayerCreateLobbyRequestEvent.GetInvocationList())
				{
					if (delegate559.Target == instance)
					{
						this.OnMultiplayerCreateLobbyRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateLobbyRequest>)delegate559;
					}
				}
			}
			if (this.OnMultiplayerCreateLobbyResultEvent != null)
			{
				foreach (Delegate delegate560 in this.OnMultiplayerCreateLobbyResultEvent.GetInvocationList())
				{
					if (delegate560.Target == instance)
					{
						this.OnMultiplayerCreateLobbyResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateLobbyResult>)delegate560;
					}
				}
			}
			if (this.OnMultiplayerCreateMatchmakingTicketRequestEvent != null)
			{
				foreach (Delegate delegate561 in this.OnMultiplayerCreateMatchmakingTicketRequestEvent.GetInvocationList())
				{
					if (delegate561.Target == instance)
					{
						this.OnMultiplayerCreateMatchmakingTicketRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateMatchmakingTicketRequest>)delegate561;
					}
				}
			}
			if (this.OnMultiplayerCreateMatchmakingTicketResultEvent != null)
			{
				foreach (Delegate delegate562 in this.OnMultiplayerCreateMatchmakingTicketResultEvent.GetInvocationList())
				{
					if (delegate562.Target == instance)
					{
						this.OnMultiplayerCreateMatchmakingTicketResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateMatchmakingTicketResult>)delegate562;
					}
				}
			}
			if (this.OnMultiplayerCreateRemoteUserRequestEvent != null)
			{
				foreach (Delegate delegate563 in this.OnMultiplayerCreateRemoteUserRequestEvent.GetInvocationList())
				{
					if (delegate563.Target == instance)
					{
						this.OnMultiplayerCreateRemoteUserRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateRemoteUserRequest>)delegate563;
					}
				}
			}
			if (this.OnMultiplayerCreateRemoteUserResultEvent != null)
			{
				foreach (Delegate delegate564 in this.OnMultiplayerCreateRemoteUserResultEvent.GetInvocationList())
				{
					if (delegate564.Target == instance)
					{
						this.OnMultiplayerCreateRemoteUserResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateRemoteUserResponse>)delegate564;
					}
				}
			}
			if (this.OnMultiplayerCreateServerBackfillTicketRequestEvent != null)
			{
				foreach (Delegate delegate565 in this.OnMultiplayerCreateServerBackfillTicketRequestEvent.GetInvocationList())
				{
					if (delegate565.Target == instance)
					{
						this.OnMultiplayerCreateServerBackfillTicketRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateServerBackfillTicketRequest>)delegate565;
					}
				}
			}
			if (this.OnMultiplayerCreateServerBackfillTicketResultEvent != null)
			{
				foreach (Delegate delegate566 in this.OnMultiplayerCreateServerBackfillTicketResultEvent.GetInvocationList())
				{
					if (delegate566.Target == instance)
					{
						this.OnMultiplayerCreateServerBackfillTicketResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateServerBackfillTicketResult>)delegate566;
					}
				}
			}
			if (this.OnMultiplayerCreateServerMatchmakingTicketRequestEvent != null)
			{
				foreach (Delegate delegate567 in this.OnMultiplayerCreateServerMatchmakingTicketRequestEvent.GetInvocationList())
				{
					if (delegate567.Target == instance)
					{
						this.OnMultiplayerCreateServerMatchmakingTicketRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateServerMatchmakingTicketRequest>)delegate567;
					}
				}
			}
			if (this.OnMultiplayerCreateServerMatchmakingTicketResultEvent != null)
			{
				foreach (Delegate delegate568 in this.OnMultiplayerCreateServerMatchmakingTicketResultEvent.GetInvocationList())
				{
					if (delegate568.Target == instance)
					{
						this.OnMultiplayerCreateServerMatchmakingTicketResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateMatchmakingTicketResult>)delegate568;
					}
				}
			}
			if (this.OnMultiplayerCreateTitleMultiplayerServersQuotaChangeRequestEvent != null)
			{
				foreach (Delegate delegate569 in this.OnMultiplayerCreateTitleMultiplayerServersQuotaChangeRequestEvent.GetInvocationList())
				{
					if (delegate569.Target == instance)
					{
						this.OnMultiplayerCreateTitleMultiplayerServersQuotaChangeRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<CreateTitleMultiplayerServersQuotaChangeRequest>)delegate569;
					}
				}
			}
			if (this.OnMultiplayerCreateTitleMultiplayerServersQuotaChangeResultEvent != null)
			{
				foreach (Delegate delegate570 in this.OnMultiplayerCreateTitleMultiplayerServersQuotaChangeResultEvent.GetInvocationList())
				{
					if (delegate570.Target == instance)
					{
						this.OnMultiplayerCreateTitleMultiplayerServersQuotaChangeResultEvent -= (PlayFabEvents.PlayFabResultEvent<CreateTitleMultiplayerServersQuotaChangeResponse>)delegate570;
					}
				}
			}
			if (this.OnMultiplayerDeleteAssetRequestEvent != null)
			{
				foreach (Delegate delegate571 in this.OnMultiplayerDeleteAssetRequestEvent.GetInvocationList())
				{
					if (delegate571.Target == instance)
					{
						this.OnMultiplayerDeleteAssetRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteAssetRequest>)delegate571;
					}
				}
			}
			if (this.OnMultiplayerDeleteAssetResultEvent != null)
			{
				foreach (Delegate delegate572 in this.OnMultiplayerDeleteAssetResultEvent.GetInvocationList())
				{
					if (delegate572.Target == instance)
					{
						this.OnMultiplayerDeleteAssetResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse>)delegate572;
					}
				}
			}
			if (this.OnMultiplayerDeleteBuildRequestEvent != null)
			{
				foreach (Delegate delegate573 in this.OnMultiplayerDeleteBuildRequestEvent.GetInvocationList())
				{
					if (delegate573.Target == instance)
					{
						this.OnMultiplayerDeleteBuildRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteBuildRequest>)delegate573;
					}
				}
			}
			if (this.OnMultiplayerDeleteBuildResultEvent != null)
			{
				foreach (Delegate delegate574 in this.OnMultiplayerDeleteBuildResultEvent.GetInvocationList())
				{
					if (delegate574.Target == instance)
					{
						this.OnMultiplayerDeleteBuildResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse>)delegate574;
					}
				}
			}
			if (this.OnMultiplayerDeleteBuildAliasRequestEvent != null)
			{
				foreach (Delegate delegate575 in this.OnMultiplayerDeleteBuildAliasRequestEvent.GetInvocationList())
				{
					if (delegate575.Target == instance)
					{
						this.OnMultiplayerDeleteBuildAliasRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteBuildAliasRequest>)delegate575;
					}
				}
			}
			if (this.OnMultiplayerDeleteBuildAliasResultEvent != null)
			{
				foreach (Delegate delegate576 in this.OnMultiplayerDeleteBuildAliasResultEvent.GetInvocationList())
				{
					if (delegate576.Target == instance)
					{
						this.OnMultiplayerDeleteBuildAliasResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse>)delegate576;
					}
				}
			}
			if (this.OnMultiplayerDeleteBuildRegionRequestEvent != null)
			{
				foreach (Delegate delegate577 in this.OnMultiplayerDeleteBuildRegionRequestEvent.GetInvocationList())
				{
					if (delegate577.Target == instance)
					{
						this.OnMultiplayerDeleteBuildRegionRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteBuildRegionRequest>)delegate577;
					}
				}
			}
			if (this.OnMultiplayerDeleteBuildRegionResultEvent != null)
			{
				foreach (Delegate delegate578 in this.OnMultiplayerDeleteBuildRegionResultEvent.GetInvocationList())
				{
					if (delegate578.Target == instance)
					{
						this.OnMultiplayerDeleteBuildRegionResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse>)delegate578;
					}
				}
			}
			if (this.OnMultiplayerDeleteCertificateRequestEvent != null)
			{
				foreach (Delegate delegate579 in this.OnMultiplayerDeleteCertificateRequestEvent.GetInvocationList())
				{
					if (delegate579.Target == instance)
					{
						this.OnMultiplayerDeleteCertificateRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteCertificateRequest>)delegate579;
					}
				}
			}
			if (this.OnMultiplayerDeleteCertificateResultEvent != null)
			{
				foreach (Delegate delegate580 in this.OnMultiplayerDeleteCertificateResultEvent.GetInvocationList())
				{
					if (delegate580.Target == instance)
					{
						this.OnMultiplayerDeleteCertificateResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse>)delegate580;
					}
				}
			}
			if (this.OnMultiplayerDeleteContainerImageRepositoryRequestEvent != null)
			{
				foreach (Delegate delegate581 in this.OnMultiplayerDeleteContainerImageRepositoryRequestEvent.GetInvocationList())
				{
					if (delegate581.Target == instance)
					{
						this.OnMultiplayerDeleteContainerImageRepositoryRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteContainerImageRequest>)delegate581;
					}
				}
			}
			if (this.OnMultiplayerDeleteContainerImageRepositoryResultEvent != null)
			{
				foreach (Delegate delegate582 in this.OnMultiplayerDeleteContainerImageRepositoryResultEvent.GetInvocationList())
				{
					if (delegate582.Target == instance)
					{
						this.OnMultiplayerDeleteContainerImageRepositoryResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse>)delegate582;
					}
				}
			}
			if (this.OnMultiplayerDeleteLobbyRequestEvent != null)
			{
				foreach (Delegate delegate583 in this.OnMultiplayerDeleteLobbyRequestEvent.GetInvocationList())
				{
					if (delegate583.Target == instance)
					{
						this.OnMultiplayerDeleteLobbyRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteLobbyRequest>)delegate583;
					}
				}
			}
			if (this.OnMultiplayerDeleteLobbyResultEvent != null)
			{
				foreach (Delegate delegate584 in this.OnMultiplayerDeleteLobbyResultEvent.GetInvocationList())
				{
					if (delegate584.Target == instance)
					{
						this.OnMultiplayerDeleteLobbyResultEvent -= (PlayFabEvents.PlayFabResultEvent<LobbyEmptyResult>)delegate584;
					}
				}
			}
			if (this.OnMultiplayerDeleteRemoteUserRequestEvent != null)
			{
				foreach (Delegate delegate585 in this.OnMultiplayerDeleteRemoteUserRequestEvent.GetInvocationList())
				{
					if (delegate585.Target == instance)
					{
						this.OnMultiplayerDeleteRemoteUserRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<DeleteRemoteUserRequest>)delegate585;
					}
				}
			}
			if (this.OnMultiplayerDeleteRemoteUserResultEvent != null)
			{
				foreach (Delegate delegate586 in this.OnMultiplayerDeleteRemoteUserResultEvent.GetInvocationList())
				{
					if (delegate586.Target == instance)
					{
						this.OnMultiplayerDeleteRemoteUserResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse>)delegate586;
					}
				}
			}
			if (this.OnMultiplayerEnableMultiplayerServersForTitleRequestEvent != null)
			{
				foreach (Delegate delegate587 in this.OnMultiplayerEnableMultiplayerServersForTitleRequestEvent.GetInvocationList())
				{
					if (delegate587.Target == instance)
					{
						this.OnMultiplayerEnableMultiplayerServersForTitleRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<EnableMultiplayerServersForTitleRequest>)delegate587;
					}
				}
			}
			if (this.OnMultiplayerEnableMultiplayerServersForTitleResultEvent != null)
			{
				foreach (Delegate delegate588 in this.OnMultiplayerEnableMultiplayerServersForTitleResultEvent.GetInvocationList())
				{
					if (delegate588.Target == instance)
					{
						this.OnMultiplayerEnableMultiplayerServersForTitleResultEvent -= (PlayFabEvents.PlayFabResultEvent<EnableMultiplayerServersForTitleResponse>)delegate588;
					}
				}
			}
			if (this.OnMultiplayerFindFriendLobbiesRequestEvent != null)
			{
				foreach (Delegate delegate589 in this.OnMultiplayerFindFriendLobbiesRequestEvent.GetInvocationList())
				{
					if (delegate589.Target == instance)
					{
						this.OnMultiplayerFindFriendLobbiesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<FindFriendLobbiesRequest>)delegate589;
					}
				}
			}
			if (this.OnMultiplayerFindFriendLobbiesResultEvent != null)
			{
				foreach (Delegate delegate590 in this.OnMultiplayerFindFriendLobbiesResultEvent.GetInvocationList())
				{
					if (delegate590.Target == instance)
					{
						this.OnMultiplayerFindFriendLobbiesResultEvent -= (PlayFabEvents.PlayFabResultEvent<FindFriendLobbiesResult>)delegate590;
					}
				}
			}
			if (this.OnMultiplayerFindLobbiesRequestEvent != null)
			{
				foreach (Delegate delegate591 in this.OnMultiplayerFindLobbiesRequestEvent.GetInvocationList())
				{
					if (delegate591.Target == instance)
					{
						this.OnMultiplayerFindLobbiesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<FindLobbiesRequest>)delegate591;
					}
				}
			}
			if (this.OnMultiplayerFindLobbiesResultEvent != null)
			{
				foreach (Delegate delegate592 in this.OnMultiplayerFindLobbiesResultEvent.GetInvocationList())
				{
					if (delegate592.Target == instance)
					{
						this.OnMultiplayerFindLobbiesResultEvent -= (PlayFabEvents.PlayFabResultEvent<FindLobbiesResult>)delegate592;
					}
				}
			}
			if (this.OnMultiplayerGetAssetDownloadUrlRequestEvent != null)
			{
				foreach (Delegate delegate593 in this.OnMultiplayerGetAssetDownloadUrlRequestEvent.GetInvocationList())
				{
					if (delegate593.Target == instance)
					{
						this.OnMultiplayerGetAssetDownloadUrlRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetAssetDownloadUrlRequest>)delegate593;
					}
				}
			}
			if (this.OnMultiplayerGetAssetDownloadUrlResultEvent != null)
			{
				foreach (Delegate delegate594 in this.OnMultiplayerGetAssetDownloadUrlResultEvent.GetInvocationList())
				{
					if (delegate594.Target == instance)
					{
						this.OnMultiplayerGetAssetDownloadUrlResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetAssetDownloadUrlResponse>)delegate594;
					}
				}
			}
			if (this.OnMultiplayerGetAssetUploadUrlRequestEvent != null)
			{
				foreach (Delegate delegate595 in this.OnMultiplayerGetAssetUploadUrlRequestEvent.GetInvocationList())
				{
					if (delegate595.Target == instance)
					{
						this.OnMultiplayerGetAssetUploadUrlRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetAssetUploadUrlRequest>)delegate595;
					}
				}
			}
			if (this.OnMultiplayerGetAssetUploadUrlResultEvent != null)
			{
				foreach (Delegate delegate596 in this.OnMultiplayerGetAssetUploadUrlResultEvent.GetInvocationList())
				{
					if (delegate596.Target == instance)
					{
						this.OnMultiplayerGetAssetUploadUrlResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetAssetUploadUrlResponse>)delegate596;
					}
				}
			}
			if (this.OnMultiplayerGetBuildRequestEvent != null)
			{
				foreach (Delegate delegate597 in this.OnMultiplayerGetBuildRequestEvent.GetInvocationList())
				{
					if (delegate597.Target == instance)
					{
						this.OnMultiplayerGetBuildRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetBuildRequest>)delegate597;
					}
				}
			}
			if (this.OnMultiplayerGetBuildResultEvent != null)
			{
				foreach (Delegate delegate598 in this.OnMultiplayerGetBuildResultEvent.GetInvocationList())
				{
					if (delegate598.Target == instance)
					{
						this.OnMultiplayerGetBuildResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetBuildResponse>)delegate598;
					}
				}
			}
			if (this.OnMultiplayerGetBuildAliasRequestEvent != null)
			{
				foreach (Delegate delegate599 in this.OnMultiplayerGetBuildAliasRequestEvent.GetInvocationList())
				{
					if (delegate599.Target == instance)
					{
						this.OnMultiplayerGetBuildAliasRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetBuildAliasRequest>)delegate599;
					}
				}
			}
			if (this.OnMultiplayerGetBuildAliasResultEvent != null)
			{
				foreach (Delegate delegate600 in this.OnMultiplayerGetBuildAliasResultEvent.GetInvocationList())
				{
					if (delegate600.Target == instance)
					{
						this.OnMultiplayerGetBuildAliasResultEvent -= (PlayFabEvents.PlayFabResultEvent<BuildAliasDetailsResponse>)delegate600;
					}
				}
			}
			if (this.OnMultiplayerGetContainerRegistryCredentialsRequestEvent != null)
			{
				foreach (Delegate delegate601 in this.OnMultiplayerGetContainerRegistryCredentialsRequestEvent.GetInvocationList())
				{
					if (delegate601.Target == instance)
					{
						this.OnMultiplayerGetContainerRegistryCredentialsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetContainerRegistryCredentialsRequest>)delegate601;
					}
				}
			}
			if (this.OnMultiplayerGetContainerRegistryCredentialsResultEvent != null)
			{
				foreach (Delegate delegate602 in this.OnMultiplayerGetContainerRegistryCredentialsResultEvent.GetInvocationList())
				{
					if (delegate602.Target == instance)
					{
						this.OnMultiplayerGetContainerRegistryCredentialsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetContainerRegistryCredentialsResponse>)delegate602;
					}
				}
			}
			if (this.OnMultiplayerGetLobbyRequestEvent != null)
			{
				foreach (Delegate delegate603 in this.OnMultiplayerGetLobbyRequestEvent.GetInvocationList())
				{
					if (delegate603.Target == instance)
					{
						this.OnMultiplayerGetLobbyRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetLobbyRequest>)delegate603;
					}
				}
			}
			if (this.OnMultiplayerGetLobbyResultEvent != null)
			{
				foreach (Delegate delegate604 in this.OnMultiplayerGetLobbyResultEvent.GetInvocationList())
				{
					if (delegate604.Target == instance)
					{
						this.OnMultiplayerGetLobbyResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetLobbyResult>)delegate604;
					}
				}
			}
			if (this.OnMultiplayerGetMatchRequestEvent != null)
			{
				foreach (Delegate delegate605 in this.OnMultiplayerGetMatchRequestEvent.GetInvocationList())
				{
					if (delegate605.Target == instance)
					{
						this.OnMultiplayerGetMatchRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetMatchRequest>)delegate605;
					}
				}
			}
			if (this.OnMultiplayerGetMatchResultEvent != null)
			{
				foreach (Delegate delegate606 in this.OnMultiplayerGetMatchResultEvent.GetInvocationList())
				{
					if (delegate606.Target == instance)
					{
						this.OnMultiplayerGetMatchResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetMatchResult>)delegate606;
					}
				}
			}
			if (this.OnMultiplayerGetMatchmakingQueueRequestEvent != null)
			{
				foreach (Delegate delegate607 in this.OnMultiplayerGetMatchmakingQueueRequestEvent.GetInvocationList())
				{
					if (delegate607.Target == instance)
					{
						this.OnMultiplayerGetMatchmakingQueueRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetMatchmakingQueueRequest>)delegate607;
					}
				}
			}
			if (this.OnMultiplayerGetMatchmakingQueueResultEvent != null)
			{
				foreach (Delegate delegate608 in this.OnMultiplayerGetMatchmakingQueueResultEvent.GetInvocationList())
				{
					if (delegate608.Target == instance)
					{
						this.OnMultiplayerGetMatchmakingQueueResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetMatchmakingQueueResult>)delegate608;
					}
				}
			}
			if (this.OnMultiplayerGetMatchmakingTicketRequestEvent != null)
			{
				foreach (Delegate delegate609 in this.OnMultiplayerGetMatchmakingTicketRequestEvent.GetInvocationList())
				{
					if (delegate609.Target == instance)
					{
						this.OnMultiplayerGetMatchmakingTicketRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetMatchmakingTicketRequest>)delegate609;
					}
				}
			}
			if (this.OnMultiplayerGetMatchmakingTicketResultEvent != null)
			{
				foreach (Delegate delegate610 in this.OnMultiplayerGetMatchmakingTicketResultEvent.GetInvocationList())
				{
					if (delegate610.Target == instance)
					{
						this.OnMultiplayerGetMatchmakingTicketResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetMatchmakingTicketResult>)delegate610;
					}
				}
			}
			if (this.OnMultiplayerGetMultiplayerServerDetailsRequestEvent != null)
			{
				foreach (Delegate delegate611 in this.OnMultiplayerGetMultiplayerServerDetailsRequestEvent.GetInvocationList())
				{
					if (delegate611.Target == instance)
					{
						this.OnMultiplayerGetMultiplayerServerDetailsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetMultiplayerServerDetailsRequest>)delegate611;
					}
				}
			}
			if (this.OnMultiplayerGetMultiplayerServerDetailsResultEvent != null)
			{
				foreach (Delegate delegate612 in this.OnMultiplayerGetMultiplayerServerDetailsResultEvent.GetInvocationList())
				{
					if (delegate612.Target == instance)
					{
						this.OnMultiplayerGetMultiplayerServerDetailsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetMultiplayerServerDetailsResponse>)delegate612;
					}
				}
			}
			if (this.OnMultiplayerGetMultiplayerServerLogsRequestEvent != null)
			{
				foreach (Delegate delegate613 in this.OnMultiplayerGetMultiplayerServerLogsRequestEvent.GetInvocationList())
				{
					if (delegate613.Target == instance)
					{
						this.OnMultiplayerGetMultiplayerServerLogsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetMultiplayerServerLogsRequest>)delegate613;
					}
				}
			}
			if (this.OnMultiplayerGetMultiplayerServerLogsResultEvent != null)
			{
				foreach (Delegate delegate614 in this.OnMultiplayerGetMultiplayerServerLogsResultEvent.GetInvocationList())
				{
					if (delegate614.Target == instance)
					{
						this.OnMultiplayerGetMultiplayerServerLogsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetMultiplayerServerLogsResponse>)delegate614;
					}
				}
			}
			if (this.OnMultiplayerGetMultiplayerSessionLogsBySessionIdRequestEvent != null)
			{
				foreach (Delegate delegate615 in this.OnMultiplayerGetMultiplayerSessionLogsBySessionIdRequestEvent.GetInvocationList())
				{
					if (delegate615.Target == instance)
					{
						this.OnMultiplayerGetMultiplayerSessionLogsBySessionIdRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetMultiplayerSessionLogsBySessionIdRequest>)delegate615;
					}
				}
			}
			if (this.OnMultiplayerGetMultiplayerSessionLogsBySessionIdResultEvent != null)
			{
				foreach (Delegate delegate616 in this.OnMultiplayerGetMultiplayerSessionLogsBySessionIdResultEvent.GetInvocationList())
				{
					if (delegate616.Target == instance)
					{
						this.OnMultiplayerGetMultiplayerSessionLogsBySessionIdResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetMultiplayerServerLogsResponse>)delegate616;
					}
				}
			}
			if (this.OnMultiplayerGetQueueStatisticsRequestEvent != null)
			{
				foreach (Delegate delegate617 in this.OnMultiplayerGetQueueStatisticsRequestEvent.GetInvocationList())
				{
					if (delegate617.Target == instance)
					{
						this.OnMultiplayerGetQueueStatisticsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetQueueStatisticsRequest>)delegate617;
					}
				}
			}
			if (this.OnMultiplayerGetQueueStatisticsResultEvent != null)
			{
				foreach (Delegate delegate618 in this.OnMultiplayerGetQueueStatisticsResultEvent.GetInvocationList())
				{
					if (delegate618.Target == instance)
					{
						this.OnMultiplayerGetQueueStatisticsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetQueueStatisticsResult>)delegate618;
					}
				}
			}
			if (this.OnMultiplayerGetRemoteLoginEndpointRequestEvent != null)
			{
				foreach (Delegate delegate619 in this.OnMultiplayerGetRemoteLoginEndpointRequestEvent.GetInvocationList())
				{
					if (delegate619.Target == instance)
					{
						this.OnMultiplayerGetRemoteLoginEndpointRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetRemoteLoginEndpointRequest>)delegate619;
					}
				}
			}
			if (this.OnMultiplayerGetRemoteLoginEndpointResultEvent != null)
			{
				foreach (Delegate delegate620 in this.OnMultiplayerGetRemoteLoginEndpointResultEvent.GetInvocationList())
				{
					if (delegate620.Target == instance)
					{
						this.OnMultiplayerGetRemoteLoginEndpointResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetRemoteLoginEndpointResponse>)delegate620;
					}
				}
			}
			if (this.OnMultiplayerGetServerBackfillTicketRequestEvent != null)
			{
				foreach (Delegate delegate621 in this.OnMultiplayerGetServerBackfillTicketRequestEvent.GetInvocationList())
				{
					if (delegate621.Target == instance)
					{
						this.OnMultiplayerGetServerBackfillTicketRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetServerBackfillTicketRequest>)delegate621;
					}
				}
			}
			if (this.OnMultiplayerGetServerBackfillTicketResultEvent != null)
			{
				foreach (Delegate delegate622 in this.OnMultiplayerGetServerBackfillTicketResultEvent.GetInvocationList())
				{
					if (delegate622.Target == instance)
					{
						this.OnMultiplayerGetServerBackfillTicketResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetServerBackfillTicketResult>)delegate622;
					}
				}
			}
			if (this.OnMultiplayerGetTitleEnabledForMultiplayerServersStatusRequestEvent != null)
			{
				foreach (Delegate delegate623 in this.OnMultiplayerGetTitleEnabledForMultiplayerServersStatusRequestEvent.GetInvocationList())
				{
					if (delegate623.Target == instance)
					{
						this.OnMultiplayerGetTitleEnabledForMultiplayerServersStatusRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetTitleEnabledForMultiplayerServersStatusRequest>)delegate623;
					}
				}
			}
			if (this.OnMultiplayerGetTitleEnabledForMultiplayerServersStatusResultEvent != null)
			{
				foreach (Delegate delegate624 in this.OnMultiplayerGetTitleEnabledForMultiplayerServersStatusResultEvent.GetInvocationList())
				{
					if (delegate624.Target == instance)
					{
						this.OnMultiplayerGetTitleEnabledForMultiplayerServersStatusResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetTitleEnabledForMultiplayerServersStatusResponse>)delegate624;
					}
				}
			}
			if (this.OnMultiplayerGetTitleMultiplayerServersQuotaChangeRequestEvent != null)
			{
				foreach (Delegate delegate625 in this.OnMultiplayerGetTitleMultiplayerServersQuotaChangeRequestEvent.GetInvocationList())
				{
					if (delegate625.Target == instance)
					{
						this.OnMultiplayerGetTitleMultiplayerServersQuotaChangeRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetTitleMultiplayerServersQuotaChangeRequest>)delegate625;
					}
				}
			}
			if (this.OnMultiplayerGetTitleMultiplayerServersQuotaChangeResultEvent != null)
			{
				foreach (Delegate delegate626 in this.OnMultiplayerGetTitleMultiplayerServersQuotaChangeResultEvent.GetInvocationList())
				{
					if (delegate626.Target == instance)
					{
						this.OnMultiplayerGetTitleMultiplayerServersQuotaChangeResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetTitleMultiplayerServersQuotaChangeResponse>)delegate626;
					}
				}
			}
			if (this.OnMultiplayerGetTitleMultiplayerServersQuotasRequestEvent != null)
			{
				foreach (Delegate delegate627 in this.OnMultiplayerGetTitleMultiplayerServersQuotasRequestEvent.GetInvocationList())
				{
					if (delegate627.Target == instance)
					{
						this.OnMultiplayerGetTitleMultiplayerServersQuotasRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetTitleMultiplayerServersQuotasRequest>)delegate627;
					}
				}
			}
			if (this.OnMultiplayerGetTitleMultiplayerServersQuotasResultEvent != null)
			{
				foreach (Delegate delegate628 in this.OnMultiplayerGetTitleMultiplayerServersQuotasResultEvent.GetInvocationList())
				{
					if (delegate628.Target == instance)
					{
						this.OnMultiplayerGetTitleMultiplayerServersQuotasResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetTitleMultiplayerServersQuotasResponse>)delegate628;
					}
				}
			}
			if (this.OnMultiplayerInviteToLobbyRequestEvent != null)
			{
				foreach (Delegate delegate629 in this.OnMultiplayerInviteToLobbyRequestEvent.GetInvocationList())
				{
					if (delegate629.Target == instance)
					{
						this.OnMultiplayerInviteToLobbyRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<InviteToLobbyRequest>)delegate629;
					}
				}
			}
			if (this.OnMultiplayerInviteToLobbyResultEvent != null)
			{
				foreach (Delegate delegate630 in this.OnMultiplayerInviteToLobbyResultEvent.GetInvocationList())
				{
					if (delegate630.Target == instance)
					{
						this.OnMultiplayerInviteToLobbyResultEvent -= (PlayFabEvents.PlayFabResultEvent<LobbyEmptyResult>)delegate630;
					}
				}
			}
			if (this.OnMultiplayerJoinArrangedLobbyRequestEvent != null)
			{
				foreach (Delegate delegate631 in this.OnMultiplayerJoinArrangedLobbyRequestEvent.GetInvocationList())
				{
					if (delegate631.Target == instance)
					{
						this.OnMultiplayerJoinArrangedLobbyRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<JoinArrangedLobbyRequest>)delegate631;
					}
				}
			}
			if (this.OnMultiplayerJoinArrangedLobbyResultEvent != null)
			{
				foreach (Delegate delegate632 in this.OnMultiplayerJoinArrangedLobbyResultEvent.GetInvocationList())
				{
					if (delegate632.Target == instance)
					{
						this.OnMultiplayerJoinArrangedLobbyResultEvent -= (PlayFabEvents.PlayFabResultEvent<JoinLobbyResult>)delegate632;
					}
				}
			}
			if (this.OnMultiplayerJoinLobbyRequestEvent != null)
			{
				foreach (Delegate delegate633 in this.OnMultiplayerJoinLobbyRequestEvent.GetInvocationList())
				{
					if (delegate633.Target == instance)
					{
						this.OnMultiplayerJoinLobbyRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<JoinLobbyRequest>)delegate633;
					}
				}
			}
			if (this.OnMultiplayerJoinLobbyResultEvent != null)
			{
				foreach (Delegate delegate634 in this.OnMultiplayerJoinLobbyResultEvent.GetInvocationList())
				{
					if (delegate634.Target == instance)
					{
						this.OnMultiplayerJoinLobbyResultEvent -= (PlayFabEvents.PlayFabResultEvent<JoinLobbyResult>)delegate634;
					}
				}
			}
			if (this.OnMultiplayerJoinMatchmakingTicketRequestEvent != null)
			{
				foreach (Delegate delegate635 in this.OnMultiplayerJoinMatchmakingTicketRequestEvent.GetInvocationList())
				{
					if (delegate635.Target == instance)
					{
						this.OnMultiplayerJoinMatchmakingTicketRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<JoinMatchmakingTicketRequest>)delegate635;
					}
				}
			}
			if (this.OnMultiplayerJoinMatchmakingTicketResultEvent != null)
			{
				foreach (Delegate delegate636 in this.OnMultiplayerJoinMatchmakingTicketResultEvent.GetInvocationList())
				{
					if (delegate636.Target == instance)
					{
						this.OnMultiplayerJoinMatchmakingTicketResultEvent -= (PlayFabEvents.PlayFabResultEvent<JoinMatchmakingTicketResult>)delegate636;
					}
				}
			}
			if (this.OnMultiplayerLeaveLobbyRequestEvent != null)
			{
				foreach (Delegate delegate637 in this.OnMultiplayerLeaveLobbyRequestEvent.GetInvocationList())
				{
					if (delegate637.Target == instance)
					{
						this.OnMultiplayerLeaveLobbyRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<LeaveLobbyRequest>)delegate637;
					}
				}
			}
			if (this.OnMultiplayerLeaveLobbyResultEvent != null)
			{
				foreach (Delegate delegate638 in this.OnMultiplayerLeaveLobbyResultEvent.GetInvocationList())
				{
					if (delegate638.Target == instance)
					{
						this.OnMultiplayerLeaveLobbyResultEvent -= (PlayFabEvents.PlayFabResultEvent<LobbyEmptyResult>)delegate638;
					}
				}
			}
			if (this.OnMultiplayerListArchivedMultiplayerServersRequestEvent != null)
			{
				foreach (Delegate delegate639 in this.OnMultiplayerListArchivedMultiplayerServersRequestEvent.GetInvocationList())
				{
					if (delegate639.Target == instance)
					{
						this.OnMultiplayerListArchivedMultiplayerServersRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListMultiplayerServersRequest>)delegate639;
					}
				}
			}
			if (this.OnMultiplayerListArchivedMultiplayerServersResultEvent != null)
			{
				foreach (Delegate delegate640 in this.OnMultiplayerListArchivedMultiplayerServersResultEvent.GetInvocationList())
				{
					if (delegate640.Target == instance)
					{
						this.OnMultiplayerListArchivedMultiplayerServersResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListMultiplayerServersResponse>)delegate640;
					}
				}
			}
			if (this.OnMultiplayerListAssetSummariesRequestEvent != null)
			{
				foreach (Delegate delegate641 in this.OnMultiplayerListAssetSummariesRequestEvent.GetInvocationList())
				{
					if (delegate641.Target == instance)
					{
						this.OnMultiplayerListAssetSummariesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListAssetSummariesRequest>)delegate641;
					}
				}
			}
			if (this.OnMultiplayerListAssetSummariesResultEvent != null)
			{
				foreach (Delegate delegate642 in this.OnMultiplayerListAssetSummariesResultEvent.GetInvocationList())
				{
					if (delegate642.Target == instance)
					{
						this.OnMultiplayerListAssetSummariesResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListAssetSummariesResponse>)delegate642;
					}
				}
			}
			if (this.OnMultiplayerListBuildAliasesRequestEvent != null)
			{
				foreach (Delegate delegate643 in this.OnMultiplayerListBuildAliasesRequestEvent.GetInvocationList())
				{
					if (delegate643.Target == instance)
					{
						this.OnMultiplayerListBuildAliasesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListBuildAliasesRequest>)delegate643;
					}
				}
			}
			if (this.OnMultiplayerListBuildAliasesResultEvent != null)
			{
				foreach (Delegate delegate644 in this.OnMultiplayerListBuildAliasesResultEvent.GetInvocationList())
				{
					if (delegate644.Target == instance)
					{
						this.OnMultiplayerListBuildAliasesResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListBuildAliasesResponse>)delegate644;
					}
				}
			}
			if (this.OnMultiplayerListBuildSummariesV2RequestEvent != null)
			{
				foreach (Delegate delegate645 in this.OnMultiplayerListBuildSummariesV2RequestEvent.GetInvocationList())
				{
					if (delegate645.Target == instance)
					{
						this.OnMultiplayerListBuildSummariesV2RequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListBuildSummariesRequest>)delegate645;
					}
				}
			}
			if (this.OnMultiplayerListBuildSummariesV2ResultEvent != null)
			{
				foreach (Delegate delegate646 in this.OnMultiplayerListBuildSummariesV2ResultEvent.GetInvocationList())
				{
					if (delegate646.Target == instance)
					{
						this.OnMultiplayerListBuildSummariesV2ResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListBuildSummariesResponse>)delegate646;
					}
				}
			}
			if (this.OnMultiplayerListCertificateSummariesRequestEvent != null)
			{
				foreach (Delegate delegate647 in this.OnMultiplayerListCertificateSummariesRequestEvent.GetInvocationList())
				{
					if (delegate647.Target == instance)
					{
						this.OnMultiplayerListCertificateSummariesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListCertificateSummariesRequest>)delegate647;
					}
				}
			}
			if (this.OnMultiplayerListCertificateSummariesResultEvent != null)
			{
				foreach (Delegate delegate648 in this.OnMultiplayerListCertificateSummariesResultEvent.GetInvocationList())
				{
					if (delegate648.Target == instance)
					{
						this.OnMultiplayerListCertificateSummariesResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListCertificateSummariesResponse>)delegate648;
					}
				}
			}
			if (this.OnMultiplayerListContainerImagesRequestEvent != null)
			{
				foreach (Delegate delegate649 in this.OnMultiplayerListContainerImagesRequestEvent.GetInvocationList())
				{
					if (delegate649.Target == instance)
					{
						this.OnMultiplayerListContainerImagesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListContainerImagesRequest>)delegate649;
					}
				}
			}
			if (this.OnMultiplayerListContainerImagesResultEvent != null)
			{
				foreach (Delegate delegate650 in this.OnMultiplayerListContainerImagesResultEvent.GetInvocationList())
				{
					if (delegate650.Target == instance)
					{
						this.OnMultiplayerListContainerImagesResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListContainerImagesResponse>)delegate650;
					}
				}
			}
			if (this.OnMultiplayerListContainerImageTagsRequestEvent != null)
			{
				foreach (Delegate delegate651 in this.OnMultiplayerListContainerImageTagsRequestEvent.GetInvocationList())
				{
					if (delegate651.Target == instance)
					{
						this.OnMultiplayerListContainerImageTagsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListContainerImageTagsRequest>)delegate651;
					}
				}
			}
			if (this.OnMultiplayerListContainerImageTagsResultEvent != null)
			{
				foreach (Delegate delegate652 in this.OnMultiplayerListContainerImageTagsResultEvent.GetInvocationList())
				{
					if (delegate652.Target == instance)
					{
						this.OnMultiplayerListContainerImageTagsResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListContainerImageTagsResponse>)delegate652;
					}
				}
			}
			if (this.OnMultiplayerListMatchmakingQueuesRequestEvent != null)
			{
				foreach (Delegate delegate653 in this.OnMultiplayerListMatchmakingQueuesRequestEvent.GetInvocationList())
				{
					if (delegate653.Target == instance)
					{
						this.OnMultiplayerListMatchmakingQueuesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListMatchmakingQueuesRequest>)delegate653;
					}
				}
			}
			if (this.OnMultiplayerListMatchmakingQueuesResultEvent != null)
			{
				foreach (Delegate delegate654 in this.OnMultiplayerListMatchmakingQueuesResultEvent.GetInvocationList())
				{
					if (delegate654.Target == instance)
					{
						this.OnMultiplayerListMatchmakingQueuesResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListMatchmakingQueuesResult>)delegate654;
					}
				}
			}
			if (this.OnMultiplayerListMatchmakingTicketsForPlayerRequestEvent != null)
			{
				foreach (Delegate delegate655 in this.OnMultiplayerListMatchmakingTicketsForPlayerRequestEvent.GetInvocationList())
				{
					if (delegate655.Target == instance)
					{
						this.OnMultiplayerListMatchmakingTicketsForPlayerRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListMatchmakingTicketsForPlayerRequest>)delegate655;
					}
				}
			}
			if (this.OnMultiplayerListMatchmakingTicketsForPlayerResultEvent != null)
			{
				foreach (Delegate delegate656 in this.OnMultiplayerListMatchmakingTicketsForPlayerResultEvent.GetInvocationList())
				{
					if (delegate656.Target == instance)
					{
						this.OnMultiplayerListMatchmakingTicketsForPlayerResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListMatchmakingTicketsForPlayerResult>)delegate656;
					}
				}
			}
			if (this.OnMultiplayerListMultiplayerServersRequestEvent != null)
			{
				foreach (Delegate delegate657 in this.OnMultiplayerListMultiplayerServersRequestEvent.GetInvocationList())
				{
					if (delegate657.Target == instance)
					{
						this.OnMultiplayerListMultiplayerServersRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListMultiplayerServersRequest>)delegate657;
					}
				}
			}
			if (this.OnMultiplayerListMultiplayerServersResultEvent != null)
			{
				foreach (Delegate delegate658 in this.OnMultiplayerListMultiplayerServersResultEvent.GetInvocationList())
				{
					if (delegate658.Target == instance)
					{
						this.OnMultiplayerListMultiplayerServersResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListMultiplayerServersResponse>)delegate658;
					}
				}
			}
			if (this.OnMultiplayerListPartyQosServersRequestEvent != null)
			{
				foreach (Delegate delegate659 in this.OnMultiplayerListPartyQosServersRequestEvent.GetInvocationList())
				{
					if (delegate659.Target == instance)
					{
						this.OnMultiplayerListPartyQosServersRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListPartyQosServersRequest>)delegate659;
					}
				}
			}
			if (this.OnMultiplayerListPartyQosServersResultEvent != null)
			{
				foreach (Delegate delegate660 in this.OnMultiplayerListPartyQosServersResultEvent.GetInvocationList())
				{
					if (delegate660.Target == instance)
					{
						this.OnMultiplayerListPartyQosServersResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListPartyQosServersResponse>)delegate660;
					}
				}
			}
			if (this.OnMultiplayerListQosServersForTitleRequestEvent != null)
			{
				foreach (Delegate delegate661 in this.OnMultiplayerListQosServersForTitleRequestEvent.GetInvocationList())
				{
					if (delegate661.Target == instance)
					{
						this.OnMultiplayerListQosServersForTitleRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListQosServersForTitleRequest>)delegate661;
					}
				}
			}
			if (this.OnMultiplayerListQosServersForTitleResultEvent != null)
			{
				foreach (Delegate delegate662 in this.OnMultiplayerListQosServersForTitleResultEvent.GetInvocationList())
				{
					if (delegate662.Target == instance)
					{
						this.OnMultiplayerListQosServersForTitleResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListQosServersForTitleResponse>)delegate662;
					}
				}
			}
			if (this.OnMultiplayerListServerBackfillTicketsForPlayerRequestEvent != null)
			{
				foreach (Delegate delegate663 in this.OnMultiplayerListServerBackfillTicketsForPlayerRequestEvent.GetInvocationList())
				{
					if (delegate663.Target == instance)
					{
						this.OnMultiplayerListServerBackfillTicketsForPlayerRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListServerBackfillTicketsForPlayerRequest>)delegate663;
					}
				}
			}
			if (this.OnMultiplayerListServerBackfillTicketsForPlayerResultEvent != null)
			{
				foreach (Delegate delegate664 in this.OnMultiplayerListServerBackfillTicketsForPlayerResultEvent.GetInvocationList())
				{
					if (delegate664.Target == instance)
					{
						this.OnMultiplayerListServerBackfillTicketsForPlayerResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListServerBackfillTicketsForPlayerResult>)delegate664;
					}
				}
			}
			if (this.OnMultiplayerListTitleMultiplayerServersQuotaChangesRequestEvent != null)
			{
				foreach (Delegate delegate665 in this.OnMultiplayerListTitleMultiplayerServersQuotaChangesRequestEvent.GetInvocationList())
				{
					if (delegate665.Target == instance)
					{
						this.OnMultiplayerListTitleMultiplayerServersQuotaChangesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListTitleMultiplayerServersQuotaChangesRequest>)delegate665;
					}
				}
			}
			if (this.OnMultiplayerListTitleMultiplayerServersQuotaChangesResultEvent != null)
			{
				foreach (Delegate delegate666 in this.OnMultiplayerListTitleMultiplayerServersQuotaChangesResultEvent.GetInvocationList())
				{
					if (delegate666.Target == instance)
					{
						this.OnMultiplayerListTitleMultiplayerServersQuotaChangesResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListTitleMultiplayerServersQuotaChangesResponse>)delegate666;
					}
				}
			}
			if (this.OnMultiplayerListVirtualMachineSummariesRequestEvent != null)
			{
				foreach (Delegate delegate667 in this.OnMultiplayerListVirtualMachineSummariesRequestEvent.GetInvocationList())
				{
					if (delegate667.Target == instance)
					{
						this.OnMultiplayerListVirtualMachineSummariesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ListVirtualMachineSummariesRequest>)delegate667;
					}
				}
			}
			if (this.OnMultiplayerListVirtualMachineSummariesResultEvent != null)
			{
				foreach (Delegate delegate668 in this.OnMultiplayerListVirtualMachineSummariesResultEvent.GetInvocationList())
				{
					if (delegate668.Target == instance)
					{
						this.OnMultiplayerListVirtualMachineSummariesResultEvent -= (PlayFabEvents.PlayFabResultEvent<ListVirtualMachineSummariesResponse>)delegate668;
					}
				}
			}
			if (this.OnMultiplayerRemoveMatchmakingQueueRequestEvent != null)
			{
				foreach (Delegate delegate669 in this.OnMultiplayerRemoveMatchmakingQueueRequestEvent.GetInvocationList())
				{
					if (delegate669.Target == instance)
					{
						this.OnMultiplayerRemoveMatchmakingQueueRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RemoveMatchmakingQueueRequest>)delegate669;
					}
				}
			}
			if (this.OnMultiplayerRemoveMatchmakingQueueResultEvent != null)
			{
				foreach (Delegate delegate670 in this.OnMultiplayerRemoveMatchmakingQueueResultEvent.GetInvocationList())
				{
					if (delegate670.Target == instance)
					{
						this.OnMultiplayerRemoveMatchmakingQueueResultEvent -= (PlayFabEvents.PlayFabResultEvent<RemoveMatchmakingQueueResult>)delegate670;
					}
				}
			}
			if (this.OnMultiplayerRemoveMemberRequestEvent != null)
			{
				foreach (Delegate delegate671 in this.OnMultiplayerRemoveMemberRequestEvent.GetInvocationList())
				{
					if (delegate671.Target == instance)
					{
						this.OnMultiplayerRemoveMemberRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RemoveMemberFromLobbyRequest>)delegate671;
					}
				}
			}
			if (this.OnMultiplayerRemoveMemberResultEvent != null)
			{
				foreach (Delegate delegate672 in this.OnMultiplayerRemoveMemberResultEvent.GetInvocationList())
				{
					if (delegate672.Target == instance)
					{
						this.OnMultiplayerRemoveMemberResultEvent -= (PlayFabEvents.PlayFabResultEvent<LobbyEmptyResult>)delegate672;
					}
				}
			}
			if (this.OnMultiplayerRequestMultiplayerServerRequestEvent != null)
			{
				foreach (Delegate delegate673 in this.OnMultiplayerRequestMultiplayerServerRequestEvent.GetInvocationList())
				{
					if (delegate673.Target == instance)
					{
						this.OnMultiplayerRequestMultiplayerServerRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RequestMultiplayerServerRequest>)delegate673;
					}
				}
			}
			if (this.OnMultiplayerRequestMultiplayerServerResultEvent != null)
			{
				foreach (Delegate delegate674 in this.OnMultiplayerRequestMultiplayerServerResultEvent.GetInvocationList())
				{
					if (delegate674.Target == instance)
					{
						this.OnMultiplayerRequestMultiplayerServerResultEvent -= (PlayFabEvents.PlayFabResultEvent<RequestMultiplayerServerResponse>)delegate674;
					}
				}
			}
			if (this.OnMultiplayerRolloverContainerRegistryCredentialsRequestEvent != null)
			{
				foreach (Delegate delegate675 in this.OnMultiplayerRolloverContainerRegistryCredentialsRequestEvent.GetInvocationList())
				{
					if (delegate675.Target == instance)
					{
						this.OnMultiplayerRolloverContainerRegistryCredentialsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<RolloverContainerRegistryCredentialsRequest>)delegate675;
					}
				}
			}
			if (this.OnMultiplayerRolloverContainerRegistryCredentialsResultEvent != null)
			{
				foreach (Delegate delegate676 in this.OnMultiplayerRolloverContainerRegistryCredentialsResultEvent.GetInvocationList())
				{
					if (delegate676.Target == instance)
					{
						this.OnMultiplayerRolloverContainerRegistryCredentialsResultEvent -= (PlayFabEvents.PlayFabResultEvent<RolloverContainerRegistryCredentialsResponse>)delegate676;
					}
				}
			}
			if (this.OnMultiplayerSetMatchmakingQueueRequestEvent != null)
			{
				foreach (Delegate delegate677 in this.OnMultiplayerSetMatchmakingQueueRequestEvent.GetInvocationList())
				{
					if (delegate677.Target == instance)
					{
						this.OnMultiplayerSetMatchmakingQueueRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SetMatchmakingQueueRequest>)delegate677;
					}
				}
			}
			if (this.OnMultiplayerSetMatchmakingQueueResultEvent != null)
			{
				foreach (Delegate delegate678 in this.OnMultiplayerSetMatchmakingQueueResultEvent.GetInvocationList())
				{
					if (delegate678.Target == instance)
					{
						this.OnMultiplayerSetMatchmakingQueueResultEvent -= (PlayFabEvents.PlayFabResultEvent<SetMatchmakingQueueResult>)delegate678;
					}
				}
			}
			if (this.OnMultiplayerShutdownMultiplayerServerRequestEvent != null)
			{
				foreach (Delegate delegate679 in this.OnMultiplayerShutdownMultiplayerServerRequestEvent.GetInvocationList())
				{
					if (delegate679.Target == instance)
					{
						this.OnMultiplayerShutdownMultiplayerServerRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<ShutdownMultiplayerServerRequest>)delegate679;
					}
				}
			}
			if (this.OnMultiplayerShutdownMultiplayerServerResultEvent != null)
			{
				foreach (Delegate delegate680 in this.OnMultiplayerShutdownMultiplayerServerResultEvent.GetInvocationList())
				{
					if (delegate680.Target == instance)
					{
						this.OnMultiplayerShutdownMultiplayerServerResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse>)delegate680;
					}
				}
			}
			if (this.OnMultiplayerSubscribeToLobbyResourceRequestEvent != null)
			{
				foreach (Delegate delegate681 in this.OnMultiplayerSubscribeToLobbyResourceRequestEvent.GetInvocationList())
				{
					if (delegate681.Target == instance)
					{
						this.OnMultiplayerSubscribeToLobbyResourceRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SubscribeToLobbyResourceRequest>)delegate681;
					}
				}
			}
			if (this.OnMultiplayerSubscribeToLobbyResourceResultEvent != null)
			{
				foreach (Delegate delegate682 in this.OnMultiplayerSubscribeToLobbyResourceResultEvent.GetInvocationList())
				{
					if (delegate682.Target == instance)
					{
						this.OnMultiplayerSubscribeToLobbyResourceResultEvent -= (PlayFabEvents.PlayFabResultEvent<SubscribeToLobbyResourceResult>)delegate682;
					}
				}
			}
			if (this.OnMultiplayerSubscribeToMatchmakingResourceRequestEvent != null)
			{
				foreach (Delegate delegate683 in this.OnMultiplayerSubscribeToMatchmakingResourceRequestEvent.GetInvocationList())
				{
					if (delegate683.Target == instance)
					{
						this.OnMultiplayerSubscribeToMatchmakingResourceRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SubscribeToMatchResourceRequest>)delegate683;
					}
				}
			}
			if (this.OnMultiplayerSubscribeToMatchmakingResourceResultEvent != null)
			{
				foreach (Delegate delegate684 in this.OnMultiplayerSubscribeToMatchmakingResourceResultEvent.GetInvocationList())
				{
					if (delegate684.Target == instance)
					{
						this.OnMultiplayerSubscribeToMatchmakingResourceResultEvent -= (PlayFabEvents.PlayFabResultEvent<SubscribeToMatchResourceResult>)delegate684;
					}
				}
			}
			if (this.OnMultiplayerUnsubscribeFromLobbyResourceRequestEvent != null)
			{
				foreach (Delegate delegate685 in this.OnMultiplayerUnsubscribeFromLobbyResourceRequestEvent.GetInvocationList())
				{
					if (delegate685.Target == instance)
					{
						this.OnMultiplayerUnsubscribeFromLobbyResourceRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnsubscribeFromLobbyResourceRequest>)delegate685;
					}
				}
			}
			if (this.OnMultiplayerUnsubscribeFromLobbyResourceResultEvent != null)
			{
				foreach (Delegate delegate686 in this.OnMultiplayerUnsubscribeFromLobbyResourceResultEvent.GetInvocationList())
				{
					if (delegate686.Target == instance)
					{
						this.OnMultiplayerUnsubscribeFromLobbyResourceResultEvent -= (PlayFabEvents.PlayFabResultEvent<LobbyEmptyResult>)delegate686;
					}
				}
			}
			if (this.OnMultiplayerUnsubscribeFromMatchmakingResourceRequestEvent != null)
			{
				foreach (Delegate delegate687 in this.OnMultiplayerUnsubscribeFromMatchmakingResourceRequestEvent.GetInvocationList())
				{
					if (delegate687.Target == instance)
					{
						this.OnMultiplayerUnsubscribeFromMatchmakingResourceRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UnsubscribeFromMatchResourceRequest>)delegate687;
					}
				}
			}
			if (this.OnMultiplayerUnsubscribeFromMatchmakingResourceResultEvent != null)
			{
				foreach (Delegate delegate688 in this.OnMultiplayerUnsubscribeFromMatchmakingResourceResultEvent.GetInvocationList())
				{
					if (delegate688.Target == instance)
					{
						this.OnMultiplayerUnsubscribeFromMatchmakingResourceResultEvent -= (PlayFabEvents.PlayFabResultEvent<UnsubscribeFromMatchResourceResult>)delegate688;
					}
				}
			}
			if (this.OnMultiplayerUntagContainerImageRequestEvent != null)
			{
				foreach (Delegate delegate689 in this.OnMultiplayerUntagContainerImageRequestEvent.GetInvocationList())
				{
					if (delegate689.Target == instance)
					{
						this.OnMultiplayerUntagContainerImageRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UntagContainerImageRequest>)delegate689;
					}
				}
			}
			if (this.OnMultiplayerUntagContainerImageResultEvent != null)
			{
				foreach (Delegate delegate690 in this.OnMultiplayerUntagContainerImageResultEvent.GetInvocationList())
				{
					if (delegate690.Target == instance)
					{
						this.OnMultiplayerUntagContainerImageResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse>)delegate690;
					}
				}
			}
			if (this.OnMultiplayerUpdateBuildAliasRequestEvent != null)
			{
				foreach (Delegate delegate691 in this.OnMultiplayerUpdateBuildAliasRequestEvent.GetInvocationList())
				{
					if (delegate691.Target == instance)
					{
						this.OnMultiplayerUpdateBuildAliasRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateBuildAliasRequest>)delegate691;
					}
				}
			}
			if (this.OnMultiplayerUpdateBuildAliasResultEvent != null)
			{
				foreach (Delegate delegate692 in this.OnMultiplayerUpdateBuildAliasResultEvent.GetInvocationList())
				{
					if (delegate692.Target == instance)
					{
						this.OnMultiplayerUpdateBuildAliasResultEvent -= (PlayFabEvents.PlayFabResultEvent<BuildAliasDetailsResponse>)delegate692;
					}
				}
			}
			if (this.OnMultiplayerUpdateBuildNameRequestEvent != null)
			{
				foreach (Delegate delegate693 in this.OnMultiplayerUpdateBuildNameRequestEvent.GetInvocationList())
				{
					if (delegate693.Target == instance)
					{
						this.OnMultiplayerUpdateBuildNameRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateBuildNameRequest>)delegate693;
					}
				}
			}
			if (this.OnMultiplayerUpdateBuildNameResultEvent != null)
			{
				foreach (Delegate delegate694 in this.OnMultiplayerUpdateBuildNameResultEvent.GetInvocationList())
				{
					if (delegate694.Target == instance)
					{
						this.OnMultiplayerUpdateBuildNameResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse>)delegate694;
					}
				}
			}
			if (this.OnMultiplayerUpdateBuildRegionRequestEvent != null)
			{
				foreach (Delegate delegate695 in this.OnMultiplayerUpdateBuildRegionRequestEvent.GetInvocationList())
				{
					if (delegate695.Target == instance)
					{
						this.OnMultiplayerUpdateBuildRegionRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateBuildRegionRequest>)delegate695;
					}
				}
			}
			if (this.OnMultiplayerUpdateBuildRegionResultEvent != null)
			{
				foreach (Delegate delegate696 in this.OnMultiplayerUpdateBuildRegionResultEvent.GetInvocationList())
				{
					if (delegate696.Target == instance)
					{
						this.OnMultiplayerUpdateBuildRegionResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse>)delegate696;
					}
				}
			}
			if (this.OnMultiplayerUpdateBuildRegionsRequestEvent != null)
			{
				foreach (Delegate delegate697 in this.OnMultiplayerUpdateBuildRegionsRequestEvent.GetInvocationList())
				{
					if (delegate697.Target == instance)
					{
						this.OnMultiplayerUpdateBuildRegionsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateBuildRegionsRequest>)delegate697;
					}
				}
			}
			if (this.OnMultiplayerUpdateBuildRegionsResultEvent != null)
			{
				foreach (Delegate delegate698 in this.OnMultiplayerUpdateBuildRegionsResultEvent.GetInvocationList())
				{
					if (delegate698.Target == instance)
					{
						this.OnMultiplayerUpdateBuildRegionsResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse>)delegate698;
					}
				}
			}
			if (this.OnMultiplayerUpdateLobbyRequestEvent != null)
			{
				foreach (Delegate delegate699 in this.OnMultiplayerUpdateLobbyRequestEvent.GetInvocationList())
				{
					if (delegate699.Target == instance)
					{
						this.OnMultiplayerUpdateLobbyRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UpdateLobbyRequest>)delegate699;
					}
				}
			}
			if (this.OnMultiplayerUpdateLobbyResultEvent != null)
			{
				foreach (Delegate delegate700 in this.OnMultiplayerUpdateLobbyResultEvent.GetInvocationList())
				{
					if (delegate700.Target == instance)
					{
						this.OnMultiplayerUpdateLobbyResultEvent -= (PlayFabEvents.PlayFabResultEvent<LobbyEmptyResult>)delegate700;
					}
				}
			}
			if (this.OnMultiplayerUploadCertificateRequestEvent != null)
			{
				foreach (Delegate delegate701 in this.OnMultiplayerUploadCertificateRequestEvent.GetInvocationList())
				{
					if (delegate701.Target == instance)
					{
						this.OnMultiplayerUploadCertificateRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<UploadCertificateRequest>)delegate701;
					}
				}
			}
			if (this.OnMultiplayerUploadCertificateResultEvent != null)
			{
				foreach (Delegate delegate702 in this.OnMultiplayerUploadCertificateResultEvent.GetInvocationList())
				{
					if (delegate702.Target == instance)
					{
						this.OnMultiplayerUploadCertificateResultEvent -= (PlayFabEvents.PlayFabResultEvent<PlayFab.MultiplayerModels.EmptyResponse>)delegate702;
					}
				}
			}
			if (this.OnProfilesGetGlobalPolicyRequestEvent != null)
			{
				foreach (Delegate delegate703 in this.OnProfilesGetGlobalPolicyRequestEvent.GetInvocationList())
				{
					if (delegate703.Target == instance)
					{
						this.OnProfilesGetGlobalPolicyRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetGlobalPolicyRequest>)delegate703;
					}
				}
			}
			if (this.OnProfilesGetGlobalPolicyResultEvent != null)
			{
				foreach (Delegate delegate704 in this.OnProfilesGetGlobalPolicyResultEvent.GetInvocationList())
				{
					if (delegate704.Target == instance)
					{
						this.OnProfilesGetGlobalPolicyResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetGlobalPolicyResponse>)delegate704;
					}
				}
			}
			if (this.OnProfilesGetProfileRequestEvent != null)
			{
				foreach (Delegate delegate705 in this.OnProfilesGetProfileRequestEvent.GetInvocationList())
				{
					if (delegate705.Target == instance)
					{
						this.OnProfilesGetProfileRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetEntityProfileRequest>)delegate705;
					}
				}
			}
			if (this.OnProfilesGetProfileResultEvent != null)
			{
				foreach (Delegate delegate706 in this.OnProfilesGetProfileResultEvent.GetInvocationList())
				{
					if (delegate706.Target == instance)
					{
						this.OnProfilesGetProfileResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetEntityProfileResponse>)delegate706;
					}
				}
			}
			if (this.OnProfilesGetProfilesRequestEvent != null)
			{
				foreach (Delegate delegate707 in this.OnProfilesGetProfilesRequestEvent.GetInvocationList())
				{
					if (delegate707.Target == instance)
					{
						this.OnProfilesGetProfilesRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetEntityProfilesRequest>)delegate707;
					}
				}
			}
			if (this.OnProfilesGetProfilesResultEvent != null)
			{
				foreach (Delegate delegate708 in this.OnProfilesGetProfilesResultEvent.GetInvocationList())
				{
					if (delegate708.Target == instance)
					{
						this.OnProfilesGetProfilesResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetEntityProfilesResponse>)delegate708;
					}
				}
			}
			if (this.OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsRequestEvent != null)
			{
				foreach (Delegate delegate709 in this.OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsRequestEvent.GetInvocationList())
				{
					if (delegate709.Target == instance)
					{
						this.OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<GetTitlePlayersFromMasterPlayerAccountIdsRequest>)delegate709;
					}
				}
			}
			if (this.OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsResultEvent != null)
			{
				foreach (Delegate delegate710 in this.OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsResultEvent.GetInvocationList())
				{
					if (delegate710.Target == instance)
					{
						this.OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsResultEvent -= (PlayFabEvents.PlayFabResultEvent<GetTitlePlayersFromMasterPlayerAccountIdsResponse>)delegate710;
					}
				}
			}
			if (this.OnProfilesSetGlobalPolicyRequestEvent != null)
			{
				foreach (Delegate delegate711 in this.OnProfilesSetGlobalPolicyRequestEvent.GetInvocationList())
				{
					if (delegate711.Target == instance)
					{
						this.OnProfilesSetGlobalPolicyRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SetGlobalPolicyRequest>)delegate711;
					}
				}
			}
			if (this.OnProfilesSetGlobalPolicyResultEvent != null)
			{
				foreach (Delegate delegate712 in this.OnProfilesSetGlobalPolicyResultEvent.GetInvocationList())
				{
					if (delegate712.Target == instance)
					{
						this.OnProfilesSetGlobalPolicyResultEvent -= (PlayFabEvents.PlayFabResultEvent<SetGlobalPolicyResponse>)delegate712;
					}
				}
			}
			if (this.OnProfilesSetProfileLanguageRequestEvent != null)
			{
				foreach (Delegate delegate713 in this.OnProfilesSetProfileLanguageRequestEvent.GetInvocationList())
				{
					if (delegate713.Target == instance)
					{
						this.OnProfilesSetProfileLanguageRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SetProfileLanguageRequest>)delegate713;
					}
				}
			}
			if (this.OnProfilesSetProfileLanguageResultEvent != null)
			{
				foreach (Delegate delegate714 in this.OnProfilesSetProfileLanguageResultEvent.GetInvocationList())
				{
					if (delegate714.Target == instance)
					{
						this.OnProfilesSetProfileLanguageResultEvent -= (PlayFabEvents.PlayFabResultEvent<SetProfileLanguageResponse>)delegate714;
					}
				}
			}
			if (this.OnProfilesSetProfilePolicyRequestEvent != null)
			{
				foreach (Delegate delegate715 in this.OnProfilesSetProfilePolicyRequestEvent.GetInvocationList())
				{
					if (delegate715.Target == instance)
					{
						this.OnProfilesSetProfilePolicyRequestEvent -= (PlayFabEvents.PlayFabRequestEvent<SetEntityProfilePolicyRequest>)delegate715;
					}
				}
			}
			if (this.OnProfilesSetProfilePolicyResultEvent != null)
			{
				foreach (Delegate delegate716 in this.OnProfilesSetProfilePolicyResultEvent.GetInvocationList())
				{
					if (delegate716.Target == instance)
					{
						this.OnProfilesSetProfilePolicyResultEvent -= (PlayFabEvents.PlayFabResultEvent<SetEntityProfilePolicyResponse>)delegate716;
					}
				}
			}
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0003874F File Offset: 0x0003694F
		private void OnProcessingErrorEvent(PlayFabRequestCommon request, PlayFabError error)
		{
			if (PlayFabEvents._instance.OnGlobalErrorEvent != null)
			{
				PlayFabEvents._instance.OnGlobalErrorEvent(request, error);
			}
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x00038770 File Offset: 0x00036970
		private void OnProcessingEvent(ApiProcessingEventArgs e)
		{
			if (e.EventType == ApiProcessingEventType.Pre)
			{
				Type type = e.Request.GetType();
				if (type == typeof(AcceptTradeRequest) && PlayFabEvents._instance.OnAcceptTradeRequestEvent != null)
				{
					PlayFabEvents._instance.OnAcceptTradeRequestEvent((AcceptTradeRequest)e.Request);
					return;
				}
				if (type == typeof(AddFriendRequest) && PlayFabEvents._instance.OnAddFriendRequestEvent != null)
				{
					PlayFabEvents._instance.OnAddFriendRequestEvent((AddFriendRequest)e.Request);
					return;
				}
				if (type == typeof(AddGenericIDRequest) && PlayFabEvents._instance.OnAddGenericIDRequestEvent != null)
				{
					PlayFabEvents._instance.OnAddGenericIDRequestEvent((AddGenericIDRequest)e.Request);
					return;
				}
				if (type == typeof(AddOrUpdateContactEmailRequest) && PlayFabEvents._instance.OnAddOrUpdateContactEmailRequestEvent != null)
				{
					PlayFabEvents._instance.OnAddOrUpdateContactEmailRequestEvent((AddOrUpdateContactEmailRequest)e.Request);
					return;
				}
				if (type == typeof(AddSharedGroupMembersRequest) && PlayFabEvents._instance.OnAddSharedGroupMembersRequestEvent != null)
				{
					PlayFabEvents._instance.OnAddSharedGroupMembersRequestEvent((AddSharedGroupMembersRequest)e.Request);
					return;
				}
				if (type == typeof(AddUsernamePasswordRequest) && PlayFabEvents._instance.OnAddUsernamePasswordRequestEvent != null)
				{
					PlayFabEvents._instance.OnAddUsernamePasswordRequestEvent((AddUsernamePasswordRequest)e.Request);
					return;
				}
				if (type == typeof(AddUserVirtualCurrencyRequest) && PlayFabEvents._instance.OnAddUserVirtualCurrencyRequestEvent != null)
				{
					PlayFabEvents._instance.OnAddUserVirtualCurrencyRequestEvent((AddUserVirtualCurrencyRequest)e.Request);
					return;
				}
				if (type == typeof(AndroidDevicePushNotificationRegistrationRequest) && PlayFabEvents._instance.OnAndroidDevicePushNotificationRegistrationRequestEvent != null)
				{
					PlayFabEvents._instance.OnAndroidDevicePushNotificationRegistrationRequestEvent((AndroidDevicePushNotificationRegistrationRequest)e.Request);
					return;
				}
				if (type == typeof(AttributeInstallRequest) && PlayFabEvents._instance.OnAttributeInstallRequestEvent != null)
				{
					PlayFabEvents._instance.OnAttributeInstallRequestEvent((AttributeInstallRequest)e.Request);
					return;
				}
				if (type == typeof(CancelTradeRequest) && PlayFabEvents._instance.OnCancelTradeRequestEvent != null)
				{
					PlayFabEvents._instance.OnCancelTradeRequestEvent((CancelTradeRequest)e.Request);
					return;
				}
				if (type == typeof(ConfirmPurchaseRequest) && PlayFabEvents._instance.OnConfirmPurchaseRequestEvent != null)
				{
					PlayFabEvents._instance.OnConfirmPurchaseRequestEvent((ConfirmPurchaseRequest)e.Request);
					return;
				}
				if (type == typeof(ConsumeItemRequest) && PlayFabEvents._instance.OnConsumeItemRequestEvent != null)
				{
					PlayFabEvents._instance.OnConsumeItemRequestEvent((ConsumeItemRequest)e.Request);
					return;
				}
				if (type == typeof(ConsumeMicrosoftStoreEntitlementsRequest) && PlayFabEvents._instance.OnConsumeMicrosoftStoreEntitlementsRequestEvent != null)
				{
					PlayFabEvents._instance.OnConsumeMicrosoftStoreEntitlementsRequestEvent((ConsumeMicrosoftStoreEntitlementsRequest)e.Request);
					return;
				}
				if (type == typeof(ConsumePS5EntitlementsRequest) && PlayFabEvents._instance.OnConsumePS5EntitlementsRequestEvent != null)
				{
					PlayFabEvents._instance.OnConsumePS5EntitlementsRequestEvent((ConsumePS5EntitlementsRequest)e.Request);
					return;
				}
				if (type == typeof(ConsumePSNEntitlementsRequest) && PlayFabEvents._instance.OnConsumePSNEntitlementsRequestEvent != null)
				{
					PlayFabEvents._instance.OnConsumePSNEntitlementsRequestEvent((ConsumePSNEntitlementsRequest)e.Request);
					return;
				}
				if (type == typeof(ConsumeXboxEntitlementsRequest) && PlayFabEvents._instance.OnConsumeXboxEntitlementsRequestEvent != null)
				{
					PlayFabEvents._instance.OnConsumeXboxEntitlementsRequestEvent((ConsumeXboxEntitlementsRequest)e.Request);
					return;
				}
				if (type == typeof(CreateSharedGroupRequest) && PlayFabEvents._instance.OnCreateSharedGroupRequestEvent != null)
				{
					PlayFabEvents._instance.OnCreateSharedGroupRequestEvent((CreateSharedGroupRequest)e.Request);
					return;
				}
				if (type == typeof(ExecuteCloudScriptRequest) && PlayFabEvents._instance.OnExecuteCloudScriptRequestEvent != null)
				{
					PlayFabEvents._instance.OnExecuteCloudScriptRequestEvent((ExecuteCloudScriptRequest)e.Request);
					return;
				}
				if (type == typeof(GetAccountInfoRequest) && PlayFabEvents._instance.OnGetAccountInfoRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetAccountInfoRequestEvent((GetAccountInfoRequest)e.Request);
					return;
				}
				if (type == typeof(GetAdPlacementsRequest) && PlayFabEvents._instance.OnGetAdPlacementsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetAdPlacementsRequestEvent((GetAdPlacementsRequest)e.Request);
					return;
				}
				if (type == typeof(ListUsersCharactersRequest) && PlayFabEvents._instance.OnGetAllUsersCharactersRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetAllUsersCharactersRequestEvent((ListUsersCharactersRequest)e.Request);
					return;
				}
				if (type == typeof(GetCatalogItemsRequest) && PlayFabEvents._instance.OnGetCatalogItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetCatalogItemsRequestEvent((GetCatalogItemsRequest)e.Request);
					return;
				}
				if (type == typeof(GetCharacterDataRequest) && PlayFabEvents._instance.OnGetCharacterDataRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetCharacterDataRequestEvent((GetCharacterDataRequest)e.Request);
					return;
				}
				if (type == typeof(GetCharacterInventoryRequest) && PlayFabEvents._instance.OnGetCharacterInventoryRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetCharacterInventoryRequestEvent((GetCharacterInventoryRequest)e.Request);
					return;
				}
				if (type == typeof(GetCharacterLeaderboardRequest) && PlayFabEvents._instance.OnGetCharacterLeaderboardRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetCharacterLeaderboardRequestEvent((GetCharacterLeaderboardRequest)e.Request);
					return;
				}
				if (type == typeof(GetCharacterDataRequest) && PlayFabEvents._instance.OnGetCharacterReadOnlyDataRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetCharacterReadOnlyDataRequestEvent((GetCharacterDataRequest)e.Request);
					return;
				}
				if (type == typeof(GetCharacterStatisticsRequest) && PlayFabEvents._instance.OnGetCharacterStatisticsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetCharacterStatisticsRequestEvent((GetCharacterStatisticsRequest)e.Request);
					return;
				}
				if (type == typeof(GetContentDownloadUrlRequest) && PlayFabEvents._instance.OnGetContentDownloadUrlRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetContentDownloadUrlRequestEvent((GetContentDownloadUrlRequest)e.Request);
					return;
				}
				if (type == typeof(CurrentGamesRequest) && PlayFabEvents._instance.OnGetCurrentGamesRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetCurrentGamesRequestEvent((CurrentGamesRequest)e.Request);
					return;
				}
				if (type == typeof(GetFriendLeaderboardRequest) && PlayFabEvents._instance.OnGetFriendLeaderboardRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetFriendLeaderboardRequestEvent((GetFriendLeaderboardRequest)e.Request);
					return;
				}
				if (type == typeof(GetFriendLeaderboardAroundPlayerRequest) && PlayFabEvents._instance.OnGetFriendLeaderboardAroundPlayerRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetFriendLeaderboardAroundPlayerRequestEvent((GetFriendLeaderboardAroundPlayerRequest)e.Request);
					return;
				}
				if (type == typeof(GetFriendsListRequest) && PlayFabEvents._instance.OnGetFriendsListRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetFriendsListRequestEvent((GetFriendsListRequest)e.Request);
					return;
				}
				if (type == typeof(GameServerRegionsRequest) && PlayFabEvents._instance.OnGetGameServerRegionsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetGameServerRegionsRequestEvent((GameServerRegionsRequest)e.Request);
					return;
				}
				if (type == typeof(GetLeaderboardRequest) && PlayFabEvents._instance.OnGetLeaderboardRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetLeaderboardRequestEvent((GetLeaderboardRequest)e.Request);
					return;
				}
				if (type == typeof(GetLeaderboardAroundCharacterRequest) && PlayFabEvents._instance.OnGetLeaderboardAroundCharacterRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetLeaderboardAroundCharacterRequestEvent((GetLeaderboardAroundCharacterRequest)e.Request);
					return;
				}
				if (type == typeof(GetLeaderboardAroundPlayerRequest) && PlayFabEvents._instance.OnGetLeaderboardAroundPlayerRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetLeaderboardAroundPlayerRequestEvent((GetLeaderboardAroundPlayerRequest)e.Request);
					return;
				}
				if (type == typeof(GetLeaderboardForUsersCharactersRequest) && PlayFabEvents._instance.OnGetLeaderboardForUserCharactersRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetLeaderboardForUserCharactersRequestEvent((GetLeaderboardForUsersCharactersRequest)e.Request);
					return;
				}
				if (type == typeof(GetPaymentTokenRequest) && PlayFabEvents._instance.OnGetPaymentTokenRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPaymentTokenRequestEvent((GetPaymentTokenRequest)e.Request);
					return;
				}
				if (type == typeof(GetPhotonAuthenticationTokenRequest) && PlayFabEvents._instance.OnGetPhotonAuthenticationTokenRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPhotonAuthenticationTokenRequestEvent((GetPhotonAuthenticationTokenRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayerCombinedInfoRequest) && PlayFabEvents._instance.OnGetPlayerCombinedInfoRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayerCombinedInfoRequestEvent((GetPlayerCombinedInfoRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayerProfileRequest) && PlayFabEvents._instance.OnGetPlayerProfileRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayerProfileRequestEvent((GetPlayerProfileRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayerSegmentsRequest) && PlayFabEvents._instance.OnGetPlayerSegmentsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayerSegmentsRequestEvent((GetPlayerSegmentsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayerStatisticsRequest) && PlayFabEvents._instance.OnGetPlayerStatisticsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayerStatisticsRequestEvent((GetPlayerStatisticsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayerStatisticVersionsRequest) && PlayFabEvents._instance.OnGetPlayerStatisticVersionsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayerStatisticVersionsRequestEvent((GetPlayerStatisticVersionsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayerTagsRequest) && PlayFabEvents._instance.OnGetPlayerTagsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayerTagsRequestEvent((GetPlayerTagsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayerTradesRequest) && PlayFabEvents._instance.OnGetPlayerTradesRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayerTradesRequestEvent((GetPlayerTradesRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayFabIDsFromFacebookIDsRequest) && PlayFabEvents._instance.OnGetPlayFabIDsFromFacebookIDsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromFacebookIDsRequestEvent((GetPlayFabIDsFromFacebookIDsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayFabIDsFromFacebookInstantGamesIdsRequest) && PlayFabEvents._instance.OnGetPlayFabIDsFromFacebookInstantGamesIdsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromFacebookInstantGamesIdsRequestEvent((GetPlayFabIDsFromFacebookInstantGamesIdsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayFabIDsFromGameCenterIDsRequest) && PlayFabEvents._instance.OnGetPlayFabIDsFromGameCenterIDsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromGameCenterIDsRequestEvent((GetPlayFabIDsFromGameCenterIDsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayFabIDsFromGenericIDsRequest) && PlayFabEvents._instance.OnGetPlayFabIDsFromGenericIDsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromGenericIDsRequestEvent((GetPlayFabIDsFromGenericIDsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayFabIDsFromGoogleIDsRequest) && PlayFabEvents._instance.OnGetPlayFabIDsFromGoogleIDsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromGoogleIDsRequestEvent((GetPlayFabIDsFromGoogleIDsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest) && PlayFabEvents._instance.OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsRequestEvent((GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayFabIDsFromKongregateIDsRequest) && PlayFabEvents._instance.OnGetPlayFabIDsFromKongregateIDsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromKongregateIDsRequestEvent((GetPlayFabIDsFromKongregateIDsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayFabIDsFromNintendoServiceAccountIdsRequest) && PlayFabEvents._instance.OnGetPlayFabIDsFromNintendoServiceAccountIdsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromNintendoServiceAccountIdsRequestEvent((GetPlayFabIDsFromNintendoServiceAccountIdsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest) && PlayFabEvents._instance.OnGetPlayFabIDsFromNintendoSwitchDeviceIdsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromNintendoSwitchDeviceIdsRequestEvent((GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayFabIDsFromPSNAccountIDsRequest) && PlayFabEvents._instance.OnGetPlayFabIDsFromPSNAccountIDsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromPSNAccountIDsRequestEvent((GetPlayFabIDsFromPSNAccountIDsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayFabIDsFromSteamIDsRequest) && PlayFabEvents._instance.OnGetPlayFabIDsFromSteamIDsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromSteamIDsRequestEvent((GetPlayFabIDsFromSteamIDsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayFabIDsFromTwitchIDsRequest) && PlayFabEvents._instance.OnGetPlayFabIDsFromTwitchIDsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromTwitchIDsRequestEvent((GetPlayFabIDsFromTwitchIDsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPlayFabIDsFromXboxLiveIDsRequest) && PlayFabEvents._instance.OnGetPlayFabIDsFromXboxLiveIDsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromXboxLiveIDsRequestEvent((GetPlayFabIDsFromXboxLiveIDsRequest)e.Request);
					return;
				}
				if (type == typeof(GetPublisherDataRequest) && PlayFabEvents._instance.OnGetPublisherDataRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPublisherDataRequestEvent((GetPublisherDataRequest)e.Request);
					return;
				}
				if (type == typeof(GetPurchaseRequest) && PlayFabEvents._instance.OnGetPurchaseRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetPurchaseRequestEvent((GetPurchaseRequest)e.Request);
					return;
				}
				if (type == typeof(GetSharedGroupDataRequest) && PlayFabEvents._instance.OnGetSharedGroupDataRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetSharedGroupDataRequestEvent((GetSharedGroupDataRequest)e.Request);
					return;
				}
				if (type == typeof(GetStoreItemsRequest) && PlayFabEvents._instance.OnGetStoreItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetStoreItemsRequestEvent((GetStoreItemsRequest)e.Request);
					return;
				}
				if (type == typeof(GetTimeRequest) && PlayFabEvents._instance.OnGetTimeRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetTimeRequestEvent((GetTimeRequest)e.Request);
					return;
				}
				if (type == typeof(GetTitleDataRequest) && PlayFabEvents._instance.OnGetTitleDataRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetTitleDataRequestEvent((GetTitleDataRequest)e.Request);
					return;
				}
				if (type == typeof(GetTitleNewsRequest) && PlayFabEvents._instance.OnGetTitleNewsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetTitleNewsRequestEvent((GetTitleNewsRequest)e.Request);
					return;
				}
				if (type == typeof(GetTitlePublicKeyRequest) && PlayFabEvents._instance.OnGetTitlePublicKeyRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetTitlePublicKeyRequestEvent((GetTitlePublicKeyRequest)e.Request);
					return;
				}
				if (type == typeof(GetTradeStatusRequest) && PlayFabEvents._instance.OnGetTradeStatusRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetTradeStatusRequestEvent((GetTradeStatusRequest)e.Request);
					return;
				}
				if (type == typeof(GetUserDataRequest) && PlayFabEvents._instance.OnGetUserDataRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetUserDataRequestEvent((GetUserDataRequest)e.Request);
					return;
				}
				if (type == typeof(GetUserInventoryRequest) && PlayFabEvents._instance.OnGetUserInventoryRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetUserInventoryRequestEvent((GetUserInventoryRequest)e.Request);
					return;
				}
				if (type == typeof(GetUserDataRequest) && PlayFabEvents._instance.OnGetUserPublisherDataRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetUserPublisherDataRequestEvent((GetUserDataRequest)e.Request);
					return;
				}
				if (type == typeof(GetUserDataRequest) && PlayFabEvents._instance.OnGetUserPublisherReadOnlyDataRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetUserPublisherReadOnlyDataRequestEvent((GetUserDataRequest)e.Request);
					return;
				}
				if (type == typeof(GetUserDataRequest) && PlayFabEvents._instance.OnGetUserReadOnlyDataRequestEvent != null)
				{
					PlayFabEvents._instance.OnGetUserReadOnlyDataRequestEvent((GetUserDataRequest)e.Request);
					return;
				}
				if (type == typeof(GrantCharacterToUserRequest) && PlayFabEvents._instance.OnGrantCharacterToUserRequestEvent != null)
				{
					PlayFabEvents._instance.OnGrantCharacterToUserRequestEvent((GrantCharacterToUserRequest)e.Request);
					return;
				}
				if (type == typeof(LinkAndroidDeviceIDRequest) && PlayFabEvents._instance.OnLinkAndroidDeviceIDRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkAndroidDeviceIDRequestEvent((LinkAndroidDeviceIDRequest)e.Request);
					return;
				}
				if (type == typeof(LinkAppleRequest) && PlayFabEvents._instance.OnLinkAppleRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkAppleRequestEvent((LinkAppleRequest)e.Request);
					return;
				}
				if (type == typeof(LinkCustomIDRequest) && PlayFabEvents._instance.OnLinkCustomIDRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkCustomIDRequestEvent((LinkCustomIDRequest)e.Request);
					return;
				}
				if (type == typeof(LinkFacebookAccountRequest) && PlayFabEvents._instance.OnLinkFacebookAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkFacebookAccountRequestEvent((LinkFacebookAccountRequest)e.Request);
					return;
				}
				if (type == typeof(LinkFacebookInstantGamesIdRequest) && PlayFabEvents._instance.OnLinkFacebookInstantGamesIdRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkFacebookInstantGamesIdRequestEvent((LinkFacebookInstantGamesIdRequest)e.Request);
					return;
				}
				if (type == typeof(LinkGameCenterAccountRequest) && PlayFabEvents._instance.OnLinkGameCenterAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkGameCenterAccountRequestEvent((LinkGameCenterAccountRequest)e.Request);
					return;
				}
				if (type == typeof(LinkGoogleAccountRequest) && PlayFabEvents._instance.OnLinkGoogleAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkGoogleAccountRequestEvent((LinkGoogleAccountRequest)e.Request);
					return;
				}
				if (type == typeof(LinkGooglePlayGamesServicesAccountRequest) && PlayFabEvents._instance.OnLinkGooglePlayGamesServicesAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkGooglePlayGamesServicesAccountRequestEvent((LinkGooglePlayGamesServicesAccountRequest)e.Request);
					return;
				}
				if (type == typeof(LinkIOSDeviceIDRequest) && PlayFabEvents._instance.OnLinkIOSDeviceIDRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkIOSDeviceIDRequestEvent((LinkIOSDeviceIDRequest)e.Request);
					return;
				}
				if (type == typeof(LinkKongregateAccountRequest) && PlayFabEvents._instance.OnLinkKongregateRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkKongregateRequestEvent((LinkKongregateAccountRequest)e.Request);
					return;
				}
				if (type == typeof(LinkNintendoServiceAccountRequest) && PlayFabEvents._instance.OnLinkNintendoServiceAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkNintendoServiceAccountRequestEvent((LinkNintendoServiceAccountRequest)e.Request);
					return;
				}
				if (type == typeof(LinkNintendoSwitchDeviceIdRequest) && PlayFabEvents._instance.OnLinkNintendoSwitchDeviceIdRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkNintendoSwitchDeviceIdRequestEvent((LinkNintendoSwitchDeviceIdRequest)e.Request);
					return;
				}
				if (type == typeof(LinkOpenIdConnectRequest) && PlayFabEvents._instance.OnLinkOpenIdConnectRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkOpenIdConnectRequestEvent((LinkOpenIdConnectRequest)e.Request);
					return;
				}
				if (type == typeof(LinkPSNAccountRequest) && PlayFabEvents._instance.OnLinkPSNAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkPSNAccountRequestEvent((LinkPSNAccountRequest)e.Request);
					return;
				}
				if (type == typeof(LinkSteamAccountRequest) && PlayFabEvents._instance.OnLinkSteamAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkSteamAccountRequestEvent((LinkSteamAccountRequest)e.Request);
					return;
				}
				if (type == typeof(LinkTwitchAccountRequest) && PlayFabEvents._instance.OnLinkTwitchRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkTwitchRequestEvent((LinkTwitchAccountRequest)e.Request);
					return;
				}
				if (type == typeof(LinkXboxAccountRequest) && PlayFabEvents._instance.OnLinkXboxAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnLinkXboxAccountRequestEvent((LinkXboxAccountRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithAndroidDeviceIDRequest) && PlayFabEvents._instance.OnLoginWithAndroidDeviceIDRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithAndroidDeviceIDRequestEvent((LoginWithAndroidDeviceIDRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithAppleRequest) && PlayFabEvents._instance.OnLoginWithAppleRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithAppleRequestEvent((LoginWithAppleRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithCustomIDRequest) && PlayFabEvents._instance.OnLoginWithCustomIDRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithCustomIDRequestEvent((LoginWithCustomIDRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithEmailAddressRequest) && PlayFabEvents._instance.OnLoginWithEmailAddressRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithEmailAddressRequestEvent((LoginWithEmailAddressRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithFacebookRequest) && PlayFabEvents._instance.OnLoginWithFacebookRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithFacebookRequestEvent((LoginWithFacebookRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithFacebookInstantGamesIdRequest) && PlayFabEvents._instance.OnLoginWithFacebookInstantGamesIdRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithFacebookInstantGamesIdRequestEvent((LoginWithFacebookInstantGamesIdRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithGameCenterRequest) && PlayFabEvents._instance.OnLoginWithGameCenterRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithGameCenterRequestEvent((LoginWithGameCenterRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithGoogleAccountRequest) && PlayFabEvents._instance.OnLoginWithGoogleAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithGoogleAccountRequestEvent((LoginWithGoogleAccountRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithGooglePlayGamesServicesRequest) && PlayFabEvents._instance.OnLoginWithGooglePlayGamesServicesRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithGooglePlayGamesServicesRequestEvent((LoginWithGooglePlayGamesServicesRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithIOSDeviceIDRequest) && PlayFabEvents._instance.OnLoginWithIOSDeviceIDRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithIOSDeviceIDRequestEvent((LoginWithIOSDeviceIDRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithKongregateRequest) && PlayFabEvents._instance.OnLoginWithKongregateRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithKongregateRequestEvent((LoginWithKongregateRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithNintendoServiceAccountRequest) && PlayFabEvents._instance.OnLoginWithNintendoServiceAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithNintendoServiceAccountRequestEvent((LoginWithNintendoServiceAccountRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithNintendoSwitchDeviceIdRequest) && PlayFabEvents._instance.OnLoginWithNintendoSwitchDeviceIdRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithNintendoSwitchDeviceIdRequestEvent((LoginWithNintendoSwitchDeviceIdRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithOpenIdConnectRequest) && PlayFabEvents._instance.OnLoginWithOpenIdConnectRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithOpenIdConnectRequestEvent((LoginWithOpenIdConnectRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithPlayFabRequest) && PlayFabEvents._instance.OnLoginWithPlayFabRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithPlayFabRequestEvent((LoginWithPlayFabRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithPSNRequest) && PlayFabEvents._instance.OnLoginWithPSNRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithPSNRequestEvent((LoginWithPSNRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithSteamRequest) && PlayFabEvents._instance.OnLoginWithSteamRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithSteamRequestEvent((LoginWithSteamRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithTwitchRequest) && PlayFabEvents._instance.OnLoginWithTwitchRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithTwitchRequestEvent((LoginWithTwitchRequest)e.Request);
					return;
				}
				if (type == typeof(LoginWithXboxRequest) && PlayFabEvents._instance.OnLoginWithXboxRequestEvent != null)
				{
					PlayFabEvents._instance.OnLoginWithXboxRequestEvent((LoginWithXboxRequest)e.Request);
					return;
				}
				if (type == typeof(MatchmakeRequest) && PlayFabEvents._instance.OnMatchmakeRequestEvent != null)
				{
					PlayFabEvents._instance.OnMatchmakeRequestEvent((MatchmakeRequest)e.Request);
					return;
				}
				if (type == typeof(OpenTradeRequest) && PlayFabEvents._instance.OnOpenTradeRequestEvent != null)
				{
					PlayFabEvents._instance.OnOpenTradeRequestEvent((OpenTradeRequest)e.Request);
					return;
				}
				if (type == typeof(PayForPurchaseRequest) && PlayFabEvents._instance.OnPayForPurchaseRequestEvent != null)
				{
					PlayFabEvents._instance.OnPayForPurchaseRequestEvent((PayForPurchaseRequest)e.Request);
					return;
				}
				if (type == typeof(PurchaseItemRequest) && PlayFabEvents._instance.OnPurchaseItemRequestEvent != null)
				{
					PlayFabEvents._instance.OnPurchaseItemRequestEvent((PurchaseItemRequest)e.Request);
					return;
				}
				if (type == typeof(RedeemCouponRequest) && PlayFabEvents._instance.OnRedeemCouponRequestEvent != null)
				{
					PlayFabEvents._instance.OnRedeemCouponRequestEvent((RedeemCouponRequest)e.Request);
					return;
				}
				if (type == typeof(RefreshPSNAuthTokenRequest) && PlayFabEvents._instance.OnRefreshPSNAuthTokenRequestEvent != null)
				{
					PlayFabEvents._instance.OnRefreshPSNAuthTokenRequestEvent((RefreshPSNAuthTokenRequest)e.Request);
					return;
				}
				if (type == typeof(RegisterForIOSPushNotificationRequest) && PlayFabEvents._instance.OnRegisterForIOSPushNotificationRequestEvent != null)
				{
					PlayFabEvents._instance.OnRegisterForIOSPushNotificationRequestEvent((RegisterForIOSPushNotificationRequest)e.Request);
					return;
				}
				if (type == typeof(RegisterPlayFabUserRequest) && PlayFabEvents._instance.OnRegisterPlayFabUserRequestEvent != null)
				{
					PlayFabEvents._instance.OnRegisterPlayFabUserRequestEvent((RegisterPlayFabUserRequest)e.Request);
					return;
				}
				if (type == typeof(RemoveContactEmailRequest) && PlayFabEvents._instance.OnRemoveContactEmailRequestEvent != null)
				{
					PlayFabEvents._instance.OnRemoveContactEmailRequestEvent((RemoveContactEmailRequest)e.Request);
					return;
				}
				if (type == typeof(RemoveFriendRequest) && PlayFabEvents._instance.OnRemoveFriendRequestEvent != null)
				{
					PlayFabEvents._instance.OnRemoveFriendRequestEvent((RemoveFriendRequest)e.Request);
					return;
				}
				if (type == typeof(RemoveGenericIDRequest) && PlayFabEvents._instance.OnRemoveGenericIDRequestEvent != null)
				{
					PlayFabEvents._instance.OnRemoveGenericIDRequestEvent((RemoveGenericIDRequest)e.Request);
					return;
				}
				if (type == typeof(RemoveSharedGroupMembersRequest) && PlayFabEvents._instance.OnRemoveSharedGroupMembersRequestEvent != null)
				{
					PlayFabEvents._instance.OnRemoveSharedGroupMembersRequestEvent((RemoveSharedGroupMembersRequest)e.Request);
					return;
				}
				if (type == typeof(ReportAdActivityRequest) && PlayFabEvents._instance.OnReportAdActivityRequestEvent != null)
				{
					PlayFabEvents._instance.OnReportAdActivityRequestEvent((ReportAdActivityRequest)e.Request);
					return;
				}
				if (type == typeof(DeviceInfoRequest) && PlayFabEvents._instance.OnReportDeviceInfoRequestEvent != null)
				{
					PlayFabEvents._instance.OnReportDeviceInfoRequestEvent((DeviceInfoRequest)e.Request);
					return;
				}
				if (type == typeof(ReportPlayerClientRequest) && PlayFabEvents._instance.OnReportPlayerRequestEvent != null)
				{
					PlayFabEvents._instance.OnReportPlayerRequestEvent((ReportPlayerClientRequest)e.Request);
					return;
				}
				if (type == typeof(RestoreIOSPurchasesRequest) && PlayFabEvents._instance.OnRestoreIOSPurchasesRequestEvent != null)
				{
					PlayFabEvents._instance.OnRestoreIOSPurchasesRequestEvent((RestoreIOSPurchasesRequest)e.Request);
					return;
				}
				if (type == typeof(RewardAdActivityRequest) && PlayFabEvents._instance.OnRewardAdActivityRequestEvent != null)
				{
					PlayFabEvents._instance.OnRewardAdActivityRequestEvent((RewardAdActivityRequest)e.Request);
					return;
				}
				if (type == typeof(SendAccountRecoveryEmailRequest) && PlayFabEvents._instance.OnSendAccountRecoveryEmailRequestEvent != null)
				{
					PlayFabEvents._instance.OnSendAccountRecoveryEmailRequestEvent((SendAccountRecoveryEmailRequest)e.Request);
					return;
				}
				if (type == typeof(SetFriendTagsRequest) && PlayFabEvents._instance.OnSetFriendTagsRequestEvent != null)
				{
					PlayFabEvents._instance.OnSetFriendTagsRequestEvent((SetFriendTagsRequest)e.Request);
					return;
				}
				if (type == typeof(SetPlayerSecretRequest) && PlayFabEvents._instance.OnSetPlayerSecretRequestEvent != null)
				{
					PlayFabEvents._instance.OnSetPlayerSecretRequestEvent((SetPlayerSecretRequest)e.Request);
					return;
				}
				if (type == typeof(StartPurchaseRequest) && PlayFabEvents._instance.OnStartPurchaseRequestEvent != null)
				{
					PlayFabEvents._instance.OnStartPurchaseRequestEvent((StartPurchaseRequest)e.Request);
					return;
				}
				if (type == typeof(SubtractUserVirtualCurrencyRequest) && PlayFabEvents._instance.OnSubtractUserVirtualCurrencyRequestEvent != null)
				{
					PlayFabEvents._instance.OnSubtractUserVirtualCurrencyRequestEvent((SubtractUserVirtualCurrencyRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkAndroidDeviceIDRequest) && PlayFabEvents._instance.OnUnlinkAndroidDeviceIDRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkAndroidDeviceIDRequestEvent((UnlinkAndroidDeviceIDRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkAppleRequest) && PlayFabEvents._instance.OnUnlinkAppleRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkAppleRequestEvent((UnlinkAppleRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkCustomIDRequest) && PlayFabEvents._instance.OnUnlinkCustomIDRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkCustomIDRequestEvent((UnlinkCustomIDRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkFacebookAccountRequest) && PlayFabEvents._instance.OnUnlinkFacebookAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkFacebookAccountRequestEvent((UnlinkFacebookAccountRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkFacebookInstantGamesIdRequest) && PlayFabEvents._instance.OnUnlinkFacebookInstantGamesIdRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkFacebookInstantGamesIdRequestEvent((UnlinkFacebookInstantGamesIdRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkGameCenterAccountRequest) && PlayFabEvents._instance.OnUnlinkGameCenterAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkGameCenterAccountRequestEvent((UnlinkGameCenterAccountRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkGoogleAccountRequest) && PlayFabEvents._instance.OnUnlinkGoogleAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkGoogleAccountRequestEvent((UnlinkGoogleAccountRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkGooglePlayGamesServicesAccountRequest) && PlayFabEvents._instance.OnUnlinkGooglePlayGamesServicesAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkGooglePlayGamesServicesAccountRequestEvent((UnlinkGooglePlayGamesServicesAccountRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkIOSDeviceIDRequest) && PlayFabEvents._instance.OnUnlinkIOSDeviceIDRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkIOSDeviceIDRequestEvent((UnlinkIOSDeviceIDRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkKongregateAccountRequest) && PlayFabEvents._instance.OnUnlinkKongregateRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkKongregateRequestEvent((UnlinkKongregateAccountRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkNintendoServiceAccountRequest) && PlayFabEvents._instance.OnUnlinkNintendoServiceAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkNintendoServiceAccountRequestEvent((UnlinkNintendoServiceAccountRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkNintendoSwitchDeviceIdRequest) && PlayFabEvents._instance.OnUnlinkNintendoSwitchDeviceIdRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkNintendoSwitchDeviceIdRequestEvent((UnlinkNintendoSwitchDeviceIdRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkOpenIdConnectRequest) && PlayFabEvents._instance.OnUnlinkOpenIdConnectRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkOpenIdConnectRequestEvent((UnlinkOpenIdConnectRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkPSNAccountRequest) && PlayFabEvents._instance.OnUnlinkPSNAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkPSNAccountRequestEvent((UnlinkPSNAccountRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkSteamAccountRequest) && PlayFabEvents._instance.OnUnlinkSteamAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkSteamAccountRequestEvent((UnlinkSteamAccountRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkTwitchAccountRequest) && PlayFabEvents._instance.OnUnlinkTwitchRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkTwitchRequestEvent((UnlinkTwitchAccountRequest)e.Request);
					return;
				}
				if (type == typeof(UnlinkXboxAccountRequest) && PlayFabEvents._instance.OnUnlinkXboxAccountRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkXboxAccountRequestEvent((UnlinkXboxAccountRequest)e.Request);
					return;
				}
				if (type == typeof(UnlockContainerInstanceRequest) && PlayFabEvents._instance.OnUnlockContainerInstanceRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlockContainerInstanceRequestEvent((UnlockContainerInstanceRequest)e.Request);
					return;
				}
				if (type == typeof(UnlockContainerItemRequest) && PlayFabEvents._instance.OnUnlockContainerItemRequestEvent != null)
				{
					PlayFabEvents._instance.OnUnlockContainerItemRequestEvent((UnlockContainerItemRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateAvatarUrlRequest) && PlayFabEvents._instance.OnUpdateAvatarUrlRequestEvent != null)
				{
					PlayFabEvents._instance.OnUpdateAvatarUrlRequestEvent((UpdateAvatarUrlRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateCharacterDataRequest) && PlayFabEvents._instance.OnUpdateCharacterDataRequestEvent != null)
				{
					PlayFabEvents._instance.OnUpdateCharacterDataRequestEvent((UpdateCharacterDataRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateCharacterStatisticsRequest) && PlayFabEvents._instance.OnUpdateCharacterStatisticsRequestEvent != null)
				{
					PlayFabEvents._instance.OnUpdateCharacterStatisticsRequestEvent((UpdateCharacterStatisticsRequest)e.Request);
					return;
				}
				if (type == typeof(UpdatePlayerStatisticsRequest) && PlayFabEvents._instance.OnUpdatePlayerStatisticsRequestEvent != null)
				{
					PlayFabEvents._instance.OnUpdatePlayerStatisticsRequestEvent((UpdatePlayerStatisticsRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateSharedGroupDataRequest) && PlayFabEvents._instance.OnUpdateSharedGroupDataRequestEvent != null)
				{
					PlayFabEvents._instance.OnUpdateSharedGroupDataRequestEvent((UpdateSharedGroupDataRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateUserDataRequest) && PlayFabEvents._instance.OnUpdateUserDataRequestEvent != null)
				{
					PlayFabEvents._instance.OnUpdateUserDataRequestEvent((UpdateUserDataRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateUserDataRequest) && PlayFabEvents._instance.OnUpdateUserPublisherDataRequestEvent != null)
				{
					PlayFabEvents._instance.OnUpdateUserPublisherDataRequestEvent((UpdateUserDataRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateUserTitleDisplayNameRequest) && PlayFabEvents._instance.OnUpdateUserTitleDisplayNameRequestEvent != null)
				{
					PlayFabEvents._instance.OnUpdateUserTitleDisplayNameRequestEvent((UpdateUserTitleDisplayNameRequest)e.Request);
					return;
				}
				if (type == typeof(ValidateAmazonReceiptRequest) && PlayFabEvents._instance.OnValidateAmazonIAPReceiptRequestEvent != null)
				{
					PlayFabEvents._instance.OnValidateAmazonIAPReceiptRequestEvent((ValidateAmazonReceiptRequest)e.Request);
					return;
				}
				if (type == typeof(ValidateGooglePlayPurchaseRequest) && PlayFabEvents._instance.OnValidateGooglePlayPurchaseRequestEvent != null)
				{
					PlayFabEvents._instance.OnValidateGooglePlayPurchaseRequestEvent((ValidateGooglePlayPurchaseRequest)e.Request);
					return;
				}
				if (type == typeof(ValidateIOSReceiptRequest) && PlayFabEvents._instance.OnValidateIOSReceiptRequestEvent != null)
				{
					PlayFabEvents._instance.OnValidateIOSReceiptRequestEvent((ValidateIOSReceiptRequest)e.Request);
					return;
				}
				if (type == typeof(ValidateWindowsReceiptRequest) && PlayFabEvents._instance.OnValidateWindowsStoreReceiptRequestEvent != null)
				{
					PlayFabEvents._instance.OnValidateWindowsStoreReceiptRequestEvent((ValidateWindowsReceiptRequest)e.Request);
					return;
				}
				if (type == typeof(WriteClientCharacterEventRequest) && PlayFabEvents._instance.OnWriteCharacterEventRequestEvent != null)
				{
					PlayFabEvents._instance.OnWriteCharacterEventRequestEvent((WriteClientCharacterEventRequest)e.Request);
					return;
				}
				if (type == typeof(WriteClientPlayerEventRequest) && PlayFabEvents._instance.OnWritePlayerEventRequestEvent != null)
				{
					PlayFabEvents._instance.OnWritePlayerEventRequestEvent((WriteClientPlayerEventRequest)e.Request);
					return;
				}
				if (type == typeof(WriteTitleEventRequest) && PlayFabEvents._instance.OnWriteTitleEventRequestEvent != null)
				{
					PlayFabEvents._instance.OnWriteTitleEventRequestEvent((WriteTitleEventRequest)e.Request);
					return;
				}
				if (type == typeof(AuthenticateCustomIdRequest) && PlayFabEvents._instance.OnAuthenticationAuthenticateGameServerWithCustomIdRequestEvent != null)
				{
					PlayFabEvents._instance.OnAuthenticationAuthenticateGameServerWithCustomIdRequestEvent((AuthenticateCustomIdRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteRequest) && PlayFabEvents._instance.OnAuthenticationDeleteRequestEvent != null)
				{
					PlayFabEvents._instance.OnAuthenticationDeleteRequestEvent((DeleteRequest)e.Request);
					return;
				}
				if (type == typeof(GetEntityTokenRequest) && PlayFabEvents._instance.OnAuthenticationGetEntityTokenRequestEvent != null)
				{
					PlayFabEvents._instance.OnAuthenticationGetEntityTokenRequestEvent((GetEntityTokenRequest)e.Request);
					return;
				}
				if (type == typeof(ValidateEntityTokenRequest) && PlayFabEvents._instance.OnAuthenticationValidateEntityTokenRequestEvent != null)
				{
					PlayFabEvents._instance.OnAuthenticationValidateEntityTokenRequestEvent((ValidateEntityTokenRequest)e.Request);
					return;
				}
				if (type == typeof(ExecuteEntityCloudScriptRequest) && PlayFabEvents._instance.OnCloudScriptExecuteEntityCloudScriptRequestEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptExecuteEntityCloudScriptRequestEvent((ExecuteEntityCloudScriptRequest)e.Request);
					return;
				}
				if (type == typeof(ExecuteFunctionRequest) && PlayFabEvents._instance.OnCloudScriptExecuteFunctionRequestEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptExecuteFunctionRequestEvent((ExecuteFunctionRequest)e.Request);
					return;
				}
				if (type == typeof(GetFunctionRequest) && PlayFabEvents._instance.OnCloudScriptGetFunctionRequestEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptGetFunctionRequestEvent((GetFunctionRequest)e.Request);
					return;
				}
				if (type == typeof(ListFunctionsRequest) && PlayFabEvents._instance.OnCloudScriptListFunctionsRequestEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptListFunctionsRequestEvent((ListFunctionsRequest)e.Request);
					return;
				}
				if (type == typeof(ListFunctionsRequest) && PlayFabEvents._instance.OnCloudScriptListHttpFunctionsRequestEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptListHttpFunctionsRequestEvent((ListFunctionsRequest)e.Request);
					return;
				}
				if (type == typeof(ListFunctionsRequest) && PlayFabEvents._instance.OnCloudScriptListQueuedFunctionsRequestEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptListQueuedFunctionsRequestEvent((ListFunctionsRequest)e.Request);
					return;
				}
				if (type == typeof(PostFunctionResultForEntityTriggeredActionRequest) && PlayFabEvents._instance.OnCloudScriptPostFunctionResultForEntityTriggeredActionRequestEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptPostFunctionResultForEntityTriggeredActionRequestEvent((PostFunctionResultForEntityTriggeredActionRequest)e.Request);
					return;
				}
				if (type == typeof(PostFunctionResultForFunctionExecutionRequest) && PlayFabEvents._instance.OnCloudScriptPostFunctionResultForFunctionExecutionRequestEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptPostFunctionResultForFunctionExecutionRequestEvent((PostFunctionResultForFunctionExecutionRequest)e.Request);
					return;
				}
				if (type == typeof(PostFunctionResultForPlayerTriggeredActionRequest) && PlayFabEvents._instance.OnCloudScriptPostFunctionResultForPlayerTriggeredActionRequestEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptPostFunctionResultForPlayerTriggeredActionRequestEvent((PostFunctionResultForPlayerTriggeredActionRequest)e.Request);
					return;
				}
				if (type == typeof(PostFunctionResultForScheduledTaskRequest) && PlayFabEvents._instance.OnCloudScriptPostFunctionResultForScheduledTaskRequestEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptPostFunctionResultForScheduledTaskRequestEvent((PostFunctionResultForScheduledTaskRequest)e.Request);
					return;
				}
				if (type == typeof(RegisterHttpFunctionRequest) && PlayFabEvents._instance.OnCloudScriptRegisterHttpFunctionRequestEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptRegisterHttpFunctionRequestEvent((RegisterHttpFunctionRequest)e.Request);
					return;
				}
				if (type == typeof(RegisterQueuedFunctionRequest) && PlayFabEvents._instance.OnCloudScriptRegisterQueuedFunctionRequestEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptRegisterQueuedFunctionRequestEvent((RegisterQueuedFunctionRequest)e.Request);
					return;
				}
				if (type == typeof(UnregisterFunctionRequest) && PlayFabEvents._instance.OnCloudScriptUnregisterFunctionRequestEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptUnregisterFunctionRequestEvent((UnregisterFunctionRequest)e.Request);
					return;
				}
				if (type == typeof(AbortFileUploadsRequest) && PlayFabEvents._instance.OnDataAbortFileUploadsRequestEvent != null)
				{
					PlayFabEvents._instance.OnDataAbortFileUploadsRequestEvent((AbortFileUploadsRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteFilesRequest) && PlayFabEvents._instance.OnDataDeleteFilesRequestEvent != null)
				{
					PlayFabEvents._instance.OnDataDeleteFilesRequestEvent((DeleteFilesRequest)e.Request);
					return;
				}
				if (type == typeof(FinalizeFileUploadsRequest) && PlayFabEvents._instance.OnDataFinalizeFileUploadsRequestEvent != null)
				{
					PlayFabEvents._instance.OnDataFinalizeFileUploadsRequestEvent((FinalizeFileUploadsRequest)e.Request);
					return;
				}
				if (type == typeof(GetFilesRequest) && PlayFabEvents._instance.OnDataGetFilesRequestEvent != null)
				{
					PlayFabEvents._instance.OnDataGetFilesRequestEvent((GetFilesRequest)e.Request);
					return;
				}
				if (type == typeof(GetObjectsRequest) && PlayFabEvents._instance.OnDataGetObjectsRequestEvent != null)
				{
					PlayFabEvents._instance.OnDataGetObjectsRequestEvent((GetObjectsRequest)e.Request);
					return;
				}
				if (type == typeof(InitiateFileUploadsRequest) && PlayFabEvents._instance.OnDataInitiateFileUploadsRequestEvent != null)
				{
					PlayFabEvents._instance.OnDataInitiateFileUploadsRequestEvent((InitiateFileUploadsRequest)e.Request);
					return;
				}
				if (type == typeof(SetObjectsRequest) && PlayFabEvents._instance.OnDataSetObjectsRequestEvent != null)
				{
					PlayFabEvents._instance.OnDataSetObjectsRequestEvent((SetObjectsRequest)e.Request);
					return;
				}
				if (type == typeof(AddInventoryItemsRequest) && PlayFabEvents._instance.OnEconomyAddInventoryItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyAddInventoryItemsRequestEvent((AddInventoryItemsRequest)e.Request);
					return;
				}
				if (type == typeof(CreateDraftItemRequest) && PlayFabEvents._instance.OnEconomyCreateDraftItemRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyCreateDraftItemRequestEvent((CreateDraftItemRequest)e.Request);
					return;
				}
				if (type == typeof(CreateUploadUrlsRequest) && PlayFabEvents._instance.OnEconomyCreateUploadUrlsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyCreateUploadUrlsRequestEvent((CreateUploadUrlsRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteEntityItemReviewsRequest) && PlayFabEvents._instance.OnEconomyDeleteEntityItemReviewsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyDeleteEntityItemReviewsRequestEvent((DeleteEntityItemReviewsRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteInventoryCollectionRequest) && PlayFabEvents._instance.OnEconomyDeleteInventoryCollectionRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyDeleteInventoryCollectionRequestEvent((DeleteInventoryCollectionRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteInventoryItemsRequest) && PlayFabEvents._instance.OnEconomyDeleteInventoryItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyDeleteInventoryItemsRequestEvent((DeleteInventoryItemsRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteItemRequest) && PlayFabEvents._instance.OnEconomyDeleteItemRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyDeleteItemRequestEvent((DeleteItemRequest)e.Request);
					return;
				}
				if (type == typeof(ExecuteInventoryOperationsRequest) && PlayFabEvents._instance.OnEconomyExecuteInventoryOperationsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyExecuteInventoryOperationsRequestEvent((ExecuteInventoryOperationsRequest)e.Request);
					return;
				}
				if (type == typeof(GetCatalogConfigRequest) && PlayFabEvents._instance.OnEconomyGetCatalogConfigRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetCatalogConfigRequestEvent((GetCatalogConfigRequest)e.Request);
					return;
				}
				if (type == typeof(GetDraftItemRequest) && PlayFabEvents._instance.OnEconomyGetDraftItemRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetDraftItemRequestEvent((GetDraftItemRequest)e.Request);
					return;
				}
				if (type == typeof(GetDraftItemsRequest) && PlayFabEvents._instance.OnEconomyGetDraftItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetDraftItemsRequestEvent((GetDraftItemsRequest)e.Request);
					return;
				}
				if (type == typeof(GetEntityDraftItemsRequest) && PlayFabEvents._instance.OnEconomyGetEntityDraftItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetEntityDraftItemsRequestEvent((GetEntityDraftItemsRequest)e.Request);
					return;
				}
				if (type == typeof(GetEntityItemReviewRequest) && PlayFabEvents._instance.OnEconomyGetEntityItemReviewRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetEntityItemReviewRequestEvent((GetEntityItemReviewRequest)e.Request);
					return;
				}
				if (type == typeof(GetInventoryCollectionIdsRequest) && PlayFabEvents._instance.OnEconomyGetInventoryCollectionIdsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetInventoryCollectionIdsRequestEvent((GetInventoryCollectionIdsRequest)e.Request);
					return;
				}
				if (type == typeof(GetInventoryItemsRequest) && PlayFabEvents._instance.OnEconomyGetInventoryItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetInventoryItemsRequestEvent((GetInventoryItemsRequest)e.Request);
					return;
				}
				if (type == typeof(GetItemRequest) && PlayFabEvents._instance.OnEconomyGetItemRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetItemRequestEvent((GetItemRequest)e.Request);
					return;
				}
				if (type == typeof(GetItemContainersRequest) && PlayFabEvents._instance.OnEconomyGetItemContainersRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetItemContainersRequestEvent((GetItemContainersRequest)e.Request);
					return;
				}
				if (type == typeof(GetItemModerationStateRequest) && PlayFabEvents._instance.OnEconomyGetItemModerationStateRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetItemModerationStateRequestEvent((GetItemModerationStateRequest)e.Request);
					return;
				}
				if (type == typeof(GetItemPublishStatusRequest) && PlayFabEvents._instance.OnEconomyGetItemPublishStatusRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetItemPublishStatusRequestEvent((GetItemPublishStatusRequest)e.Request);
					return;
				}
				if (type == typeof(GetItemReviewsRequest) && PlayFabEvents._instance.OnEconomyGetItemReviewsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetItemReviewsRequestEvent((GetItemReviewsRequest)e.Request);
					return;
				}
				if (type == typeof(GetItemReviewSummaryRequest) && PlayFabEvents._instance.OnEconomyGetItemReviewSummaryRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetItemReviewSummaryRequestEvent((GetItemReviewSummaryRequest)e.Request);
					return;
				}
				if (type == typeof(GetItemsRequest) && PlayFabEvents._instance.OnEconomyGetItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetItemsRequestEvent((GetItemsRequest)e.Request);
					return;
				}
				if (type == typeof(GetMicrosoftStoreAccessTokensRequest) && PlayFabEvents._instance.OnEconomyGetMicrosoftStoreAccessTokensRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetMicrosoftStoreAccessTokensRequestEvent((GetMicrosoftStoreAccessTokensRequest)e.Request);
					return;
				}
				if (type == typeof(PublishDraftItemRequest) && PlayFabEvents._instance.OnEconomyPublishDraftItemRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyPublishDraftItemRequestEvent((PublishDraftItemRequest)e.Request);
					return;
				}
				if (type == typeof(PurchaseInventoryItemsRequest) && PlayFabEvents._instance.OnEconomyPurchaseInventoryItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyPurchaseInventoryItemsRequestEvent((PurchaseInventoryItemsRequest)e.Request);
					return;
				}
				if (type == typeof(RedeemAppleAppStoreInventoryItemsRequest) && PlayFabEvents._instance.OnEconomyRedeemAppleAppStoreInventoryItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyRedeemAppleAppStoreInventoryItemsRequestEvent((RedeemAppleAppStoreInventoryItemsRequest)e.Request);
					return;
				}
				if (type == typeof(RedeemGooglePlayInventoryItemsRequest) && PlayFabEvents._instance.OnEconomyRedeemGooglePlayInventoryItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyRedeemGooglePlayInventoryItemsRequestEvent((RedeemGooglePlayInventoryItemsRequest)e.Request);
					return;
				}
				if (type == typeof(RedeemMicrosoftStoreInventoryItemsRequest) && PlayFabEvents._instance.OnEconomyRedeemMicrosoftStoreInventoryItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyRedeemMicrosoftStoreInventoryItemsRequestEvent((RedeemMicrosoftStoreInventoryItemsRequest)e.Request);
					return;
				}
				if (type == typeof(RedeemNintendoEShopInventoryItemsRequest) && PlayFabEvents._instance.OnEconomyRedeemNintendoEShopInventoryItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyRedeemNintendoEShopInventoryItemsRequestEvent((RedeemNintendoEShopInventoryItemsRequest)e.Request);
					return;
				}
				if (type == typeof(RedeemPlayStationStoreInventoryItemsRequest) && PlayFabEvents._instance.OnEconomyRedeemPlayStationStoreInventoryItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyRedeemPlayStationStoreInventoryItemsRequestEvent((RedeemPlayStationStoreInventoryItemsRequest)e.Request);
					return;
				}
				if (type == typeof(RedeemSteamInventoryItemsRequest) && PlayFabEvents._instance.OnEconomyRedeemSteamInventoryItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyRedeemSteamInventoryItemsRequestEvent((RedeemSteamInventoryItemsRequest)e.Request);
					return;
				}
				if (type == typeof(ReportItemRequest) && PlayFabEvents._instance.OnEconomyReportItemRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyReportItemRequestEvent((ReportItemRequest)e.Request);
					return;
				}
				if (type == typeof(ReportItemReviewRequest) && PlayFabEvents._instance.OnEconomyReportItemReviewRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyReportItemReviewRequestEvent((ReportItemReviewRequest)e.Request);
					return;
				}
				if (type == typeof(ReviewItemRequest) && PlayFabEvents._instance.OnEconomyReviewItemRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyReviewItemRequestEvent((ReviewItemRequest)e.Request);
					return;
				}
				if (type == typeof(SearchItemsRequest) && PlayFabEvents._instance.OnEconomySearchItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomySearchItemsRequestEvent((SearchItemsRequest)e.Request);
					return;
				}
				if (type == typeof(SetItemModerationStateRequest) && PlayFabEvents._instance.OnEconomySetItemModerationStateRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomySetItemModerationStateRequestEvent((SetItemModerationStateRequest)e.Request);
					return;
				}
				if (type == typeof(SubmitItemReviewVoteRequest) && PlayFabEvents._instance.OnEconomySubmitItemReviewVoteRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomySubmitItemReviewVoteRequestEvent((SubmitItemReviewVoteRequest)e.Request);
					return;
				}
				if (type == typeof(SubtractInventoryItemsRequest) && PlayFabEvents._instance.OnEconomySubtractInventoryItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomySubtractInventoryItemsRequestEvent((SubtractInventoryItemsRequest)e.Request);
					return;
				}
				if (type == typeof(TakedownItemReviewsRequest) && PlayFabEvents._instance.OnEconomyTakedownItemReviewsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyTakedownItemReviewsRequestEvent((TakedownItemReviewsRequest)e.Request);
					return;
				}
				if (type == typeof(TransferInventoryItemsRequest) && PlayFabEvents._instance.OnEconomyTransferInventoryItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyTransferInventoryItemsRequestEvent((TransferInventoryItemsRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateCatalogConfigRequest) && PlayFabEvents._instance.OnEconomyUpdateCatalogConfigRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyUpdateCatalogConfigRequestEvent((UpdateCatalogConfigRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateDraftItemRequest) && PlayFabEvents._instance.OnEconomyUpdateDraftItemRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyUpdateDraftItemRequestEvent((UpdateDraftItemRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateInventoryItemsRequest) && PlayFabEvents._instance.OnEconomyUpdateInventoryItemsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEconomyUpdateInventoryItemsRequestEvent((UpdateInventoryItemsRequest)e.Request);
					return;
				}
				if (type == typeof(WriteEventsRequest) && PlayFabEvents._instance.OnEventsWriteEventsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEventsWriteEventsRequestEvent((WriteEventsRequest)e.Request);
					return;
				}
				if (type == typeof(WriteEventsRequest) && PlayFabEvents._instance.OnEventsWriteTelemetryEventsRequestEvent != null)
				{
					PlayFabEvents._instance.OnEventsWriteTelemetryEventsRequestEvent((WriteEventsRequest)e.Request);
					return;
				}
				if (type == typeof(CreateExclusionGroupRequest) && PlayFabEvents._instance.OnExperimentationCreateExclusionGroupRequestEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationCreateExclusionGroupRequestEvent((CreateExclusionGroupRequest)e.Request);
					return;
				}
				if (type == typeof(CreateExperimentRequest) && PlayFabEvents._instance.OnExperimentationCreateExperimentRequestEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationCreateExperimentRequestEvent((CreateExperimentRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteExclusionGroupRequest) && PlayFabEvents._instance.OnExperimentationDeleteExclusionGroupRequestEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationDeleteExclusionGroupRequestEvent((DeleteExclusionGroupRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteExperimentRequest) && PlayFabEvents._instance.OnExperimentationDeleteExperimentRequestEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationDeleteExperimentRequestEvent((DeleteExperimentRequest)e.Request);
					return;
				}
				if (type == typeof(GetExclusionGroupsRequest) && PlayFabEvents._instance.OnExperimentationGetExclusionGroupsRequestEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationGetExclusionGroupsRequestEvent((GetExclusionGroupsRequest)e.Request);
					return;
				}
				if (type == typeof(GetExclusionGroupTrafficRequest) && PlayFabEvents._instance.OnExperimentationGetExclusionGroupTrafficRequestEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationGetExclusionGroupTrafficRequestEvent((GetExclusionGroupTrafficRequest)e.Request);
					return;
				}
				if (type == typeof(GetExperimentsRequest) && PlayFabEvents._instance.OnExperimentationGetExperimentsRequestEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationGetExperimentsRequestEvent((GetExperimentsRequest)e.Request);
					return;
				}
				if (type == typeof(GetLatestScorecardRequest) && PlayFabEvents._instance.OnExperimentationGetLatestScorecardRequestEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationGetLatestScorecardRequestEvent((GetLatestScorecardRequest)e.Request);
					return;
				}
				if (type == typeof(GetTreatmentAssignmentRequest) && PlayFabEvents._instance.OnExperimentationGetTreatmentAssignmentRequestEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationGetTreatmentAssignmentRequestEvent((GetTreatmentAssignmentRequest)e.Request);
					return;
				}
				if (type == typeof(StartExperimentRequest) && PlayFabEvents._instance.OnExperimentationStartExperimentRequestEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationStartExperimentRequestEvent((StartExperimentRequest)e.Request);
					return;
				}
				if (type == typeof(StopExperimentRequest) && PlayFabEvents._instance.OnExperimentationStopExperimentRequestEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationStopExperimentRequestEvent((StopExperimentRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateExclusionGroupRequest) && PlayFabEvents._instance.OnExperimentationUpdateExclusionGroupRequestEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationUpdateExclusionGroupRequestEvent((UpdateExclusionGroupRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateExperimentRequest) && PlayFabEvents._instance.OnExperimentationUpdateExperimentRequestEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationUpdateExperimentRequestEvent((UpdateExperimentRequest)e.Request);
					return;
				}
				if (type == typeof(InsightsEmptyRequest) && PlayFabEvents._instance.OnInsightsGetDetailsRequestEvent != null)
				{
					PlayFabEvents._instance.OnInsightsGetDetailsRequestEvent((InsightsEmptyRequest)e.Request);
					return;
				}
				if (type == typeof(InsightsEmptyRequest) && PlayFabEvents._instance.OnInsightsGetLimitsRequestEvent != null)
				{
					PlayFabEvents._instance.OnInsightsGetLimitsRequestEvent((InsightsEmptyRequest)e.Request);
					return;
				}
				if (type == typeof(InsightsGetOperationStatusRequest) && PlayFabEvents._instance.OnInsightsGetOperationStatusRequestEvent != null)
				{
					PlayFabEvents._instance.OnInsightsGetOperationStatusRequestEvent((InsightsGetOperationStatusRequest)e.Request);
					return;
				}
				if (type == typeof(InsightsGetPendingOperationsRequest) && PlayFabEvents._instance.OnInsightsGetPendingOperationsRequestEvent != null)
				{
					PlayFabEvents._instance.OnInsightsGetPendingOperationsRequestEvent((InsightsGetPendingOperationsRequest)e.Request);
					return;
				}
				if (type == typeof(InsightsSetPerformanceRequest) && PlayFabEvents._instance.OnInsightsSetPerformanceRequestEvent != null)
				{
					PlayFabEvents._instance.OnInsightsSetPerformanceRequestEvent((InsightsSetPerformanceRequest)e.Request);
					return;
				}
				if (type == typeof(InsightsSetStorageRetentionRequest) && PlayFabEvents._instance.OnInsightsSetStorageRetentionRequestEvent != null)
				{
					PlayFabEvents._instance.OnInsightsSetStorageRetentionRequestEvent((InsightsSetStorageRetentionRequest)e.Request);
					return;
				}
				if (type == typeof(AcceptGroupApplicationRequest) && PlayFabEvents._instance.OnGroupsAcceptGroupApplicationRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsAcceptGroupApplicationRequestEvent((AcceptGroupApplicationRequest)e.Request);
					return;
				}
				if (type == typeof(AcceptGroupInvitationRequest) && PlayFabEvents._instance.OnGroupsAcceptGroupInvitationRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsAcceptGroupInvitationRequestEvent((AcceptGroupInvitationRequest)e.Request);
					return;
				}
				if (type == typeof(AddMembersRequest) && PlayFabEvents._instance.OnGroupsAddMembersRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsAddMembersRequestEvent((AddMembersRequest)e.Request);
					return;
				}
				if (type == typeof(ApplyToGroupRequest) && PlayFabEvents._instance.OnGroupsApplyToGroupRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsApplyToGroupRequestEvent((ApplyToGroupRequest)e.Request);
					return;
				}
				if (type == typeof(BlockEntityRequest) && PlayFabEvents._instance.OnGroupsBlockEntityRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsBlockEntityRequestEvent((BlockEntityRequest)e.Request);
					return;
				}
				if (type == typeof(ChangeMemberRoleRequest) && PlayFabEvents._instance.OnGroupsChangeMemberRoleRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsChangeMemberRoleRequestEvent((ChangeMemberRoleRequest)e.Request);
					return;
				}
				if (type == typeof(CreateGroupRequest) && PlayFabEvents._instance.OnGroupsCreateGroupRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsCreateGroupRequestEvent((CreateGroupRequest)e.Request);
					return;
				}
				if (type == typeof(CreateGroupRoleRequest) && PlayFabEvents._instance.OnGroupsCreateRoleRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsCreateRoleRequestEvent((CreateGroupRoleRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteGroupRequest) && PlayFabEvents._instance.OnGroupsDeleteGroupRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsDeleteGroupRequestEvent((DeleteGroupRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteRoleRequest) && PlayFabEvents._instance.OnGroupsDeleteRoleRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsDeleteRoleRequestEvent((DeleteRoleRequest)e.Request);
					return;
				}
				if (type == typeof(GetGroupRequest) && PlayFabEvents._instance.OnGroupsGetGroupRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsGetGroupRequestEvent((GetGroupRequest)e.Request);
					return;
				}
				if (type == typeof(InviteToGroupRequest) && PlayFabEvents._instance.OnGroupsInviteToGroupRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsInviteToGroupRequestEvent((InviteToGroupRequest)e.Request);
					return;
				}
				if (type == typeof(IsMemberRequest) && PlayFabEvents._instance.OnGroupsIsMemberRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsIsMemberRequestEvent((IsMemberRequest)e.Request);
					return;
				}
				if (type == typeof(ListGroupApplicationsRequest) && PlayFabEvents._instance.OnGroupsListGroupApplicationsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsListGroupApplicationsRequestEvent((ListGroupApplicationsRequest)e.Request);
					return;
				}
				if (type == typeof(ListGroupBlocksRequest) && PlayFabEvents._instance.OnGroupsListGroupBlocksRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsListGroupBlocksRequestEvent((ListGroupBlocksRequest)e.Request);
					return;
				}
				if (type == typeof(ListGroupInvitationsRequest) && PlayFabEvents._instance.OnGroupsListGroupInvitationsRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsListGroupInvitationsRequestEvent((ListGroupInvitationsRequest)e.Request);
					return;
				}
				if (type == typeof(ListGroupMembersRequest) && PlayFabEvents._instance.OnGroupsListGroupMembersRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsListGroupMembersRequestEvent((ListGroupMembersRequest)e.Request);
					return;
				}
				if (type == typeof(ListMembershipRequest) && PlayFabEvents._instance.OnGroupsListMembershipRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsListMembershipRequestEvent((ListMembershipRequest)e.Request);
					return;
				}
				if (type == typeof(ListMembershipOpportunitiesRequest) && PlayFabEvents._instance.OnGroupsListMembershipOpportunitiesRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsListMembershipOpportunitiesRequestEvent((ListMembershipOpportunitiesRequest)e.Request);
					return;
				}
				if (type == typeof(RemoveGroupApplicationRequest) && PlayFabEvents._instance.OnGroupsRemoveGroupApplicationRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsRemoveGroupApplicationRequestEvent((RemoveGroupApplicationRequest)e.Request);
					return;
				}
				if (type == typeof(RemoveGroupInvitationRequest) && PlayFabEvents._instance.OnGroupsRemoveGroupInvitationRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsRemoveGroupInvitationRequestEvent((RemoveGroupInvitationRequest)e.Request);
					return;
				}
				if (type == typeof(RemoveMembersRequest) && PlayFabEvents._instance.OnGroupsRemoveMembersRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsRemoveMembersRequestEvent((RemoveMembersRequest)e.Request);
					return;
				}
				if (type == typeof(UnblockEntityRequest) && PlayFabEvents._instance.OnGroupsUnblockEntityRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsUnblockEntityRequestEvent((UnblockEntityRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateGroupRequest) && PlayFabEvents._instance.OnGroupsUpdateGroupRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsUpdateGroupRequestEvent((UpdateGroupRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateGroupRoleRequest) && PlayFabEvents._instance.OnGroupsUpdateRoleRequestEvent != null)
				{
					PlayFabEvents._instance.OnGroupsUpdateRoleRequestEvent((UpdateGroupRoleRequest)e.Request);
					return;
				}
				if (type == typeof(GetLanguageListRequest) && PlayFabEvents._instance.OnLocalizationGetLanguageListRequestEvent != null)
				{
					PlayFabEvents._instance.OnLocalizationGetLanguageListRequestEvent((GetLanguageListRequest)e.Request);
					return;
				}
				if (type == typeof(CancelAllMatchmakingTicketsForPlayerRequest) && PlayFabEvents._instance.OnMultiplayerCancelAllMatchmakingTicketsForPlayerRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCancelAllMatchmakingTicketsForPlayerRequestEvent((CancelAllMatchmakingTicketsForPlayerRequest)e.Request);
					return;
				}
				if (type == typeof(CancelAllServerBackfillTicketsForPlayerRequest) && PlayFabEvents._instance.OnMultiplayerCancelAllServerBackfillTicketsForPlayerRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCancelAllServerBackfillTicketsForPlayerRequestEvent((CancelAllServerBackfillTicketsForPlayerRequest)e.Request);
					return;
				}
				if (type == typeof(CancelMatchmakingTicketRequest) && PlayFabEvents._instance.OnMultiplayerCancelMatchmakingTicketRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCancelMatchmakingTicketRequestEvent((CancelMatchmakingTicketRequest)e.Request);
					return;
				}
				if (type == typeof(CancelServerBackfillTicketRequest) && PlayFabEvents._instance.OnMultiplayerCancelServerBackfillTicketRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCancelServerBackfillTicketRequestEvent((CancelServerBackfillTicketRequest)e.Request);
					return;
				}
				if (type == typeof(CreateBuildAliasRequest) && PlayFabEvents._instance.OnMultiplayerCreateBuildAliasRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateBuildAliasRequestEvent((CreateBuildAliasRequest)e.Request);
					return;
				}
				if (type == typeof(CreateBuildWithCustomContainerRequest) && PlayFabEvents._instance.OnMultiplayerCreateBuildWithCustomContainerRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateBuildWithCustomContainerRequestEvent((CreateBuildWithCustomContainerRequest)e.Request);
					return;
				}
				if (type == typeof(CreateBuildWithManagedContainerRequest) && PlayFabEvents._instance.OnMultiplayerCreateBuildWithManagedContainerRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateBuildWithManagedContainerRequestEvent((CreateBuildWithManagedContainerRequest)e.Request);
					return;
				}
				if (type == typeof(CreateBuildWithProcessBasedServerRequest) && PlayFabEvents._instance.OnMultiplayerCreateBuildWithProcessBasedServerRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateBuildWithProcessBasedServerRequestEvent((CreateBuildWithProcessBasedServerRequest)e.Request);
					return;
				}
				if (type == typeof(CreateLobbyRequest) && PlayFabEvents._instance.OnMultiplayerCreateLobbyRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateLobbyRequestEvent((CreateLobbyRequest)e.Request);
					return;
				}
				if (type == typeof(CreateMatchmakingTicketRequest) && PlayFabEvents._instance.OnMultiplayerCreateMatchmakingTicketRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateMatchmakingTicketRequestEvent((CreateMatchmakingTicketRequest)e.Request);
					return;
				}
				if (type == typeof(CreateRemoteUserRequest) && PlayFabEvents._instance.OnMultiplayerCreateRemoteUserRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateRemoteUserRequestEvent((CreateRemoteUserRequest)e.Request);
					return;
				}
				if (type == typeof(CreateServerBackfillTicketRequest) && PlayFabEvents._instance.OnMultiplayerCreateServerBackfillTicketRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateServerBackfillTicketRequestEvent((CreateServerBackfillTicketRequest)e.Request);
					return;
				}
				if (type == typeof(CreateServerMatchmakingTicketRequest) && PlayFabEvents._instance.OnMultiplayerCreateServerMatchmakingTicketRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateServerMatchmakingTicketRequestEvent((CreateServerMatchmakingTicketRequest)e.Request);
					return;
				}
				if (type == typeof(CreateTitleMultiplayerServersQuotaChangeRequest) && PlayFabEvents._instance.OnMultiplayerCreateTitleMultiplayerServersQuotaChangeRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateTitleMultiplayerServersQuotaChangeRequestEvent((CreateTitleMultiplayerServersQuotaChangeRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteAssetRequest) && PlayFabEvents._instance.OnMultiplayerDeleteAssetRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteAssetRequestEvent((DeleteAssetRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteBuildRequest) && PlayFabEvents._instance.OnMultiplayerDeleteBuildRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteBuildRequestEvent((DeleteBuildRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteBuildAliasRequest) && PlayFabEvents._instance.OnMultiplayerDeleteBuildAliasRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteBuildAliasRequestEvent((DeleteBuildAliasRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteBuildRegionRequest) && PlayFabEvents._instance.OnMultiplayerDeleteBuildRegionRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteBuildRegionRequestEvent((DeleteBuildRegionRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteCertificateRequest) && PlayFabEvents._instance.OnMultiplayerDeleteCertificateRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteCertificateRequestEvent((DeleteCertificateRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteContainerImageRequest) && PlayFabEvents._instance.OnMultiplayerDeleteContainerImageRepositoryRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteContainerImageRepositoryRequestEvent((DeleteContainerImageRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteLobbyRequest) && PlayFabEvents._instance.OnMultiplayerDeleteLobbyRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteLobbyRequestEvent((DeleteLobbyRequest)e.Request);
					return;
				}
				if (type == typeof(DeleteRemoteUserRequest) && PlayFabEvents._instance.OnMultiplayerDeleteRemoteUserRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteRemoteUserRequestEvent((DeleteRemoteUserRequest)e.Request);
					return;
				}
				if (type == typeof(EnableMultiplayerServersForTitleRequest) && PlayFabEvents._instance.OnMultiplayerEnableMultiplayerServersForTitleRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerEnableMultiplayerServersForTitleRequestEvent((EnableMultiplayerServersForTitleRequest)e.Request);
					return;
				}
				if (type == typeof(FindFriendLobbiesRequest) && PlayFabEvents._instance.OnMultiplayerFindFriendLobbiesRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerFindFriendLobbiesRequestEvent((FindFriendLobbiesRequest)e.Request);
					return;
				}
				if (type == typeof(FindLobbiesRequest) && PlayFabEvents._instance.OnMultiplayerFindLobbiesRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerFindLobbiesRequestEvent((FindLobbiesRequest)e.Request);
					return;
				}
				if (type == typeof(GetAssetDownloadUrlRequest) && PlayFabEvents._instance.OnMultiplayerGetAssetDownloadUrlRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetAssetDownloadUrlRequestEvent((GetAssetDownloadUrlRequest)e.Request);
					return;
				}
				if (type == typeof(GetAssetUploadUrlRequest) && PlayFabEvents._instance.OnMultiplayerGetAssetUploadUrlRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetAssetUploadUrlRequestEvent((GetAssetUploadUrlRequest)e.Request);
					return;
				}
				if (type == typeof(GetBuildRequest) && PlayFabEvents._instance.OnMultiplayerGetBuildRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetBuildRequestEvent((GetBuildRequest)e.Request);
					return;
				}
				if (type == typeof(GetBuildAliasRequest) && PlayFabEvents._instance.OnMultiplayerGetBuildAliasRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetBuildAliasRequestEvent((GetBuildAliasRequest)e.Request);
					return;
				}
				if (type == typeof(GetContainerRegistryCredentialsRequest) && PlayFabEvents._instance.OnMultiplayerGetContainerRegistryCredentialsRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetContainerRegistryCredentialsRequestEvent((GetContainerRegistryCredentialsRequest)e.Request);
					return;
				}
				if (type == typeof(GetLobbyRequest) && PlayFabEvents._instance.OnMultiplayerGetLobbyRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetLobbyRequestEvent((GetLobbyRequest)e.Request);
					return;
				}
				if (type == typeof(GetMatchRequest) && PlayFabEvents._instance.OnMultiplayerGetMatchRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetMatchRequestEvent((GetMatchRequest)e.Request);
					return;
				}
				if (type == typeof(GetMatchmakingQueueRequest) && PlayFabEvents._instance.OnMultiplayerGetMatchmakingQueueRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetMatchmakingQueueRequestEvent((GetMatchmakingQueueRequest)e.Request);
					return;
				}
				if (type == typeof(GetMatchmakingTicketRequest) && PlayFabEvents._instance.OnMultiplayerGetMatchmakingTicketRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetMatchmakingTicketRequestEvent((GetMatchmakingTicketRequest)e.Request);
					return;
				}
				if (type == typeof(GetMultiplayerServerDetailsRequest) && PlayFabEvents._instance.OnMultiplayerGetMultiplayerServerDetailsRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetMultiplayerServerDetailsRequestEvent((GetMultiplayerServerDetailsRequest)e.Request);
					return;
				}
				if (type == typeof(GetMultiplayerServerLogsRequest) && PlayFabEvents._instance.OnMultiplayerGetMultiplayerServerLogsRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetMultiplayerServerLogsRequestEvent((GetMultiplayerServerLogsRequest)e.Request);
					return;
				}
				if (type == typeof(GetMultiplayerSessionLogsBySessionIdRequest) && PlayFabEvents._instance.OnMultiplayerGetMultiplayerSessionLogsBySessionIdRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetMultiplayerSessionLogsBySessionIdRequestEvent((GetMultiplayerSessionLogsBySessionIdRequest)e.Request);
					return;
				}
				if (type == typeof(GetQueueStatisticsRequest) && PlayFabEvents._instance.OnMultiplayerGetQueueStatisticsRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetQueueStatisticsRequestEvent((GetQueueStatisticsRequest)e.Request);
					return;
				}
				if (type == typeof(GetRemoteLoginEndpointRequest) && PlayFabEvents._instance.OnMultiplayerGetRemoteLoginEndpointRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetRemoteLoginEndpointRequestEvent((GetRemoteLoginEndpointRequest)e.Request);
					return;
				}
				if (type == typeof(GetServerBackfillTicketRequest) && PlayFabEvents._instance.OnMultiplayerGetServerBackfillTicketRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetServerBackfillTicketRequestEvent((GetServerBackfillTicketRequest)e.Request);
					return;
				}
				if (type == typeof(GetTitleEnabledForMultiplayerServersStatusRequest) && PlayFabEvents._instance.OnMultiplayerGetTitleEnabledForMultiplayerServersStatusRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetTitleEnabledForMultiplayerServersStatusRequestEvent((GetTitleEnabledForMultiplayerServersStatusRequest)e.Request);
					return;
				}
				if (type == typeof(GetTitleMultiplayerServersQuotaChangeRequest) && PlayFabEvents._instance.OnMultiplayerGetTitleMultiplayerServersQuotaChangeRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetTitleMultiplayerServersQuotaChangeRequestEvent((GetTitleMultiplayerServersQuotaChangeRequest)e.Request);
					return;
				}
				if (type == typeof(GetTitleMultiplayerServersQuotasRequest) && PlayFabEvents._instance.OnMultiplayerGetTitleMultiplayerServersQuotasRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetTitleMultiplayerServersQuotasRequestEvent((GetTitleMultiplayerServersQuotasRequest)e.Request);
					return;
				}
				if (type == typeof(InviteToLobbyRequest) && PlayFabEvents._instance.OnMultiplayerInviteToLobbyRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerInviteToLobbyRequestEvent((InviteToLobbyRequest)e.Request);
					return;
				}
				if (type == typeof(JoinArrangedLobbyRequest) && PlayFabEvents._instance.OnMultiplayerJoinArrangedLobbyRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerJoinArrangedLobbyRequestEvent((JoinArrangedLobbyRequest)e.Request);
					return;
				}
				if (type == typeof(JoinLobbyRequest) && PlayFabEvents._instance.OnMultiplayerJoinLobbyRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerJoinLobbyRequestEvent((JoinLobbyRequest)e.Request);
					return;
				}
				if (type == typeof(JoinMatchmakingTicketRequest) && PlayFabEvents._instance.OnMultiplayerJoinMatchmakingTicketRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerJoinMatchmakingTicketRequestEvent((JoinMatchmakingTicketRequest)e.Request);
					return;
				}
				if (type == typeof(LeaveLobbyRequest) && PlayFabEvents._instance.OnMultiplayerLeaveLobbyRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerLeaveLobbyRequestEvent((LeaveLobbyRequest)e.Request);
					return;
				}
				if (type == typeof(ListMultiplayerServersRequest) && PlayFabEvents._instance.OnMultiplayerListArchivedMultiplayerServersRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListArchivedMultiplayerServersRequestEvent((ListMultiplayerServersRequest)e.Request);
					return;
				}
				if (type == typeof(ListAssetSummariesRequest) && PlayFabEvents._instance.OnMultiplayerListAssetSummariesRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListAssetSummariesRequestEvent((ListAssetSummariesRequest)e.Request);
					return;
				}
				if (type == typeof(ListBuildAliasesRequest) && PlayFabEvents._instance.OnMultiplayerListBuildAliasesRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListBuildAliasesRequestEvent((ListBuildAliasesRequest)e.Request);
					return;
				}
				if (type == typeof(ListBuildSummariesRequest) && PlayFabEvents._instance.OnMultiplayerListBuildSummariesV2RequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListBuildSummariesV2RequestEvent((ListBuildSummariesRequest)e.Request);
					return;
				}
				if (type == typeof(ListCertificateSummariesRequest) && PlayFabEvents._instance.OnMultiplayerListCertificateSummariesRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListCertificateSummariesRequestEvent((ListCertificateSummariesRequest)e.Request);
					return;
				}
				if (type == typeof(ListContainerImagesRequest) && PlayFabEvents._instance.OnMultiplayerListContainerImagesRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListContainerImagesRequestEvent((ListContainerImagesRequest)e.Request);
					return;
				}
				if (type == typeof(ListContainerImageTagsRequest) && PlayFabEvents._instance.OnMultiplayerListContainerImageTagsRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListContainerImageTagsRequestEvent((ListContainerImageTagsRequest)e.Request);
					return;
				}
				if (type == typeof(ListMatchmakingQueuesRequest) && PlayFabEvents._instance.OnMultiplayerListMatchmakingQueuesRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListMatchmakingQueuesRequestEvent((ListMatchmakingQueuesRequest)e.Request);
					return;
				}
				if (type == typeof(ListMatchmakingTicketsForPlayerRequest) && PlayFabEvents._instance.OnMultiplayerListMatchmakingTicketsForPlayerRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListMatchmakingTicketsForPlayerRequestEvent((ListMatchmakingTicketsForPlayerRequest)e.Request);
					return;
				}
				if (type == typeof(ListMultiplayerServersRequest) && PlayFabEvents._instance.OnMultiplayerListMultiplayerServersRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListMultiplayerServersRequestEvent((ListMultiplayerServersRequest)e.Request);
					return;
				}
				if (type == typeof(ListPartyQosServersRequest) && PlayFabEvents._instance.OnMultiplayerListPartyQosServersRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListPartyQosServersRequestEvent((ListPartyQosServersRequest)e.Request);
					return;
				}
				if (type == typeof(ListQosServersForTitleRequest) && PlayFabEvents._instance.OnMultiplayerListQosServersForTitleRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListQosServersForTitleRequestEvent((ListQosServersForTitleRequest)e.Request);
					return;
				}
				if (type == typeof(ListServerBackfillTicketsForPlayerRequest) && PlayFabEvents._instance.OnMultiplayerListServerBackfillTicketsForPlayerRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListServerBackfillTicketsForPlayerRequestEvent((ListServerBackfillTicketsForPlayerRequest)e.Request);
					return;
				}
				if (type == typeof(ListTitleMultiplayerServersQuotaChangesRequest) && PlayFabEvents._instance.OnMultiplayerListTitleMultiplayerServersQuotaChangesRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListTitleMultiplayerServersQuotaChangesRequestEvent((ListTitleMultiplayerServersQuotaChangesRequest)e.Request);
					return;
				}
				if (type == typeof(ListVirtualMachineSummariesRequest) && PlayFabEvents._instance.OnMultiplayerListVirtualMachineSummariesRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListVirtualMachineSummariesRequestEvent((ListVirtualMachineSummariesRequest)e.Request);
					return;
				}
				if (type == typeof(RemoveMatchmakingQueueRequest) && PlayFabEvents._instance.OnMultiplayerRemoveMatchmakingQueueRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerRemoveMatchmakingQueueRequestEvent((RemoveMatchmakingQueueRequest)e.Request);
					return;
				}
				if (type == typeof(RemoveMemberFromLobbyRequest) && PlayFabEvents._instance.OnMultiplayerRemoveMemberRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerRemoveMemberRequestEvent((RemoveMemberFromLobbyRequest)e.Request);
					return;
				}
				if (type == typeof(RequestMultiplayerServerRequest) && PlayFabEvents._instance.OnMultiplayerRequestMultiplayerServerRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerRequestMultiplayerServerRequestEvent((RequestMultiplayerServerRequest)e.Request);
					return;
				}
				if (type == typeof(RolloverContainerRegistryCredentialsRequest) && PlayFabEvents._instance.OnMultiplayerRolloverContainerRegistryCredentialsRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerRolloverContainerRegistryCredentialsRequestEvent((RolloverContainerRegistryCredentialsRequest)e.Request);
					return;
				}
				if (type == typeof(SetMatchmakingQueueRequest) && PlayFabEvents._instance.OnMultiplayerSetMatchmakingQueueRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerSetMatchmakingQueueRequestEvent((SetMatchmakingQueueRequest)e.Request);
					return;
				}
				if (type == typeof(ShutdownMultiplayerServerRequest) && PlayFabEvents._instance.OnMultiplayerShutdownMultiplayerServerRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerShutdownMultiplayerServerRequestEvent((ShutdownMultiplayerServerRequest)e.Request);
					return;
				}
				if (type == typeof(SubscribeToLobbyResourceRequest) && PlayFabEvents._instance.OnMultiplayerSubscribeToLobbyResourceRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerSubscribeToLobbyResourceRequestEvent((SubscribeToLobbyResourceRequest)e.Request);
					return;
				}
				if (type == typeof(SubscribeToMatchResourceRequest) && PlayFabEvents._instance.OnMultiplayerSubscribeToMatchmakingResourceRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerSubscribeToMatchmakingResourceRequestEvent((SubscribeToMatchResourceRequest)e.Request);
					return;
				}
				if (type == typeof(UnsubscribeFromLobbyResourceRequest) && PlayFabEvents._instance.OnMultiplayerUnsubscribeFromLobbyResourceRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUnsubscribeFromLobbyResourceRequestEvent((UnsubscribeFromLobbyResourceRequest)e.Request);
					return;
				}
				if (type == typeof(UnsubscribeFromMatchResourceRequest) && PlayFabEvents._instance.OnMultiplayerUnsubscribeFromMatchmakingResourceRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUnsubscribeFromMatchmakingResourceRequestEvent((UnsubscribeFromMatchResourceRequest)e.Request);
					return;
				}
				if (type == typeof(UntagContainerImageRequest) && PlayFabEvents._instance.OnMultiplayerUntagContainerImageRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUntagContainerImageRequestEvent((UntagContainerImageRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateBuildAliasRequest) && PlayFabEvents._instance.OnMultiplayerUpdateBuildAliasRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUpdateBuildAliasRequestEvent((UpdateBuildAliasRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateBuildNameRequest) && PlayFabEvents._instance.OnMultiplayerUpdateBuildNameRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUpdateBuildNameRequestEvent((UpdateBuildNameRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateBuildRegionRequest) && PlayFabEvents._instance.OnMultiplayerUpdateBuildRegionRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUpdateBuildRegionRequestEvent((UpdateBuildRegionRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateBuildRegionsRequest) && PlayFabEvents._instance.OnMultiplayerUpdateBuildRegionsRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUpdateBuildRegionsRequestEvent((UpdateBuildRegionsRequest)e.Request);
					return;
				}
				if (type == typeof(UpdateLobbyRequest) && PlayFabEvents._instance.OnMultiplayerUpdateLobbyRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUpdateLobbyRequestEvent((UpdateLobbyRequest)e.Request);
					return;
				}
				if (type == typeof(UploadCertificateRequest) && PlayFabEvents._instance.OnMultiplayerUploadCertificateRequestEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUploadCertificateRequestEvent((UploadCertificateRequest)e.Request);
					return;
				}
				if (type == typeof(GetGlobalPolicyRequest) && PlayFabEvents._instance.OnProfilesGetGlobalPolicyRequestEvent != null)
				{
					PlayFabEvents._instance.OnProfilesGetGlobalPolicyRequestEvent((GetGlobalPolicyRequest)e.Request);
					return;
				}
				if (type == typeof(GetEntityProfileRequest) && PlayFabEvents._instance.OnProfilesGetProfileRequestEvent != null)
				{
					PlayFabEvents._instance.OnProfilesGetProfileRequestEvent((GetEntityProfileRequest)e.Request);
					return;
				}
				if (type == typeof(GetEntityProfilesRequest) && PlayFabEvents._instance.OnProfilesGetProfilesRequestEvent != null)
				{
					PlayFabEvents._instance.OnProfilesGetProfilesRequestEvent((GetEntityProfilesRequest)e.Request);
					return;
				}
				if (type == typeof(GetTitlePlayersFromMasterPlayerAccountIdsRequest) && PlayFabEvents._instance.OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsRequestEvent != null)
				{
					PlayFabEvents._instance.OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsRequestEvent((GetTitlePlayersFromMasterPlayerAccountIdsRequest)e.Request);
					return;
				}
				if (type == typeof(SetGlobalPolicyRequest) && PlayFabEvents._instance.OnProfilesSetGlobalPolicyRequestEvent != null)
				{
					PlayFabEvents._instance.OnProfilesSetGlobalPolicyRequestEvent((SetGlobalPolicyRequest)e.Request);
					return;
				}
				if (type == typeof(SetProfileLanguageRequest) && PlayFabEvents._instance.OnProfilesSetProfileLanguageRequestEvent != null)
				{
					PlayFabEvents._instance.OnProfilesSetProfileLanguageRequestEvent((SetProfileLanguageRequest)e.Request);
					return;
				}
				if (type == typeof(SetEntityProfilePolicyRequest) && PlayFabEvents._instance.OnProfilesSetProfilePolicyRequestEvent != null)
				{
					PlayFabEvents._instance.OnProfilesSetProfilePolicyRequestEvent((SetEntityProfilePolicyRequest)e.Request);
					return;
				}
			}
			else
			{
				Type type2 = e.Result.GetType();
				if (type2 == typeof(LoginResult) && PlayFabEvents._instance.OnLoginResultEvent != null)
				{
					PlayFabEvents._instance.OnLoginResultEvent((LoginResult)e.Result);
					return;
				}
				if (type2 == typeof(AcceptTradeResponse) && PlayFabEvents._instance.OnAcceptTradeResultEvent != null)
				{
					PlayFabEvents._instance.OnAcceptTradeResultEvent((AcceptTradeResponse)e.Result);
					return;
				}
				if (type2 == typeof(AddFriendResult) && PlayFabEvents._instance.OnAddFriendResultEvent != null)
				{
					PlayFabEvents._instance.OnAddFriendResultEvent((AddFriendResult)e.Result);
					return;
				}
				if (type2 == typeof(AddGenericIDResult) && PlayFabEvents._instance.OnAddGenericIDResultEvent != null)
				{
					PlayFabEvents._instance.OnAddGenericIDResultEvent((AddGenericIDResult)e.Result);
					return;
				}
				if (type2 == typeof(AddOrUpdateContactEmailResult) && PlayFabEvents._instance.OnAddOrUpdateContactEmailResultEvent != null)
				{
					PlayFabEvents._instance.OnAddOrUpdateContactEmailResultEvent((AddOrUpdateContactEmailResult)e.Result);
					return;
				}
				if (type2 == typeof(AddSharedGroupMembersResult) && PlayFabEvents._instance.OnAddSharedGroupMembersResultEvent != null)
				{
					PlayFabEvents._instance.OnAddSharedGroupMembersResultEvent((AddSharedGroupMembersResult)e.Result);
					return;
				}
				if (type2 == typeof(AddUsernamePasswordResult) && PlayFabEvents._instance.OnAddUsernamePasswordResultEvent != null)
				{
					PlayFabEvents._instance.OnAddUsernamePasswordResultEvent((AddUsernamePasswordResult)e.Result);
					return;
				}
				if (type2 == typeof(ModifyUserVirtualCurrencyResult) && PlayFabEvents._instance.OnAddUserVirtualCurrencyResultEvent != null)
				{
					PlayFabEvents._instance.OnAddUserVirtualCurrencyResultEvent((ModifyUserVirtualCurrencyResult)e.Result);
					return;
				}
				if (type2 == typeof(AndroidDevicePushNotificationRegistrationResult) && PlayFabEvents._instance.OnAndroidDevicePushNotificationRegistrationResultEvent != null)
				{
					PlayFabEvents._instance.OnAndroidDevicePushNotificationRegistrationResultEvent((AndroidDevicePushNotificationRegistrationResult)e.Result);
					return;
				}
				if (type2 == typeof(AttributeInstallResult) && PlayFabEvents._instance.OnAttributeInstallResultEvent != null)
				{
					PlayFabEvents._instance.OnAttributeInstallResultEvent((AttributeInstallResult)e.Result);
					return;
				}
				if (type2 == typeof(CancelTradeResponse) && PlayFabEvents._instance.OnCancelTradeResultEvent != null)
				{
					PlayFabEvents._instance.OnCancelTradeResultEvent((CancelTradeResponse)e.Result);
					return;
				}
				if (type2 == typeof(ConfirmPurchaseResult) && PlayFabEvents._instance.OnConfirmPurchaseResultEvent != null)
				{
					PlayFabEvents._instance.OnConfirmPurchaseResultEvent((ConfirmPurchaseResult)e.Result);
					return;
				}
				if (type2 == typeof(ConsumeItemResult) && PlayFabEvents._instance.OnConsumeItemResultEvent != null)
				{
					PlayFabEvents._instance.OnConsumeItemResultEvent((ConsumeItemResult)e.Result);
					return;
				}
				if (type2 == typeof(ConsumeMicrosoftStoreEntitlementsResponse) && PlayFabEvents._instance.OnConsumeMicrosoftStoreEntitlementsResultEvent != null)
				{
					PlayFabEvents._instance.OnConsumeMicrosoftStoreEntitlementsResultEvent((ConsumeMicrosoftStoreEntitlementsResponse)e.Result);
					return;
				}
				if (type2 == typeof(ConsumePS5EntitlementsResult) && PlayFabEvents._instance.OnConsumePS5EntitlementsResultEvent != null)
				{
					PlayFabEvents._instance.OnConsumePS5EntitlementsResultEvent((ConsumePS5EntitlementsResult)e.Result);
					return;
				}
				if (type2 == typeof(ConsumePSNEntitlementsResult) && PlayFabEvents._instance.OnConsumePSNEntitlementsResultEvent != null)
				{
					PlayFabEvents._instance.OnConsumePSNEntitlementsResultEvent((ConsumePSNEntitlementsResult)e.Result);
					return;
				}
				if (type2 == typeof(ConsumeXboxEntitlementsResult) && PlayFabEvents._instance.OnConsumeXboxEntitlementsResultEvent != null)
				{
					PlayFabEvents._instance.OnConsumeXboxEntitlementsResultEvent((ConsumeXboxEntitlementsResult)e.Result);
					return;
				}
				if (type2 == typeof(CreateSharedGroupResult) && PlayFabEvents._instance.OnCreateSharedGroupResultEvent != null)
				{
					PlayFabEvents._instance.OnCreateSharedGroupResultEvent((CreateSharedGroupResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ClientModels.ExecuteCloudScriptResult) && PlayFabEvents._instance.OnExecuteCloudScriptResultEvent != null)
				{
					PlayFabEvents._instance.OnExecuteCloudScriptResultEvent((PlayFab.ClientModels.ExecuteCloudScriptResult)e.Result);
					return;
				}
				if (type2 == typeof(GetAccountInfoResult) && PlayFabEvents._instance.OnGetAccountInfoResultEvent != null)
				{
					PlayFabEvents._instance.OnGetAccountInfoResultEvent((GetAccountInfoResult)e.Result);
					return;
				}
				if (type2 == typeof(GetAdPlacementsResult) && PlayFabEvents._instance.OnGetAdPlacementsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetAdPlacementsResultEvent((GetAdPlacementsResult)e.Result);
					return;
				}
				if (type2 == typeof(ListUsersCharactersResult) && PlayFabEvents._instance.OnGetAllUsersCharactersResultEvent != null)
				{
					PlayFabEvents._instance.OnGetAllUsersCharactersResultEvent((ListUsersCharactersResult)e.Result);
					return;
				}
				if (type2 == typeof(GetCatalogItemsResult) && PlayFabEvents._instance.OnGetCatalogItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetCatalogItemsResultEvent((GetCatalogItemsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetCharacterDataResult) && PlayFabEvents._instance.OnGetCharacterDataResultEvent != null)
				{
					PlayFabEvents._instance.OnGetCharacterDataResultEvent((GetCharacterDataResult)e.Result);
					return;
				}
				if (type2 == typeof(GetCharacterInventoryResult) && PlayFabEvents._instance.OnGetCharacterInventoryResultEvent != null)
				{
					PlayFabEvents._instance.OnGetCharacterInventoryResultEvent((GetCharacterInventoryResult)e.Result);
					return;
				}
				if (type2 == typeof(GetCharacterLeaderboardResult) && PlayFabEvents._instance.OnGetCharacterLeaderboardResultEvent != null)
				{
					PlayFabEvents._instance.OnGetCharacterLeaderboardResultEvent((GetCharacterLeaderboardResult)e.Result);
					return;
				}
				if (type2 == typeof(GetCharacterDataResult) && PlayFabEvents._instance.OnGetCharacterReadOnlyDataResultEvent != null)
				{
					PlayFabEvents._instance.OnGetCharacterReadOnlyDataResultEvent((GetCharacterDataResult)e.Result);
					return;
				}
				if (type2 == typeof(GetCharacterStatisticsResult) && PlayFabEvents._instance.OnGetCharacterStatisticsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetCharacterStatisticsResultEvent((GetCharacterStatisticsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetContentDownloadUrlResult) && PlayFabEvents._instance.OnGetContentDownloadUrlResultEvent != null)
				{
					PlayFabEvents._instance.OnGetContentDownloadUrlResultEvent((GetContentDownloadUrlResult)e.Result);
					return;
				}
				if (type2 == typeof(CurrentGamesResult) && PlayFabEvents._instance.OnGetCurrentGamesResultEvent != null)
				{
					PlayFabEvents._instance.OnGetCurrentGamesResultEvent((CurrentGamesResult)e.Result);
					return;
				}
				if (type2 == typeof(GetLeaderboardResult) && PlayFabEvents._instance.OnGetFriendLeaderboardResultEvent != null)
				{
					PlayFabEvents._instance.OnGetFriendLeaderboardResultEvent((GetLeaderboardResult)e.Result);
					return;
				}
				if (type2 == typeof(GetFriendLeaderboardAroundPlayerResult) && PlayFabEvents._instance.OnGetFriendLeaderboardAroundPlayerResultEvent != null)
				{
					PlayFabEvents._instance.OnGetFriendLeaderboardAroundPlayerResultEvent((GetFriendLeaderboardAroundPlayerResult)e.Result);
					return;
				}
				if (type2 == typeof(GetFriendsListResult) && PlayFabEvents._instance.OnGetFriendsListResultEvent != null)
				{
					PlayFabEvents._instance.OnGetFriendsListResultEvent((GetFriendsListResult)e.Result);
					return;
				}
				if (type2 == typeof(GameServerRegionsResult) && PlayFabEvents._instance.OnGetGameServerRegionsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetGameServerRegionsResultEvent((GameServerRegionsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetLeaderboardResult) && PlayFabEvents._instance.OnGetLeaderboardResultEvent != null)
				{
					PlayFabEvents._instance.OnGetLeaderboardResultEvent((GetLeaderboardResult)e.Result);
					return;
				}
				if (type2 == typeof(GetLeaderboardAroundCharacterResult) && PlayFabEvents._instance.OnGetLeaderboardAroundCharacterResultEvent != null)
				{
					PlayFabEvents._instance.OnGetLeaderboardAroundCharacterResultEvent((GetLeaderboardAroundCharacterResult)e.Result);
					return;
				}
				if (type2 == typeof(GetLeaderboardAroundPlayerResult) && PlayFabEvents._instance.OnGetLeaderboardAroundPlayerResultEvent != null)
				{
					PlayFabEvents._instance.OnGetLeaderboardAroundPlayerResultEvent((GetLeaderboardAroundPlayerResult)e.Result);
					return;
				}
				if (type2 == typeof(GetLeaderboardForUsersCharactersResult) && PlayFabEvents._instance.OnGetLeaderboardForUserCharactersResultEvent != null)
				{
					PlayFabEvents._instance.OnGetLeaderboardForUserCharactersResultEvent((GetLeaderboardForUsersCharactersResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPaymentTokenResult) && PlayFabEvents._instance.OnGetPaymentTokenResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPaymentTokenResultEvent((GetPaymentTokenResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPhotonAuthenticationTokenResult) && PlayFabEvents._instance.OnGetPhotonAuthenticationTokenResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPhotonAuthenticationTokenResultEvent((GetPhotonAuthenticationTokenResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayerCombinedInfoResult) && PlayFabEvents._instance.OnGetPlayerCombinedInfoResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayerCombinedInfoResultEvent((GetPlayerCombinedInfoResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayerProfileResult) && PlayFabEvents._instance.OnGetPlayerProfileResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayerProfileResultEvent((GetPlayerProfileResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayerSegmentsResult) && PlayFabEvents._instance.OnGetPlayerSegmentsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayerSegmentsResultEvent((GetPlayerSegmentsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayerStatisticsResult) && PlayFabEvents._instance.OnGetPlayerStatisticsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayerStatisticsResultEvent((GetPlayerStatisticsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayerStatisticVersionsResult) && PlayFabEvents._instance.OnGetPlayerStatisticVersionsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayerStatisticVersionsResultEvent((GetPlayerStatisticVersionsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayerTagsResult) && PlayFabEvents._instance.OnGetPlayerTagsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayerTagsResultEvent((GetPlayerTagsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayerTradesResponse) && PlayFabEvents._instance.OnGetPlayerTradesResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayerTradesResultEvent((GetPlayerTradesResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayFabIDsFromFacebookIDsResult) && PlayFabEvents._instance.OnGetPlayFabIDsFromFacebookIDsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromFacebookIDsResultEvent((GetPlayFabIDsFromFacebookIDsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayFabIDsFromFacebookInstantGamesIdsResult) && PlayFabEvents._instance.OnGetPlayFabIDsFromFacebookInstantGamesIdsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromFacebookInstantGamesIdsResultEvent((GetPlayFabIDsFromFacebookInstantGamesIdsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayFabIDsFromGameCenterIDsResult) && PlayFabEvents._instance.OnGetPlayFabIDsFromGameCenterIDsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromGameCenterIDsResultEvent((GetPlayFabIDsFromGameCenterIDsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayFabIDsFromGenericIDsResult) && PlayFabEvents._instance.OnGetPlayFabIDsFromGenericIDsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromGenericIDsResultEvent((GetPlayFabIDsFromGenericIDsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayFabIDsFromGoogleIDsResult) && PlayFabEvents._instance.OnGetPlayFabIDsFromGoogleIDsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromGoogleIDsResultEvent((GetPlayFabIDsFromGoogleIDsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult) && PlayFabEvents._instance.OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsResultEvent((GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayFabIDsFromKongregateIDsResult) && PlayFabEvents._instance.OnGetPlayFabIDsFromKongregateIDsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromKongregateIDsResultEvent((GetPlayFabIDsFromKongregateIDsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayFabIDsFromNintendoServiceAccountIdsResult) && PlayFabEvents._instance.OnGetPlayFabIDsFromNintendoServiceAccountIdsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromNintendoServiceAccountIdsResultEvent((GetPlayFabIDsFromNintendoServiceAccountIdsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayFabIDsFromNintendoSwitchDeviceIdsResult) && PlayFabEvents._instance.OnGetPlayFabIDsFromNintendoSwitchDeviceIdsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromNintendoSwitchDeviceIdsResultEvent((GetPlayFabIDsFromNintendoSwitchDeviceIdsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayFabIDsFromPSNAccountIDsResult) && PlayFabEvents._instance.OnGetPlayFabIDsFromPSNAccountIDsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromPSNAccountIDsResultEvent((GetPlayFabIDsFromPSNAccountIDsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayFabIDsFromSteamIDsResult) && PlayFabEvents._instance.OnGetPlayFabIDsFromSteamIDsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromSteamIDsResultEvent((GetPlayFabIDsFromSteamIDsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayFabIDsFromTwitchIDsResult) && PlayFabEvents._instance.OnGetPlayFabIDsFromTwitchIDsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromTwitchIDsResultEvent((GetPlayFabIDsFromTwitchIDsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPlayFabIDsFromXboxLiveIDsResult) && PlayFabEvents._instance.OnGetPlayFabIDsFromXboxLiveIDsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPlayFabIDsFromXboxLiveIDsResultEvent((GetPlayFabIDsFromXboxLiveIDsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPublisherDataResult) && PlayFabEvents._instance.OnGetPublisherDataResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPublisherDataResultEvent((GetPublisherDataResult)e.Result);
					return;
				}
				if (type2 == typeof(GetPurchaseResult) && PlayFabEvents._instance.OnGetPurchaseResultEvent != null)
				{
					PlayFabEvents._instance.OnGetPurchaseResultEvent((GetPurchaseResult)e.Result);
					return;
				}
				if (type2 == typeof(GetSharedGroupDataResult) && PlayFabEvents._instance.OnGetSharedGroupDataResultEvent != null)
				{
					PlayFabEvents._instance.OnGetSharedGroupDataResultEvent((GetSharedGroupDataResult)e.Result);
					return;
				}
				if (type2 == typeof(GetStoreItemsResult) && PlayFabEvents._instance.OnGetStoreItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetStoreItemsResultEvent((GetStoreItemsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetTimeResult) && PlayFabEvents._instance.OnGetTimeResultEvent != null)
				{
					PlayFabEvents._instance.OnGetTimeResultEvent((GetTimeResult)e.Result);
					return;
				}
				if (type2 == typeof(GetTitleDataResult) && PlayFabEvents._instance.OnGetTitleDataResultEvent != null)
				{
					PlayFabEvents._instance.OnGetTitleDataResultEvent((GetTitleDataResult)e.Result);
					return;
				}
				if (type2 == typeof(GetTitleNewsResult) && PlayFabEvents._instance.OnGetTitleNewsResultEvent != null)
				{
					PlayFabEvents._instance.OnGetTitleNewsResultEvent((GetTitleNewsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetTitlePublicKeyResult) && PlayFabEvents._instance.OnGetTitlePublicKeyResultEvent != null)
				{
					PlayFabEvents._instance.OnGetTitlePublicKeyResultEvent((GetTitlePublicKeyResult)e.Result);
					return;
				}
				if (type2 == typeof(GetTradeStatusResponse) && PlayFabEvents._instance.OnGetTradeStatusResultEvent != null)
				{
					PlayFabEvents._instance.OnGetTradeStatusResultEvent((GetTradeStatusResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetUserDataResult) && PlayFabEvents._instance.OnGetUserDataResultEvent != null)
				{
					PlayFabEvents._instance.OnGetUserDataResultEvent((GetUserDataResult)e.Result);
					return;
				}
				if (type2 == typeof(GetUserInventoryResult) && PlayFabEvents._instance.OnGetUserInventoryResultEvent != null)
				{
					PlayFabEvents._instance.OnGetUserInventoryResultEvent((GetUserInventoryResult)e.Result);
					return;
				}
				if (type2 == typeof(GetUserDataResult) && PlayFabEvents._instance.OnGetUserPublisherDataResultEvent != null)
				{
					PlayFabEvents._instance.OnGetUserPublisherDataResultEvent((GetUserDataResult)e.Result);
					return;
				}
				if (type2 == typeof(GetUserDataResult) && PlayFabEvents._instance.OnGetUserPublisherReadOnlyDataResultEvent != null)
				{
					PlayFabEvents._instance.OnGetUserPublisherReadOnlyDataResultEvent((GetUserDataResult)e.Result);
					return;
				}
				if (type2 == typeof(GetUserDataResult) && PlayFabEvents._instance.OnGetUserReadOnlyDataResultEvent != null)
				{
					PlayFabEvents._instance.OnGetUserReadOnlyDataResultEvent((GetUserDataResult)e.Result);
					return;
				}
				if (type2 == typeof(GrantCharacterToUserResult) && PlayFabEvents._instance.OnGrantCharacterToUserResultEvent != null)
				{
					PlayFabEvents._instance.OnGrantCharacterToUserResultEvent((GrantCharacterToUserResult)e.Result);
					return;
				}
				if (type2 == typeof(LinkAndroidDeviceIDResult) && PlayFabEvents._instance.OnLinkAndroidDeviceIDResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkAndroidDeviceIDResultEvent((LinkAndroidDeviceIDResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ClientModels.EmptyResult) && PlayFabEvents._instance.OnLinkAppleResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkAppleResultEvent((PlayFab.ClientModels.EmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(LinkCustomIDResult) && PlayFabEvents._instance.OnLinkCustomIDResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkCustomIDResultEvent((LinkCustomIDResult)e.Result);
					return;
				}
				if (type2 == typeof(LinkFacebookAccountResult) && PlayFabEvents._instance.OnLinkFacebookAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkFacebookAccountResultEvent((LinkFacebookAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(LinkFacebookInstantGamesIdResult) && PlayFabEvents._instance.OnLinkFacebookInstantGamesIdResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkFacebookInstantGamesIdResultEvent((LinkFacebookInstantGamesIdResult)e.Result);
					return;
				}
				if (type2 == typeof(LinkGameCenterAccountResult) && PlayFabEvents._instance.OnLinkGameCenterAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkGameCenterAccountResultEvent((LinkGameCenterAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(LinkGoogleAccountResult) && PlayFabEvents._instance.OnLinkGoogleAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkGoogleAccountResultEvent((LinkGoogleAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(LinkGooglePlayGamesServicesAccountResult) && PlayFabEvents._instance.OnLinkGooglePlayGamesServicesAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkGooglePlayGamesServicesAccountResultEvent((LinkGooglePlayGamesServicesAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(LinkIOSDeviceIDResult) && PlayFabEvents._instance.OnLinkIOSDeviceIDResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkIOSDeviceIDResultEvent((LinkIOSDeviceIDResult)e.Result);
					return;
				}
				if (type2 == typeof(LinkKongregateAccountResult) && PlayFabEvents._instance.OnLinkKongregateResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkKongregateResultEvent((LinkKongregateAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ClientModels.EmptyResult) && PlayFabEvents._instance.OnLinkNintendoServiceAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkNintendoServiceAccountResultEvent((PlayFab.ClientModels.EmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(LinkNintendoSwitchDeviceIdResult) && PlayFabEvents._instance.OnLinkNintendoSwitchDeviceIdResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkNintendoSwitchDeviceIdResultEvent((LinkNintendoSwitchDeviceIdResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ClientModels.EmptyResult) && PlayFabEvents._instance.OnLinkOpenIdConnectResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkOpenIdConnectResultEvent((PlayFab.ClientModels.EmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(LinkPSNAccountResult) && PlayFabEvents._instance.OnLinkPSNAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkPSNAccountResultEvent((LinkPSNAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(LinkSteamAccountResult) && PlayFabEvents._instance.OnLinkSteamAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkSteamAccountResultEvent((LinkSteamAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(LinkTwitchAccountResult) && PlayFabEvents._instance.OnLinkTwitchResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkTwitchResultEvent((LinkTwitchAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(LinkXboxAccountResult) && PlayFabEvents._instance.OnLinkXboxAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnLinkXboxAccountResultEvent((LinkXboxAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(MatchmakeResult) && PlayFabEvents._instance.OnMatchmakeResultEvent != null)
				{
					PlayFabEvents._instance.OnMatchmakeResultEvent((MatchmakeResult)e.Result);
					return;
				}
				if (type2 == typeof(OpenTradeResponse) && PlayFabEvents._instance.OnOpenTradeResultEvent != null)
				{
					PlayFabEvents._instance.OnOpenTradeResultEvent((OpenTradeResponse)e.Result);
					return;
				}
				if (type2 == typeof(PayForPurchaseResult) && PlayFabEvents._instance.OnPayForPurchaseResultEvent != null)
				{
					PlayFabEvents._instance.OnPayForPurchaseResultEvent((PayForPurchaseResult)e.Result);
					return;
				}
				if (type2 == typeof(PurchaseItemResult) && PlayFabEvents._instance.OnPurchaseItemResultEvent != null)
				{
					PlayFabEvents._instance.OnPurchaseItemResultEvent((PurchaseItemResult)e.Result);
					return;
				}
				if (type2 == typeof(RedeemCouponResult) && PlayFabEvents._instance.OnRedeemCouponResultEvent != null)
				{
					PlayFabEvents._instance.OnRedeemCouponResultEvent((RedeemCouponResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ClientModels.EmptyResponse) && PlayFabEvents._instance.OnRefreshPSNAuthTokenResultEvent != null)
				{
					PlayFabEvents._instance.OnRefreshPSNAuthTokenResultEvent((PlayFab.ClientModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(RegisterForIOSPushNotificationResult) && PlayFabEvents._instance.OnRegisterForIOSPushNotificationResultEvent != null)
				{
					PlayFabEvents._instance.OnRegisterForIOSPushNotificationResultEvent((RegisterForIOSPushNotificationResult)e.Result);
					return;
				}
				if (type2 == typeof(RegisterPlayFabUserResult) && PlayFabEvents._instance.OnRegisterPlayFabUserResultEvent != null)
				{
					PlayFabEvents._instance.OnRegisterPlayFabUserResultEvent((RegisterPlayFabUserResult)e.Result);
					return;
				}
				if (type2 == typeof(RemoveContactEmailResult) && PlayFabEvents._instance.OnRemoveContactEmailResultEvent != null)
				{
					PlayFabEvents._instance.OnRemoveContactEmailResultEvent((RemoveContactEmailResult)e.Result);
					return;
				}
				if (type2 == typeof(RemoveFriendResult) && PlayFabEvents._instance.OnRemoveFriendResultEvent != null)
				{
					PlayFabEvents._instance.OnRemoveFriendResultEvent((RemoveFriendResult)e.Result);
					return;
				}
				if (type2 == typeof(RemoveGenericIDResult) && PlayFabEvents._instance.OnRemoveGenericIDResultEvent != null)
				{
					PlayFabEvents._instance.OnRemoveGenericIDResultEvent((RemoveGenericIDResult)e.Result);
					return;
				}
				if (type2 == typeof(RemoveSharedGroupMembersResult) && PlayFabEvents._instance.OnRemoveSharedGroupMembersResultEvent != null)
				{
					PlayFabEvents._instance.OnRemoveSharedGroupMembersResultEvent((RemoveSharedGroupMembersResult)e.Result);
					return;
				}
				if (type2 == typeof(ReportAdActivityResult) && PlayFabEvents._instance.OnReportAdActivityResultEvent != null)
				{
					PlayFabEvents._instance.OnReportAdActivityResultEvent((ReportAdActivityResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ClientModels.EmptyResponse) && PlayFabEvents._instance.OnReportDeviceInfoResultEvent != null)
				{
					PlayFabEvents._instance.OnReportDeviceInfoResultEvent((PlayFab.ClientModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(ReportPlayerClientResult) && PlayFabEvents._instance.OnReportPlayerResultEvent != null)
				{
					PlayFabEvents._instance.OnReportPlayerResultEvent((ReportPlayerClientResult)e.Result);
					return;
				}
				if (type2 == typeof(RestoreIOSPurchasesResult) && PlayFabEvents._instance.OnRestoreIOSPurchasesResultEvent != null)
				{
					PlayFabEvents._instance.OnRestoreIOSPurchasesResultEvent((RestoreIOSPurchasesResult)e.Result);
					return;
				}
				if (type2 == typeof(RewardAdActivityResult) && PlayFabEvents._instance.OnRewardAdActivityResultEvent != null)
				{
					PlayFabEvents._instance.OnRewardAdActivityResultEvent((RewardAdActivityResult)e.Result);
					return;
				}
				if (type2 == typeof(SendAccountRecoveryEmailResult) && PlayFabEvents._instance.OnSendAccountRecoveryEmailResultEvent != null)
				{
					PlayFabEvents._instance.OnSendAccountRecoveryEmailResultEvent((SendAccountRecoveryEmailResult)e.Result);
					return;
				}
				if (type2 == typeof(SetFriendTagsResult) && PlayFabEvents._instance.OnSetFriendTagsResultEvent != null)
				{
					PlayFabEvents._instance.OnSetFriendTagsResultEvent((SetFriendTagsResult)e.Result);
					return;
				}
				if (type2 == typeof(SetPlayerSecretResult) && PlayFabEvents._instance.OnSetPlayerSecretResultEvent != null)
				{
					PlayFabEvents._instance.OnSetPlayerSecretResultEvent((SetPlayerSecretResult)e.Result);
					return;
				}
				if (type2 == typeof(StartPurchaseResult) && PlayFabEvents._instance.OnStartPurchaseResultEvent != null)
				{
					PlayFabEvents._instance.OnStartPurchaseResultEvent((StartPurchaseResult)e.Result);
					return;
				}
				if (type2 == typeof(ModifyUserVirtualCurrencyResult) && PlayFabEvents._instance.OnSubtractUserVirtualCurrencyResultEvent != null)
				{
					PlayFabEvents._instance.OnSubtractUserVirtualCurrencyResultEvent((ModifyUserVirtualCurrencyResult)e.Result);
					return;
				}
				if (type2 == typeof(UnlinkAndroidDeviceIDResult) && PlayFabEvents._instance.OnUnlinkAndroidDeviceIDResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkAndroidDeviceIDResultEvent((UnlinkAndroidDeviceIDResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ClientModels.EmptyResponse) && PlayFabEvents._instance.OnUnlinkAppleResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkAppleResultEvent((PlayFab.ClientModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(UnlinkCustomIDResult) && PlayFabEvents._instance.OnUnlinkCustomIDResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkCustomIDResultEvent((UnlinkCustomIDResult)e.Result);
					return;
				}
				if (type2 == typeof(UnlinkFacebookAccountResult) && PlayFabEvents._instance.OnUnlinkFacebookAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkFacebookAccountResultEvent((UnlinkFacebookAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(UnlinkFacebookInstantGamesIdResult) && PlayFabEvents._instance.OnUnlinkFacebookInstantGamesIdResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkFacebookInstantGamesIdResultEvent((UnlinkFacebookInstantGamesIdResult)e.Result);
					return;
				}
				if (type2 == typeof(UnlinkGameCenterAccountResult) && PlayFabEvents._instance.OnUnlinkGameCenterAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkGameCenterAccountResultEvent((UnlinkGameCenterAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(UnlinkGoogleAccountResult) && PlayFabEvents._instance.OnUnlinkGoogleAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkGoogleAccountResultEvent((UnlinkGoogleAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(UnlinkGooglePlayGamesServicesAccountResult) && PlayFabEvents._instance.OnUnlinkGooglePlayGamesServicesAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkGooglePlayGamesServicesAccountResultEvent((UnlinkGooglePlayGamesServicesAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(UnlinkIOSDeviceIDResult) && PlayFabEvents._instance.OnUnlinkIOSDeviceIDResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkIOSDeviceIDResultEvent((UnlinkIOSDeviceIDResult)e.Result);
					return;
				}
				if (type2 == typeof(UnlinkKongregateAccountResult) && PlayFabEvents._instance.OnUnlinkKongregateResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkKongregateResultEvent((UnlinkKongregateAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ClientModels.EmptyResponse) && PlayFabEvents._instance.OnUnlinkNintendoServiceAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkNintendoServiceAccountResultEvent((PlayFab.ClientModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(UnlinkNintendoSwitchDeviceIdResult) && PlayFabEvents._instance.OnUnlinkNintendoSwitchDeviceIdResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkNintendoSwitchDeviceIdResultEvent((UnlinkNintendoSwitchDeviceIdResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ClientModels.EmptyResponse) && PlayFabEvents._instance.OnUnlinkOpenIdConnectResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkOpenIdConnectResultEvent((PlayFab.ClientModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(UnlinkPSNAccountResult) && PlayFabEvents._instance.OnUnlinkPSNAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkPSNAccountResultEvent((UnlinkPSNAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(UnlinkSteamAccountResult) && PlayFabEvents._instance.OnUnlinkSteamAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkSteamAccountResultEvent((UnlinkSteamAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(UnlinkTwitchAccountResult) && PlayFabEvents._instance.OnUnlinkTwitchResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkTwitchResultEvent((UnlinkTwitchAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(UnlinkXboxAccountResult) && PlayFabEvents._instance.OnUnlinkXboxAccountResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlinkXboxAccountResultEvent((UnlinkXboxAccountResult)e.Result);
					return;
				}
				if (type2 == typeof(UnlockContainerItemResult) && PlayFabEvents._instance.OnUnlockContainerInstanceResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlockContainerInstanceResultEvent((UnlockContainerItemResult)e.Result);
					return;
				}
				if (type2 == typeof(UnlockContainerItemResult) && PlayFabEvents._instance.OnUnlockContainerItemResultEvent != null)
				{
					PlayFabEvents._instance.OnUnlockContainerItemResultEvent((UnlockContainerItemResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ClientModels.EmptyResponse) && PlayFabEvents._instance.OnUpdateAvatarUrlResultEvent != null)
				{
					PlayFabEvents._instance.OnUpdateAvatarUrlResultEvent((PlayFab.ClientModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(UpdateCharacterDataResult) && PlayFabEvents._instance.OnUpdateCharacterDataResultEvent != null)
				{
					PlayFabEvents._instance.OnUpdateCharacterDataResultEvent((UpdateCharacterDataResult)e.Result);
					return;
				}
				if (type2 == typeof(UpdateCharacterStatisticsResult) && PlayFabEvents._instance.OnUpdateCharacterStatisticsResultEvent != null)
				{
					PlayFabEvents._instance.OnUpdateCharacterStatisticsResultEvent((UpdateCharacterStatisticsResult)e.Result);
					return;
				}
				if (type2 == typeof(UpdatePlayerStatisticsResult) && PlayFabEvents._instance.OnUpdatePlayerStatisticsResultEvent != null)
				{
					PlayFabEvents._instance.OnUpdatePlayerStatisticsResultEvent((UpdatePlayerStatisticsResult)e.Result);
					return;
				}
				if (type2 == typeof(UpdateSharedGroupDataResult) && PlayFabEvents._instance.OnUpdateSharedGroupDataResultEvent != null)
				{
					PlayFabEvents._instance.OnUpdateSharedGroupDataResultEvent((UpdateSharedGroupDataResult)e.Result);
					return;
				}
				if (type2 == typeof(UpdateUserDataResult) && PlayFabEvents._instance.OnUpdateUserDataResultEvent != null)
				{
					PlayFabEvents._instance.OnUpdateUserDataResultEvent((UpdateUserDataResult)e.Result);
					return;
				}
				if (type2 == typeof(UpdateUserDataResult) && PlayFabEvents._instance.OnUpdateUserPublisherDataResultEvent != null)
				{
					PlayFabEvents._instance.OnUpdateUserPublisherDataResultEvent((UpdateUserDataResult)e.Result);
					return;
				}
				if (type2 == typeof(UpdateUserTitleDisplayNameResult) && PlayFabEvents._instance.OnUpdateUserTitleDisplayNameResultEvent != null)
				{
					PlayFabEvents._instance.OnUpdateUserTitleDisplayNameResultEvent((UpdateUserTitleDisplayNameResult)e.Result);
					return;
				}
				if (type2 == typeof(ValidateAmazonReceiptResult) && PlayFabEvents._instance.OnValidateAmazonIAPReceiptResultEvent != null)
				{
					PlayFabEvents._instance.OnValidateAmazonIAPReceiptResultEvent((ValidateAmazonReceiptResult)e.Result);
					return;
				}
				if (type2 == typeof(ValidateGooglePlayPurchaseResult) && PlayFabEvents._instance.OnValidateGooglePlayPurchaseResultEvent != null)
				{
					PlayFabEvents._instance.OnValidateGooglePlayPurchaseResultEvent((ValidateGooglePlayPurchaseResult)e.Result);
					return;
				}
				if (type2 == typeof(ValidateIOSReceiptResult) && PlayFabEvents._instance.OnValidateIOSReceiptResultEvent != null)
				{
					PlayFabEvents._instance.OnValidateIOSReceiptResultEvent((ValidateIOSReceiptResult)e.Result);
					return;
				}
				if (type2 == typeof(ValidateWindowsReceiptResult) && PlayFabEvents._instance.OnValidateWindowsStoreReceiptResultEvent != null)
				{
					PlayFabEvents._instance.OnValidateWindowsStoreReceiptResultEvent((ValidateWindowsReceiptResult)e.Result);
					return;
				}
				if (type2 == typeof(WriteEventResponse) && PlayFabEvents._instance.OnWriteCharacterEventResultEvent != null)
				{
					PlayFabEvents._instance.OnWriteCharacterEventResultEvent((WriteEventResponse)e.Result);
					return;
				}
				if (type2 == typeof(WriteEventResponse) && PlayFabEvents._instance.OnWritePlayerEventResultEvent != null)
				{
					PlayFabEvents._instance.OnWritePlayerEventResultEvent((WriteEventResponse)e.Result);
					return;
				}
				if (type2 == typeof(WriteEventResponse) && PlayFabEvents._instance.OnWriteTitleEventResultEvent != null)
				{
					PlayFabEvents._instance.OnWriteTitleEventResultEvent((WriteEventResponse)e.Result);
					return;
				}
				if (type2 == typeof(AuthenticateCustomIdResult) && PlayFabEvents._instance.OnAuthenticationAuthenticateGameServerWithCustomIdResultEvent != null)
				{
					PlayFabEvents._instance.OnAuthenticationAuthenticateGameServerWithCustomIdResultEvent((AuthenticateCustomIdResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.AuthenticationModels.EmptyResponse) && PlayFabEvents._instance.OnAuthenticationDeleteResultEvent != null)
				{
					PlayFabEvents._instance.OnAuthenticationDeleteResultEvent((PlayFab.AuthenticationModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetEntityTokenResponse) && PlayFabEvents._instance.OnAuthenticationGetEntityTokenResultEvent != null)
				{
					PlayFabEvents._instance.OnAuthenticationGetEntityTokenResultEvent((GetEntityTokenResponse)e.Result);
					return;
				}
				if (type2 == typeof(ValidateEntityTokenResponse) && PlayFabEvents._instance.OnAuthenticationValidateEntityTokenResultEvent != null)
				{
					PlayFabEvents._instance.OnAuthenticationValidateEntityTokenResultEvent((ValidateEntityTokenResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.CloudScriptModels.ExecuteCloudScriptResult) && PlayFabEvents._instance.OnCloudScriptExecuteEntityCloudScriptResultEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptExecuteEntityCloudScriptResultEvent((PlayFab.CloudScriptModels.ExecuteCloudScriptResult)e.Result);
					return;
				}
				if (type2 == typeof(ExecuteFunctionResult) && PlayFabEvents._instance.OnCloudScriptExecuteFunctionResultEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptExecuteFunctionResultEvent((ExecuteFunctionResult)e.Result);
					return;
				}
				if (type2 == typeof(GetFunctionResult) && PlayFabEvents._instance.OnCloudScriptGetFunctionResultEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptGetFunctionResultEvent((GetFunctionResult)e.Result);
					return;
				}
				if (type2 == typeof(ListFunctionsResult) && PlayFabEvents._instance.OnCloudScriptListFunctionsResultEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptListFunctionsResultEvent((ListFunctionsResult)e.Result);
					return;
				}
				if (type2 == typeof(ListHttpFunctionsResult) && PlayFabEvents._instance.OnCloudScriptListHttpFunctionsResultEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptListHttpFunctionsResultEvent((ListHttpFunctionsResult)e.Result);
					return;
				}
				if (type2 == typeof(ListQueuedFunctionsResult) && PlayFabEvents._instance.OnCloudScriptListQueuedFunctionsResultEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptListQueuedFunctionsResultEvent((ListQueuedFunctionsResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.CloudScriptModels.EmptyResult) && PlayFabEvents._instance.OnCloudScriptPostFunctionResultForEntityTriggeredActionResultEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptPostFunctionResultForEntityTriggeredActionResultEvent((PlayFab.CloudScriptModels.EmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.CloudScriptModels.EmptyResult) && PlayFabEvents._instance.OnCloudScriptPostFunctionResultForFunctionExecutionResultEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptPostFunctionResultForFunctionExecutionResultEvent((PlayFab.CloudScriptModels.EmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.CloudScriptModels.EmptyResult) && PlayFabEvents._instance.OnCloudScriptPostFunctionResultForPlayerTriggeredActionResultEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptPostFunctionResultForPlayerTriggeredActionResultEvent((PlayFab.CloudScriptModels.EmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.CloudScriptModels.EmptyResult) && PlayFabEvents._instance.OnCloudScriptPostFunctionResultForScheduledTaskResultEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptPostFunctionResultForScheduledTaskResultEvent((PlayFab.CloudScriptModels.EmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.CloudScriptModels.EmptyResult) && PlayFabEvents._instance.OnCloudScriptRegisterHttpFunctionResultEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptRegisterHttpFunctionResultEvent((PlayFab.CloudScriptModels.EmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.CloudScriptModels.EmptyResult) && PlayFabEvents._instance.OnCloudScriptRegisterQueuedFunctionResultEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptRegisterQueuedFunctionResultEvent((PlayFab.CloudScriptModels.EmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.CloudScriptModels.EmptyResult) && PlayFabEvents._instance.OnCloudScriptUnregisterFunctionResultEvent != null)
				{
					PlayFabEvents._instance.OnCloudScriptUnregisterFunctionResultEvent((PlayFab.CloudScriptModels.EmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(AbortFileUploadsResponse) && PlayFabEvents._instance.OnDataAbortFileUploadsResultEvent != null)
				{
					PlayFabEvents._instance.OnDataAbortFileUploadsResultEvent((AbortFileUploadsResponse)e.Result);
					return;
				}
				if (type2 == typeof(DeleteFilesResponse) && PlayFabEvents._instance.OnDataDeleteFilesResultEvent != null)
				{
					PlayFabEvents._instance.OnDataDeleteFilesResultEvent((DeleteFilesResponse)e.Result);
					return;
				}
				if (type2 == typeof(FinalizeFileUploadsResponse) && PlayFabEvents._instance.OnDataFinalizeFileUploadsResultEvent != null)
				{
					PlayFabEvents._instance.OnDataFinalizeFileUploadsResultEvent((FinalizeFileUploadsResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetFilesResponse) && PlayFabEvents._instance.OnDataGetFilesResultEvent != null)
				{
					PlayFabEvents._instance.OnDataGetFilesResultEvent((GetFilesResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetObjectsResponse) && PlayFabEvents._instance.OnDataGetObjectsResultEvent != null)
				{
					PlayFabEvents._instance.OnDataGetObjectsResultEvent((GetObjectsResponse)e.Result);
					return;
				}
				if (type2 == typeof(InitiateFileUploadsResponse) && PlayFabEvents._instance.OnDataInitiateFileUploadsResultEvent != null)
				{
					PlayFabEvents._instance.OnDataInitiateFileUploadsResultEvent((InitiateFileUploadsResponse)e.Result);
					return;
				}
				if (type2 == typeof(SetObjectsResponse) && PlayFabEvents._instance.OnDataSetObjectsResultEvent != null)
				{
					PlayFabEvents._instance.OnDataSetObjectsResultEvent((SetObjectsResponse)e.Result);
					return;
				}
				if (type2 == typeof(AddInventoryItemsResponse) && PlayFabEvents._instance.OnEconomyAddInventoryItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyAddInventoryItemsResultEvent((AddInventoryItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(CreateDraftItemResponse) && PlayFabEvents._instance.OnEconomyCreateDraftItemResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyCreateDraftItemResultEvent((CreateDraftItemResponse)e.Result);
					return;
				}
				if (type2 == typeof(CreateUploadUrlsResponse) && PlayFabEvents._instance.OnEconomyCreateUploadUrlsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyCreateUploadUrlsResultEvent((CreateUploadUrlsResponse)e.Result);
					return;
				}
				if (type2 == typeof(DeleteEntityItemReviewsResponse) && PlayFabEvents._instance.OnEconomyDeleteEntityItemReviewsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyDeleteEntityItemReviewsResultEvent((DeleteEntityItemReviewsResponse)e.Result);
					return;
				}
				if (type2 == typeof(DeleteInventoryCollectionResponse) && PlayFabEvents._instance.OnEconomyDeleteInventoryCollectionResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyDeleteInventoryCollectionResultEvent((DeleteInventoryCollectionResponse)e.Result);
					return;
				}
				if (type2 == typeof(DeleteInventoryItemsResponse) && PlayFabEvents._instance.OnEconomyDeleteInventoryItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyDeleteInventoryItemsResultEvent((DeleteInventoryItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(DeleteItemResponse) && PlayFabEvents._instance.OnEconomyDeleteItemResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyDeleteItemResultEvent((DeleteItemResponse)e.Result);
					return;
				}
				if (type2 == typeof(ExecuteInventoryOperationsResponse) && PlayFabEvents._instance.OnEconomyExecuteInventoryOperationsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyExecuteInventoryOperationsResultEvent((ExecuteInventoryOperationsResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetCatalogConfigResponse) && PlayFabEvents._instance.OnEconomyGetCatalogConfigResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetCatalogConfigResultEvent((GetCatalogConfigResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetDraftItemResponse) && PlayFabEvents._instance.OnEconomyGetDraftItemResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetDraftItemResultEvent((GetDraftItemResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetDraftItemsResponse) && PlayFabEvents._instance.OnEconomyGetDraftItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetDraftItemsResultEvent((GetDraftItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetEntityDraftItemsResponse) && PlayFabEvents._instance.OnEconomyGetEntityDraftItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetEntityDraftItemsResultEvent((GetEntityDraftItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetEntityItemReviewResponse) && PlayFabEvents._instance.OnEconomyGetEntityItemReviewResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetEntityItemReviewResultEvent((GetEntityItemReviewResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetInventoryCollectionIdsResponse) && PlayFabEvents._instance.OnEconomyGetInventoryCollectionIdsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetInventoryCollectionIdsResultEvent((GetInventoryCollectionIdsResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetInventoryItemsResponse) && PlayFabEvents._instance.OnEconomyGetInventoryItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetInventoryItemsResultEvent((GetInventoryItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetItemResponse) && PlayFabEvents._instance.OnEconomyGetItemResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetItemResultEvent((GetItemResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetItemContainersResponse) && PlayFabEvents._instance.OnEconomyGetItemContainersResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetItemContainersResultEvent((GetItemContainersResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetItemModerationStateResponse) && PlayFabEvents._instance.OnEconomyGetItemModerationStateResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetItemModerationStateResultEvent((GetItemModerationStateResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetItemPublishStatusResponse) && PlayFabEvents._instance.OnEconomyGetItemPublishStatusResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetItemPublishStatusResultEvent((GetItemPublishStatusResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetItemReviewsResponse) && PlayFabEvents._instance.OnEconomyGetItemReviewsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetItemReviewsResultEvent((GetItemReviewsResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetItemReviewSummaryResponse) && PlayFabEvents._instance.OnEconomyGetItemReviewSummaryResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetItemReviewSummaryResultEvent((GetItemReviewSummaryResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetItemsResponse) && PlayFabEvents._instance.OnEconomyGetItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetItemsResultEvent((GetItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetMicrosoftStoreAccessTokensResponse) && PlayFabEvents._instance.OnEconomyGetMicrosoftStoreAccessTokensResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyGetMicrosoftStoreAccessTokensResultEvent((GetMicrosoftStoreAccessTokensResponse)e.Result);
					return;
				}
				if (type2 == typeof(PublishDraftItemResponse) && PlayFabEvents._instance.OnEconomyPublishDraftItemResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyPublishDraftItemResultEvent((PublishDraftItemResponse)e.Result);
					return;
				}
				if (type2 == typeof(PurchaseInventoryItemsResponse) && PlayFabEvents._instance.OnEconomyPurchaseInventoryItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyPurchaseInventoryItemsResultEvent((PurchaseInventoryItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(RedeemAppleAppStoreInventoryItemsResponse) && PlayFabEvents._instance.OnEconomyRedeemAppleAppStoreInventoryItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyRedeemAppleAppStoreInventoryItemsResultEvent((RedeemAppleAppStoreInventoryItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(RedeemGooglePlayInventoryItemsResponse) && PlayFabEvents._instance.OnEconomyRedeemGooglePlayInventoryItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyRedeemGooglePlayInventoryItemsResultEvent((RedeemGooglePlayInventoryItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(RedeemMicrosoftStoreInventoryItemsResponse) && PlayFabEvents._instance.OnEconomyRedeemMicrosoftStoreInventoryItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyRedeemMicrosoftStoreInventoryItemsResultEvent((RedeemMicrosoftStoreInventoryItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(RedeemNintendoEShopInventoryItemsResponse) && PlayFabEvents._instance.OnEconomyRedeemNintendoEShopInventoryItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyRedeemNintendoEShopInventoryItemsResultEvent((RedeemNintendoEShopInventoryItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(RedeemPlayStationStoreInventoryItemsResponse) && PlayFabEvents._instance.OnEconomyRedeemPlayStationStoreInventoryItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyRedeemPlayStationStoreInventoryItemsResultEvent((RedeemPlayStationStoreInventoryItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(RedeemSteamInventoryItemsResponse) && PlayFabEvents._instance.OnEconomyRedeemSteamInventoryItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyRedeemSteamInventoryItemsResultEvent((RedeemSteamInventoryItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(ReportItemResponse) && PlayFabEvents._instance.OnEconomyReportItemResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyReportItemResultEvent((ReportItemResponse)e.Result);
					return;
				}
				if (type2 == typeof(ReportItemReviewResponse) && PlayFabEvents._instance.OnEconomyReportItemReviewResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyReportItemReviewResultEvent((ReportItemReviewResponse)e.Result);
					return;
				}
				if (type2 == typeof(ReviewItemResponse) && PlayFabEvents._instance.OnEconomyReviewItemResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyReviewItemResultEvent((ReviewItemResponse)e.Result);
					return;
				}
				if (type2 == typeof(SearchItemsResponse) && PlayFabEvents._instance.OnEconomySearchItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomySearchItemsResultEvent((SearchItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(SetItemModerationStateResponse) && PlayFabEvents._instance.OnEconomySetItemModerationStateResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomySetItemModerationStateResultEvent((SetItemModerationStateResponse)e.Result);
					return;
				}
				if (type2 == typeof(SubmitItemReviewVoteResponse) && PlayFabEvents._instance.OnEconomySubmitItemReviewVoteResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomySubmitItemReviewVoteResultEvent((SubmitItemReviewVoteResponse)e.Result);
					return;
				}
				if (type2 == typeof(SubtractInventoryItemsResponse) && PlayFabEvents._instance.OnEconomySubtractInventoryItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomySubtractInventoryItemsResultEvent((SubtractInventoryItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(TakedownItemReviewsResponse) && PlayFabEvents._instance.OnEconomyTakedownItemReviewsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyTakedownItemReviewsResultEvent((TakedownItemReviewsResponse)e.Result);
					return;
				}
				if (type2 == typeof(TransferInventoryItemsResponse) && PlayFabEvents._instance.OnEconomyTransferInventoryItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyTransferInventoryItemsResultEvent((TransferInventoryItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(UpdateCatalogConfigResponse) && PlayFabEvents._instance.OnEconomyUpdateCatalogConfigResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyUpdateCatalogConfigResultEvent((UpdateCatalogConfigResponse)e.Result);
					return;
				}
				if (type2 == typeof(UpdateDraftItemResponse) && PlayFabEvents._instance.OnEconomyUpdateDraftItemResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyUpdateDraftItemResultEvent((UpdateDraftItemResponse)e.Result);
					return;
				}
				if (type2 == typeof(UpdateInventoryItemsResponse) && PlayFabEvents._instance.OnEconomyUpdateInventoryItemsResultEvent != null)
				{
					PlayFabEvents._instance.OnEconomyUpdateInventoryItemsResultEvent((UpdateInventoryItemsResponse)e.Result);
					return;
				}
				if (type2 == typeof(WriteEventsResponse) && PlayFabEvents._instance.OnEventsWriteEventsResultEvent != null)
				{
					PlayFabEvents._instance.OnEventsWriteEventsResultEvent((WriteEventsResponse)e.Result);
					return;
				}
				if (type2 == typeof(WriteEventsResponse) && PlayFabEvents._instance.OnEventsWriteTelemetryEventsResultEvent != null)
				{
					PlayFabEvents._instance.OnEventsWriteTelemetryEventsResultEvent((WriteEventsResponse)e.Result);
					return;
				}
				if (type2 == typeof(CreateExclusionGroupResult) && PlayFabEvents._instance.OnExperimentationCreateExclusionGroupResultEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationCreateExclusionGroupResultEvent((CreateExclusionGroupResult)e.Result);
					return;
				}
				if (type2 == typeof(CreateExperimentResult) && PlayFabEvents._instance.OnExperimentationCreateExperimentResultEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationCreateExperimentResultEvent((CreateExperimentResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ExperimentationModels.EmptyResponse) && PlayFabEvents._instance.OnExperimentationDeleteExclusionGroupResultEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationDeleteExclusionGroupResultEvent((PlayFab.ExperimentationModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ExperimentationModels.EmptyResponse) && PlayFabEvents._instance.OnExperimentationDeleteExperimentResultEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationDeleteExperimentResultEvent((PlayFab.ExperimentationModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetExclusionGroupsResult) && PlayFabEvents._instance.OnExperimentationGetExclusionGroupsResultEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationGetExclusionGroupsResultEvent((GetExclusionGroupsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetExclusionGroupTrafficResult) && PlayFabEvents._instance.OnExperimentationGetExclusionGroupTrafficResultEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationGetExclusionGroupTrafficResultEvent((GetExclusionGroupTrafficResult)e.Result);
					return;
				}
				if (type2 == typeof(GetExperimentsResult) && PlayFabEvents._instance.OnExperimentationGetExperimentsResultEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationGetExperimentsResultEvent((GetExperimentsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetLatestScorecardResult) && PlayFabEvents._instance.OnExperimentationGetLatestScorecardResultEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationGetLatestScorecardResultEvent((GetLatestScorecardResult)e.Result);
					return;
				}
				if (type2 == typeof(GetTreatmentAssignmentResult) && PlayFabEvents._instance.OnExperimentationGetTreatmentAssignmentResultEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationGetTreatmentAssignmentResultEvent((GetTreatmentAssignmentResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ExperimentationModels.EmptyResponse) && PlayFabEvents._instance.OnExperimentationStartExperimentResultEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationStartExperimentResultEvent((PlayFab.ExperimentationModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ExperimentationModels.EmptyResponse) && PlayFabEvents._instance.OnExperimentationStopExperimentResultEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationStopExperimentResultEvent((PlayFab.ExperimentationModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ExperimentationModels.EmptyResponse) && PlayFabEvents._instance.OnExperimentationUpdateExclusionGroupResultEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationUpdateExclusionGroupResultEvent((PlayFab.ExperimentationModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.ExperimentationModels.EmptyResponse) && PlayFabEvents._instance.OnExperimentationUpdateExperimentResultEvent != null)
				{
					PlayFabEvents._instance.OnExperimentationUpdateExperimentResultEvent((PlayFab.ExperimentationModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(InsightsGetDetailsResponse) && PlayFabEvents._instance.OnInsightsGetDetailsResultEvent != null)
				{
					PlayFabEvents._instance.OnInsightsGetDetailsResultEvent((InsightsGetDetailsResponse)e.Result);
					return;
				}
				if (type2 == typeof(InsightsGetLimitsResponse) && PlayFabEvents._instance.OnInsightsGetLimitsResultEvent != null)
				{
					PlayFabEvents._instance.OnInsightsGetLimitsResultEvent((InsightsGetLimitsResponse)e.Result);
					return;
				}
				if (type2 == typeof(InsightsGetOperationStatusResponse) && PlayFabEvents._instance.OnInsightsGetOperationStatusResultEvent != null)
				{
					PlayFabEvents._instance.OnInsightsGetOperationStatusResultEvent((InsightsGetOperationStatusResponse)e.Result);
					return;
				}
				if (type2 == typeof(InsightsGetPendingOperationsResponse) && PlayFabEvents._instance.OnInsightsGetPendingOperationsResultEvent != null)
				{
					PlayFabEvents._instance.OnInsightsGetPendingOperationsResultEvent((InsightsGetPendingOperationsResponse)e.Result);
					return;
				}
				if (type2 == typeof(InsightsOperationResponse) && PlayFabEvents._instance.OnInsightsSetPerformanceResultEvent != null)
				{
					PlayFabEvents._instance.OnInsightsSetPerformanceResultEvent((InsightsOperationResponse)e.Result);
					return;
				}
				if (type2 == typeof(InsightsOperationResponse) && PlayFabEvents._instance.OnInsightsSetStorageRetentionResultEvent != null)
				{
					PlayFabEvents._instance.OnInsightsSetStorageRetentionResultEvent((InsightsOperationResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.GroupsModels.EmptyResponse) && PlayFabEvents._instance.OnGroupsAcceptGroupApplicationResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsAcceptGroupApplicationResultEvent((PlayFab.GroupsModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.GroupsModels.EmptyResponse) && PlayFabEvents._instance.OnGroupsAcceptGroupInvitationResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsAcceptGroupInvitationResultEvent((PlayFab.GroupsModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.GroupsModels.EmptyResponse) && PlayFabEvents._instance.OnGroupsAddMembersResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsAddMembersResultEvent((PlayFab.GroupsModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(ApplyToGroupResponse) && PlayFabEvents._instance.OnGroupsApplyToGroupResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsApplyToGroupResultEvent((ApplyToGroupResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.GroupsModels.EmptyResponse) && PlayFabEvents._instance.OnGroupsBlockEntityResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsBlockEntityResultEvent((PlayFab.GroupsModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.GroupsModels.EmptyResponse) && PlayFabEvents._instance.OnGroupsChangeMemberRoleResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsChangeMemberRoleResultEvent((PlayFab.GroupsModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(CreateGroupResponse) && PlayFabEvents._instance.OnGroupsCreateGroupResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsCreateGroupResultEvent((CreateGroupResponse)e.Result);
					return;
				}
				if (type2 == typeof(CreateGroupRoleResponse) && PlayFabEvents._instance.OnGroupsCreateRoleResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsCreateRoleResultEvent((CreateGroupRoleResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.GroupsModels.EmptyResponse) && PlayFabEvents._instance.OnGroupsDeleteGroupResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsDeleteGroupResultEvent((PlayFab.GroupsModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.GroupsModels.EmptyResponse) && PlayFabEvents._instance.OnGroupsDeleteRoleResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsDeleteRoleResultEvent((PlayFab.GroupsModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetGroupResponse) && PlayFabEvents._instance.OnGroupsGetGroupResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsGetGroupResultEvent((GetGroupResponse)e.Result);
					return;
				}
				if (type2 == typeof(InviteToGroupResponse) && PlayFabEvents._instance.OnGroupsInviteToGroupResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsInviteToGroupResultEvent((InviteToGroupResponse)e.Result);
					return;
				}
				if (type2 == typeof(IsMemberResponse) && PlayFabEvents._instance.OnGroupsIsMemberResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsIsMemberResultEvent((IsMemberResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListGroupApplicationsResponse) && PlayFabEvents._instance.OnGroupsListGroupApplicationsResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsListGroupApplicationsResultEvent((ListGroupApplicationsResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListGroupBlocksResponse) && PlayFabEvents._instance.OnGroupsListGroupBlocksResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsListGroupBlocksResultEvent((ListGroupBlocksResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListGroupInvitationsResponse) && PlayFabEvents._instance.OnGroupsListGroupInvitationsResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsListGroupInvitationsResultEvent((ListGroupInvitationsResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListGroupMembersResponse) && PlayFabEvents._instance.OnGroupsListGroupMembersResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsListGroupMembersResultEvent((ListGroupMembersResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListMembershipResponse) && PlayFabEvents._instance.OnGroupsListMembershipResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsListMembershipResultEvent((ListMembershipResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListMembershipOpportunitiesResponse) && PlayFabEvents._instance.OnGroupsListMembershipOpportunitiesResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsListMembershipOpportunitiesResultEvent((ListMembershipOpportunitiesResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.GroupsModels.EmptyResponse) && PlayFabEvents._instance.OnGroupsRemoveGroupApplicationResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsRemoveGroupApplicationResultEvent((PlayFab.GroupsModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.GroupsModels.EmptyResponse) && PlayFabEvents._instance.OnGroupsRemoveGroupInvitationResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsRemoveGroupInvitationResultEvent((PlayFab.GroupsModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.GroupsModels.EmptyResponse) && PlayFabEvents._instance.OnGroupsRemoveMembersResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsRemoveMembersResultEvent((PlayFab.GroupsModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.GroupsModels.EmptyResponse) && PlayFabEvents._instance.OnGroupsUnblockEntityResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsUnblockEntityResultEvent((PlayFab.GroupsModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(UpdateGroupResponse) && PlayFabEvents._instance.OnGroupsUpdateGroupResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsUpdateGroupResultEvent((UpdateGroupResponse)e.Result);
					return;
				}
				if (type2 == typeof(UpdateGroupRoleResponse) && PlayFabEvents._instance.OnGroupsUpdateRoleResultEvent != null)
				{
					PlayFabEvents._instance.OnGroupsUpdateRoleResultEvent((UpdateGroupRoleResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetLanguageListResponse) && PlayFabEvents._instance.OnLocalizationGetLanguageListResultEvent != null)
				{
					PlayFabEvents._instance.OnLocalizationGetLanguageListResultEvent((GetLanguageListResponse)e.Result);
					return;
				}
				if (type2 == typeof(CancelAllMatchmakingTicketsForPlayerResult) && PlayFabEvents._instance.OnMultiplayerCancelAllMatchmakingTicketsForPlayerResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCancelAllMatchmakingTicketsForPlayerResultEvent((CancelAllMatchmakingTicketsForPlayerResult)e.Result);
					return;
				}
				if (type2 == typeof(CancelAllServerBackfillTicketsForPlayerResult) && PlayFabEvents._instance.OnMultiplayerCancelAllServerBackfillTicketsForPlayerResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCancelAllServerBackfillTicketsForPlayerResultEvent((CancelAllServerBackfillTicketsForPlayerResult)e.Result);
					return;
				}
				if (type2 == typeof(CancelMatchmakingTicketResult) && PlayFabEvents._instance.OnMultiplayerCancelMatchmakingTicketResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCancelMatchmakingTicketResultEvent((CancelMatchmakingTicketResult)e.Result);
					return;
				}
				if (type2 == typeof(CancelServerBackfillTicketResult) && PlayFabEvents._instance.OnMultiplayerCancelServerBackfillTicketResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCancelServerBackfillTicketResultEvent((CancelServerBackfillTicketResult)e.Result);
					return;
				}
				if (type2 == typeof(BuildAliasDetailsResponse) && PlayFabEvents._instance.OnMultiplayerCreateBuildAliasResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateBuildAliasResultEvent((BuildAliasDetailsResponse)e.Result);
					return;
				}
				if (type2 == typeof(CreateBuildWithCustomContainerResponse) && PlayFabEvents._instance.OnMultiplayerCreateBuildWithCustomContainerResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateBuildWithCustomContainerResultEvent((CreateBuildWithCustomContainerResponse)e.Result);
					return;
				}
				if (type2 == typeof(CreateBuildWithManagedContainerResponse) && PlayFabEvents._instance.OnMultiplayerCreateBuildWithManagedContainerResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateBuildWithManagedContainerResultEvent((CreateBuildWithManagedContainerResponse)e.Result);
					return;
				}
				if (type2 == typeof(CreateBuildWithProcessBasedServerResponse) && PlayFabEvents._instance.OnMultiplayerCreateBuildWithProcessBasedServerResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateBuildWithProcessBasedServerResultEvent((CreateBuildWithProcessBasedServerResponse)e.Result);
					return;
				}
				if (type2 == typeof(CreateLobbyResult) && PlayFabEvents._instance.OnMultiplayerCreateLobbyResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateLobbyResultEvent((CreateLobbyResult)e.Result);
					return;
				}
				if (type2 == typeof(CreateMatchmakingTicketResult) && PlayFabEvents._instance.OnMultiplayerCreateMatchmakingTicketResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateMatchmakingTicketResultEvent((CreateMatchmakingTicketResult)e.Result);
					return;
				}
				if (type2 == typeof(CreateRemoteUserResponse) && PlayFabEvents._instance.OnMultiplayerCreateRemoteUserResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateRemoteUserResultEvent((CreateRemoteUserResponse)e.Result);
					return;
				}
				if (type2 == typeof(CreateServerBackfillTicketResult) && PlayFabEvents._instance.OnMultiplayerCreateServerBackfillTicketResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateServerBackfillTicketResultEvent((CreateServerBackfillTicketResult)e.Result);
					return;
				}
				if (type2 == typeof(CreateMatchmakingTicketResult) && PlayFabEvents._instance.OnMultiplayerCreateServerMatchmakingTicketResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateServerMatchmakingTicketResultEvent((CreateMatchmakingTicketResult)e.Result);
					return;
				}
				if (type2 == typeof(CreateTitleMultiplayerServersQuotaChangeResponse) && PlayFabEvents._instance.OnMultiplayerCreateTitleMultiplayerServersQuotaChangeResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerCreateTitleMultiplayerServersQuotaChangeResultEvent((CreateTitleMultiplayerServersQuotaChangeResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.MultiplayerModels.EmptyResponse) && PlayFabEvents._instance.OnMultiplayerDeleteAssetResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteAssetResultEvent((PlayFab.MultiplayerModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.MultiplayerModels.EmptyResponse) && PlayFabEvents._instance.OnMultiplayerDeleteBuildResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteBuildResultEvent((PlayFab.MultiplayerModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.MultiplayerModels.EmptyResponse) && PlayFabEvents._instance.OnMultiplayerDeleteBuildAliasResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteBuildAliasResultEvent((PlayFab.MultiplayerModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.MultiplayerModels.EmptyResponse) && PlayFabEvents._instance.OnMultiplayerDeleteBuildRegionResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteBuildRegionResultEvent((PlayFab.MultiplayerModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.MultiplayerModels.EmptyResponse) && PlayFabEvents._instance.OnMultiplayerDeleteCertificateResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteCertificateResultEvent((PlayFab.MultiplayerModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.MultiplayerModels.EmptyResponse) && PlayFabEvents._instance.OnMultiplayerDeleteContainerImageRepositoryResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteContainerImageRepositoryResultEvent((PlayFab.MultiplayerModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(LobbyEmptyResult) && PlayFabEvents._instance.OnMultiplayerDeleteLobbyResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteLobbyResultEvent((LobbyEmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.MultiplayerModels.EmptyResponse) && PlayFabEvents._instance.OnMultiplayerDeleteRemoteUserResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerDeleteRemoteUserResultEvent((PlayFab.MultiplayerModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(EnableMultiplayerServersForTitleResponse) && PlayFabEvents._instance.OnMultiplayerEnableMultiplayerServersForTitleResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerEnableMultiplayerServersForTitleResultEvent((EnableMultiplayerServersForTitleResponse)e.Result);
					return;
				}
				if (type2 == typeof(FindFriendLobbiesResult) && PlayFabEvents._instance.OnMultiplayerFindFriendLobbiesResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerFindFriendLobbiesResultEvent((FindFriendLobbiesResult)e.Result);
					return;
				}
				if (type2 == typeof(FindLobbiesResult) && PlayFabEvents._instance.OnMultiplayerFindLobbiesResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerFindLobbiesResultEvent((FindLobbiesResult)e.Result);
					return;
				}
				if (type2 == typeof(GetAssetDownloadUrlResponse) && PlayFabEvents._instance.OnMultiplayerGetAssetDownloadUrlResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetAssetDownloadUrlResultEvent((GetAssetDownloadUrlResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetAssetUploadUrlResponse) && PlayFabEvents._instance.OnMultiplayerGetAssetUploadUrlResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetAssetUploadUrlResultEvent((GetAssetUploadUrlResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetBuildResponse) && PlayFabEvents._instance.OnMultiplayerGetBuildResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetBuildResultEvent((GetBuildResponse)e.Result);
					return;
				}
				if (type2 == typeof(BuildAliasDetailsResponse) && PlayFabEvents._instance.OnMultiplayerGetBuildAliasResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetBuildAliasResultEvent((BuildAliasDetailsResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetContainerRegistryCredentialsResponse) && PlayFabEvents._instance.OnMultiplayerGetContainerRegistryCredentialsResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetContainerRegistryCredentialsResultEvent((GetContainerRegistryCredentialsResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetLobbyResult) && PlayFabEvents._instance.OnMultiplayerGetLobbyResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetLobbyResultEvent((GetLobbyResult)e.Result);
					return;
				}
				if (type2 == typeof(GetMatchResult) && PlayFabEvents._instance.OnMultiplayerGetMatchResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetMatchResultEvent((GetMatchResult)e.Result);
					return;
				}
				if (type2 == typeof(GetMatchmakingQueueResult) && PlayFabEvents._instance.OnMultiplayerGetMatchmakingQueueResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetMatchmakingQueueResultEvent((GetMatchmakingQueueResult)e.Result);
					return;
				}
				if (type2 == typeof(GetMatchmakingTicketResult) && PlayFabEvents._instance.OnMultiplayerGetMatchmakingTicketResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetMatchmakingTicketResultEvent((GetMatchmakingTicketResult)e.Result);
					return;
				}
				if (type2 == typeof(GetMultiplayerServerDetailsResponse) && PlayFabEvents._instance.OnMultiplayerGetMultiplayerServerDetailsResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetMultiplayerServerDetailsResultEvent((GetMultiplayerServerDetailsResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetMultiplayerServerLogsResponse) && PlayFabEvents._instance.OnMultiplayerGetMultiplayerServerLogsResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetMultiplayerServerLogsResultEvent((GetMultiplayerServerLogsResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetMultiplayerServerLogsResponse) && PlayFabEvents._instance.OnMultiplayerGetMultiplayerSessionLogsBySessionIdResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetMultiplayerSessionLogsBySessionIdResultEvent((GetMultiplayerServerLogsResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetQueueStatisticsResult) && PlayFabEvents._instance.OnMultiplayerGetQueueStatisticsResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetQueueStatisticsResultEvent((GetQueueStatisticsResult)e.Result);
					return;
				}
				if (type2 == typeof(GetRemoteLoginEndpointResponse) && PlayFabEvents._instance.OnMultiplayerGetRemoteLoginEndpointResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetRemoteLoginEndpointResultEvent((GetRemoteLoginEndpointResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetServerBackfillTicketResult) && PlayFabEvents._instance.OnMultiplayerGetServerBackfillTicketResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetServerBackfillTicketResultEvent((GetServerBackfillTicketResult)e.Result);
					return;
				}
				if (type2 == typeof(GetTitleEnabledForMultiplayerServersStatusResponse) && PlayFabEvents._instance.OnMultiplayerGetTitleEnabledForMultiplayerServersStatusResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetTitleEnabledForMultiplayerServersStatusResultEvent((GetTitleEnabledForMultiplayerServersStatusResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetTitleMultiplayerServersQuotaChangeResponse) && PlayFabEvents._instance.OnMultiplayerGetTitleMultiplayerServersQuotaChangeResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetTitleMultiplayerServersQuotaChangeResultEvent((GetTitleMultiplayerServersQuotaChangeResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetTitleMultiplayerServersQuotasResponse) && PlayFabEvents._instance.OnMultiplayerGetTitleMultiplayerServersQuotasResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerGetTitleMultiplayerServersQuotasResultEvent((GetTitleMultiplayerServersQuotasResponse)e.Result);
					return;
				}
				if (type2 == typeof(LobbyEmptyResult) && PlayFabEvents._instance.OnMultiplayerInviteToLobbyResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerInviteToLobbyResultEvent((LobbyEmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(JoinLobbyResult) && PlayFabEvents._instance.OnMultiplayerJoinArrangedLobbyResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerJoinArrangedLobbyResultEvent((JoinLobbyResult)e.Result);
					return;
				}
				if (type2 == typeof(JoinLobbyResult) && PlayFabEvents._instance.OnMultiplayerJoinLobbyResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerJoinLobbyResultEvent((JoinLobbyResult)e.Result);
					return;
				}
				if (type2 == typeof(JoinMatchmakingTicketResult) && PlayFabEvents._instance.OnMultiplayerJoinMatchmakingTicketResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerJoinMatchmakingTicketResultEvent((JoinMatchmakingTicketResult)e.Result);
					return;
				}
				if (type2 == typeof(LobbyEmptyResult) && PlayFabEvents._instance.OnMultiplayerLeaveLobbyResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerLeaveLobbyResultEvent((LobbyEmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(ListMultiplayerServersResponse) && PlayFabEvents._instance.OnMultiplayerListArchivedMultiplayerServersResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListArchivedMultiplayerServersResultEvent((ListMultiplayerServersResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListAssetSummariesResponse) && PlayFabEvents._instance.OnMultiplayerListAssetSummariesResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListAssetSummariesResultEvent((ListAssetSummariesResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListBuildAliasesResponse) && PlayFabEvents._instance.OnMultiplayerListBuildAliasesResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListBuildAliasesResultEvent((ListBuildAliasesResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListBuildSummariesResponse) && PlayFabEvents._instance.OnMultiplayerListBuildSummariesV2ResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListBuildSummariesV2ResultEvent((ListBuildSummariesResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListCertificateSummariesResponse) && PlayFabEvents._instance.OnMultiplayerListCertificateSummariesResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListCertificateSummariesResultEvent((ListCertificateSummariesResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListContainerImagesResponse) && PlayFabEvents._instance.OnMultiplayerListContainerImagesResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListContainerImagesResultEvent((ListContainerImagesResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListContainerImageTagsResponse) && PlayFabEvents._instance.OnMultiplayerListContainerImageTagsResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListContainerImageTagsResultEvent((ListContainerImageTagsResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListMatchmakingQueuesResult) && PlayFabEvents._instance.OnMultiplayerListMatchmakingQueuesResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListMatchmakingQueuesResultEvent((ListMatchmakingQueuesResult)e.Result);
					return;
				}
				if (type2 == typeof(ListMatchmakingTicketsForPlayerResult) && PlayFabEvents._instance.OnMultiplayerListMatchmakingTicketsForPlayerResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListMatchmakingTicketsForPlayerResultEvent((ListMatchmakingTicketsForPlayerResult)e.Result);
					return;
				}
				if (type2 == typeof(ListMultiplayerServersResponse) && PlayFabEvents._instance.OnMultiplayerListMultiplayerServersResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListMultiplayerServersResultEvent((ListMultiplayerServersResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListPartyQosServersResponse) && PlayFabEvents._instance.OnMultiplayerListPartyQosServersResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListPartyQosServersResultEvent((ListPartyQosServersResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListQosServersForTitleResponse) && PlayFabEvents._instance.OnMultiplayerListQosServersForTitleResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListQosServersForTitleResultEvent((ListQosServersForTitleResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListServerBackfillTicketsForPlayerResult) && PlayFabEvents._instance.OnMultiplayerListServerBackfillTicketsForPlayerResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListServerBackfillTicketsForPlayerResultEvent((ListServerBackfillTicketsForPlayerResult)e.Result);
					return;
				}
				if (type2 == typeof(ListTitleMultiplayerServersQuotaChangesResponse) && PlayFabEvents._instance.OnMultiplayerListTitleMultiplayerServersQuotaChangesResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListTitleMultiplayerServersQuotaChangesResultEvent((ListTitleMultiplayerServersQuotaChangesResponse)e.Result);
					return;
				}
				if (type2 == typeof(ListVirtualMachineSummariesResponse) && PlayFabEvents._instance.OnMultiplayerListVirtualMachineSummariesResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerListVirtualMachineSummariesResultEvent((ListVirtualMachineSummariesResponse)e.Result);
					return;
				}
				if (type2 == typeof(RemoveMatchmakingQueueResult) && PlayFabEvents._instance.OnMultiplayerRemoveMatchmakingQueueResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerRemoveMatchmakingQueueResultEvent((RemoveMatchmakingQueueResult)e.Result);
					return;
				}
				if (type2 == typeof(LobbyEmptyResult) && PlayFabEvents._instance.OnMultiplayerRemoveMemberResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerRemoveMemberResultEvent((LobbyEmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(RequestMultiplayerServerResponse) && PlayFabEvents._instance.OnMultiplayerRequestMultiplayerServerResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerRequestMultiplayerServerResultEvent((RequestMultiplayerServerResponse)e.Result);
					return;
				}
				if (type2 == typeof(RolloverContainerRegistryCredentialsResponse) && PlayFabEvents._instance.OnMultiplayerRolloverContainerRegistryCredentialsResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerRolloverContainerRegistryCredentialsResultEvent((RolloverContainerRegistryCredentialsResponse)e.Result);
					return;
				}
				if (type2 == typeof(SetMatchmakingQueueResult) && PlayFabEvents._instance.OnMultiplayerSetMatchmakingQueueResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerSetMatchmakingQueueResultEvent((SetMatchmakingQueueResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.MultiplayerModels.EmptyResponse) && PlayFabEvents._instance.OnMultiplayerShutdownMultiplayerServerResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerShutdownMultiplayerServerResultEvent((PlayFab.MultiplayerModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(SubscribeToLobbyResourceResult) && PlayFabEvents._instance.OnMultiplayerSubscribeToLobbyResourceResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerSubscribeToLobbyResourceResultEvent((SubscribeToLobbyResourceResult)e.Result);
					return;
				}
				if (type2 == typeof(SubscribeToMatchResourceResult) && PlayFabEvents._instance.OnMultiplayerSubscribeToMatchmakingResourceResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerSubscribeToMatchmakingResourceResultEvent((SubscribeToMatchResourceResult)e.Result);
					return;
				}
				if (type2 == typeof(LobbyEmptyResult) && PlayFabEvents._instance.OnMultiplayerUnsubscribeFromLobbyResourceResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUnsubscribeFromLobbyResourceResultEvent((LobbyEmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(UnsubscribeFromMatchResourceResult) && PlayFabEvents._instance.OnMultiplayerUnsubscribeFromMatchmakingResourceResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUnsubscribeFromMatchmakingResourceResultEvent((UnsubscribeFromMatchResourceResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.MultiplayerModels.EmptyResponse) && PlayFabEvents._instance.OnMultiplayerUntagContainerImageResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUntagContainerImageResultEvent((PlayFab.MultiplayerModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(BuildAliasDetailsResponse) && PlayFabEvents._instance.OnMultiplayerUpdateBuildAliasResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUpdateBuildAliasResultEvent((BuildAliasDetailsResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.MultiplayerModels.EmptyResponse) && PlayFabEvents._instance.OnMultiplayerUpdateBuildNameResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUpdateBuildNameResultEvent((PlayFab.MultiplayerModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.MultiplayerModels.EmptyResponse) && PlayFabEvents._instance.OnMultiplayerUpdateBuildRegionResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUpdateBuildRegionResultEvent((PlayFab.MultiplayerModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.MultiplayerModels.EmptyResponse) && PlayFabEvents._instance.OnMultiplayerUpdateBuildRegionsResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUpdateBuildRegionsResultEvent((PlayFab.MultiplayerModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(LobbyEmptyResult) && PlayFabEvents._instance.OnMultiplayerUpdateLobbyResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUpdateLobbyResultEvent((LobbyEmptyResult)e.Result);
					return;
				}
				if (type2 == typeof(PlayFab.MultiplayerModels.EmptyResponse) && PlayFabEvents._instance.OnMultiplayerUploadCertificateResultEvent != null)
				{
					PlayFabEvents._instance.OnMultiplayerUploadCertificateResultEvent((PlayFab.MultiplayerModels.EmptyResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetGlobalPolicyResponse) && PlayFabEvents._instance.OnProfilesGetGlobalPolicyResultEvent != null)
				{
					PlayFabEvents._instance.OnProfilesGetGlobalPolicyResultEvent((GetGlobalPolicyResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetEntityProfileResponse) && PlayFabEvents._instance.OnProfilesGetProfileResultEvent != null)
				{
					PlayFabEvents._instance.OnProfilesGetProfileResultEvent((GetEntityProfileResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetEntityProfilesResponse) && PlayFabEvents._instance.OnProfilesGetProfilesResultEvent != null)
				{
					PlayFabEvents._instance.OnProfilesGetProfilesResultEvent((GetEntityProfilesResponse)e.Result);
					return;
				}
				if (type2 == typeof(GetTitlePlayersFromMasterPlayerAccountIdsResponse) && PlayFabEvents._instance.OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsResultEvent != null)
				{
					PlayFabEvents._instance.OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsResultEvent((GetTitlePlayersFromMasterPlayerAccountIdsResponse)e.Result);
					return;
				}
				if (type2 == typeof(SetGlobalPolicyResponse) && PlayFabEvents._instance.OnProfilesSetGlobalPolicyResultEvent != null)
				{
					PlayFabEvents._instance.OnProfilesSetGlobalPolicyResultEvent((SetGlobalPolicyResponse)e.Result);
					return;
				}
				if (type2 == typeof(SetProfileLanguageResponse) && PlayFabEvents._instance.OnProfilesSetProfileLanguageResultEvent != null)
				{
					PlayFabEvents._instance.OnProfilesSetProfileLanguageResultEvent((SetProfileLanguageResponse)e.Result);
					return;
				}
				if (type2 == typeof(SetEntityProfilePolicyResponse) && PlayFabEvents._instance.OnProfilesSetProfilePolicyResultEvent != null)
				{
					PlayFabEvents._instance.OnProfilesSetProfilePolicyResultEvent((SetEntityProfilePolicyResponse)e.Result);
					return;
				}
			}
		}

		// Token: 0x0400176E RID: 5998
		private static PlayFabEvents _instance;

		// Token: 0x0200042B RID: 1067
		// (Invoke) Token: 0x06000E24 RID: 3620
		public delegate void PlayFabErrorEvent(PlayFabRequestCommon request, PlayFabError error);

		// Token: 0x0200042C RID: 1068
		// (Invoke) Token: 0x06000E28 RID: 3624
		public delegate void PlayFabResultEvent<in TResult>(TResult result) where TResult : PlayFabResultCommon;

		// Token: 0x0200042D RID: 1069
		// (Invoke) Token: 0x06000E2C RID: 3628
		public delegate void PlayFabRequestEvent<in TRequest>(TRequest request) where TRequest : PlayFabRequestCommon;
	}
}
