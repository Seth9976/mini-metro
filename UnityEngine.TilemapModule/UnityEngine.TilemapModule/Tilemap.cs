using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Tilemaps
{
	// Token: 0x02000006 RID: 6
	[RequireComponent(typeof(Transform))]
	[NativeHeader("Modules/Grid/Public/GridMarshalling.h")]
	[NativeHeader("Modules/Grid/Public/Grid.h")]
	[NativeHeader("Runtime/Graphics/SpriteFrame.h")]
	[NativeHeader("Modules/Tilemap/Public/TilemapTile.h")]
	[NativeType(Header = "Modules/Tilemap/Public/Tilemap.h")]
	[NativeHeader("Modules/Tilemap/Public/TilemapMarshalling.h")]
	public sealed class Tilemap : GridLayout
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002528 File Offset: 0x00000728
		internal bool bufferSyncTile
		{
			get
			{
				return this.m_BufferSyncTile;
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002540 File Offset: 0x00000740
		internal static bool HasSyncTileCallback()
		{
			return Tilemap.tilemapTileChanged != null;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000255C File Offset: 0x0000075C
		internal static bool HasPositionsChangedCallback()
		{
			return Tilemap.tilemapPositionsChanged != null;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002578 File Offset: 0x00000778
		private void HandleSyncTileCallback(Tilemap.SyncTile[] syncTiles)
		{
			bool flag = Tilemap.tilemapTileChanged == null;
			if (!flag)
			{
				this.SendTilemapTileChangedCallback(syncTiles);
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000259C File Offset: 0x0000079C
		private unsafe void HandlePositionsChangedCallback(int count, IntPtr positionsIntPtr)
		{
			bool flag = Tilemap.tilemapPositionsChanged == null;
			if (!flag)
			{
				void* ptr = positionsIntPtr.ToPointer();
				NativeArray<Vector3Int> nativeArray = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Vector3Int>(ptr, count, Allocator.Invalid);
				this.SendTilemapPositionsChangedCallback(nativeArray);
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000025D4 File Offset: 0x000007D4
		private void SendTilemapTileChangedCallback(Tilemap.SyncTile[] syncTiles)
		{
			try
			{
				Tilemap.tilemapTileChanged(this, syncTiles);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex, this);
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002610 File Offset: 0x00000810
		private void SendTilemapPositionsChangedCallback(NativeArray<Vector3Int> positions)
		{
			try
			{
				Tilemap.tilemapPositionsChanged(this, positions);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex, this);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000264C File Offset: 0x0000084C
		[NativeMethod(Name = "RefreshTileAsset")]
		public void RefreshTile(Vector3Int position)
		{
			this.RefreshTile_Injected(ref position);
		}

		// Token: 0x06000025 RID: 37
		[FreeFunction(Name = "TilemapBindings::RefreshTileAssetsNative", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal unsafe extern void RefreshTilesNative(void* positions, int count);

		// Token: 0x06000026 RID: 38 RVA: 0x00002656 File Offset: 0x00000856
		[RequiredByNativeCode]
		internal void GetSyncTileCallbackSettings(ref Tilemap.SyncTileCallbackSettings settings)
		{
			settings.hasSyncTileCallback = Tilemap.HasSyncTileCallback();
			settings.hasPositionsChangedCallback = Tilemap.HasPositionsChangedCallback();
			settings.isBufferSyncTile = this.bufferSyncTile;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0000267B File Offset: 0x0000087B
		[RequiredByNativeCode]
		private void DoSyncTileCallback(Tilemap.SyncTile[] syncTiles)
		{
			this.HandleSyncTileCallback(syncTiles);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002686 File Offset: 0x00000886
		[RequiredByNativeCode]
		private void DoPositionsChangedCallback(int count, IntPtr positionsIntPtr)
		{
			this.HandlePositionsChangedCallback(count, positionsIntPtr);
		}

		// Token: 0x06000029 RID: 41
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void RefreshTile_Injected(ref Vector3Int position);

		// Token: 0x04000010 RID: 16
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action<Tilemap, Tilemap.SyncTile[]> tilemapTileChanged;

		// Token: 0x04000011 RID: 17
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<Tilemap, NativeArray<Vector3Int>> tilemapPositionsChanged;

		// Token: 0x04000012 RID: 18
		private bool m_BufferSyncTile;

		// Token: 0x02000007 RID: 7
		[RequiredByNativeCode]
		public struct SyncTile
		{
			// Token: 0x04000013 RID: 19
			internal Vector3Int m_Position;

			// Token: 0x04000014 RID: 20
			internal TileBase m_Tile;

			// Token: 0x04000015 RID: 21
			internal TileData m_TileData;
		}

		// Token: 0x02000008 RID: 8
		internal struct SyncTileCallbackSettings
		{
			// Token: 0x04000016 RID: 22
			internal bool hasSyncTileCallback;

			// Token: 0x04000017 RID: 23
			internal bool hasPositionsChangedCallback;

			// Token: 0x04000018 RID: 24
			internal bool isBufferSyncTile;
		}
	}
}
