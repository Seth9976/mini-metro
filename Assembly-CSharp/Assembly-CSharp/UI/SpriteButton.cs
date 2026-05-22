using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003E1 RID: 993
	public class SpriteButton : AnimButton
	{
		// Token: 0x060028FA RID: 10490 RVA: 0x000FB034 File Offset: 0x000F9234
		public SpriteButton(string spriteName, float spriteScale, ButtonContext context = null)
			: base(context)
		{
			this._mesh = new FSpriteMesh(spriteName);
			this._sprite = new FInstancedSprite(this._mesh, Main.Instance.Scene.MenuDetailPartitionId, 0, FShader.Textured);
			this._sprite.scale = spriteScale * Futile.resourceScale;
			this.AddChild(this._sprite);
			base.Hitbox = new Rect(new Vector2(this._mesh.Width * -0.5f * this._sprite.scaleX, this._mesh.Height * -0.5f * this._sprite.scaleY), new Vector2(this._mesh.Width * this._sprite.scaleX, this._mesh.Height * this._sprite.scaleY));
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x000FB115 File Offset: 0x000F9315
		public void SwitchSprite(string newSpriteName)
		{
			this._mesh = new FSpriteMesh(newSpriteName);
			this._sprite.SpriteMesh = this._mesh;
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x060028FC RID: 10492 RVA: 0x000FB134 File Offset: 0x000F9334
		public Vector2 Dimensions
		{
			get
			{
				return new Vector2(this._mesh.Width * this._scaleX * this._sprite.scaleX, this._mesh.Height * this._scaleY * this._sprite.scaleY);
			}
		}

		// Token: 0x04001C22 RID: 7202
		private FSpriteMesh _mesh;

		// Token: 0x04001C23 RID: 7203
		private FInstancedSprite _sprite;
	}
}
