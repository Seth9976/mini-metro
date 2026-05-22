using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000270 RID: 624
	public struct LODParameters : IEquatable<LODParameters>
	{
		// Token: 0x060008F6 RID: 2294 RVA: 0x00015074 File Offset: 0x00013274
		public bool Equals(LODParameters other)
		{
			return this.m_IsOrthographic == other.m_IsOrthographic && this.m_CameraPosition.Equals(other.m_CameraPosition) && this.m_FieldOfView.Equals(other.m_FieldOfView) && this.m_OrthoSize.Equals(other.m_OrthoSize) && this.m_CameraPixelHeight == other.m_CameraPixelHeight;
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x000150E0 File Offset: 0x000132E0
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is LODParameters && this.Equals((LODParameters)obj);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00015118 File Offset: 0x00013318
		public override int GetHashCode()
		{
			int num = this.m_IsOrthographic;
			num = (num * 397) ^ this.m_CameraPosition.GetHashCode();
			num = (num * 397) ^ this.m_FieldOfView.GetHashCode();
			num = (num * 397) ^ this.m_OrthoSize.GetHashCode();
			return (num * 397) ^ this.m_CameraPixelHeight;
		}

		// Token: 0x040006FD RID: 1789
		private int m_IsOrthographic;

		// Token: 0x040006FE RID: 1790
		private Vector3 m_CameraPosition;

		// Token: 0x040006FF RID: 1791
		private float m_FieldOfView;

		// Token: 0x04000700 RID: 1792
		private float m_OrthoSize;

		// Token: 0x04000701 RID: 1793
		private int m_CameraPixelHeight;
	}
}
