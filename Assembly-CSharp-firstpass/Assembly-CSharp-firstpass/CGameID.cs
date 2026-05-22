using System;

namespace Steamworks
{
	// Token: 0x020001AC RID: 428
	[Serializable]
	public struct CGameID : IEquatable<CGameID>, IComparable<CGameID>
	{
		// Token: 0x060009A8 RID: 2472 RVA: 0x0000E75D File Offset: 0x0000C95D
		public CGameID(ulong GameID)
		{
			this.m_GameID = GameID;
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x0000E766 File Offset: 0x0000C966
		public CGameID(AppId_t nAppID)
		{
			this.m_GameID = 0UL;
			this.SetAppID(nAppID);
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x0000E777 File Offset: 0x0000C977
		public CGameID(AppId_t nAppID, uint nModID)
		{
			this.m_GameID = 0UL;
			this.SetAppID(nAppID);
			this.SetType(CGameID.EGameIDType.k_EGameIDTypeGameMod);
			this.SetModID(nModID);
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x0000E796 File Offset: 0x0000C996
		public bool IsSteamApp()
		{
			return this.Type() == CGameID.EGameIDType.k_EGameIDTypeApp;
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x0000E7A1 File Offset: 0x0000C9A1
		public bool IsMod()
		{
			return this.Type() == CGameID.EGameIDType.k_EGameIDTypeGameMod;
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x0000E7AC File Offset: 0x0000C9AC
		public bool IsShortcut()
		{
			return this.Type() == CGameID.EGameIDType.k_EGameIDTypeShortcut;
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x0000E7B7 File Offset: 0x0000C9B7
		public bool IsP2PFile()
		{
			return this.Type() == CGameID.EGameIDType.k_EGameIDTypeP2P;
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0000E7C2 File Offset: 0x0000C9C2
		public AppId_t AppID()
		{
			return new AppId_t((uint)(this.m_GameID & 16777215UL));
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0000E7D7 File Offset: 0x0000C9D7
		public CGameID.EGameIDType Type()
		{
			return (CGameID.EGameIDType)((this.m_GameID >> 24) & 255UL);
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0000E7EA File Offset: 0x0000C9EA
		public uint ModID()
		{
			return (uint)((this.m_GameID >> 32) & (ulong)(-1));
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0000E7FC File Offset: 0x0000C9FC
		public bool IsValid()
		{
			switch (this.Type())
			{
			case CGameID.EGameIDType.k_EGameIDTypeApp:
				return this.AppID() != AppId_t.Invalid;
			case CGameID.EGameIDType.k_EGameIDTypeGameMod:
				return this.AppID() != AppId_t.Invalid && (this.ModID() & 2147483648U) > 0U;
			case CGameID.EGameIDType.k_EGameIDTypeShortcut:
				return (this.ModID() & 2147483648U) > 0U;
			case CGameID.EGameIDType.k_EGameIDTypeP2P:
				return this.AppID() == AppId_t.Invalid && (this.ModID() & 2147483648U) > 0U;
			default:
				return false;
			}
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0000E892 File Offset: 0x0000CA92
		public void Reset()
		{
			this.m_GameID = 0UL;
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0000E75D File Offset: 0x0000C95D
		public void Set(ulong GameID)
		{
			this.m_GameID = GameID;
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0000E89C File Offset: 0x0000CA9C
		private void SetAppID(AppId_t other)
		{
			this.m_GameID = (this.m_GameID & 18446744073692774400UL) | ((ulong)(uint)other & 16777215UL);
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0000E8C0 File Offset: 0x0000CAC0
		private void SetType(CGameID.EGameIDType other)
		{
			this.m_GameID = (this.m_GameID & 18446744069431361535UL) | (ulong)((ulong)((long)other & 255L) << 24);
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x0000E8E5 File Offset: 0x0000CAE5
		private void SetModID(uint other)
		{
			this.m_GameID = (this.m_GameID & (ulong)(-1)) | (((ulong)other & (ulong)(-1)) << 32);
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0000E8FF File Offset: 0x0000CAFF
		public override string ToString()
		{
			return this.m_GameID.ToString();
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x0000E90C File Offset: 0x0000CB0C
		public override bool Equals(object other)
		{
			return other is CGameID && this == (CGameID)other;
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0000E929 File Offset: 0x0000CB29
		public override int GetHashCode()
		{
			return this.m_GameID.GetHashCode();
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x0000E936 File Offset: 0x0000CB36
		public static bool operator ==(CGameID x, CGameID y)
		{
			return x.m_GameID == y.m_GameID;
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0000E946 File Offset: 0x0000CB46
		public static bool operator !=(CGameID x, CGameID y)
		{
			return !(x == y);
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x0000E952 File Offset: 0x0000CB52
		public static explicit operator CGameID(ulong value)
		{
			return new CGameID(value);
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x0000E95A File Offset: 0x0000CB5A
		public static explicit operator ulong(CGameID that)
		{
			return that.m_GameID;
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x0000E936 File Offset: 0x0000CB36
		public bool Equals(CGameID other)
		{
			return this.m_GameID == other.m_GameID;
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0000E962 File Offset: 0x0000CB62
		public int CompareTo(CGameID other)
		{
			return this.m_GameID.CompareTo(other.m_GameID);
		}

		// Token: 0x04000B20 RID: 2848
		public ulong m_GameID;

		// Token: 0x020001AD RID: 429
		public enum EGameIDType
		{
			// Token: 0x04000B22 RID: 2850
			k_EGameIDTypeApp,
			// Token: 0x04000B23 RID: 2851
			k_EGameIDTypeGameMod,
			// Token: 0x04000B24 RID: 2852
			k_EGameIDTypeShortcut,
			// Token: 0x04000B25 RID: 2853
			k_EGameIDTypeP2P
		}
	}
}
