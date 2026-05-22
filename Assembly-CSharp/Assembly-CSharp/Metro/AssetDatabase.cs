using System;
using System.Collections.Generic;

namespace Metro
{
	// Token: 0x020003F2 RID: 1010
	public class AssetDatabase
	{
		// Token: 0x0600295D RID: 10589 RVA: 0x000FC570 File Offset: 0x000FA770
		public AssetDatabase(Game game)
		{
			this.game = game;
		}

		// Token: 0x0600295E RID: 10590 RVA: 0x000FC5A8 File Offset: 0x000FA7A8
		public void Reset()
		{
			for (int i = 0; i < this.availableAssets.Length; i++)
			{
				this.availableAssets[i] = 0;
				this.totalAssets[i] = 0;
				this.initialAssets[i] = 0;
			}
		}

		// Token: 0x0600295F RID: 10591 RVA: 0x000FC5E4 File Offset: 0x000FA7E4
		public void AddAsset(AssetType type, bool isInitial = false)
		{
			if (isInitial)
			{
				this.initialAssets[(int)type]++;
			}
			this.totalAssets[(int)type]++;
			this.availableAssets[(int)type]++;
			if (this.game.HudScreen != null)
			{
				this.game.HudScreen.AssetPanel.AddAsset(type, isInitial);
			}
		}

		// Token: 0x06002960 RID: 10592 RVA: 0x000FC64B File Offset: 0x000FA84B
		public int GetTotalAssets(AssetType type)
		{
			return this.totalAssets[(int)type];
		}

		// Token: 0x06002961 RID: 10593 RVA: 0x000FC655 File Offset: 0x000FA855
		public int GetAvailableAssets(AssetType type)
		{
			return this.availableAssets[(int)type];
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06002962 RID: 10594 RVA: 0x000FC660 File Offset: 0x000FA860
		public AssetType AvailableLocomotiveAsset
		{
			get
			{
				for (int i = 0; i < this.availableAssets.Length; i++)
				{
					AssetType assetType = (AssetType)i;
					if (Asset.IsLocomotive(assetType) && this.availableAssets[i] > 0)
					{
						return assetType;
					}
				}
				return AssetType.None;
			}
		}

		// Token: 0x06002963 RID: 10595 RVA: 0x000FC698 File Offset: 0x000FA898
		public AssetType SpecificAvailableLocomotiveAsset(List<AssetType> allowedTrains)
		{
			for (int i = 0; i < this.availableAssets.Length; i++)
			{
				AssetType assetType = (AssetType)i;
				if (Asset.IsLocomotive(assetType) && allowedTrains.Contains(assetType) && this.availableAssets[i] > 0)
				{
					return assetType;
				}
			}
			return AssetType.None;
		}

		// Token: 0x06002964 RID: 10596 RVA: 0x000FC6DC File Offset: 0x000FA8DC
		public int GetChosenAssets(AssetType type)
		{
			int num = this.GetTotalAssets(type);
			int num2 = this.initialAssets[(int)type];
			return num - num2;
		}

		// Token: 0x06002965 RID: 10597 RVA: 0x000FC6FB File Offset: 0x000FA8FB
		public Asset GetAsset(AssetType type)
		{
			if (type == AssetType.Line || type == AssetType.Crossing)
			{
				return null;
			}
			if (this.availableAssets[(int)type] <= 0)
			{
				return null;
			}
			return new Asset(type);
		}

		// Token: 0x06002966 RID: 10598 RVA: 0x000FC71C File Offset: 0x000FA91C
		public bool ConsumeAsset(AssetType type, bool snap = false)
		{
			if (this.availableAssets[(int)type] <= 0)
			{
				return false;
			}
			if (!this.game.HasInfiniteAssets)
			{
				this.availableAssets[(int)type]--;
				Debug.Log("AssetDatabase: ConsumeAsset({0}), {1} remaining.", new object[]
				{
					type,
					this.availableAssets[(int)type]
				});
			}
			this.game.HudScreen.AssetPanel.UpdateAsset(type, snap);
			return true;
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x000FC798 File Offset: 0x000FA998
		public void ReleaseAsset(AssetType type)
		{
			Debug.Log("AssetDatabase: ReleaseAsset({0}), {1} available.", new object[]
			{
				type,
				this.availableAssets[(int)type]
			});
			this.availableAssets[(int)type]++;
			this.game.HudScreen.AssetPanel.UpdateAsset(type, false);
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06002968 RID: 10600 RVA: 0x000FC7F6 File Offset: 0x000FA9F6
		public bool AreAnyUpgradesAvailable
		{
			get
			{
				return this.availableAssets[2] > 0 || this.availableAssets[3] > 0 || this.availableAssets[4] > 0 || this.availableAssets[6] > 0;
			}
		}

		// Token: 0x04001C5E RID: 7262
		private Game game;

		// Token: 0x04001C5F RID: 7263
		private int[] initialAssets = new int[10];

		// Token: 0x04001C60 RID: 7264
		private int[] availableAssets = new int[10];

		// Token: 0x04001C61 RID: 7265
		private int[] totalAssets = new int[10];
	}
}
