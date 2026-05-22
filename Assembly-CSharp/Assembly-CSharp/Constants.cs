using System;
using UnityEngine;

// Token: 0x02000166 RID: 358
public class Constants
{
	// Token: 0x170004AB RID: 1195
	// (get) Token: 0x06001055 RID: 4181 RVA: 0x0005DED5 File Offset: 0x0005C0D5
	public static int MAX_LOCOMOTIVES_PER_ROUTE_SANDBOX
	{
		get
		{
			if (Main.IsMobile)
			{
				return 6;
			}
			return 8;
		}
	}

	// Token: 0x170004AC RID: 1196
	// (get) Token: 0x06001056 RID: 4182 RVA: 0x0005DEE1 File Offset: 0x0005C0E1
	public static float SandboxBoostedPeepSpawnMultiplier
	{
		get
		{
			if (Main.IsMobile)
			{
				return 1.5f;
			}
			return 3f;
		}
	}

	// Token: 0x06001057 RID: 4183 RVA: 0x0005DEF8 File Offset: 0x0005C0F8
	public static int ZenMilestone(int milestoneIndex)
	{
		if (milestoneIndex < Constants.ZEN_MILESTONES.Length)
		{
			return Constants.ZEN_MILESTONES[milestoneIndex];
		}
		int num = 0;
		int num2 = milestoneIndex - Constants.ZEN_MILESTONES.Length + 1;
		for (int i = 0; i < num2; i++)
		{
			num += 15 + i;
		}
		return Constants.ZEN_MILESTONES[Constants.ZEN_MILESTONES.Length - 1] + num;
	}

	// Token: 0x040008B2 RID: 2226
	public const float DAY_LENGTH = 20f;

	// Token: 0x040008B3 RID: 2227
	public const float HOUR_LENGTH = 0.8333333f;

	// Token: 0x040008B4 RID: 2228
	public const int DEFAULT_CIRCLE_RESOLUTION = 32;

	// Token: 0x040008B5 RID: 2229
	public static int CIRCLE_RESOLUTION = 32;

	// Token: 0x040008B6 RID: 2230
	public const int SPLINE_RESOLUTION = 9;

	// Token: 0x040008B7 RID: 2231
	public const float FOCUS_TOUCH_BUFFER = 20f;

	// Token: 0x040008B8 RID: 2232
	public const float PHONE_TOUCH_BUFFER = 10f;

	// Token: 0x040008B9 RID: 2233
	public const float ASSET_PLACEMENT_TOUCH_BUFFER = 30f;

	// Token: 0x040008BA RID: 2234
	public const float ERROR_SIZE = 37f;

	// Token: 0x040008BB RID: 2235
	public const float ERROR_WIDTH = 14f;

	// Token: 0x040008BC RID: 2236
	public const float TOTAL_WIDTH = 2048f;

	// Token: 0x040008BD RID: 2237
	public const float TOTAL_HEIGHT = 1536f;

	// Token: 0x040008BE RID: 2238
	public const float STATION_SIZE = 36f;

	// Token: 0x040008BF RID: 2239
	public const float STATION_HIGHLIGHT_SIZE = 7f;

	// Token: 0x040008C0 RID: 2240
	public const float STATION_SCALE_PER_UPGRADE = 0.35f;

	// Token: 0x040008C1 RID: 2241
	public const float INTERCHANGE_SCALE = 0.5f;

	// Token: 0x040008C2 RID: 2242
	public const float INTERCHANGE_HOVER_SCALE = 0.65f;

	// Token: 0x040008C3 RID: 2243
	public const float STATION_TOUCH_SIZE = 50f;

	// Token: 0x040008C4 RID: 2244
	public const float STATION_CLICK_BUFFER = 0f;

	// Token: 0x040008C5 RID: 2245
	public const float STATION_TOUCH_BUFFER = 10f;

	// Token: 0x040008C6 RID: 2246
	public const float PEEP_SIZE = 15f;

	// Token: 0x040008C7 RID: 2247
	public const float PEEP_TOUCH_SIZE = 30f;

	// Token: 0x040008C8 RID: 2248
	public const float PEEP_TOUCH_BUFFER = 0f;

	// Token: 0x040008C9 RID: 2249
	public const float PEEP_STATION_SEPARATION_X = 18f;

	// Token: 0x040008CA RID: 2250
	public const float PEEP_STATION_SEPARATION_Y = 20f;

