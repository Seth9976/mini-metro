using System;
using System.Runtime.InteropServices;
using Metro;
using UnityEngine;

// Token: 0x02000285 RID: 645
public class NativeExtensions
{
	// Token: 0x06001C5E RID: 7262 RVA: 0x000C4EAB File Offset: 0x000C30AB
	public static void Start()
	{
		NativeExtensions.setLogDelegate(Marshal.GetFunctionPointerForDelegate<NativeExtensions.LogDelegate>(new NativeExtensions.LogDelegate(global::Metro.Debug.Log)));
	}

	// Token: 0x06001C5F RID: 7263
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	public static extern void transformGeoSprite(IntPtr outPositions, IntPtr outNormals, IntPtr outColors, int outIndex, IntPtr inPositions, IntPtr inNormals, IntPtr inAlphas, int vertexCount, IntPtr indices, int indexCount, float a, float b, float c, float d, float tx, float ty, float scale, byte red, byte green, byte blue, byte alpha);

	// Token: 0x06001C60 RID: 7264
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	public static extern void transformGeoSpriteColors(IntPtr outColors, int outIndex, IntPtr inAlphas, int vertexCount, IntPtr indices, int indexCount, byte red, byte green, byte blue, byte alpha);

	// Token: 0x06001C61 RID: 7265
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	public static extern void addAlphaFringe(IntPtr positions, IntPtr normals, IntPtr colors, ref int vertexCount, IntPtr indices, ref int indexCount, IntPtr path, int pathCount, int isPathLooping, int matchAlpha);

	// Token: 0x06001C62 RID: 7266
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	public static extern void filterPositions(IntPtr filteredGrid, out int filteredGridCount, out int fallbackIndex, out float fallbackDistance, IntPtr grid, int gridCount, IntPtr dmzs, int dmzCount, float dmzRadius, bool inCentre, bool generateFallback, float spawnAreaX, float spawnAreaY, float spawnAreaWidth, float spawnAreaHeight, float pauseAreaX, float pauseAreaY, float pauseAreaWidth, float pauseAreaHeight, float clockAreaX, float clockAreaY, float clockAreaWidth, float clockAreaHeight);

	// Token: 0x06001C63 RID: 7267
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl, EntryPoint = "quantizeImage")]
	public unsafe static extern void quantizeImageUnsafe(IntPtr indexedPixels, IntPtr colorMap, void* pixels, int width, int height, bool isFirstImage);

	// Token: 0x06001C64 RID: 7268
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl, EntryPoint = "quantizeImage")]
	public static extern void quantizeImageSafe(IntPtr indexedPixels, IntPtr colorMap, IntPtr pixels, int width, int height, bool isFirstImage);

	// Token: 0x06001C65 RID: 7269
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr decompressRLEData(out int width, out int height, IntPtr rleData, int rleDataLength);

	// Token: 0x06001C66 RID: 7270
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl, EntryPoint = "decompressRLEImage")]
	public static extern IntPtr decompressRLEFile(out int width, out int height, string filename);

	// Token: 0x06001C67 RID: 7271
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	public static extern void releaseRLEDecompressor();

	// Token: 0x06001C68 RID: 7272 RVA: 0x000C4EC3 File Offset: 0x000C30C3
	public static IntPtr decompressRLEImageAndroid(out int width, out int height, string filename, IntPtr assetManager)
	{
		width = 0;
		height = 0;
		return IntPtr.Zero;
	}

	// Token: 0x06001C69 RID: 7273 RVA: 0x00003D18 File Offset: 0x00001F18
	public static int readAsset(string filename, IntPtr assetManager, IntPtr buffer, int bufferLength)
	{
		return 0;
	}

	// Token: 0x06001C6A RID: 7274
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	public static extern int decompressAudioSample(IntPtr decompressedAudio, int decompressedOffset, int decompressedLength, int resampledLength, int decompressedSampleRate, IntPtr compressedAudio, int compressedOffset, int compressedSampleRate);

	// Token: 0x06001C6B RID: 7275
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	public static extern int getDisplayCount();

	// Token: 0x06001C6C RID: 7276
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool getWindowMoving();

	// Token: 0x06001C6D RID: 7277
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	public static extern int getActiveDisplayIndex();

	// Token: 0x06001C6E RID: 7278
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool setActiveDisplay(int displayIndex);

	// Token: 0x06001C6F RID: 7279
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	public static extern int getDisplayWidth(int displayIndex);

	// Token: 0x06001C70 RID: 7280
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	public static extern int getDisplayHeight(int displayIndex);

	// Token: 0x06001C71 RID: 7281
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	public static extern int resizeWindow(int width, int height);

	// Token: 0x06001C72 RID: 7282
	[DllImport("minimetrox", CallingConvention = CallingConvention.Cdecl)]
	private static extern void setLogDelegate(IntPtr logDelegate);

	// Token: 0x06001C73 RID: 7283 RVA: 0x000C4ED0 File Offset: 0x000C30D0
	public static IntPtr GetAndroidAssetManager()
	{
		IntPtr intPtr = AndroidJNI.FindClass("com/unity3d/player/UnityPlayer");
		IntPtr staticFieldID = AndroidJNI.GetStaticFieldID(intPtr, "currentActivity", "Landroid/app/Activity;");
		IntPtr staticObjectField = AndroidJNI.GetStaticObjectField(intPtr, staticFieldID);
		IntPtr methodID = AndroidJNI.GetMethodID(AndroidJNI.GetObjectClass(staticObjectField), "getAssets", "()Landroid/content/res/AssetManager;");
		return AndroidJNI.CallObjectMethod(staticObjectField, methodID, new jvalue[2]);
	}

	// Token: 0x02000286 RID: 646
	// (Invoke) Token: 0x06001C76 RID: 7286
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void LogDelegate(string message);
}
