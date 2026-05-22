using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003E7 RID: 999
	internal class TextureSlotManager
	{
		// Token: 0x06001A42 RID: 6722 RVA: 0x00071CCC File Offset: 0x0006FECC
		static TextureSlotManager()
		{
			for (int i = 0; i < TextureSlotManager.k_SlotCount; i++)
			{
				TextureSlotManager.slotIds[i] = Shader.PropertyToID(string.Format("_Texture{0}", i));
			}
		}

		// Token: 0x06001A43 RID: 6723 RVA: 0x00071D40 File Offset: 0x0006FF40
		public TextureSlotManager()
		{
			this.m_Textures = new TextureId[TextureSlotManager.k_SlotCount];
			this.m_Tickets = new int[TextureSlotManager.k_SlotCount];
			this.m_GpuTextures = new Vector4[TextureSlotManager.k_SlotCount * TextureSlotManager.k_SlotSize];
			this.Reset();
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x00071DA8 File Offset: 0x0006FFA8
		public void Reset()
		{
			this.m_CurrentTicket = 0;
			this.m_FirstUsedTicket = 0;
			for (int i = 0; i < TextureSlotManager.k_SlotCount; i++)
			{
				this.m_Textures[i] = TextureId.invalid;
				this.m_Tickets[i] = -1;
				this.SetGpuData(i, TextureId.invalid, 1, 1, 0f);
			}
		}

		// Token: 0x06001A45 RID: 6725 RVA: 0x00071E08 File Offset: 0x00070008
		public void StartNewBatch()
		{
			int num = this.m_CurrentTicket + 1;
			this.m_CurrentTicket = num;
			this.m_FirstUsedTicket = num;
			this.FreeSlots = TextureSlotManager.k_SlotCount;
		}

		// Token: 0x06001A46 RID: 6726 RVA: 0x00071E3C File Offset: 0x0007003C
		public int IndexOf(TextureId id)
		{
			for (int i = 0; i < TextureSlotManager.k_SlotCount; i++)
			{
				bool flag = this.m_Textures[i].index == id.index;
				if (flag)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x00071E88 File Offset: 0x00070088
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void MarkUsed(int slotIndex)
		{
			int num = this.m_Tickets[slotIndex];
			bool flag = num < this.m_FirstUsedTicket;
			int num2;
			if (flag)
			{
				num2 = this.FreeSlots - 1;
				this.FreeSlots = num2;
			}
			int[] tickets = this.m_Tickets;
			num2 = this.m_CurrentTicket + 1;
			this.m_CurrentTicket = num2;
			tickets[slotIndex] = num2;
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06001A48 RID: 6728 RVA: 0x00071ED6 File Offset: 0x000700D6
		// (set) Token: 0x06001A49 RID: 6729 RVA: 0x00071EDE File Offset: 0x000700DE
		public int FreeSlots { get; private set; } = TextureSlotManager.k_SlotCount;

		// Token: 0x06001A4A RID: 6730 RVA: 0x00071EE8 File Offset: 0x000700E8
		public int FindOldestSlot()
		{
			int num = this.m_Tickets[0];
			int num2 = 0;
			for (int i = 1; i < TextureSlotManager.k_SlotCount; i++)
			{
				bool flag = this.m_Tickets[i] < num;
				if (flag)
				{
					num = this.m_Tickets[i];
					num2 = i;
				}
			}
			return num2;
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x00071F3C File Offset: 0x0007013C
		public void Bind(TextureId id, float sdfScale, int slot, MaterialPropertyBlock mat)
		{
			Texture texture = this.textureRegistry.GetTexture(id);
			bool flag = texture == null;
			if (flag)
			{
				texture = Texture2D.whiteTexture;
			}
			this.m_Textures[slot] = id;
			this.MarkUsed(slot);
			this.SetGpuData(slot, id, texture.width, texture.height, sdfScale);
			mat.SetTexture(TextureSlotManager.slotIds[slot], texture);
			mat.SetVectorArray(TextureSlotManager.textureTableId, this.m_GpuTextures);
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x00071FB8 File Offset: 0x000701B8
		public void SetGpuData(int slotIndex, TextureId id, int textureWidth, int textureHeight, float sdfScale)
		{
			int num = slotIndex * TextureSlotManager.k_SlotSize;
			float num2 = 1f / (float)textureWidth;
			float num3 = 1f / (float)textureHeight;
			this.m_GpuTextures[num] = new Vector4(id.ConvertToGpu(), num2, num3, sdfScale);
			this.m_GpuTextures[num + 1] = new Vector4((float)textureWidth, (float)textureHeight, 0f, 0f);
		}

		// Token: 0x04000E75 RID: 3701
		internal static readonly int k_SlotCount = (UIRenderDevice.shaderModelIs35 ? 8 : 4);

		// Token: 0x04000E76 RID: 3702
		internal static readonly int k_SlotSize = 2;

		// Token: 0x04000E77 RID: 3703
		internal static readonly int[] slotIds = new int[TextureSlotManager.k_SlotCount];

		// Token: 0x04000E78 RID: 3704
		internal static readonly int textureTableId = Shader.PropertyToID("_TextureInfo");

		// Token: 0x04000E79 RID: 3705
		private TextureId[] m_Textures;

		// Token: 0x04000E7A RID: 3706
		private int[] m_Tickets;

		// Token: 0x04000E7B RID: 3707
		private int m_CurrentTicket;

		// Token: 0x04000E7C RID: 3708
		private int m_FirstUsedTicket;

		// Token: 0x04000E7D RID: 3709
		private Vector4[] m_GpuTextures;

		// Token: 0x04000E7F RID: 3711
		internal TextureRegistry textureRegistry = TextureRegistry.instance;
	}
}