	// Token: 0x040008CB RID: 2251
	public const float PEEP_STATION_OFFSET_X = 32f;

	// Token: 0x040008CC RID: 2252
	public const float PEEP_STATION_OFFSET_Y = 10f;

	// Token: 0x040008CD RID: 2253
	public const int PEEP_STATION_COLUMNS = 6;

	// Token: 0x040008CE RID: 2254
	public const int PEEP_STATION_MAX_COUNT = 18;

	// Token: 0x040008CF RID: 2255
	public const int PEEP_STATION_FAQ_MAX_COUNT = 2;

	// Token: 0x040008D0 RID: 2256
	public const float ROUTE_WIDTH = 12f;

	// Token: 0x040008D1 RID: 2257
	public const float ROUTE_CORNER_RADIUS = 24f;

	// Token: 0x040008D2 RID: 2258
	public const float TERMINATOR_LENGTH = 54f;

	// Token: 0x040008D3 RID: 2259
	public const float TERMINATOR_WIDTH = 39.15f;

	// Token: 0x040008D4 RID: 2260
	public const float TERMINATOR_CLICK_BUFFER = 20f;

	// Token: 0x040008D5 RID: 2261
	public const float TERMINATOR_TOUCH_BUFFER = 30f;

	// Token: 0x040008D6 RID: 2262
	public const float ROUTE_CLICK_BUFFER = 10f;

	// Token: 0x040008D7 RID: 2263
	public const float ROUTE_TOUCH_BUFFER = 25f;

	// Token: 0x040008D8 RID: 2264
	public const float DEFAULT_RAILCAR_WIDTH = 26f;

	// Token: 0x040008D9 RID: 2265
	public const float RAILCAR_SPACING = 32.5f;

	// Token: 0x040008DA RID: 2266
	public const float RAILCAR_CLICK_BUFFER = 10f;

	// Token: 0x040008DB RID: 2267
	public const float RAILCAR_TOUCH_BUFFER = 10f;

	// Token: 0x040008DC RID: 2268
	public const float RAILCAR_TOUCH_SIZE_EXPANSION = 20f;

	// Token: 0x040008DD RID: 2269
	public const float PEEP_RAILCAR_SCALE = 0.75f;

	// Token: 0x040008DE RID: 2270
	public const int PEEP_RAILCAR_COLUMNS = 2;

	// Token: 0x040008DF RID: 2271
	public const float PEEP_RAILCAR_SEPARATION_X = 13f;

	// Token: 0x040008E0 RID: 2272
	public const float PEEP_RAILCAR_SEPARATION_Y = 13f;

	// Token: 0x040008E1 RID: 2273
	public const int MAX_LINKS_PER_DIRECTION = 3;

	// Token: 0x040008E2 RID: 2274
	public const float MIN_LINK_LENGTH = 30f;

	// Token: 0x040008E3 RID: 2275
	public const float MIN_LINK_LENGTH_FOR_ERROR = 75f;

	// Token: 0x040008E4 RID: 2276
	public const float MinReservationWaitTime = 1.25f;

	// Token: 0x040008E5 RID: 2277
	public const float TUNNEL_SPEED_SCALE = 1f;

	// Token: 0x040008E6 RID: 2278
	public const float LINE_CROSSING_SPEED_SCALE = 0.4f;

	// Token: 0x040008E7 RID: 2279
	public const int DEFAULT_MAX_LINE_COUNT = 7;

	// Token: 0x040008E8 RID: 2280
	public const int MAX_LOCOMOTIVES_PER_ROUTE = 4;

	// Token: 0x040008E9 RID: 2281
	public const int NUM_CARRIAGES_PER_UPGRADE = 1;

	// Token: 0x040008EA RID: 2282
	public const int MAX_CARRIAGES_PER_ROUTE = 64;

	// Token: 0x040008EB RID: 2283
	public const int MAX_STATION_UPGRADES = 2;

	// Token: 0x040008EC RID: 2284
	public const int DEFAULT_STATION_CAPACITY = 6;

	// Token: 0x040008ED RID: 2285
	public const int DEFAULT_INTERCHANGE_CAPACITY = 18;

	// Token: 0x040008EE RID: 2286
	public const int EXTRA_STATION_CAPACITY_PER_UPGRADE = 6;

	// Token: 0x040008EF RID: 2287
	public const float LOAD_TIME_SCALE_PER_UPGRADE = 0.5f;

	// Token: 0x040008F0 RID: 2288
	public const float STATION_EXPIRY_TIME = 45f;

