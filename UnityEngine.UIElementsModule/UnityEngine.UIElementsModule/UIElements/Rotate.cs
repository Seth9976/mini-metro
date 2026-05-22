using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200029D RID: 669
	public struct Rotate : IEquatable<Rotate>
	{
		// Token: 0x06001338 RID: 4920 RVA: 0x00055916 File Offset: 0x00053B16
		public Rotate(Angle angle)
		{
			this.m_Angle = angle;
			this.m_Axis = Vector3.forward;
			this.m_IsNone = false;
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x00055934 File Offset: 0x00053B34
		internal static Rotate Initial()
		{
			return new Rotate(0f);
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x00055958 File Offset: 0x00053B58
		public static Rotate None()
		{
			Rotate rotate = Rotate.Initial();
			rotate.m_IsNone = true;
			return rotate;
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x0600133B RID: 4923 RVA: 0x00055979 File Offset: 0x00053B79
		// (set) Token: 0x0600133C RID: 4924 RVA: 0x00055981 File Offset: 0x00053B81
		public Angle angle
		{
			get
			{
				return this.m_Angle;
			}
			set
			{
				this.m_Angle = value;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x0005598A File Offset: 0x00053B8A
		internal Vector3 axis
		{
			get
			{
				return this.m_Axis;
			}
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x00055994 File Offset: 0x00053B94
		public static bool operator ==(Rotate lhs, Rotate rhs)
		{
			return lhs.m_Angle == rhs.m_Angle && lhs.m_Axis == rhs.m_Axis && lhs.m_IsNone == rhs.m_IsNone;
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x000559E0 File Offset: 0x00053BE0
		public static bool operator !=(Rotate lhs, Rotate rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x000559FC File Offset: 0x00053BFC
		public bool Equals(Rotate other)
		{
			return other == this;
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x00055A1C File Offset: 0x00053C1C
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is Rotate)
			{
				Rotate rotate = (Rotate)obj;
				flag = this.Equals(rotate);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x00055A48 File Offset: 0x00053C48
		public override int GetHashCode()
		{
			return (this.m_Angle.GetHashCode() * 793) ^ (this.m_Axis.GetHashCode() * 791) ^ (this.m_IsNone.GetHashCode() * 197);
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x00055A9C File Offset: 0x00053C9C
		public override string ToString()
		{
			return this.m_Angle.ToString() + " " + this.m_Axis.ToString();
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x00055ADC File Offset: 0x00053CDC
		internal Quaternion ToQuaternion()
		{
			return Quaternion.AngleAxis(this.m_Angle.ToDegrees(), this.m_Axis);
		}

		// Token: 0x0400098E RID: 2446
		private Angle m_Angle;

		// Token: 0x0400098F RID: 2447
		private Vector3 m_Axis;

		// Token: 0x04000990 RID: 2448
		private bool m_IsNone;
	}
}
