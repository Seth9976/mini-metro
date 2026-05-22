using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Mono.Unity
{
	// Token: 0x02000027 RID: 39
	internal static class UnityTls
	{
		// Token: 0x06000072 RID: 114
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr GetUnityTlsInterface();

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002C2F File Offset: 0x00000E2F
		public static bool IsSupported
		{
			get
			{
				return UnityTls.NativeInterface != null;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002C3C File Offset: 0x00000E3C
		public static UnityTls.unitytls_interface_struct NativeInterface
		{
			get
			{
				if (UnityTls.marshalledInterface == null)
				{
					IntPtr unityTlsInterface = UnityTls.GetUnityTlsInterface();
					if (unityTlsInterface == IntPtr.Zero)
					{
						return null;
					}
					UnityTls.marshalledInterface = Marshal.PtrToStructure<UnityTls.unitytls_interface_struct>(unityTlsInterface);
				}
				return UnityTls.marshalledInterface;
			}
		}

		// Token: 0x040000B4 RID: 180
		private static UnityTls.unitytls_interface_struct marshalledInterface;

		// Token: 0x02000028 RID: 40
		public enum unitytls_error_code : uint
		{
			// Token: 0x040000B6 RID: 182
			UNITYTLS_SUCCESS,
			// Token: 0x040000B7 RID: 183
			UNITYTLS_INVALID_ARGUMENT,
			// Token: 0x040000B8 RID: 184
			UNITYTLS_INVALID_FORMAT,
			// Token: 0x040000B9 RID: 185
			UNITYTLS_INVALID_PASSWORD,
			// Token: 0x040000BA RID: 186
			UNITYTLS_INVALID_STATE,
			// Token: 0x040000BB RID: 187
			UNITYTLS_BUFFER_OVERFLOW,
			// Token: 0x040000BC RID: 188
			UNITYTLS_OUT_OF_MEMORY,
			// Token: 0x040000BD RID: 189
			UNITYTLS_INTERNAL_ERROR,
			// Token: 0x040000BE RID: 190
			UNITYTLS_NOT_SUPPORTED,
			// Token: 0x040000BF RID: 191
			UNITYTLS_ENTROPY_SOURCE_FAILED,
			// Token: 0x040000C0 RID: 192
			UNITYTLS_STREAM_CLOSED,
			// Token: 0x040000C1 RID: 193
			UNITYTLS_USER_CUSTOM_ERROR_START = 1048576U,
			// Token: 0x040000C2 RID: 194
			UNITYTLS_USER_WOULD_BLOCK,
			// Token: 0x040000C3 RID: 195
			UNITYTLS_USER_READ_FAILED,
			// Token: 0x040000C4 RID: 196
			UNITYTLS_USER_WRITE_FAILED,
			// Token: 0x040000C5 RID: 197
			UNITYTLS_USER_UNKNOWN_ERROR,
			// Token: 0x040000C6 RID: 198
			UNITYTLS_USER_CUSTOM_ERROR_END = 2097152U
		}

		// Token: 0x02000029 RID: 41
		public struct unitytls_errorstate
		{
			// Token: 0x040000C7 RID: 199
			private uint magic;

			// Token: 0x040000C8 RID: 200
			public UnityTls.unitytls_error_code code;

			// Token: 0x040000C9 RID: 201
			private ulong reserved;
		}

		// Token: 0x0200002A RID: 42
		public struct unitytls_key
		{
		}

		// Token: 0x0200002B RID: 43
		public struct unitytls_key_ref
		{
			// Token: 0x040000CA RID: 202
			public ulong handle;
		}

		// Token: 0x0200002C RID: 44
		public struct unitytls_x509_ref
		{
			// Token: 0x040000CB RID: 203
			public ulong handle;
		}

		// Token: 0x0200002D RID: 45
		public struct unitytls_x509list
		{
		}

		// Token: 0x0200002E RID: 46
		public struct unitytls_x509list_ref
		{
			// Token: 0x040000CC RID: 204
			public ulong handle;
		}

		// Token: 0x0200002F RID: 47
		[Flags]
		public enum unitytls_x509verify_result : uint
		{
			// Token: 0x040000CE RID: 206
			UNITYTLS_X509VERIFY_SUCCESS = 0U,
			// Token: 0x040000CF RID: 207
			UNITYTLS_X509VERIFY_NOT_DONE = 2147483648U,
			// Token: 0x040000D0 RID: 208
			UNITYTLS_X509VERIFY_FATAL_ERROR = 4294967295U,
			// Token: 0x040000D1 RID: 209
			UNITYTLS_X509VERIFY_FLAG_EXPIRED = 1U,
			// Token: 0x040000D2 RID: 210
			UNITYTLS_X509VERIFY_FLAG_REVOKED = 2U,
			// Token: 0x040000D3 RID: 211
			UNITYTLS_X509VERIFY_FLAG_CN_MISMATCH = 4U,
			// Token: 0x040000D4 RID: 212
			UNITYTLS_X509VERIFY_FLAG_NOT_TRUSTED = 8U,
			// Token: 0x040000D5 RID: 213
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR1 = 65536U,
			// Token: 0x040000D6 RID: 214
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR2 = 131072U,
			// Token: 0x040000D7 RID: 215
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR3 = 262144U,
			// Token: 0x040000D8 RID: 216
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR4 = 524288U,
			// Token: 0x040000D9 RID: 217
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR5 = 1048576U,
			// Token: 0x040000DA RID: 218
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR6 = 2097152U,
			// Token: 0x040000DB RID: 219
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR7 = 4194304U,
			// Token: 0x040000DC RID: 220
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR8 = 8388608U,
			// Token: 0x040000DD RID: 221
			UNITYTLS_X509VERIFY_FLAG_UNKNOWN_ERROR = 134217728U
		}

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x06000076 RID: 118
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public unsafe delegate UnityTls.unitytls_x509verify_result unitytls_x509verify_callback(void* userData, UnityTls.unitytls_x509_ref cert, UnityTls.unitytls_x509verify_result result, UnityTls.unitytls_errorstate* errorState);

		// Token: 0x02000031 RID: 49
		public struct unitytls_tlsctx
		{
		}

		// Token: 0x02000032 RID: 50
		public struct unitytls_x509name
		{
		}

		// Token: 0x02000033 RID: 51
		public enum unitytls_ciphersuite : uint
		{
			// Token: 0x040000DF RID: 223
			UNITYTLS_CIPHERSUITE_INVALID = 16777215U
		}

		// Token: 0x02000034 RID: 52
		public enum unitytls_protocol : uint
		{
			// Token: 0x040000E1 RID: 225
			UNITYTLS_PROTOCOL_TLS_1_0,
			// Token: 0x040000E2 RID: 226
			UNITYTLS_PROTOCOL_TLS_1_1,
			// Token: 0x040000E3 RID: 227
			UNITYTLS_PROTOCOL_TLS_1_2,
			// Token: 0x040000E4 RID: 228
			UNITYTLS_PROTOCOL_INVALID
		}

		// Token: 0x02000035 RID: 53
		public struct unitytls_tlsctx_protocolrange
		{
			// Token: 0x040000E5 RID: 229
			public UnityTls.unitytls_protocol min;

			// Token: 0x040000E6 RID: 230
			public UnityTls.unitytls_protocol max;
		}

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x06000078 RID: 120
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public unsafe delegate IntPtr unitytls_tlsctx_write_callback(void* userData, byte* data, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x0600007A RID: 122
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public unsafe delegate IntPtr unitytls_tlsctx_read_callback(void* userData, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState);

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x0600007C RID: 124
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public unsafe delegate void unitytls_tlsctx_trace_callback(void* userData, UnityTls.unitytls_tlsctx* ctx, byte* traceMessage, IntPtr traceMessageLen);

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x0600007E RID: 126
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public unsafe delegate void unitytls_tlsctx_certificate_callback(void* userData, UnityTls.unitytls_tlsctx* ctx, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509name* caList, IntPtr caListLen, UnityTls.unitytls_x509list_ref* chain, UnityTls.unitytls_key_ref* key, UnityTls.unitytls_errorstate* errorState);

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x06000080 RID: 128
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public unsafe delegate UnityTls.unitytls_x509verify_result unitytls_tlsctx_x509verify_callback(void* userData, UnityTls.unitytls_x509list_ref chain, UnityTls.unitytls_errorstate* errorState);

		// Token: 0x0200003B RID: 59
		public struct unitytls_tlsctx_callbacks
		{
			// Token: 0x040000E7 RID: 231
			public UnityTls.unitytls_tlsctx_read_callback read;

			// Token: 0x040000E8 RID: 232
			public UnityTls.unitytls_tlsctx_write_callback write;

			// Token: 0x040000E9 RID: 233
			public unsafe void* data;
		}

		// Token: 0x0200003C RID: 60
		[StructLayout(0)]
		public class unitytls_interface_struct
		{
			// Token: 0x040000EA RID: 234
			public readonly ulong UNITYTLS_INVALID_HANDLE;

			// Token: 0x040000EB RID: 235
			public readonly UnityTls.unitytls_tlsctx_protocolrange UNITYTLS_TLSCTX_PROTOCOLRANGE_DEFAULT;

			// Token: 0x040000EC RID: 236
			public UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t unitytls_errorstate_create;

			// Token: 0x040000ED RID: 237
			public UnityTls.unitytls_interface_struct.unitytls_errorstate_raise_error_t unitytls_errorstate_raise_error;

			// Token: 0x040000EE RID: 238
			public UnityTls.unitytls_interface_struct.unitytls_key_get_ref_t unitytls_key_get_ref;

			// Token: 0x040000EF RID: 239
			public UnityTls.unitytls_interface_struct.unitytls_key_parse_der_t unitytls_key_parse_der;

			// Token: 0x040000F0 RID: 240
			public UnityTls.unitytls_interface_struct.unitytls_key_parse_pem_t unitytls_key_parse_pem;

			// Token: 0x040000F1 RID: 241
			public UnityTls.unitytls_interface_struct.unitytls_key_free_t unitytls_key_free;

			// Token: 0x040000F2 RID: 242
			public UnityTls.unitytls_interface_struct.unitytls_x509_export_der_t unitytls_x509_export_der;

			// Token: 0x040000F3 RID: 243
			public UnityTls.unitytls_interface_struct.unitytls_x509list_get_ref_t unitytls_x509list_get_ref;

			// Token: 0x040000F4 RID: 244
			public UnityTls.unitytls_interface_struct.unitytls_x509list_get_x509_t unitytls_x509list_get_x509;

			// Token: 0x040000F5 RID: 245
			public UnityTls.unitytls_interface_struct.unitytls_x509list_create_t unitytls_x509list_create;

			// Token: 0x040000F6 RID: 246
			public UnityTls.unitytls_interface_struct.unitytls_x509list_append_t unitytls_x509list_append;

			// Token: 0x040000F7 RID: 247
			public UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t unitytls_x509list_append_der;

			// Token: 0x040000F8 RID: 248
			public UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t unitytls_x509list_append_pem;

			// Token: 0x040000F9 RID: 249
			public UnityTls.unitytls_interface_struct.unitytls_x509list_free_t unitytls_x509list_free;

			// Token: 0x040000FA RID: 250
			public UnityTls.unitytls_interface_struct.unitytls_x509verify_default_ca_t unitytls_x509verify_default_ca;

			// Token: 0x040000FB RID: 251
			public UnityTls.unitytls_interface_struct.unitytls_x509verify_explicit_ca_t unitytls_x509verify_explicit_ca;

			// Token: 0x040000FC RID: 252
			public UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_server_t unitytls_tlsctx_create_server;

			// Token: 0x040000FD RID: 253
			public UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_client_t unitytls_tlsctx_create_client;

			// Token: 0x040000FE RID: 254
			public UnityTls.unitytls_interface_struct.unitytls_tlsctx_server_require_client_authentication_t unitytls_tlsctx_server_require_client_authentication;

			// Token: 0x040000FF RID: 255
			public UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_certificate_callback_t unitytls_tlsctx_set_certificate_callback;

			// Token: 0x04000100 RID: 256
			public UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_trace_callback_t unitytls_tlsctx_set_trace_callback;

			// Token: 0x04000101 RID: 257
			public UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_x509verify_callback_t unitytls_tlsctx_set_x509verify_callback;

			// Token: 0x04000102 RID: 258
			public UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_supported_ciphersuites_t unitytls_tlsctx_set_supported_ciphersuites;

			// Token: 0x04000103 RID: 259
			public UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_ciphersuite_t unitytls_tlsctx_get_ciphersuite;

			// Token: 0x04000104 RID: 260
			public UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_protocol_t unitytls_tlsctx_get_protocol;

			// Token: 0x04000105 RID: 261
			public UnityTls.unitytls_interface_struct.unitytls_tlsctx_process_handshake_t unitytls_tlsctx_process_handshake;

			// Token: 0x04000106 RID: 262
			public UnityTls.unitytls_interface_struct.unitytls_tlsctx_read_t unitytls_tlsctx_read;

			// Token: 0x04000107 RID: 263
			public UnityTls.unitytls_interface_struct.unitytls_tlsctx_write_t unitytls_tlsctx_write;

			// Token: 0x04000108 RID: 264
			public UnityTls.unitytls_interface_struct.unitytls_tlsctx_notify_close_t unitytls_tlsctx_notify_close;

			// Token: 0x04000109 RID: 265
			public UnityTls.unitytls_interface_struct.unitytls_tlsctx_free_t unitytls_tlsctx_free;

			// Token: 0x0400010A RID: 266
			public UnityTls.unitytls_interface_struct.unitytls_random_generate_bytes_t unitytls_random_generate_bytes;

			// Token: 0x0200003D RID: 61
			// (Invoke) Token: 0x06000083 RID: 131
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public delegate UnityTls.unitytls_errorstate unitytls_errorstate_create_t();

			// Token: 0x0200003E RID: 62
			// (Invoke) Token: 0x06000085 RID: 133
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate void unitytls_errorstate_raise_error_t(UnityTls.unitytls_errorstate* errorState, UnityTls.unitytls_error_code errorCode);

			// Token: 0x0200003F RID: 63
			// (Invoke) Token: 0x06000087 RID: 135
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate UnityTls.unitytls_key_ref unitytls_key_get_ref_t(UnityTls.unitytls_key* key, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000040 RID: 64
			// (Invoke) Token: 0x06000089 RID: 137
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate UnityTls.unitytls_key* unitytls_key_parse_der_t(byte* buffer, IntPtr bufferLen, byte* password, IntPtr passwordLen, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000041 RID: 65
			// (Invoke) Token: 0x0600008B RID: 139
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate UnityTls.unitytls_key* unitytls_key_parse_pem_t(byte* buffer, IntPtr bufferLen, byte* password, IntPtr passwordLen, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000042 RID: 66
			// (Invoke) Token: 0x0600008D RID: 141
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate void unitytls_key_free_t(UnityTls.unitytls_key* key);

			// Token: 0x02000043 RID: 67
			// (Invoke) Token: 0x0600008F RID: 143
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate IntPtr unitytls_x509_export_der_t(UnityTls.unitytls_x509_ref cert, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000044 RID: 68
			// (Invoke) Token: 0x06000091 RID: 145
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate UnityTls.unitytls_x509list_ref unitytls_x509list_get_ref_t(UnityTls.unitytls_x509list* list, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000045 RID: 69
			// (Invoke) Token: 0x06000093 RID: 147
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate UnityTls.unitytls_x509_ref unitytls_x509list_get_x509_t(UnityTls.unitytls_x509list_ref list, IntPtr index, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000046 RID: 70
			// (Invoke) Token: 0x06000095 RID: 149
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate UnityTls.unitytls_x509list* unitytls_x509list_create_t(UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000047 RID: 71
			// (Invoke) Token: 0x06000097 RID: 151
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate void unitytls_x509list_append_t(UnityTls.unitytls_x509list* list, UnityTls.unitytls_x509_ref cert, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000048 RID: 72
			// (Invoke) Token: 0x06000099 RID: 153
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate void unitytls_x509list_append_der_t(UnityTls.unitytls_x509list* list, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000049 RID: 73
			// (Invoke) Token: 0x0600009B RID: 155
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate void unitytls_x509list_free_t(UnityTls.unitytls_x509list* list);

			// Token: 0x0200004A RID: 74
			// (Invoke) Token: 0x0600009D RID: 157
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate UnityTls.unitytls_x509verify_result unitytls_x509verify_default_ca_t(UnityTls.unitytls_x509list_ref chain, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509verify_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x0200004B RID: 75
			// (Invoke) Token: 0x0600009F RID: 159
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate UnityTls.unitytls_x509verify_result unitytls_x509verify_explicit_ca_t(UnityTls.unitytls_x509list_ref chain, UnityTls.unitytls_x509list_ref trustCA, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509verify_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x0200004C RID: 76
			// (Invoke) Token: 0x060000A1 RID: 161
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate UnityTls.unitytls_tlsctx* unitytls_tlsctx_create_server_t(UnityTls.unitytls_tlsctx_protocolrange supportedProtocols, UnityTls.unitytls_tlsctx_callbacks callbacks, ulong certChain, ulong leafCertificateKey, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x0200004D RID: 77
			// (Invoke) Token: 0x060000A3 RID: 163
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate UnityTls.unitytls_tlsctx* unitytls_tlsctx_create_client_t(UnityTls.unitytls_tlsctx_protocolrange supportedProtocols, UnityTls.unitytls_tlsctx_callbacks callbacks, byte* cn, IntPtr cnLen, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x0200004E RID: 78
			// (Invoke) Token: 0x060000A5 RID: 165
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate void unitytls_tlsctx_server_require_client_authentication_t(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_x509list_ref clientAuthCAList, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x0200004F RID: 79
			// (Invoke) Token: 0x060000A7 RID: 167
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate void unitytls_tlsctx_set_certificate_callback_t(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_tlsctx_certificate_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000050 RID: 80
			// (Invoke) Token: 0x060000A9 RID: 169
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate void unitytls_tlsctx_set_trace_callback_t(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_tlsctx_trace_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000051 RID: 81
			// (Invoke) Token: 0x060000AB RID: 171
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate void unitytls_tlsctx_set_x509verify_callback_t(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_tlsctx_x509verify_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000052 RID: 82
			// (Invoke) Token: 0x060000AD RID: 173
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate void unitytls_tlsctx_set_supported_ciphersuites_t(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_ciphersuite* supportedCiphersuites, IntPtr supportedCiphersuitesLen, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000053 RID: 83
			// (Invoke) Token: 0x060000AF RID: 175
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate UnityTls.unitytls_ciphersuite unitytls_tlsctx_get_ciphersuite_t(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000054 RID: 84
			// (Invoke) Token: 0x060000B1 RID: 177
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate UnityTls.unitytls_protocol unitytls_tlsctx_get_protocol_t(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000055 RID: 85
			// (Invoke) Token: 0x060000B3 RID: 179
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate UnityTls.unitytls_x509verify_result unitytls_tlsctx_process_handshake_t(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000056 RID: 86
			// (Invoke) Token: 0x060000B5 RID: 181
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate IntPtr unitytls_tlsctx_read_t(UnityTls.unitytls_tlsctx* ctx, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000057 RID: 87
			// (Invoke) Token: 0x060000B7 RID: 183
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate IntPtr unitytls_tlsctx_write_t(UnityTls.unitytls_tlsctx* ctx, byte* data, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000058 RID: 88
			// (Invoke) Token: 0x060000B9 RID: 185
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate void unitytls_tlsctx_notify_close_t(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState);

			// Token: 0x02000059 RID: 89
			// (Invoke) Token: 0x060000BB RID: 187
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate void unitytls_tlsctx_free_t(UnityTls.unitytls_tlsctx* ctx);

			// Token: 0x0200005A RID: 90
			// (Invoke) Token: 0x060000BD RID: 189
			[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
			public unsafe delegate void unitytls_random_generate_bytes_t(byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState);
		}
	}
}