	// Token: 0x040008F1 RID: 2289
	public const float STATION_EXPIRY_GRACE_TIME = 2f;

	// Token: 0x040008F2 RID: 2290
	public const float STATION_WEEK_START_EXPIRY_GRACE_TIME = 5f;

	// Token: 0x040008F3 RID: 2291
	public const float DEPARTURE_DELAY = 0.8f;

	// Token: 0x040008F4 RID: 2292
	public const float EXPIRY_TIMER_SIZE = 45f;

	// Token: 0x040008F5 RID: 2293
	public const float STATION_PREVIEW = 1.333f;

	// Token: 0x040008F6 RID: 2294
	public const float STATION_PREVIEW_EXTREME = 20f;

	// Token: 0x040008F7 RID: 2295
	public const float STATION_PREVIEW_SIZE = 0.3f;

	// Token: 0x040008F8 RID: 2296
	public const int BACKGROUND_Z = 0;

	// Token: 0x040008F9 RID: 2297
	public const int OBSTACLE_Z = 1;

	// Token: 0x040008FA RID: 2298
	public const int LINE_Z = 2;

	// Token: 0x040008FB RID: 2299
	public const int TERMINATOR_Z = 3;

	// Token: 0x040008FC RID: 2300
	public const int TRAIN_Z = 4;

	// Token: 0x040008FD RID: 2301
	public const int SUPERLINE_Z = 5;

	// Token: 0x040008FE RID: 2302
	public const int DANGLING_LINE_Z = 6;

	// Token: 0x040008FF RID: 2303
	public const int LINE_ERROR_Z = 7;

	// Token: 0x04000900 RID: 2304
	public const int TIMER_Z = 8;

	// Token: 0x04000901 RID: 2305
	public const int STATION_WARNING_Z = 9;

	// Token: 0x04000902 RID: 2306
	public const int STATION_HIGHLIGHT_Z = 10;

	// Token: 0x04000903 RID: 2307
	public const int STATION_Z = 11;

	// Token: 0x04000904 RID: 2308
	public const int DYNAMIC_STATION_Z = 12;

	// Token: 0x04000905 RID: 2309
	public const int MESSAGE_Z = 13;

	// Token: 0x04000906 RID: 2310
	public const int MENU_Z = 14;

	// Token: 0x04000907 RID: 2311
	public const int ASSET_Z = 15;

	// Token: 0x04000908 RID: 2312
	public const int DEBUG_Z = 16;

	// Token: 0x04000909 RID: 2313
	public const int NUM_CITY_LAYERS = 17;

	// Token: 0x0400090A RID: 2314
	public const float STATION_MARGIN = 65f;

	// Token: 0x0400090B RID: 2315
	public const float STATION_GRID = 50f;

	// Token: 0x0400090C RID: 2316
	public static DeviceVariable<float> SAFE_AREA_BOTTOM_MARGIN = new DeviceVariable<float>(new float[] { 0f, 43f });

	// Token: 0x0400090D RID: 2317
	public static DeviceVariable<float> UI_SIZE_LEFT = new DeviceVariable<float>(new float[] { 0f, 110.5f });

	// Token: 0x0400090E RID: 2318
	public static DeviceVariable<float> UI_SIZE_RIGHT = new DeviceVariable<float>(new float[] { 0f, 100.75f });

	// Token: 0x0400090F RID: 2319
	public static DeviceVariable<float> UI_SIZE_LEFT_SANDBOX = new DeviceVariable<float>(new float[] { 0f, 60.5f });

	// Token: 0x04000910 RID: 2320
	public static DeviceVariable<float> UI_SIZE_RIGHT_SANDBOX = new DeviceVariable<float>(new float[] { 0f, 50.75f });

	// Token: 0x04000911 RID: 2321
	public const float DEFAULT_OBSTACLE_CORNER_RADIUS = 24f;

	// Token: 0x04000912 RID: 2322
	public const float STATION_LINE_WIDTH = 0.3f;

	// Token: 0x04000913 RID: 2323
	public const float MIN_TUNNEL_LENGTH = 40f;

	// Token: 0x04000914 RID: 2324
	public const float MIN_CENTRAL_STATION_SEPARATION = 180f;

	// Token: 0x04000915 RID: 2325
	public const float MIN_SUBURBAN_STATION_SEPARATION = 100f;

	// Token: 0x04000916 RID: 2326
	public const int MIN_SUBURBS = 2;

