using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003C8 RID: 968
	public class PhotoFrame
	{
		// Token: 0x060027FC RID: 10236 RVA: 0x000F6D10 File Offset: 0x000F4F10
		public PhotoFrame(string name, Vector2 nativeSize, Color32 color)
		{
			this._nativeSize = nativeSize;
			for (int i = 0; i < 4; i++)
			{
				this._cornerSprites[i] = new FSpriteMesh(name + PhotoFrame.CornerNames[i]);
			}
			this._leftSprite = new FSpriteMesh(name + "Left");
			this._topSprite = new FSpriteMesh(name + "Top");
			this._color = color;
		}

		// Token: 0x060027FD RID: 10237 RVA: 0x000F6D90 File Offset: 0x000F4F90
		public FContainer GenerateFrame(Vector2 frameSize, int partitionId, int layer = 1)
		{
			float num = this._nativeSize.x / this._nativeSize.y;
			float num2 = frameSize.x / frameSize.y;
			float num3;
			if (num > num2)
			{
				num3 = frameSize.x / (this._nativeSize.x * Futile.resourceScaleInverse);
			}
			else
			{
				num3 = frameSize.y / (this._nativeSize.y * Futile.resourceScaleInverse);
			}
			num3 /= Main.Instance.AspectScale;
			FContainer fcontainer = new FContainer();
			FInstancedSprite finstancedSprite = new FInstancedSprite(this._cornerSprites[0], partitionId, layer, null);
			finstancedSprite.SetPosition(new Vector2(frameSize.x * -0.5f, frameSize.y * 0.5f) / Main.Instance.AspectScale + new Vector2(this._cornerSprites[0].Width * 0.5f, this._cornerSprites[0].Height * -0.5f) * num3);
			finstancedSprite.scale = num3;
			finstancedSprite.color = this._color;
			fcontainer.AddChild(finstancedSprite);
			FInstancedSprite finstancedSprite2 = new FInstancedSprite(this._cornerSprites[1], partitionId, layer, null);
			finstancedSprite2.SetPosition(new Vector2(frameSize.x * 0.5f, frameSize.y * 0.5f) / Main.Instance.AspectScale + new Vector2(this._cornerSprites[1].Width * -0.5f, this._cornerSprites[1].Height * -0.5f) * num3);
			finstancedSprite2.scale = num3;
			finstancedSprite2.color = this._color;
			fcontainer.AddChild(finstancedSprite2);
			FInstancedSprite finstancedSprite3 = new FInstancedSprite(this._cornerSprites[2], partitionId, layer, null);
			finstancedSprite3.SetPosition(new Vector2(frameSize.x * 0.5f, frameSize.y * -0.5f) / Main.Instance.AspectScale + new Vector2(this._cornerSprites[2].Width * -0.5f, this._cornerSprites[2].Height * 0.5f) * num3);
			finstancedSprite3.scale = num3;
			finstancedSprite3.color = this._color;
			fcontainer.AddChild(finstancedSprite3);
			FInstancedSprite finstancedSprite4 = new FInstancedSprite(this._cornerSprites[3], partitionId, layer, null);
			finstancedSprite4.SetPosition(new Vector2(frameSize.x * -0.5f, frameSize.y * -0.5f) / Main.Instance.AspectScale + new Vector2(this._cornerSprites[3].Width * 0.5f, this._cornerSprites[3].Height * 0.5f) * num3);
			finstancedSprite4.scale = num3;
			finstancedSprite4.color = this._color;
			fcontainer.AddChild(finstancedSprite4);
			float num4 = frameSize.y / Main.Instance.AspectScale - (this._cornerSprites[0].Height + this._cornerSprites[3].Height) * num3;
			FInstancedSprite finstancedSprite5 = new FInstancedSprite(this._leftSprite, partitionId, layer, null);
			finstancedSprite5.SetPosition(new Vector2(frameSize.x * -0.5f, 0f) / Main.Instance.AspectScale + new Vector2(this._leftSprite.Width * 0.5f, 0f) * num3);
			finstancedSprite5.scaleX = num3;
			finstancedSprite5.scaleY = num4 / this._leftSprite.Height;
			finstancedSprite5.color = this._color;
			fcontainer.AddChild(finstancedSprite5);
			num4 = frameSize.x / Main.Instance.AspectScale - (this._cornerSprites[0].Width + this._cornerSprites[1].Width) * num3;
			FInstancedSprite finstancedSprite6 = new FInstancedSprite(this._topSprite, partitionId, layer, null);
			finstancedSprite6.SetPosition(new Vector2(0f, frameSize.y * 0.5f) / Main.Instance.AspectScale + new Vector2(0f, this._topSprite.Height * -0.5f) * num3);
			finstancedSprite6.scaleX = num4 / this._topSprite.Width;
			finstancedSprite6.scaleY = num3;
			finstancedSprite6.color = this._color;
			fcontainer.AddChild(finstancedSprite6);
			num4 = frameSize.y / Main.Instance.AspectScale - (this._cornerSprites[1].Height + this._cornerSprites[2].Height) * num3;
			FInstancedSprite finstancedSprite7 = new FInstancedSprite(this._leftSprite, partitionId, layer, null);
			finstancedSprite7.rotation = 180f;
			finstancedSprite7.SetPosition(new Vector2(frameSize.x * 0.5f, 0f) / Main.Instance.AspectScale + new Vector2(this._leftSprite.Width * -0.5f, 0f) * num3);
			finstancedSprite7.scaleX = num3;
			finstancedSprite7.scaleY = num4 / this._leftSprite.Height;
			finstancedSprite7.color = this._color;
			fcontainer.AddChild(finstancedSprite7);
			num4 = frameSize.x / Main.Instance.AspectScale - (this._cornerSprites[2].Width + this._cornerSprites[3].Width) * num3;
			FInstancedSprite finstancedSprite8 = new FInstancedSprite(this._topSprite, partitionId, layer, null);
			finstancedSprite8.rotation = 180f;
			finstancedSprite8.SetPosition(new Vector2(0f, frameSize.y * -0.5f) / Main.Instance.AspectScale + new Vector2(0f, this._topSprite.Height * 0.5f) * num3);
			finstancedSprite8.scaleX = num4 / this._leftSprite.Height;
			finstancedSprite8.scaleY = num3;
			finstancedSprite8.color = this._color;
			fcontainer.AddChild(finstancedSprite8);
			return fcontainer;
		}

		// Token: 0x04001B97 RID: 7063
		private readonly Vector2 _nativeSize;

		// Token: 0x04001B98 RID: 7064
		private readonly FSpriteMesh[] _cornerSprites = new FSpriteMesh[4];

		// Token: 0x04001B99 RID: 7065
		private readonly FSpriteMesh _leftSprite;

		// Token: 0x04001B9A RID: 7066
		private readonly FSpriteMesh _topSprite;

		// Token: 0x04001B9B RID: 7067
		private Color32 _color;

		// Token: 0x04001B9C RID: 7068
		private static string[] CornerNames = new string[] { "TopLeft", "TopRight", "BottomRight", "BottomLeft" };
	}
}
