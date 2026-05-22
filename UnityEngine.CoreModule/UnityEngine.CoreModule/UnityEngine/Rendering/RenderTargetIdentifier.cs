using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000259 RID: 601
	public struct RenderTargetIdentifier : IEquatable<RenderTargetIdentifier>
	{
		// Token: 0x060008DB RID: 2267 RVA: 0x00014B50 File Offset: 0x00012D50
		public override string ToString()
		{
			return UnityString.Format("Type {0} NameID {1} InstanceID {2} BufferPointer {3} MipLevel {4} CubeFace {5} DepthSlice {6}", new object[] { this.m_Type, this.m_NameID, this.m_InstanceID, this.m_BufferPointer, this.m_MipLevel, this.m_CubeFace, this.m_DepthSlice });
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x00014BD4 File Offset: 0x00012DD4
		public override int GetHashCode()
		{
			return (this.m_Type.GetHashCode() * 23 + this.m_NameID.GetHashCode()) * 23 + this.m_InstanceID.GetHashCode();
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00014C18 File Offset: 0x00012E18
		public bool Equals(RenderTargetIdentifier rhs)
		{
			return this.m_Type == rhs.m_Type && this.m_NameID == rhs.m_NameID && this.m_InstanceID == rhs.m_InstanceID && this.m_BufferPointer == rhs.m_BufferPointer && this.m_MipLevel == rhs.m_MipLevel && this.m_CubeFace == rhs.m_CubeFace && this.m_DepthSlice == rhs.m_DepthSlice;
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00014C94 File Offset: 0x00012E94
		public override bool Equals(object obj)
		{
			bool flag = !(obj is RenderTargetIdentifier);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				RenderTargetIdentifier renderTargetIdentifier = (RenderTargetIdentifier)obj;
				flag2 = this.Equals(renderTargetIdentifier);
			}
			return flag2;
		}

		// Token: 0x0400068B RID: 1675
		private BuiltinRenderTextureType m_Type;

		// Token: 0x0400068C RID: 1676
		private int m_NameID;

		// Token: 0x0400068D RID: 1677
		private int m_InstanceID;

		// Token: 0x0400068E RID: 1678
		private IntPtr m_BufferPointer;

		// Token: 0x0400068F RID: 1679
		private int m_MipLevel;

		// Token: 0x04000690 RID: 1680
		private CubemapFace m_CubeFace;

		// Token: 0x04000691 RID: 1681
		private int m_DepthSlice;
	}
}