	// Token: 0x04000917 RID: 2327
	public const int MAX_SUBURBS = 4;

	// Token: 0x04000918 RID: 2328
	public const float SUBURB_DMZ = 150f;

	// Token: 0x04000919 RID: 2329
	public const float LINK_INTERSECTION_TOLERANCE = 1E-05f;

	// Token: 0x0400091A RID: 2330
	public const float MIN_CORNER_SEPARATION = 3f;

	// Token: 0x0400091B RID: 2331
	public const float DEFAULT_TWEEN_IN_DURATION = 0.65f;

	// Token: 0x0400091C RID: 2332
	public const float DEFAULT_TWEEN_OUT_DURATION = 0.45f;

	// Token: 0x0400091D RID: 2333
	public const float POPUP_TWEEN_DURATION = 0.2f;

	// Token: 0x0400091E RID: 2334
	public const float CLOCK_TWEEN_IN_DURATION = 1.3f;

	// Token: 0x0400091F RID: 2335
	public const float RAILCAR_SCALE_IN_DURATION = 0.65f;

	// Token: 0x04000920 RID: 2336
	public const float RAILCAR_SCALE_OUT_DURATION = 0.45f;

	// Token: 0x04000921 RID: 2337
	public const float LINK_SCALE_IN_DURATION = 0.65f;

	// Token: 0x04000922 RID: 2338
	public const float LINK_SCALE_OUT_DURATION = 0.45f;

	// Token: 0x04000923 RID: 2339
	public const float PEEP_SCALE_IN_DURATION = 0.65f;

	// Token: 0x04000924 RID: 2340
	public const float STATION_SCALE_IN_DURATION = 0.65f;

	// Token: 0x04000925 RID: 2341
	public const float COLOR_TWEEN_DURATION = 0.45f;

	// Token: 0x04000926 RID: 2342
	public const float CITY_TWEEN_IN_DURATION = 0.65f;

	// Token: 0x04000927 RID: 2343
	public const float CITY_TWEEN_OUT_DURATION = 0.45f;

	// Token: 0x04000928 RID: 2344
	public const float OBSTACLE_EDGE_TWEEN_IN_DELAY = 0f;

	// Token: 0x04000929 RID: 2345
	public const float OBSTACLE_EDGE_TWEEN_IN_DURATION = 0.65f;

	// Token: 0x0400092A RID: 2346
	public const float OBSTACLE_EDGE_TWEEN_OUT_DELAY = 0.225f;

	// Token: 0x0400092B RID: 2347
	public const float OBSTACLE_EDGE_TWEEN_OUT_DURATION = 0.225f;

	// Token: 0x0400092C RID: 2348
	public const float OBSTACLE_BODY_FADE_IN_DELAY = 0f;

	// Token: 0x0400092D RID: 2349
	public const float OBSTACLE_BODY_FADE_IN_DURATION = 0.65f;

	// Token: 0x0400092E RID: 2350
	public const float OBSTACLE_BODY_FADE_OUT_DELAY = 0.225f;

	// Token: 0x0400092F RID: 2351
	public const float OBSTACLE_BODY_FADE_OUT_DURATION = 0.225f;

	// Token: 0x04000930 RID: 2352
	public const GoEaseType DEFAULT_TWEEN_IN_EASE = GoEaseType.ElasticOut;

	// Token: 0x04000931 RID: 2353
	public const GoEaseType DEFAULT_TWEEN_OUT_EASE = GoEaseType.BackIn;

	// Token: 0x04000932 RID: 2354
	public const float UI_BUTTON_TWEEN_DURATION = 0.25f;

	// Token: 0x04000933 RID: 2355
	public const float UI_MARGIN = 10f;

	// Token: 0x04000934 RID: 2356
	public const float UI_TOOLBAR_HEIGHT = 48f;

	// Token: 0x04000935 RID: 2357
	public const float UI_SMALL_ICON_HEIGHT = 20f;

	// Token: 0x04000936 RID: 2358
	public const float UNCONNECTED_STATION_WARNING_TIMER = 8f;

	// Token: 0x04000937 RID: 2359
	public static float UI_MIN_LINK_ERROR_SEPARATION = 25f;

	// Token: 0x04000938 RID: 2360
	public static float DOUBLE_TAP_DELAY = 0.35f;

	// Token: 0x04000939 RID: 2361
	public static float TAP_DISTANCE_THRESHOLD = 20f;

