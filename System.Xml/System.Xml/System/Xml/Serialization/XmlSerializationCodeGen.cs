using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x0200016E RID: 366
	internal class XmlSerializationCodeGen
	{
		// Token: 0x060012C4 RID: 4804 RVA: 0x0005AA68 File Offset: 0x00058C68
		internal XmlSerializationCodeGen(IndentedWriter writer, TypeScope[] scopes, string access, string className)
		{
			this.writer = writer;
			this.scopes = scopes;
			if (scopes.Length != 0)
			{
				this.stringTypeDesc = scopes[0].GetTypeDesc(typeof(string));
				this.qnameTypeDesc = scopes[0].GetTypeDesc(typeof(XmlQualifiedName));
			}
			this.raCodeGen = new ReflectionAwareCodeGen(writer);
			this.className = className;
			this.access = access;
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x0005AAEE File Offset: 0x00058CEE
		internal IndentedWriter Writer
		{
			get
			{
				return this.writer;
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x060012C6 RID: 4806 RVA: 0x0005AAF6 File Offset: 0x00058CF6
		// (set) Token: 0x060012C7 RID: 4807 RVA: 0x0005AAFE File Offset: 0x00058CFE
		internal int NextMethodNumber
		{
			get
			{
				return this.nextMethodNumber;
			}
			set
			{
				this.nextMethodNumber = value;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x060012C8 RID: 4808 RVA: 0x0005AB07 File Offset: 0x00058D07
		internal ReflectionAwareCodeGen RaCodeGen
		{
			get
			{
				return this.raCodeGen;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x060012C9 RID: 4809 RVA: 0x0005AB0F File Offset: 0x00058D0F
		internal TypeDesc StringTypeDesc
		{
			get
			{
				return this.stringTypeDesc;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x060012CA RID: 4810 RVA: 0x0005AB17 File Offset: 0x00058D17
		internal TypeDesc QnameTypeDesc
		{
			get
			{
				return this.qnameTypeDesc;
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x060012CB RID: 4811 RVA: 0x0005AB1F File Offset: 0x00058D1F
		internal string ClassName
		{
			get
			{
				return this.className;
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x060012CC RID: 4812 RVA: 0x0005AB27 File Offset: 0x00058D27
		internal string Access
		{
			get
			{
				return this.access;
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x060012CD RID: 4813 RVA: 0x0005AB2F File Offset: 0x00058D2F
		internal TypeScope[] Scopes
		{
			get
			{
				return this.scopes;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x0005AB37 File Offset: 0x00058D37
		internal Hashtable MethodNames
		{
			get
			{
				return this.methodNames;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x060012CF RID: 4815 RVA: 0x0005AB3F File Offset: 0x00058D3F
		internal Hashtable GeneratedMethods
		{
			get
			{
				return this.generatedMethods;
			}
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x00003060 File Offset: 0x00001260
		internal virtual void GenerateMethod(TypeMapping mapping)
		{
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x0005AB48 File Offset: 0x00058D48
		internal void GenerateReferencedMethods()
		{
			while (this.references > 0)
			{
				TypeMapping[] array = this.referencedMethods;
				int num = this.references - 1;
				this.references = num;
				TypeMapping typeMapping = array[num];
				this.GenerateMethod(typeMapping);
			}
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x0005AB80 File Offset: 0x00058D80
		internal string ReferenceMapping(TypeMapping mapping)
		{
			if (!mapping.IsSoap && this.generatedMethods[mapping] == null)
			{
				this.referencedMethods = this.EnsureArrayIndex(this.referencedMethods, this.references);
				TypeMapping[] array = this.referencedMethods;
				int num = this.references;
				this.references = num + 1;
				array[num] = mapping;
			}
			return (string)this.methodNames[mapping];
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x0005ABE8 File Offset: 0x00058DE8
		private TypeMapping[] EnsureArrayIndex(TypeMapping[] a, int index)
		{
			if (a == null)
			{
				return new TypeMapping[32];
			}
			if (index < a.Length)
			{
				return a;
			}
			TypeMapping[] array = new TypeMapping[a.Length + 32];
			Array.Copy(a, array, index);
			return array;
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x0005AC1D File Offset: 0x00058E1D
		internal void WriteQuotedCSharpString(string value)
		{
			this.raCodeGen.WriteQuotedCSharpString(value);
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x0005AC2C File Offset: 0x00058E2C
		internal void GenerateHashtableGetBegin(string privateName, string publicName)
		{
			this.writer.Write(typeof(Hashtable).FullName);
			this.writer.Write(" ");
			this.writer.Write(privateName);
			this.writer.WriteLine(" = null;");
			this.writer.Write("public override ");
			this.writer.Write(typeof(Hashtable).FullName);
			this.writer.Write(" ");
			this.writer.Write(publicName);
			this.writer.WriteLine(" {");
			IndentedWriter indentedWriter = this.writer;
			int num = indentedWriter.Indent;
			indentedWriter.Indent = num + 1;
			this.writer.WriteLine("get {");
			IndentedWriter indentedWriter2 = this.writer;
			num = indentedWriter2.Indent;
			indentedWriter2.Indent = num + 1;
			this.writer.Write("if (");
			this.writer.Write(privateName);
			this.writer.WriteLine(" == null) {");
			IndentedWriter indentedWriter3 = this.writer;
			num = indentedWriter3.Indent;
			indentedWriter3.Indent = num + 1;
			this.writer.Write(typeof(Hashtable).FullName);
			this.writer.Write(" _tmp = new ");
			this.writer.Write(typeof(Hashtable).FullName);
			this.writer.WriteLine("();");
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x0005ADA4 File Offset: 0x00058FA4
		internal void GenerateHashtableGetEnd(string privateName)
		{
			this.writer.Write("if (");
			this.writer.Write(privateName);
			this.writer.Write(" == null) ");
			this.writer.Write(privateName);
			this.writer.WriteLine(" = _tmp;");
			IndentedWriter indentedWriter = this.writer;
			int num = indentedWriter.Indent;
			indentedWriter.Indent = num - 1;
			this.writer.WriteLine("}");
			this.writer.Write("return ");
			this.writer.Write(privateName);
			this.writer.WriteLine(";");
			IndentedWriter indentedWriter2 = this.writer;
			num = indentedWriter2.Indent;
			indentedWriter2.Indent = num - 1;
			this.writer.WriteLine("}");
			IndentedWriter indentedWriter3 = this.writer;
			num = indentedWriter3.Indent;
			indentedWriter3.Indent = num - 1;
			this.writer.WriteLine("}");
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x0005AE94 File Offset: 0x00059094
		internal void GeneratePublicMethods(string privateName, string publicName, string[] methods, XmlMapping[] xmlMappings)
		{
			this.GenerateHashtableGetBegin(privateName, publicName);
			if (methods != null && methods.Length != 0 && xmlMappings != null && xmlMappings.Length == methods.Length)
			{
				for (int i = 0; i < methods.Length; i++)
				{
					if (methods[i] != null)
					{
						this.writer.Write("_tmp[");
						this.WriteQuotedCSharpString(xmlMappings[i].Key);
						this.writer.Write("] = ");
						this.WriteQuotedCSharpString(methods[i]);
						this.writer.WriteLine(";");
					}
				}
			}
			this.GenerateHashtableGetEnd(privateName);
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x0005AF20 File Offset: 0x00059120
		internal void GenerateSupportedTypes(Type[] types)
		{
			this.writer.Write("public override ");
			this.writer.Write(typeof(bool).FullName);
			this.writer.Write(" CanSerialize(");
			this.writer.Write(typeof(Type).FullName);
			this.writer.WriteLine(" type) {");
			IndentedWriter indentedWriter = this.writer;
			int num = indentedWriter.Indent;
			indentedWriter.Indent = num + 1;
			Hashtable hashtable = new Hashtable();
			foreach (Type type in types)
			{
				if (!(type == null) && (type.IsPublic || type.IsNestedPublic) && hashtable[type] == null && !DynamicAssemblies.IsTypeDynamic(type) && !type.IsGenericType && (!type.ContainsGenericParameters || !DynamicAssemblies.IsTypeDynamic(type.GetGenericArguments())))
				{
					hashtable[type] = type;
					this.writer.Write("if (type == typeof(");
					this.writer.Write(CodeIdentifier.GetCSharpName(type));
					this.writer.WriteLine(")) return true;");
				}
			}
			this.writer.WriteLine("return false;");
			IndentedWriter indentedWriter2 = this.writer;
			num = indentedWriter2.Indent;
			indentedWriter2.Indent = num - 1;
			this.writer.WriteLine("}");
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x0005B07C File Offset: 0x0005927C
		internal string GenerateBaseSerializer(string baseSerializer, string readerClass, string writerClass, CodeIdentifiers classes)
		{
			baseSerializer = CodeIdentifier.MakeValid(baseSerializer);
			baseSerializer = classes.AddUnique(baseSerializer, baseSerializer);
			this.writer.WriteLine();
			this.writer.Write("public abstract class ");
			this.writer.Write(CodeIdentifier.GetCSharpName(baseSerializer));
			this.writer.Write(" : ");
			this.writer.Write(typeof(XmlSerializer).FullName);
			this.writer.WriteLine(" {");
			IndentedWriter indentedWriter = this.writer;
			int num = indentedWriter.Indent;
			indentedWriter.Indent = num + 1;
			this.writer.Write("protected override ");
			this.writer.Write(typeof(XmlSerializationReader).FullName);
			this.writer.WriteLine(" CreateReader() {");
			IndentedWriter indentedWriter2 = this.writer;
			num = indentedWriter2.Indent;
			indentedWriter2.Indent = num + 1;
			this.writer.Write("return new ");
			this.writer.Write(readerClass);
			this.writer.WriteLine("();");
			IndentedWriter indentedWriter3 = this.writer;
			num = indentedWriter3.Indent;
			indentedWriter3.Indent = num - 1;
			this.writer.WriteLine("}");
			this.writer.Write("protected override ");
			this.writer.Write(typeof(XmlSerializationWriter).FullName);
			this.writer.WriteLine(" CreateWriter() {");
			IndentedWriter indentedWriter4 = this.writer;
			num = indentedWriter4.Indent;
			indentedWriter4.Indent = num + 1;
			this.writer.Write("return new ");
			this.writer.Write(writerClass);
			this.writer.WriteLine("();");
			IndentedWriter indentedWriter5 = this.writer;
			num = indentedWriter5.Indent;
			indentedWriter5.Indent = num - 1;
			this.writer.WriteLine("}");
			IndentedWriter indentedWriter6 = this.writer;
			num = indentedWriter6.Indent;
			indentedWriter6.Indent = num - 1;
			this.writer.WriteLine("}");
			return baseSerializer;
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x0005B280 File Offset: 0x00059480
		internal string GenerateTypedSerializer(string readMethod, string writeMethod, XmlMapping mapping, CodeIdentifiers classes, string baseSerializer, string readerClass, string writerClass)
		{
			string text = CodeIdentifier.MakeValid(Accessor.UnescapeName(mapping.Accessor.Mapping.TypeDesc.Name));
			text = classes.AddUnique(text + "Serializer", mapping);
			this.writer.WriteLine();
			this.writer.Write("public sealed class ");
			this.writer.Write(CodeIdentifier.GetCSharpName(text));
			this.writer.Write(" : ");
			this.writer.Write(baseSerializer);
			this.writer.WriteLine(" {");
			IndentedWriter indentedWriter = this.writer;
			int num = indentedWriter.Indent;
			indentedWriter.Indent = num + 1;
			this.writer.WriteLine();
			this.writer.Write("public override ");
			this.writer.Write(typeof(bool).FullName);
			this.writer.Write(" CanDeserialize(");
			this.writer.Write(typeof(XmlReader).FullName);
			this.writer.WriteLine(" xmlReader) {");
			IndentedWriter indentedWriter2 = this.writer;
			num = indentedWriter2.Indent;
			indentedWriter2.Indent = num + 1;
			if (mapping.Accessor.Any)
			{
				this.writer.WriteLine("return true;");
			}
			else
			{
				this.writer.Write("return xmlReader.IsStartElement(");
				this.WriteQuotedCSharpString(mapping.Accessor.Name);
				this.writer.Write(", ");
				this.WriteQuotedCSharpString(mapping.Accessor.Namespace);
				this.writer.WriteLine(");");
			}
			IndentedWriter indentedWriter3 = this.writer;
			num = indentedWriter3.Indent;
			indentedWriter3.Indent = num - 1;
			this.writer.WriteLine("}");
			if (writeMethod != null)
			{
				this.writer.WriteLine();
				this.writer.Write("protected override void Serialize(object objectToSerialize, ");
				this.writer.Write(typeof(XmlSerializationWriter).FullName);
				this.writer.WriteLine(" writer) {");
				IndentedWriter indentedWriter4 = this.writer;
				num = indentedWriter4.Indent;
				indentedWriter4.Indent = num + 1;
				this.writer.Write("((");
				this.writer.Write(writerClass);
				this.writer.Write(")writer).");
				this.writer.Write(writeMethod);
				this.writer.Write("(");
				if (mapping is XmlMembersMapping)
				{
					this.writer.Write("(object[])");
				}
				this.writer.WriteLine("objectToSerialize);");
				IndentedWriter indentedWriter5 = this.writer;
				num = indentedWriter5.Indent;
				indentedWriter5.Indent = num - 1;
				this.writer.WriteLine("}");
			}
			if (readMethod != null)
			{
				this.writer.WriteLine();
				this.writer.Write("protected override object Deserialize(");
				this.writer.Write(typeof(XmlSerializationReader).FullName);
				this.writer.WriteLine(" reader) {");
				IndentedWriter indentedWriter6 = this.writer;
				num = indentedWriter6.Indent;
				indentedWriter6.Indent = num + 1;
				this.writer.Write("return ((");
				this.writer.Write(readerClass);
				this.writer.Write(")reader).");
				this.writer.Write(readMethod);
				this.writer.WriteLine("();");
				IndentedWriter indentedWriter7 = this.writer;
				num = indentedWriter7.Indent;
				indentedWriter7.Indent = num - 1;
				this.writer.WriteLine("}");
			}
			IndentedWriter indentedWriter8 = this.writer;
			num = indentedWriter8.Indent;
			indentedWriter8.Indent = num - 1;
			this.writer.WriteLine("}");
			return text;
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x0005B634 File Offset: 0x00059834
		private void GenerateTypedSerializers(Hashtable serializers)
		{
			string text = "typedSerializers";
			this.GenerateHashtableGetBegin(text, "TypedSerializers");
			foreach (object obj in serializers.Keys)
			{
				string text2 = (string)obj;
				this.writer.Write("_tmp.Add(");
				this.WriteQuotedCSharpString(text2);
				this.writer.Write(", new ");
				this.writer.Write((string)serializers[text2]);
				this.writer.WriteLine("());");
			}
			this.GenerateHashtableGetEnd("typedSerializers");
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x0005B6F4 File Offset: 0x000598F4
		private void GenerateGetSerializer(Hashtable serializers, XmlMapping[] xmlMappings)
		{
			this.writer.Write("public override ");
			this.writer.Write(typeof(XmlSerializer).FullName);
			this.writer.Write(" GetSerializer(");
			this.writer.Write(typeof(Type).FullName);
			this.writer.WriteLine(" type) {");
			IndentedWriter indentedWriter = this.writer;
			int num = indentedWriter.Indent;
			indentedWriter.Indent = num + 1;
			for (int i = 0; i < xmlMappings.Length; i++)
			{
				if (xmlMappings[i] is XmlTypeMapping)
				{
					Type type = xmlMappings[i].Accessor.Mapping.TypeDesc.Type;
					if (!(type == null) && (type.IsPublic || type.IsNestedPublic) && !DynamicAssemblies.IsTypeDynamic(type) && !type.IsGenericType && (!type.ContainsGenericParameters || !DynamicAssemblies.IsTypeDynamic(type.GetGenericArguments())))
					{
						this.writer.Write("if (type == typeof(");
						this.writer.Write(CodeIdentifier.GetCSharpName(type));
						this.writer.Write(")) return new ");
						this.writer.Write((string)serializers[xmlMappings[i].Key]);
						this.writer.WriteLine("();");
					}
				}
			}
			this.writer.WriteLine("return null;");
			IndentedWriter indentedWriter2 = this.writer;
			num = indentedWriter2.Indent;
			indentedWriter2.Indent = num - 1;
			this.writer.WriteLine("}");
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x0005B88C File Offset: 0x00059A8C
		internal void GenerateSerializerContract(string className, XmlMapping[] xmlMappings, Type[] types, string readerType, string[] readMethods, string writerType, string[] writerMethods, Hashtable serializers)
		{
			this.writer.WriteLine();
			this.writer.Write("public class XmlSerializerContract : global::");
			this.writer.Write(typeof(XmlSerializerImplementation).FullName);
			this.writer.WriteLine(" {");
			IndentedWriter indentedWriter = this.writer;
			int num = indentedWriter.Indent;
			indentedWriter.Indent = num + 1;
			this.writer.Write("public override global::");
			this.writer.Write(typeof(XmlSerializationReader).FullName);
			this.writer.Write(" Reader { get { return new ");
			this.writer.Write(readerType);
			this.writer.WriteLine("(); } }");
			this.writer.Write("public override global::");
			this.writer.Write(typeof(XmlSerializationWriter).FullName);
			this.writer.Write(" Writer { get { return new ");
			this.writer.Write(writerType);
			this.writer.WriteLine("(); } }");
			this.GeneratePublicMethods("readMethods", "ReadMethods", readMethods, xmlMappings);
			this.GeneratePublicMethods("writeMethods", "WriteMethods", writerMethods, xmlMappings);
			this.GenerateTypedSerializers(serializers);
			this.GenerateSupportedTypes(types);
			this.GenerateGetSerializer(serializers, xmlMappings);
			IndentedWriter indentedWriter2 = this.writer;
			num = indentedWriter2.Indent;
			indentedWriter2.Indent = num - 1;
			this.writer.WriteLine("}");
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x0005BA04 File Offset: 0x00059C04
		internal static bool IsWildcard(SpecialMapping mapping)
		{
			if (mapping is SerializableMapping)
			{
				return ((SerializableMapping)mapping).IsAny;
			}
			return mapping.TypeDesc.CanBeElementValue;
		}

		// Token: 0x04000764 RID: 1892
		private IndentedWriter writer;

		// Token: 0x04000765 RID: 1893
		private int nextMethodNumber;

		// Token: 0x04000766 RID: 1894
		private Hashtable methodNames = new Hashtable();

		// Token: 0x04000767 RID: 1895
		private ReflectionAwareCodeGen raCodeGen;

		// Token: 0x04000768 RID: 1896
		private TypeScope[] scopes;

		// Token: 0x04000769 RID: 1897
		private TypeDesc stringTypeDesc;

		// Token: 0x0400076A RID: 1898
		private TypeDesc qnameTypeDesc;

		// Token: 0x0400076B RID: 1899
		private string access;

		// Token: 0x0400076C RID: 1900
		private string className;

		// Token: 0x0400076D RID: 1901
		private TypeMapping[] referencedMethods;

		// Token: 0x0400076E RID: 1902
		private int references;

		// Token: 0x0400076F RID: 1903
		private Hashtable generatedMethods = new Hashtable();
	}
}
