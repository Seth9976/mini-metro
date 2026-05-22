using System;

namespace System.Security.Cryptography
{
	// Token: 0x020003BE RID: 958
	internal static class Constants
	{
		// Token: 0x04000FDE RID: 4062
		internal const int S_OK = 0;

		// Token: 0x04000FDF RID: 4063
		internal const int NTE_FILENOTFOUND = -2147024894;

		// Token: 0x04000FE0 RID: 4064
		internal const int NTE_NO_KEY = -2146893811;

		// Token: 0x04000FE1 RID: 4065
		internal const int NTE_BAD_KEYSET = -2146893802;

		// Token: 0x04000FE2 RID: 4066
		internal const int NTE_KEYSET_NOT_DEF = -2146893799;

		// Token: 0x04000FE3 RID: 4067
		internal const int KP_IV = 1;

		// Token: 0x04000FE4 RID: 4068
		internal const int KP_MODE = 4;

		// Token: 0x04000FE5 RID: 4069
		internal const int KP_MODE_BITS = 5;

		// Token: 0x04000FE6 RID: 4070
		internal const int KP_EFFECTIVE_KEYLEN = 19;

		// Token: 0x04000FE7 RID: 4071
		internal const int ALG_CLASS_SIGNATURE = 8192;

		// Token: 0x04000FE8 RID: 4072
		internal const int ALG_CLASS_DATA_ENCRYPT = 24576;

		// Token: 0x04000FE9 RID: 4073
		internal const int ALG_CLASS_HASH = 32768;

		// Token: 0x04000FEA RID: 4074
		internal const int ALG_CLASS_KEY_EXCHANGE = 40960;

		// Token: 0x04000FEB RID: 4075
		internal const int ALG_TYPE_DSS = 512;

		// Token: 0x04000FEC RID: 4076
		internal const int ALG_TYPE_RSA = 1024;

		// Token: 0x04000FED RID: 4077
		internal const int ALG_TYPE_BLOCK = 1536;

		// Token: 0x04000FEE RID: 4078
		internal const int ALG_TYPE_STREAM = 2048;

		// Token: 0x04000FEF RID: 4079
		internal const int ALG_TYPE_ANY = 0;

		// Token: 0x04000FF0 RID: 4080
		internal const int CALG_MD5 = 32771;

		// Token: 0x04000FF1 RID: 4081
		internal const int CALG_SHA1 = 32772;

		// Token: 0x04000FF2 RID: 4082
		internal const int CALG_SHA_256 = 32780;

		// Token: 0x04000FF3 RID: 4083
		internal const int CALG_SHA_384 = 32781;

		// Token: 0x04000FF4 RID: 4084
		internal const int CALG_SHA_512 = 32782;

		// Token: 0x04000FF5 RID: 4085
		internal const int CALG_RSA_KEYX = 41984;

		// Token: 0x04000FF6 RID: 4086
		internal const int CALG_RSA_SIGN = 9216;

		// Token: 0x04000FF7 RID: 4087
		internal const int CALG_DSS_SIGN = 8704;

		// Token: 0x04000FF8 RID: 4088
		internal const int CALG_DES = 26113;

		// Token: 0x04000FF9 RID: 4089
		internal const int CALG_RC2 = 26114;

		// Token: 0x04000FFA RID: 4090
		internal const int CALG_3DES = 26115;

		// Token: 0x04000FFB RID: 4091
		internal const int CALG_3DES_112 = 26121;

		// Token: 0x04000FFC RID: 4092
		internal const int CALG_AES_128 = 26126;

		// Token: 0x04000FFD RID: 4093
		internal const int CALG_AES_192 = 26127;

		// Token: 0x04000FFE RID: 4094
		internal const int CALG_AES_256 = 26128;

		// Token: 0x04000FFF RID: 4095
		internal const int CALG_RC4 = 26625;

		// Token: 0x04001000 RID: 4096
		internal const int PROV_RSA_FULL = 1;

		// Token: 0x04001001 RID: 4097
		internal const int PROV_DSS_DH = 13;