	// Token: 0x0400093A RID: 2362
	public static float StationMinCentrality = 9f;

	// Token: 0x0400093B RID: 2363
	public static float StationMaxCentrality = 27f;

	// Token: 0x0400093C RID: 2364
	public static float StationMinCentralityScale = 1.1f;

	// Token: 0x0400093D RID: 2365
	public static float StationMaxCentralityScale = 0.5f;

	// Token: 0x0400093E RID: 2366
	public static float PeepFirstPickupServiceDelta = 0.075f;

	// Token: 0x0400093F RID: 2367
	public static float PeepSubsequentPickupServiceDelta = 0f;

	// Token: 0x04000940 RID: 2368
	public static float PeepAbandonStationServiceDelta = -0.3f;

	// Token: 0x04000941 RID: 2369
	public static float MinService = 0.3f;

	// Token: 0x04000942 RID: 2370
	public static float MaxService = 5f;

	// Token: 0x04000943 RID: 2371
	public static float MaxServiceSandbox = 2.5f;

	// Token: 0x04000944 RID: 2372
	public static float SPECIAL_STATION_REPLACEMENT_CHANCE = 0.5f;

	// Token: 0x04000945 RID: 2373
	public static float PEEP_SPAWN_SCALE = 1f;

	// Token: 0x04000946 RID: 2374
	public static float STATION_SPAWN_TENSION_SCALE = 0.1f;

	// Token: 0x04000947 RID: 2375
	public static float PEEP_SPAWN_TENSION_SCALE = 0.08f;

	// Token: 0x04000948 RID: 2376
	public static float DMZ_TENSION_SCALE = 0.25f;

	// Token: 0x04000949 RID: 2377
	public static float CAPACITY_PER_STATION_BREACH = 0.19f;

	// Token: 0x0400094A RID: 2378
	public static int ZEN_STATION_OVERFLOW = 2;

	// Token: 0x0400094B RID: 2379
	public static int ZEN_NUM_DAYS_INCLUDE_IN_ROLLING_AVERAGE = 7;

	// Token: 0x0400094C RID: 2380
	public static int[] ZEN_MILESTONES = new int[]
	{
		5, 10, 15, 20, 24, 28, 33, 36, 39, 43,
		47, 52, 56, 60, 65, 75, 90, 105, 120, 135,
		150
	};

	// Token: 0x0400094D RID: 2381
	public static float ACHIEVEMENT_MODE_TIP_DURATION = 6f;

	// Token: 0x0400094E RID: 2382
	public static float PATH_STATION_LOADING_COST = 3.5f;

	// Token: 0x0400094F RID: 2383
	public static float PATH_ROUTE_CHANGE_COST = 5f;

	// Token: 0x04000950 RID: 2384
	public static Color DEBUG_PEEP_HIGHLIGHT = Color.green;

	// Token: 0x04000951 RID: 2385
	public static Color DEBUG_PATH_SUCCESSFUL = Color.green;

	// Token: 0x04000952 RID: 2386
	public static Color DEBUG_PATH_UNSUCCESSFUL = Color.grey;

	// Token: 0x04000953 RID: 2387
	public static int DEFAULT_RAILCAR_CAPACITY = 6;

	// Token: 0x04000954 RID: 2388
	public static float RAILCAR_SPEED_BOOST = 0.3f;

	// Token: 0x04000955 RID: 2389
	public static int RAILCAR_CAPACITY_BOOST = 2;

	// Token: 0x04000956 RID: 2390
	public static int STATION_CAPACITY_BOOST = 3;

	// Token: 0x04000957 RID: 2391
	public static float THEME_TWEEN_DURATION = 0.2f;

	// Token: 0x04000958 RID: 2392
	public static GoEaseType THEME_TWEEN_EASE_TYPE = GoEaseType.QuadInOut;

	// Token: 0x04000959 RID: 2393
	public static float MinPeepWaitTime = 30f;

	// Token: 0x0400095A RID: 2394
	public static float MaxPeepWaitTime = 40f;

	// Token: 0x0400095B RID: 2395
	public static float FOCUS_ZOOM_AMOUNT = 0.6f;

	// Token: 0x0400095C RID: 2396
	public static float FOCUS_BOUND_MARGIN = 144f;

	// Token: 0x0400095D RID: 2397
	public static int STATION_DELETE_ALPHA = 100;

	// Token: 0x0400095E RID: 2398
	public static float SANDBOX_STATION_PROXIMITY_DISTANCE = 108f;
}
