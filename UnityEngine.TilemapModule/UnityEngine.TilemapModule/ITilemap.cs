using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Scripting;

namespace UnityEngine.Tilemaps
{
	// Token: 0x02000002 RID: 2
	[RequiredByNativeCode]
	public class ITilemap
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		internal ITilemap()
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
		public void RefreshTile(Vector3Int position)
		{
			bool addToList = this.m_AddToList;
			if (addToList)
			{
				bool flag = this.m_RefreshCount >= this.m_RefreshPos.Length;
				if (flag)
				{
					NativeArray<Vector3Int> nativeArray = new NativeArray<Vector3Int>(Math.Max(1, this.m_RefreshCount * 2), Allocator.Temp, NativeArrayOptions.ClearMemory);
					NativeArray<Vector3Int>.Copy(this.m_RefreshPos, nativeArray, this.m_RefreshPos.Length);
					this.m_RefreshPos.Dispose();
					this.m_RefreshPos = nativeArray;
				}
				int refreshCount = this.m_RefreshCount;
				this.m_RefreshCount = refreshCount + 1;
				this.m_RefreshPos[refreshCount] = position;
			}
			else
			{
				this.m_Tilemap.RefreshTile(position);
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002104 File Offset: 0x00000304
		[RequiredByNativeCode]
		private static ITilemap CreateInstance()
		{
			ITilemap.s_Instance = new ITilemap();
			return ITilemap.s_Instance;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002128 File Offset: 0x00000328
		[RequiredByNativeCode]
		private unsafe static void FindAllRefreshPositions(ITilemap tilemap, int count, IntPtr oldTilesIntPtr, IntPtr newTilesIntPtr, IntPtr positionsIntPtr)
		{
			tilemap.m_AddToList = true;
			NativeArray<Vector3Int> refreshPos = tilemap.m_RefreshPos;
			bool flag = !tilemap.m_RefreshPos.IsCreated || tilemap.m_RefreshPos.Length < count;
			if (flag)
			{
				tilemap.m_RefreshPos = new NativeArray<Vector3Int>(Math.Max(16, count), Allocator.Temp, NativeArrayOptions.ClearMemory);
			}
			tilemap.m_RefreshCount = 0;
			void* ptr = oldTilesIntPtr.ToPointer();
			void* ptr2 = newTilesIntPtr.ToPointer();
			void* ptr3 = positionsIntPtr.ToPointer();
			NativeArray<int> nativeArray = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<int>(ptr, count, Allocator.Invalid);
			NativeArray<int> nativeArray2 = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<int>(ptr2, count, Allocator.Invalid);
			NativeArray<Vector3Int> nativeArray3 = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Vector3Int>(ptr3, count, Allocator.Invalid);
			for (int i = 0; i < count; i++)
			{
				int num = nativeArray[i];
				int num2 = nativeArray2[i];
				Vector3Int vector3Int = nativeArray3[i];
				bool flag2 = num != 0;
				if (flag2)
				{
					TileBase tileBase = (TileBase)Object.ForceLoadFromInstanceID(num);
					tileBase.RefreshTile(vector3Int, tilemap);
				}
				bool flag3 = num2 != 0;
				if (flag3)
				{
					TileBase tileBase2 = (TileBase)Object.ForceLoadFromInstanceID(num2);
					tileBase2.RefreshTile(vector3Int, tilemap);
				}
			}
			tilemap.m_Tilemap.RefreshTilesNative(tilemap.m_RefreshPos.m_Buffer, tilemap.m_RefreshCount);
			tilemap.m_RefreshPos.Dispose();
			tilemap.m_AddToList = false;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002270 File Offset: 0x00000470
		[RequiredByNativeCode]
		private unsafe static void GetAllTileData(ITilemap tilemap, int count, IntPtr tilesIntPtr, IntPtr positionsIntPtr, IntPtr outTileDataIntPtr)
		{
			void* ptr = tilesIntPtr.ToPointer();
			void* ptr2 = positionsIntPtr.ToPointer();
			void* ptr3 = outTileDataIntPtr.ToPointer();
			NativeArray<int> nativeArray = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<int>(ptr, count, Allocator.Invalid);
			NativeArray<Vector3Int> nativeArray2 = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Vector3Int>(ptr2, count, Allocator.Invalid);
			NativeArray<TileData> nativeArray3 = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<TileData>(ptr3, count, Allocator.Invalid);
			for (int i = 0; i < count; i++)
			{
				TileData @default = TileData.Default;
				int num = nativeArray[i];
				bool flag = num != 0;
				if (flag)
				{
					TileBase tileBase = (TileBase)Object.ForceLoadFromInstanceID(num);
					tileBase.GetTileData(nativeArray2[i], tilemap, ref @default);
				}
				nativeArray3[i] = @default;
			}
		}

		// Token: 0x04000001 RID: 1
		internal static ITilemap s_Instance;

		// Token: 0x04000002 RID: 2
		internal Tilemap m_Tilemap;

		// Token: 0x04000003 RID: 3
		internal bool m_AddToList;

		// Token: 0x04000004 RID: 4
		internal int m_RefreshCount;

		// Token: 0x04000005 RID: 5
		internal NativeArray<Vector3Int> m_RefreshPos;
	}
}