		// Token: 0x04001002 RID: 4098
		internal const int PROV_RSA_AES = 24;

		// Token: 0x04001003 RID: 4099
		internal const int AT_KEYEXCHANGE = 1;

		// Token: 0x04001004 RID: 4100
		internal const int AT_SIGNATURE = 2;

		// Token: 0x04001005 RID: 4101
		internal const int PUBLICKEYBLOB = 6;

		// Token: 0x04001006 RID: 4102
		internal const int PRIVATEKEYBLOB = 7;

		// Token: 0x04001007 RID: 4103
		internal const int CRYPT_OAEP = 64;

		// Token: 0x04001008 RID: 4104
		internal const uint CRYPT_VERIFYCONTEXT = 4026531840U;

		// Token: 0x04001009 RID: 4105
		internal const uint CRYPT_NEWKEYSET = 8U;

		// Token: 0x0400100A RID: 4106
		internal const uint CRYPT_DELETEKEYSET = 16U;

		// Token: 0x0400100B RID: 4107
		internal const uint CRYPT_MACHINE_KEYSET = 32U;

		// Token: 0x0400100C RID: 4108
		internal const uint CRYPT_SILENT = 64U;

		// Token: 0x0400100D RID: 4109
		internal const uint CRYPT_EXPORTABLE = 1U;

		// Token: 0x0400100E RID: 4110
		internal const uint CLR_KEYLEN = 1U;

		// Token: 0x0400100F RID: 4111
		internal const uint CLR_PUBLICKEYONLY = 2U;

		// Token: 0x04001010 RID: 4112
		internal const uint CLR_EXPORTABLE = 3U;

		// Token: 0x04001011 RID: 4113
		internal const uint CLR_REMOVABLE = 4U;

		// Token: 0x04001012 RID: 4114
		internal const uint CLR_HARDWARE = 5U;

		// Token: 0x04001013 RID: 4115
		internal const uint CLR_ACCESSIBLE = 6U;

		// Token: 0x04001014 RID: 4116
		internal const uint CLR_PROTECTED = 7U;

		// Token: 0x04001015 RID: 4117
		internal const uint CLR_UNIQUE_CONTAINER = 8U;

		// Token: 0x04001016 RID: 4118
		internal const uint CLR_ALGID = 9U;

		// Token: 0x04001017 RID: 4119
		internal const uint CLR_PP_CLIENT_HWND = 10U;

		// Token: 0x04001018 RID: 4120
		internal const uint CLR_PP_PIN = 11U;

		// Token: 0x04001019 RID: 4121
		internal const string OID_RSA_SMIMEalgCMS3DESwrap = "1.2.840.113549.1.9.16.3.6";

		// Token: 0x0400101A RID: 4122
		internal const string OID_RSA_MD5 = "1.2.840.113549.2.5";

		// Token: 0x0400101B RID: 4123
		internal const string OID_RSA_RC2CBC = "1.2.840.113549.3.2";

		// Token: 0x0400101C RID: 4124
		internal const string OID_RSA_DES_EDE3_CBC = "1.2.840.113549.3.7";

		// Token: 0x0400101D RID: 4125
		internal const string OID_OIWSEC_desCBC = "1.3.14.3.2.7";

		// Token: 0x0400101E RID: 4126
		internal const string OID_OIWSEC_SHA1 = "1.3.14.3.2.26";

		// Token: 0x0400101F RID: 4127
		internal const string OID_OIWSEC_SHA256 = "2.16.840.1.101.3.4.2.1";

		// Token: 0x04001020 RID: 4128
		internal const string OID_OIWSEC_SHA384 = "2.16.840.1.101.3.4.2.2";

		// Token: 0x04001021 RID: 4129
		internal const string OID_OIWSEC_SHA512 = "2.16.840.1.101.3.4.2.3";

		// Token: 0x04001022 RID: 4130
		internal const string OID_OIWSEC_RIPEMD160 = "1.3.36.3.2.1";
	}
}
