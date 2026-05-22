using System;
using UnityEngine.UIElements.UIR;

namespace UnityEngine.UIElements
{
	// Token: 0x02000019 RID: 25
	internal abstract class AtlasBase
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x00002F24 File Offset: 0x00001124
		public virtual bool TryGetAtlas(VisualElement ctx, Texture2D src, out TextureId atlas, out RectInt atlasRect)
		{
			atlas = TextureId.invalid;
			atlasRect = default(RectInt);
			return false;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002F4A File Offset: 0x0000114A
		public virtual void ReturnAtlas(VisualElement ctx, Texture2D src, TextureId atlas)
		{
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002F4A File Offset: 0x0000114A
		public virtual void Reset()
		{
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002F4A File Offset: 0x0000114A
		protected virtual void OnAssignedToPanel(IPanel panel)
		{
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002F4A File Offset: 0x0000114A
		protected virtual void OnRemovedFromPanel(IPanel panel)
		{
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00002F4A File Offset: 0x0000114A
		protected virtual void OnUpdateDynamicTextures(IPanel panel)
		{
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00002F4D File Offset: 0x0000114D
		internal void InvokeAssignedToPanel(IPanel panel)
		{
			this.OnAssignedToPanel(panel);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00002F58 File Offset: 0x00001158
		internal void InvokeRemovedFromPanel(IPanel panel)
		{
			this.OnRemovedFromPanel(panel);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00002F63 File Offset: 0x00001163
		internal void InvokeUpdateDynamicTextures(IPanel panel)
		{
			this.OnUpdateDynamicTextures(panel);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00002F70 File Offset: 0x00001170
		protected static void RepaintTexturedElements(IPanel panel)
		{
			Panel panel2 = panel as Panel;
			UIRRepaintUpdater uirrepaintUpdater = ((panel2 != null) ? panel2.GetUpdater(VisualTreeUpdatePhase.Repaint) : null) as UIRRepaintUpdater;
			if (uirrepaintUpdater != null)
			{
				RenderChain renderChain = uirrepaintUpdater.renderChain;
				if (renderChain != null)
				{
					renderChain.RepaintTexturedElements();
				}
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00002FAF File Offset: 0x000011AF
		protected void SetDynamicTexture(TextureId id, Texture texture)
		{
			this.textureRegistry.UpdateDynamic(id, texture);
		}

		// Token: 0x0400004F RID: 79
		internal TextureRegistry textureRegistry = TextureRegistry.instance;
	}
}
