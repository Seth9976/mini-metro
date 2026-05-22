using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003DF RID: 991
	public class SigilButton : HitboxButton
	{
		// Token: 0x060028E9 RID: 10473 RVA: 0x000FAC5C File Offset: 0x000F8E5C
		public SigilButton(Theme theme, ButtonContext context = null)
			: base(context)
		{
			base.AudioProfile = UIAudioProfile.StartGame;
			this.sprite = GeoFactory.Instance.GetSigilSprite(250f);
			this.sprite.color = Constants.LIGHT_GREY.GetColor(theme);
			this.AddChild(this.sprite);
			base.Hitbox = new Rect(-150f, -150f, 300f, 300f);
		}

		// Token: 0x060028EA RID: 10474 RVA: 0x000FACD1 File Offset: 0x000F8ED1
		public override void HandleThemeChanged(Theme theme)
		{
			this.sprite.color = Constants.LIGHT_GREY.GetColor(theme);
		}

		// Token: 0x060028EB RID: 10475 RVA: 0x000FACE9 File Offset: 0x000F8EE9
		public override string ToString()
		{
			return "[UI.SigilButton]";
		}

		// Token: 0x060028EC RID: 10476 RVA: 0x000FACF0 File Offset: 0x000F8EF0
		public override void HandleOverChanged(bool isOver)
		{
		}

		// Token: 0x060028ED RID: 10477 RVA: 0x000FACF4 File Offset: 0x000F8EF4
		protected override bool IsEventSuppressed(UIEventType type)
		{
			return (type & (UIEventType.MouseOver | UIEventType.MouseOut)) != UIEventType.None;
		}

		// Token: 0x04001C19 RID: 7193
		private FGeoSprite sprite;
	}
}
