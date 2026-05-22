using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020001AE RID: 430
	[Serializable]
	[StructLayout(0, Pack = 4)]
	public struct CSteamID : IEquatable<CSteamID>, IComparable<CSteamID>
	{
		// Token: 0x060009C1 RID: 2497 RVA: 0x0000E975 File Offset: 0x0000CB75
		public CSteamID(AccountID_t unAccountID, EUniverse eUniverse, EAccountType eAccountType)
		{
			this.m_SteamID = 0UL;
			this.Set(unAccountID, eUniverse, eAccountType);
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x0000E988 File Offset: 0x0000CB88
		public CSteamID(AccountID_t unAccountID, uint unAccountInstance, EUniverse eUniverse, EAccountType eAccountType)
		{
			this.m_SteamID = 0UL;
			this.InstancedSet(unAccountID, unAccountInstance, eUniverse, eAccountType);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0000E99D File Offset: 0x0000CB9D
		public CSteamID(ulong ulSteamID)
		{
			this.m_SteamID = ulSteamID;
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0000E9A6 File Offset: 0x0000CBA6
		public void Set(AccountID_t unAccountID, EUniverse eUniverse, EAccountType eAccountType)
		{
			this.SetAccountID(unAccountID);
			this.SetEUniverse(eUniverse);
			this.SetEAccountType(eAccountType);
			if (eAccountType == EAccountType.k_EAccountTypeClan || eAccountType == EAccountType.k_EAccountTypeGameServer)
			{
				this.SetAccountInstance(0U);
				return;
			}
			this.SetAccountInstance(1U);
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x0000E9D4 File Offset: 0x0000CBD4
		public void InstancedSet(AccountID_t unAccountID, uint unInstance, EUniverse eUniverse, EAccountType eAccountType)
		{
			this.SetAccountID(unAccountID);
			this.SetEUniverse(eUniverse);
			this.SetEAccountType(eAccountType);
			this.SetAccountInstance(unInstance);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0000E9F3 File Offset: 0x0000CBF3
		public void Clear()
		{
			this.m_SteamID = 0UL;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0000E9FD File Offset: 0x0000CBFD
		public void CreateBlankAnonLogon(EUniverse eUniverse)
		{
			this.SetAccountID(new AccountID_t(0U));
			this.SetEUniverse(eUniverse);
			this.SetEAccountType(EAccountType.k_EAccountTypeAnonGameServer);
			this.SetAccountInstance(0U);
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0000EA20 File Offset: 0x0000CC20
		public void CreateBlankAnonUserLogon(EUniverse eUniverse)
		{
			this.SetAccountID(new AccountID_t(0U));
			this.SetEUniverse(eUniverse);
			this.SetEAccountType(EAccountType.k_EAccountTypeAnonUser);
			this.SetAccountInstance(0U);
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0000EA44 File Offset: 0x0000CC44
		public bool BBlankAnonAccount()
		{
			return this.GetAccountID() == new AccountID_t(0U) && this.BAnonAccount() && this.GetUnAccountInstance() == 0U;
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0000EA6C File Offset: 0x0000CC6C
		public bool BGameServerAccount()
		{
			return this.GetEAccountType() == EAccountType.k_EAccountTypeGameServer || this.GetEAccountType() == EAccountType.k_EAccountTypeAnonGameServer;
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x0000EA82 File Offset: 0x0000CC82
		public bool BPersistentGameServerAccount()
		{
			return this.GetEAccountType() == EAccountType.k_EAccountTypeGameServer;
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0000EA8D File Offset: 0x0000CC8D
		public bool BAnonGameServerAccount()
		{
			return this.GetEAccountType() == EAccountType.k_EAccountTypeAnonGameServer;
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0000EA98 File Offset: 0x0000CC98
		public bool BContentServerAccount()
		{
			return this.GetEAccountType() == EAccountType.k_EAccountTypeContentServer;
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0000EAA3 File Offset: 0x0000CCA3
		public bool BClanAccount()
		{
			return this.GetEAccountType() == EAccountType.k_EAccountTypeClan;
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0000EAAE File Offset: 0x0000CCAE
		public bool BChatAccount()
		{
			return this.GetEAccountType() == EAccountType.k_EAccountTypeChat;
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0000EAB9 File Offset: 0x0000CCB9
		public bool IsLobby()
		{
			return this.GetEAccountType() == EAccountType.k_EAccountTypeChat && (this.GetUnAccountInstance() & 262144U) > 0U;
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x0000EAD5 File Offset: 0x0000CCD5
		public bool BIndividualAccount()
		{
			return this.GetEAccountType() == EAccountType.k_EAccountTypeIndividual || this.GetEAccountType() == EAccountType.k_EAccountTypeConsoleUser;
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x0000EAEC File Offset: 0x0000CCEC
		public bool BAnonAccount()
		{
			return this.GetEAccountType() == EAccountType.k_EAccountTypeAnonUser || this.GetEAccountType() == EAccountType.k_EAccountTypeAnonGameServer;
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x0000EB03 File Offset: 0x0000CD03
		public bool BAnonUserAccount()
		{
			return this.GetEAccountType() == EAccountType.k_EAccountTypeAnonUser;
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x0000EB0F File Offset: 0x0000CD0F
		public bool BConsoleUserAccount()
		{
			return this.GetEAccountType() == EAccountType.k_EAccountTypeConsoleUser;
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x0000EB1B File Offset: 0x0000CD1B
		public void SetAccountID(AccountID_t other)
		{
			this.m_SteamID = (this.m_SteamID & 18446744069414584320UL) | ((ulong)(uint)other & (ulong)(-1));
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0000EB3E File Offset: 0x0000CD3E
		public void SetAccountInstance(uint other)
		{
			this.m_SteamID = (this.m_SteamID & 18442240478377148415UL) | (((ulong)other & 1048575UL) << 32);
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x0000EB63 File Offset: 0x0000CD63
		public void SetEAccountType(EAccountType other)
		{
			this.m_SteamID = (this.m_SteamID & 18379190079298994175UL) | (ulong)((ulong)((long)other & 15L) << 52);
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x0000EB85 File Offset: 0x0000CD85
		public void SetEUniverse(EUniverse other)
		{
			this.m_SteamID = (this.m_SteamID & 72057594037927935UL) | (ulong)((ulong)((long)other & 255L) << 56);
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0000EBAA File Offset: 0x0000CDAA
		public AccountID_t GetAccountID()
		{
			return new AccountID_t((uint)(this.m_SteamID & (ulong)(-1)));
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0000EBBB File Offset: 0x0000CDBB
		public uint GetUnAccountInstance()
		{
			return (uint)((this.m_SteamID >> 32) & 1048575UL);
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x0000EBCE File Offset: 0x0000CDCE
		public EAccountType GetEAccountType()
		{
			return (EAccountType)((this.m_SteamID >> 52) & 15UL);
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x0000EBDE File Offset: 0x0000CDDE
		public EUniverse GetEUniverse()
		{
			return (EUniverse)((this.m_SteamID >> 56) & 255UL);
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0000EBF4 File Offset: 0x0000CDF4
		public bool IsValid()
		{
			return this.GetEAccountType() > EAccountType.k_EAccountTypeInvalid && this.GetEAccountType() < EAccountType.k_EAccountTypeMax && this.GetEUniverse() > EUniverse.k_EUniverseInvalid && this.GetEUniverse() < EUniverse.k_EUniverseMax && (this.GetEAccountType() != EAccountType.k_EAccountTypeIndividual || (!(this.GetAccountID() == new AccountID_t(0U)) && this.GetUnAccountInstance() <= 1U)) && (this.GetEAccountType() != EAccountType.k_EAccountTypeClan || (!(this.GetAccountID() == new AccountID_t(0U)) && this.GetUnAccountInstance() == 0U)) && (this.GetEAccountType() != EAccountType.k_EAccountTypeGameServer || !(this.GetAccountID() == new AccountID_t(0U)));
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x0000EC96 File Offset: 0x0000CE96
		public override string ToString()
		{
			return this.m_SteamID.ToString();
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x0000ECA3 File Offset: 0x0000CEA3
		public override bool Equals(object other)
		{
			return other is CSteamID && this == (CSteamID)other;
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0000ECC0 File Offset: 0x0000CEC0
		public override int GetHashCode()
		{
			return this.m_SteamID.GetHashCode();
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0000ECCD File Offset: 0x0000CECD
		public static bool operator ==(CSteamID x, CSteamID y)
		{
			return x.m_SteamID == y.m_SteamID;
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0000ECDD File Offset: 0x0000CEDD
		public static bool operator !=(CSteamID x, CSteamID y)
		{
			return !(x == y);
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0000ECE9 File Offset: 0x0000CEE9
		public static explicit operator CSteamID(ulong value)
		{
			return new CSteamID(value);
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0000ECF1 File Offset: 0x0000CEF1
		public static explicit operator ulong(CSteamID that)
		{
			return that.m_SteamID;
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x0000ECCD File Offset: 0x0000CECD
		public bool Equals(CSteamID other)
		{
			return this.m_SteamID == other.m_SteamID;
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0000ECF9 File Offset: 0x0000CEF9
		public int CompareTo(CSteamID other)
		{
			return this.m_SteamID.CompareTo(other.m_SteamID);
		}

		// Token: 0x04000B26 RID: 2854
		public static readonly CSteamID Nil = default(CSteamID);

		// Token: 0x04000B27 RID: 2855
		public static readonly CSteamID OutofDateGS = new CSteamID(new AccountID_t(0U), 0U, EUniverse.k_EUniverseInvalid, EAccountType.k_EAccountTypeInvalid);

		// Token: 0x04000B28 RID: 2856
		public static readonly CSteamID LanModeGS = new CSteamID(new AccountID_t(0U), 0U, EUniverse.k_EUniversePublic, EAccountType.k_EAccountTypeInvalid);

		// Token: 0x04000B29 RID: 2857
		public static readonly CSteamID NotInitYetGS = new CSteamID(new AccountID_t(1U), 0U, EUniverse.k_EUniverseInvalid, EAccountType.k_EAccountTypeInvalid);

		// Token: 0x04000B2A RID: 2858
		public static readonly CSteamID NonSteamGS = new CSteamID(new AccountID_t(2U), 0U, EUniverse.k_EUniverseInvalid, EAccountType.k_EAccountTypeInvalid);

		// Token: 0x04000B2B RID: 2859
		public ulong m_SteamID;
	}
}
