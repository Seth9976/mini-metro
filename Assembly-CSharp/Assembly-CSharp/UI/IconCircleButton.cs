using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003B6 RID: 950
	public class IconCircleButton : CircleButton
	{
		// Token: 0x0600271F RID: 10015 RVA: 0x000F0500 File Offset: 0x000EE700
		public IconCircleButton(Theme theme, Icon.Type type, CircadianColor color, ButtonContext context = null, bool useSmallCircle = true, int layer = 1, float scale = 1f, float iconSize = 2.2f)
			: base(theme, context, layer, -1, false, scale, useSmallCircle)
		{
			this.icon = new Icon(theme, type, color, false, -1f, layer);
			this.icon.Transform = this.circleContainer;
			this.icon.PartitionId = Main.Instance.Scene.MenuDetailPartitionId;
			if (this.icon.Size <= 0f)
			{
				this.icon.Size = iconSize;
			}
			this.circleContainer.AddChild(this.icon);
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x000F0594 File Offset: 0x000EE794
		public void AddOutline(float radius, float width, Color32 color)
		{
			FPath fpath = new FPath(true);
			fpath.AddCircle(Vector2.zero, radius, 1f);
			FGeoSprite fgeoSprite = new FGeoSprite(fpath.Stroke(new FSolidBrush(width, -1f, -1f), FStrokePosition.INNER, true, 0f, null, FStrokeAlphaFringeGeneration.All), Main.Instance.Scene.MenuDetailPartitionId, 1, null, -1, null);
			fgeoSprite.color = color;
			this.circleContainer.AddChild(fgeoSprite);
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06002721 RID: 10017 RVA: 0x000F060A File Offset: 0x000EE80A
		// (set) Token: 0x06002722 RID: 10018 RVA: 0x000F0612 File Offset: 0x000EE812
		public override Color32 Color
		{
			get
			{
				return base.Color;
			}
			set
			{
				base.Color = value;
				this.icon.SetOverrideBackgroundColor(value);
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06002723 RID: 10019 RVA: 0x000F0627 File Offset: 0x000EE827
		// (set) Token: 0x06002724 RID: 10020 RVA: 0x000F0634 File Offset: 0x000EE834
		public int IconAlpha
		{
			get
			{
				return this.icon.alpha;
			}
			set
			{
				this.icon.alpha = value;
			}
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06002725 RID: 10021 RVA: 0x000F0642 File Offset: 0x000EE842
		// (set) Token: 0x06002726 RID: 10022 RVA: 0x000F064F File Offset: 0x000EE84F
		public CircadianColor IconColor
		{
			get
			{
				return this.icon.Color;
			}
			set
			{
				this.icon.Color = value;
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06002727 RID: 10023 RVA: 0x000F065D File Offset: 0x000EE85D
		// (set) Token: 0x06002728 RID: 10024 RVA: 0x000F066A File Offset: 0x000EE86A
		public int CircleAlpha
		{
			get
			{
				return this.circle.alpha;
			}
			set
			{
				this.circle.alpha = value;
			}
		}

		// Token: 0x06002729 RID: 10025 RVA: 0x000F0678 File Offset: 0x000EE878
		public void UpdateIconColor()
		{
			this.icon.UpdateColor();
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x0600272A RID: 10026 RVA: 0x0000F230 File Offset: 0x0000D430
		public override bool IsHighPriority
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600272B RID: 10027 RVA: 0x000F0685 File Offset: 0x000EE885
		public override void HandleThemeChanged(Theme theme)
		{
			base.HandleThemeChanged(theme);
			this.icon.HandleThemeChanged(theme);
		}

		// Token: 0x0600272C RID: 10028 RVA: 0x000F069A File Offset: 0x000EE89A
		public override string ToString()
		{
			return string.Format("[IconCircleButton]", Array.Empty<object>());
		}

		// Token: 0x04001AC8 RID: 6856
		private Icon icon;
	}
}
