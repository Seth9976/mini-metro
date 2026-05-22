using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;

namespace System
{
	// Token: 0x020001E4 RID: 484
	internal class TypeSpec
	{
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600125F RID: 4703 RVA: 0x0004B561 File Offset: 0x00049761
		internal bool HasModifiers
		{
			get
			{
				return this.modifier_spec != null;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06001260 RID: 4704 RVA: 0x0004B56C File Offset: 0x0004976C
		internal bool IsNested
		{
			get
			{
				return this.nested != null && this.nested.Count > 0;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06001261 RID: 4705 RVA: 0x0004B586 File Offset: 0x00049786
		internal bool IsByRef
		{
			get
			{
				return this.is_byref;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x0004B58E File Offset: 0x0004978E
		internal TypeName Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06001263 RID: 4707 RVA: 0x0004B596 File Offset: 0x00049796
		internal IEnumerable<TypeName> Nested
		{
			get
			{
				if (this.nested != null)
				{
					return this.nested;
				}
				return Array.Empty<TypeName>();
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x0004B5AC File Offset: 0x000497AC
		internal IEnumerable<ModifierSpec> Modifiers
		{
			get
			{
				if (this.modifier_spec != null)
				{
					return this.modifier_spec;
				}
				return Array.Empty<ModifierSpec>();
			}
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x0004B5C4 File Offset: 0x000497C4
		private string GetDisplayFullName(TypeSpec.DisplayNameFormat flags)
		{
			bool flag = (flags & TypeSpec.DisplayNameFormat.WANT_ASSEMBLY) > TypeSpec.DisplayNameFormat.Default;
			bool flag2 = (flags & TypeSpec.DisplayNameFormat.NO_MODIFIERS) == TypeSpec.DisplayNameFormat.Default;
			StringBuilder stringBuilder = new StringBuilder(this.name.DisplayName);
			if (this.nested != null)
			{
				foreach (TypeIdentifier typeIdentifier in this.nested)
				{
					stringBuilder.Append('+').Append(typeIdentifier.DisplayName);
				}
			}
			if (this.generic_params != null)
			{
				stringBuilder.Append('[');
				for (int i = 0; i < this.generic_params.Count; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(", ");
					}
					if (this.generic_params[i].assembly_name != null)
					{
						stringBuilder.Append('[').Append(this.generic_params[i].DisplayFullName).Append(']');
					}
					else
					{
						stringBuilder.Append(this.generic_params[i].DisplayFullName);
					}
				}
				stringBuilder.Append(']');
			}
			if (flag2)
			{
				this.GetModifierString(stringBuilder);
			}
			if (this.assembly_name != null && flag)
			{
				stringBuilder.Append(", ").Append(this.assembly_name);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x0004B720 File Offset: 0x00049920
		private StringBuilder GetModifierString(StringBuilder sb)
		{
			if (this.modifier_spec != null)
			{
				foreach (ModifierSpec modifierSpec in this.modifier_spec)
				{
					modifierSpec.Append(sb);
				}
			}
			if (this.is_byref)
			{
				sb.Append('&');
			}
			return sb;
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06001267 RID: 4711 RVA: 0x0004B78C File Offset: 0x0004998C
		internal string DisplayFullName
		{
			get
			{
				if (this.display_fullname == null)
				{
					this.display_fullname = this.GetDisplayFullName(TypeSpec.DisplayNameFormat.Default);
				}
				return this.display_fullname;
			}
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x0004B7AC File Offset: 0x000499AC
		internal static TypeSpec Parse(string typeName)
		{
			int num = 0;
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			TypeSpec typeSpec = TypeSpec.Parse(typeName, ref num, false, true);
			if (num < typeName.Length)
			{
				throw new ArgumentException("Count not parse the whole type name", "typeName");
			}
			return typeSpec;
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x0004B7EC File Offset: 0x000499EC
		internal static string EscapeDisplayName(string internalName)
		{
			StringBuilder stringBuilder = new StringBuilder(internalName.Length);
			int i = 0;
			while (i < internalName.Length)
			{
				char c = internalName[i];
				switch (c)
				{
				case '&':
				case '*':
				case '+':
				case ',':
					goto IL_0056;
				case '\'':
				case '(':
				case ')':
					goto IL_0067;
				default:
					switch (c)
					{
					case '[':
					case '\\':
					case ']':
						goto IL_0056;
					default:
						goto IL_0067;
					}
					break;
				}
				IL_006F:
				i++;
				continue;
				IL_0056:
				stringBuilder.Append('\\').Append(c);
				goto IL_006F;
				IL_0067:
				stringBuilder.Append(c);
				goto IL_006F;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x0004B87C File Offset: 0x00049A7C
		internal static string UnescapeInternalName(string displayName)
		{
			StringBuilder stringBuilder = new StringBuilder(displayName.Length);
			for (int i = 0; i < displayName.Length; i++)
			{
				char c = displayName[i];
				if (c == '\\' && ++i < displayName.Length)
				{
					c = displayName[i];
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x0004B8D8 File Offset: 0x00049AD8
		internal Type Resolve(Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError, bool ignoreCase, ref StackCrawlMark stackMark)
		{
			Assembly assembly = null;
			if (assemblyResolver == null && typeResolver == null)
			{
				return RuntimeType.GetType(this.DisplayFullName, throwOnError, ignoreCase, false, ref stackMark);
			}
			if (this.assembly_name != null)
			{
				if (assemblyResolver != null)
				{
					assembly = assemblyResolver(new AssemblyName(this.assembly_name));
				}
				else
				{
					assembly = Assembly.Load(this.assembly_name);
				}
				if (assembly == null)
				{
					if (throwOnError)
					{
						throw new FileNotFoundException("Could not resolve assembly '" + this.assembly_name + "'");
					}
					return null;
				}
			}
			Type type = null;
			if (typeResolver != null)
			{
				type = typeResolver(assembly, this.name.DisplayName, ignoreCase);
			}
			else
			{
				type = assembly.GetType(this.name.DisplayName, false, ignoreCase);
			}
			if (!(type == null))
			{
				if (this.nested != null)
				{
					foreach (TypeIdentifier typeIdentifier in this.nested)
					{
						Type nestedType = type.GetNestedType(typeIdentifier.DisplayName, BindingFlags.Public | BindingFlags.NonPublic);
						if (nestedType == null)
						{
							if (throwOnError)
							{
								string text = "Could not resolve type '";
								TypeIdentifier typeIdentifier2 = typeIdentifier;
								throw new TypeLoadException(text + ((typeIdentifier2 != null) ? typeIdentifier2.ToString() : null) + "'");
							}
							return null;
						}
						else
						{
							type = nestedType;
						}
					}
				}
				if (this.generic_params != null)
				{
					Type[] array = new Type[this.generic_params.Count];
					int i = 0;
					while (i < array.Length)
					{
						Type type2 = this.generic_params[i].Resolve(assemblyResolver, typeResolver, throwOnError, ignoreCase, ref stackMark);
						if (type2 == null)
						{
							if (throwOnError)
							{
								string text2 = "Could not resolve type '";
								TypeIdentifier typeIdentifier3 = this.generic_params[i].name;
								throw new TypeLoadException(text2 + ((typeIdentifier3 != null) ? typeIdentifier3.ToString() : null) + "'");
							}
							return null;
						}
						else
						{
							array[i] = type2;
							i++;
						}
					}
					type = type.MakeGenericType(array);
				}
				if (this.modifier_spec != null)
				{
					foreach (ModifierSpec modifierSpec in this.modifier_spec)
					{
						type = modifierSpec.Resolve(type);
					}
				}
				if (this.is_byref)
				{
					type = type.MakeByRefType();
				}
				return type;
			}
			if (throwOnError)
			{
				string text3 = "Could not resolve type '";
				TypeIdentifier typeIdentifier4 = this.name;
				throw new TypeLoadException(text3 + ((typeIdentifier4 != null) ? typeIdentifier4.ToString() : null) + "'");
			}
			return null;
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x0004BB44 File Offset: 0x00049D44
		private void AddName(string type_name)
		{
			if (this.name == null)
			{
				this.name = TypeSpec.ParsedTypeIdentifier(type_name);
				return;
			}
			if (this.nested == null)
			{
				this.nested = new List<TypeIdentifier>();
			}
			this.nested.Add(TypeSpec.ParsedTypeIdentifier(type_name));
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x0004BB7F File Offset: 0x00049D7F
		private void AddModifier(ModifierSpec md)
		{
			if (this.modifier_spec == null)
			{
				this.modifier_spec = new List<ModifierSpec>();
			}
			this.modifier_spec.Add(md);
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x0004BBA0 File Offset: 0x00049DA0
		private static void SkipSpace(string name, ref int pos)
		{
			int num = pos;
			while (num < name.Length && char.IsWhiteSpace(name[num]))
			{
				num++;
			}
			pos = num;
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x0004BBD0 File Offset: 0x00049DD0
		private static void BoundCheck(int idx, string s)
		{
			if (idx >= s.Length)
			{
				throw new ArgumentException("Invalid generic arguments spec", "typeName");
			}
		}

		// Token: 0x06001270 RID: 4720 RVA: 0x0004BBEB File Offset: 0x00049DEB
		private static TypeIdentifier ParsedTypeIdentifier(string displayName)
		{
			return TypeIdentifiers.FromDisplay(displayName);
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x0004BBF4 File Offset: 0x00049DF4
		private static TypeSpec Parse(string name, ref int p, bool is_recurse, bool allow_aqn)
		{
			int i = p;
			bool flag = false;
			TypeSpec typeSpec = new TypeSpec();
			TypeSpec.SkipSpace(name, ref i);
			int num = i;
			while (i < name.Length)
			{
				char c = name[i];
				switch (c)
				{
				case '&':
				case '*':
					goto IL_0098;
				case '\'':
				case '(':
				case ')':
					break;
				case '+':
					typeSpec.AddName(name.Substring(num, i - num));
					num = i + 1;
					break;
				case ',':
					goto IL_0077;
				default:
					switch (c)
					{
					case '[':
						goto IL_0098;
					case '\\':
						i++;
						break;
					case ']':
						goto IL_0077;
					}
					break;
				}
				IL_00D6:
				if (!flag)
				{
					i++;
					continue;
				}
				break;
				IL_0077:
				typeSpec.AddName(name.Substring(num, i - num));
				num = i + 1;
				flag = true;
				if (is_recurse && !allow_aqn)
				{
					p = i;
					return typeSpec;
				}
				goto IL_00D6;
				IL_0098:
				if (name[i] != '[' && is_recurse)
				{
					throw new ArgumentException("Generic argument can't be byref or pointer type", "typeName");
				}
				typeSpec.AddName(name.Substring(num, i - num));
				num = i + 1;
				flag = true;
				goto IL_00D6;
			}
			if (num < i)
			{
				typeSpec.AddName(name.Substring(num, i - num));
			}
			else if (num == i)
			{
				typeSpec.AddName(string.Empty);
			}
			if (flag)
			{
				while (i < name.Length)
				{
					char c = name[i];
					if (c <= '*')
					{
						if (c != '&')
						{
							if (c != '*')
							{
								goto IL_04BE;
							}
							if (typeSpec.is_byref)
							{
								throw new ArgumentException("Can't have a pointer to a byref type", "typeName");
							}
							int num2 = 1;
							while (i + 1 < name.Length && name[i + 1] == '*')
							{
								i++;
								num2++;
							}
							typeSpec.AddModifier(new PointerSpec(num2));
						}
						else
						{
							if (typeSpec.is_byref)
							{
								throw new ArgumentException("Can't have a byref of a byref", "typeName");
							}
							typeSpec.is_byref = true;
						}
					}
					else if (c != ',')
					{
						if (c != '[')
						{
							if (c != ']')
							{
								goto IL_04BE;
							}
							if (is_recurse)
							{
								p = i;
								return typeSpec;
							}
							throw new ArgumentException("Unmatched ']'", "typeName");
						}
						else
						{
							if (typeSpec.is_byref)
							{
								throw new ArgumentException("Byref qualifier must be the last one of a type", "typeName");
							}
							i++;
							if (i >= name.Length)
							{
								throw new ArgumentException("Invalid array/generic spec", "typeName");
							}
							TypeSpec.SkipSpace(name, ref i);
							if (name[i] != ',' && name[i] != '*' && name[i] != ']')
							{
								List<TypeSpec> list = new List<TypeSpec>();
								if (typeSpec.HasModifiers)
								{
									throw new ArgumentException("generic args after array spec or pointer type", "typeName");
								}
								while (i < name.Length)
								{
									TypeSpec.SkipSpace(name, ref i);
									bool flag2 = name[i] == '[';
									if (flag2)
									{
										i++;
									}
									list.Add(TypeSpec.Parse(name, ref i, true, flag2));
									TypeSpec.BoundCheck(i, name);
									if (flag2)
									{
										if (name[i] != ']')
										{
											throw new ArgumentException("Unclosed assembly-qualified type name at " + name[i].ToString(), "typeName");
										}
										i++;
										TypeSpec.BoundCheck(i, name);
									}
									if (name[i] == ']')
									{
										break;
									}
									if (name[i] != ',')
									{
										throw new ArgumentException("Invalid generic arguments separator " + name[i].ToString(), "typeName");
									}
									i++;
								}
								if (i >= name.Length || name[i] != ']')
								{
									throw new ArgumentException("Error parsing generic params spec", "typeName");
								}
								typeSpec.generic_params = list;
							}
							else
							{
								int num3 = 1;
								bool flag3 = false;
								while (i < name.Length && name[i] != ']')
								{
									if (name[i] == '*')
									{
										if (flag3)
										{
											throw new ArgumentException("Array spec cannot have 2 bound dimensions", "typeName");
										}
										flag3 = true;
									}
									else
									{
										if (name[i] != ',')
										{
											throw new ArgumentException("Invalid character in array spec " + name[i].ToString(), "typeName");
										}
										num3++;
									}
									i++;
									TypeSpec.SkipSpace(name, ref i);
								}
								if (i >= name.Length || name[i] != ']')
								{
									throw new ArgumentException("Error parsing array spec", "typeName");
								}
								if (num3 > 1 && flag3)
								{
									throw new ArgumentException("Invalid array spec, multi-dimensional array cannot be bound", "typeName");
								}
								typeSpec.AddModifier(new ArraySpec(num3, flag3));
							}
						}
					}
					else if (is_recurse && allow_aqn)
					{
						int num4 = i;
						while (num4 < name.Length && name[num4] != ']')
						{
							num4++;
						}
						if (num4 >= name.Length)
						{
							throw new ArgumentException("Unmatched ']' while parsing generic argument assembly name");
						}
						typeSpec.assembly_name = name.Substring(i + 1, num4 - i - 1).Trim();
						p = num4;
						return typeSpec;
					}
					else
					{
						if (is_recurse)
						{
							p = i;
							return typeSpec;
						}
						if (allow_aqn)
						{
							typeSpec.assembly_name = name.Substring(i + 1).Trim();
							i = name.Length;
						}
					}
					i++;
					continue;
					IL_04BE:
					throw new ArgumentException("Bad type def, can't handle '" + name[i].ToString() + "' at " + i.ToString(), "typeName");
				}
			}
			p = i;
			return typeSpec;
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x0004C104 File Offset: 0x0004A304
		internal TypeName TypeNameWithoutModifiers()
		{
			return new TypeSpec.TypeSpecTypeName(this, false);
		}

		// Token: 0x04000989 RID: 2441
		private TypeIdentifier name;

		// Token: 0x0400098A RID: 2442
		private string assembly_name;

		// Token: 0x0400098B RID: 2443
		private List<TypeIdentifier> nested;

		// Token: 0x0400098C RID: 2444
		private List<TypeSpec> generic_params;

		// Token: 0x0400098D RID: 2445
		private List<ModifierSpec> modifier_spec;

		// Token: 0x0400098E RID: 2446
		private bool is_byref;

		// Token: 0x0400098F RID: 2447
		private string display_fullname;

		// Token: 0x020001E5 RID: 485
		[Flags]
		internal enum DisplayNameFormat
		{
			// Token: 0x04000991 RID: 2449
			Default = 0,
			// Token: 0x04000992 RID: 2450
			WANT_ASSEMBLY = 1,
			// Token: 0x04000993 RID: 2451
			NO_MODIFIERS = 2
		}

		// Token: 0x020001E6 RID: 486
		private class TypeSpecTypeName : TypeNames.ATypeName, TypeName, IEquatable<TypeName>
		{
			// Token: 0x06001274 RID: 4724 RVA: 0x0004C10D File Offset: 0x0004A30D
			internal TypeSpecTypeName(TypeSpec ts, bool wantModifiers)
			{
				this.ts = ts;
				this.want_modifiers = wantModifiers;
			}

			// Token: 0x170001E5 RID: 485
			// (get) Token: 0x06001275 RID: 4725 RVA: 0x0004C123 File Offset: 0x0004A323
			public override string DisplayName
			{
				get
				{
					if (this.want_modifiers)
					{
						return this.ts.DisplayFullName;
					}
					return this.ts.GetDisplayFullName(TypeSpec.DisplayNameFormat.NO_MODIFIERS);
				}
			}

			// Token: 0x06001276 RID: 4726 RVA: 0x0004B3CE File Offset: 0x000495CE
			public override TypeName NestedName(TypeIdentifier innerName)
			{
				return TypeNames.FromDisplay(this.DisplayName + "+" + innerName.DisplayName);
			}

			// Token: 0x04000994 RID: 2452
			private TypeSpec ts;

			// Token: 0x04000995 RID: 2453
			private bool want_modifiers;
		}
	}
}
