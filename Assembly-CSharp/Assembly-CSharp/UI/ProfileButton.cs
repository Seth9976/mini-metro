using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003CD RID: 973
	public class ProfileButton : CityScreenButton
	{
		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x0600281A RID: 10266 RVA: 0x000F7A7D File Offset: 0x000F5C7D
		// (set) Token: 0x0600281B RID: 10267 RVA: 0x000F7A85 File Offset: 0x000F5C85
		public AaProfileData AaProfile { get; private set; }

		// Token: 0x0600281C RID: 10268 RVA: 0x000F7A90 File Offset: 0x000F5C90
		public ProfileButton(Theme theme, AaProfileData aaProfile, ButtonContext buttonContext)
			: base(buttonContext)
		{
			this.AaProfile = aaProfile;
			this.header = new FInstancedGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MenuGeoPartitionId, 0, FInstancedGeoShader.Standard);
			this.header.scaleX = ProfileButton.HeaderDimensions.x * 0.5f;
			this.header.scaleY = ProfileButton.HeaderDimensions.y * 0.5f;
			this.header.color = aaProfile.ProfileColor;
			this.AddChild(this.header);
			this.header.SetPosition(ProfileButton.HeaderPosition);
			this.profileIcon = GeoFactory.Instance.GetAssetIcon(aaProfile.ProfileIcon, 100f, Constants.WHITE, Main.Instance.Scene.MenuDetailPartitionId, 0);
			this.AddChild(this.profileIcon);
			this.profileIcon.SetPosition(ProfileButton.ProfileIconPosition);
			this.activeIcon = GeoFactory.Instance.GetTick(20f, Constants.BLACK, Main.Instance.Scene.MenuDetailPartitionId, 0);
			this.AddChild(this.activeIcon);
			this.activeIcon.SetPosition(ProfileButton.ActiveIconPosition);
			this.UpdateActiveIcon();
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x000F7BEF File Offset: 0x000F5DEF
		public void UpdateActiveIcon()
		{
			this.activeIcon.isVisible = false;
		}

		// Token: 0x04001BAE RID: 7086
		private FInstancedGeoSprite header;

		// Token: 0x04001BAF RID: 7087
		private FInstancedGeoSprite profileIcon;

		// Token: 0x04001BB0 RID: 7088
		private FGeoSprite activeIcon;

		// Token: 0x04001BB1 RID: 7089
		private static DeviceVariable<Vector2> HeaderDimensions = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(208f, 208f),
			new Vector2(233f, 233f)
		});

		// Token: 0x04001BB2 RID: 7090
		private static DeviceVariable<Vector2> HeaderPosition = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(110f, 10f),
			new Vector2(109f, -80f)
		});

		// Token: 0x04001BB3 RID: 7091
		private static DeviceVariable<Vector2> ProfileIconPosition = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(110f, 10f),
			new Vector2(109f, -80f)
		});

		// Token: 0x04001BB4 RID: 7092
		private static DeviceVariable<Vector2> ActiveIconPosition = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(110f, -100f),
			new Vector2(210f, -180f)
		});
	}
}
