// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : ModelGenerator.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using WodiLib.SourceGenerator.Core;
using WodiLib.SourceGenerator.Core.Dtos;
using WodiLib.SourceGenerator.Core.Extensions;
using WodiLib.SourceGenerator.Core.SourceAddables.PostInitialize;
using WodiLib.SourceGenerator.Core.SourceBuilder;
using WodiLib.SourceGenerator.Core.Templates.FromAttribute;
using WodiLib.SourceGenerator.Domain.Model.Generation.PostInitAction.Attributes;

namespace WodiLib.SourceGenerator.Domain.Model.Generation.Main
{
    /// <summary>
    /// </summary>
    internal partial class ModelGenerator : MainSourceAddableTemplate
    {
        public override InitializeAttributeSourceAddable TargetAttribute =>
            ModelAttribute.Instance;

        /// <inheritdoc/>
        public override IReadOnlyList<AttributePropertySpec> AttributePropertySpecs { get; }
            = new[]
            {
                AttributePropertySpec.Recursive<string>(ModelAttribute.Description.Name),
                AttributePropertySpec.RecursiveTypeSymbol(ModelAttribute.BaseModelClass.Name),
                AttributePropertySpec.RecursiveArray(ModelAttribute.SettingsParameterTypes.Name),
            };

        /// <inheritdoc/>
        public override IReadOnlyList<PreComputedFlag> PreComputedFlags { get; }
            = new[]
            {
                // 型パラメータ制約
                new PreComputedFlag(
                    PreComputedKeys.TypeParamConstraints,
                    (typeSymbol, _) =>
                    {
                        var classTypeParameters = typeSymbol.TypeParameters;
                        var constraints = classTypeParameters.Select(t =>
                                {
                                    var constraintList = t.ConstraintTypes
                                        .Select(constraint => constraint.ToDisplayString())
                                        .ToList();

                                    if (t.HasConstructorConstraint) constraintList.Add("new()");
                                    if (t.HasNotNullConstraint) constraintList.Add("notnull");
                                    if (t.HasValueTypeConstraint) constraintList.Add("struct");
                                    if (t.HasReferenceTypeConstraint) constraintList.Add("class");
                                    if (t.HasUnmanagedTypeConstraint) constraintList.Add("unmanaged");

                                    if (constraintList.Count == 0) return null;
                                    return $"where {t.Name} : {constraintList.Join(", ")}";
                                }
                            )
                            .Where(t => t != null)
                            .ToArray();

                        return constraints.Length > 0
                            ? constraints
                            : null;
                    }
                ),
                // BaseSettingsParameterTypes
                new PreComputedFlag(
                    PreComputedKeys.BaseSettingsParameterTypes,
                    (typeSymbol, _) =>
                    {
                        if (typeSymbol.BaseType is null) return null;
                        if (typeSymbol.BaseType.FullName().StartsWith("WodiLib.Sys.BaseModel")) return null;

                        return typeSymbol.BaseType.TypeParameters.Select(t =>
                                {
                                    var keyword = t.Variance switch
                                    {
                                        VarianceKind.None => "",
                                        VarianceKind.In => "in ",
                                        VarianceKind.Out => "out ",
                                        _ => "",
                                    };
                                    return $"{keyword}{t.Name}";
                                }
                            )
                            .ToArray();
                    }
                ),
                // ImmutablePropertyData の配列
                new PreComputedFlag(
                    PreComputedKeys.ImmutablePropertyDataList,
                    (typeSymbol, _) =>
                    {
                        return typeSymbol.GetMembers()
                            .OfType<IPropertySymbol>()
                            .Where(p => !p.IsStatic)
                            .Select(p =>
                                {
                                    var attr = p.GetAttributes()
                                        .FirstOrDefault(a => a.AttributeClass?.FullName()
                                                             == ImmutablePropertyAttribute.Instance.TypeFullName
                                        );
                                    if (attr is null) return null;

                                    var accessibility = attr.GetPropertyData<string>(
                                        nameof(ImmutablePropertyAttribute.Accessibility)
                                    )!;
                                    var returnType = attr.GetPropertyData<INamedTypeSymbol?>(
                                        nameof(ImmutablePropertyAttribute.ReturnType)
                                    );
                                    var isNullableReturn =
                                        (returnType ?? p.Type).NullableAnnotation == NullableAnnotation.Annotated;
                                    var returnTypeFullName = (returnType?.FullName() ?? p.Type.FullName())
                                                             + (isNullableReturn
                                                                 ? "?"
                                                                 : "");

                                    // 保持する属性を事前に解決
                                    var preservedAttributes = p.GetAttributes()
                                        .Select(a => ConvertAttributeToString(a))
                                        .Where(s => !string.IsNullOrEmpty(s))
                                        .ToArray();

                                    return new ImmutablePropertyData(
                                        p.Name,
                                        accessibility,
                                        returnTypeFullName,
                                        preservedAttributes,
                                        mutableClassName: typeSymbol.ClassName()
                                    );
                                }
                            )
                            .Where(x => x != null)
                            .Cast<ImmutablePropertyData>()
                            .ToArray();
                    }
                ),
                // SettingsPropertyData の配列
                new PreComputedFlag(
                    PreComputedKeys.SettingsPropertyDataList,
                    (typeSymbol, _) =>
                    {
                        return typeSymbol.GetMembers()
                            .OfType<IPropertySymbol>()
                            .Where(p => !p.IsStatic)
                            .Select(p =>
                                {
                                    var attr = p.GetAttributes()
                                        .FirstOrDefault(a => a.AttributeClass?.FullName()
                                                             == SettingsPropertyAttribute.Instance.TypeFullName
                                        );
                                    if (attr is null) return null;

                                    var defaultValue = attr.GetPropertyData<string?>(
                                                           nameof(SettingsPropertyAttribute.DefaultValue)
                                                       )
                                                       ?? "default";
                                    var forceAbstract = attr.GetPropertyData<bool?>(
                                                            nameof(SettingsPropertyAttribute.ForceAbstract)
                                                        )
                                                        ?? false;
                                    var forceVirtual = attr.GetPropertyData<bool?>(
                                                           nameof(SettingsPropertyAttribute.ForceVirtual)
                                                       )
                                                       ?? false;
                                    var setterAccessibility = attr.GetPropertyData<string?>(
                                                                  nameof(SettingsPropertyAttribute.SetterAccessibility)
                                                              )
                                                              ?? "public";
                                    var returnType = attr.GetPropertyData<INamedTypeSymbol?>(
                                        nameof(SettingsPropertyAttribute.ReturnType)
                                    );

                                    var actualReturnType = returnType ?? p.Type;
                                    var returnTypeFullName = actualReturnType.FullName();
                                    var isOverrideReturnType = returnType is not null;
                                    var isNullable = actualReturnType.NullableAnnotation
                                                     == NullableAnnotation.Annotated;

                                    // 保持する属性を事前に解決
                                    var preservedAttributes = p.GetAttributes()
                                        .Select(a => ConvertAttributeToString(a))
                                        .Where(s => !string.IsNullOrEmpty(s))
                                        .ToArray();

                                    return new SettingsPropertyData(
                                        p.Name,
                                        returnTypeFullName,
                                        isOverrideReturnType,
                                        isNullable,
                                        p.IsAbstract,
                                        p.IsVirtual,
                                        p.IsOverride,
                                        defaultValue,
                                        forceAbstract,
                                        forceVirtual,
                                        setterAccessibility,
                                        preservedAttributes
                                    );
                                }
                            )
                            .Where(x => x != null)
                            .Cast<SettingsPropertyData>()
                            .ToArray();
                    }
                ),
                // ImmutableMethodData の配列
                new PreComputedFlag(
                    PreComputedKeys.ImmutableMethodDataList,
                    (typeSymbol, _) =>
                    {
                        return typeSymbol.GetMembers()
                            .OfType<IMethodSymbol>()
                            .Where(m => !m.IsStatic)
                            .Select(m =>
                                {
                                    var attr = m.GetAttributes()
                                        .FirstOrDefault(a => a.AttributeClass?.FullName()
                                                             == ImmutableMethodAttribute.Instance.TypeFullName
                                        );
                                    if (attr is null) return null;

                                    var accessibility = attr.GetPropertyData<string>(
                                        nameof(ImmutableMethodAttribute.Accessibility)
                                    )!;

                                    var returnTypeFullName = m.ReturnType.FullName();
                                    var isNullableReturn =
                                        m.ReturnType.NullableAnnotation == NullableAnnotation.Annotated;
                                    var isAbstract = m.IsAbstract;

                                    var typeParams = m.TypeParameters.Select(t => t.Name).ToArray();

                                    var paramInfos = m.Parameters.Select(p =>
                                            {
                                                var refKind = p.RefKind switch
                                                {
                                                    RefKind.Out => "out ",
                                                    RefKind.Ref => "ref ",
                                                    _ => "",
                                                };
                                                return new MethodParamData(p.Name, p.Type.ToString(), refKind);
                                            }
                                        )
                                        .ToArray();

                                    // 保持する属性を事前に解決
                                    var preservedAttributes = m.GetAttributes()
                                        .Select(a => ConvertAttributeToString(a))
                                        .Where(s => !string.IsNullOrEmpty(s))
                                        .ToArray();

                                    return new ImmutableMethodData(
                                        m.Name,
                                        accessibility,
                                        returnTypeFullName,
                                        isNullableReturn,
                                        isAbstract,
                                        typeParams,
                                        paramInfos,
                                        preservedAttributes
                                    );
                                }
                            )
                            .Where(x => x != null)
                            .Cast<ImmutableMethodData>()
                            .ToArray();
                    }
                ),
                // SettingsInterface の ItemEquals メソッド本体
                new PreComputedFlag(
                    PreComputedKeys.SettingsInterfaceItemEqualsBody,
                    (typeSymbol, attrData) =>
                    {
                        var mutableModelClassName = typeSymbol.ClassName();
                        var dtoNameBase = $"{mutableModelClassName.Split('<')[0]}Settings";

                        var settingsParameterTypes =
                            attrData.GetArrayPropertyDataRecursive(ModelAttribute.SettingsParameterTypes.Name);
                        var joinedSettingsParameterTypes = settingsParameterTypes is not null
                            ? string.Join(", ", settingsParameterTypes)
                            : null;
                        var markedSettingsParameterTypes =
                            joinedSettingsParameterTypes is not null
                                ? $"<{joinedSettingsParameterTypes}>"
                                : "";
                        var settingsInterfaceName = $"I{dtoNameBase}{markedSettingsParameterTypes}";

                        return GetSettingsInterfaceItemEqualsMethodBody(typeSymbol, settingsInterfaceName);
                    }
                ),
                // モデルのソースファイルの using
                // （ItemEquals の本文を設定DTOにも写すため、本文が参照する名前空間を生成ファイルでも使えるようにする）
                new PreComputedFlag(
                    PreComputedKeys.SourceUsings,
                    (typeSymbol, _) => GetSourceUsings(typeSymbol)
                ),
            };

        private protected override SourceFormatTargetBlock GenerateTImportUsingSource(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            var fixedUsings = new[]
            {
                "using System.Diagnostics.Contracts;", // PureAttribute 使用のため
                "using System.Linq;", // IEnumerable<T> 拡張メソッド使用のため
                "using WodiLib.Sys;", // EqualityComparerFactory 使用のため
            };

            // 設定DTOに写した ItemEquals の本文が参照できるよう、モデルのソースファイルの using も加える
            // （重複すると CS0105 の警告になるため除く）
            var sourceUsings = (typeInfo.GetAttr<string>(PreComputedKeys.SourceUsings) ?? "")
                .Split('\n')
                .Where(u => u.Length > 0 && !fixedUsings.Contains(u));

            return fixedUsings.Concat(sourceUsings).ToArray();
        }

        private protected override SourceFormatTargetBlock GenerateTypeDefinitionSource(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            try
            {
                var modelInfo = BuildModelInformation(typeInfo);
                CollectModelMembers(typeInfo, modelInfo);

                return SourceTextFormatter.Format(
                    "",
                    // 設定インタフェース
                    BuildSettingsInterfaceSource(modelInfo),
                    SourceFormatTargetBlock.Empty,
                    // 設定DTO
                    BuildSettingsDtoSource(modelInfo),
                    SourceFormatTargetBlock.Empty,
                    // モデルクラス
                    BuildMutableClassSource(modelInfo),
                    SourceFormatTargetBlock.Empty,
                    // 読取専用モデルクラス
                    BuildImmutableClassSource(modelInfo)
                );
            }
            catch (Exception e)
            {
                return e.ToString();
            }
        }

        private static void CollectModelMembers(ExtractedTypeInfo typeInfo, ModelInformation modelInfo)
        {
            // ImmutablePropertyData
            var immutablePropertyDataArray =
                typeInfo.GetAttr<ImmutablePropertyData[]>(PreComputedKeys.ImmutablePropertyDataList);
            if (immutablePropertyDataArray is not null)
            {
                foreach (var data in immutablePropertyDataArray)
                {
                    modelInfo.Members.ImmutableModelProperties.Add(
                        new ImmutableModelPropertyDefinition(data)
                    );
                }
            }

            // SettingsPropertyData
            var settingsPropertyDataArray =
                typeInfo.GetAttr<SettingsPropertyData[]>(PreComputedKeys.SettingsPropertyDataList);
            if (settingsPropertyDataArray is not null)
            {
                foreach (var data in settingsPropertyDataArray)
                {
                    modelInfo.Members.SettingsProperties.Add(
                        new ModelSettingsPropertyDefinition(
                            data,
                            modelInfo.ImmutableInfo.ImmutableModelClassNameWithoutInOutKeyword,
                            modelInfo.SettingsInterfaceInfo.SettingsInterfaceName
                        )
                    );
                }
            }

            // ImmutableMethodData
            var immutableMethodDataArray =
                typeInfo.GetAttr<ImmutableMethodData[]>(PreComputedKeys.ImmutableMethodDataList);
            if (immutableMethodDataArray is not null)
            {
                foreach (var data in immutableMethodDataArray)
                {
                    modelInfo.Members.PureMethods.Add(
                        new MethodDefinition(data)
                    );
                }
            }
        }

        private static ModelInformation BuildModelInformation(
            ExtractedTypeInfo typeInfo
        )
        {
            var mutableModelClassName = typeInfo.ClassName;

            var description = typeInfo.GetAttr<string>(ModelAttribute.Description.Name)
                              ?? "";
            var accessibility = typeInfo.AccessibilityText;
            var isAbstract = typeInfo.IsAbstract;

            var typeParamConstraints =
                typeInfo.GetAttr<string[]>(PreComputedKeys.TypeParamConstraints);
            var settingsParameterTypes =
                typeInfo.GetAttrArray(ModelAttribute.SettingsParameterTypes.Name);

            var baseModelClassFullName = typeInfo.GetAttr<string>(ModelAttribute.BaseModelClass.Name);
            var baseModelClass = GetBaseModelClassName(baseModelClassFullName);
            var baseModelClassNoGeneric = baseModelClass?.Split('<')[0];

            var isExtendClass = baseModelClass is not null;

            var immutableModelClassName = $"ReadOnly{mutableModelClassName}";

            var joinedSettingsParameterTypes = settingsParameterTypes is not null
                ? string.Join(", ", settingsParameterTypes)
                : null;
            var markedSettingsParameterTypes =
                joinedSettingsParameterTypes is not null
                    ? $"<{joinedSettingsParameterTypes}>"
                    : "";

            var dtoNameBase = $"{mutableModelClassName.Split('<')[0]}Settings";

            var settingsInterfaceName = $"I{dtoNameBase}{markedSettingsParameterTypes}";
            var settingsInterfaceNameWithoutIOKeyword = settingsInterfaceName.Replace("out ", "").Replace("in ", "");

            var settingsDtoName =
                $"{dtoNameBase}{markedSettingsParameterTypes.Replace("out ", "").Replace("in ", "")}";

            var baseSettingsParameterTypes =
                typeInfo.GetAttr<string[]>(PreComputedKeys.BaseSettingsParameterTypes);

            var joinedBaseSettingsParameterTypes =
                baseSettingsParameterTypes is not null
                    ? string.Join(", ", baseSettingsParameterTypes)
                    : null;
            var markedBaseSettingsParameterTypes =
                joinedBaseSettingsParameterTypes is not null
                    ? $"<{joinedBaseSettingsParameterTypes}>"
                    : "";

            var extendsSettingsInterface =
                $" : WodiLib.Sys.IEqualityComparable<{settingsInterfaceNameWithoutIOKeyword}>"
                + (
                    baseModelClassNoGeneric is not null
                        ? $", I{baseModelClassNoGeneric}Settings{markedBaseSettingsParameterTypes}"
                        : ""
                );
            var extendsSettingsDto = baseModelClassNoGeneric is not null
                ? $"{baseModelClassNoGeneric}Settings{markedBaseSettingsParameterTypes}, {settingsInterfaceNameWithoutIOKeyword}"
                : settingsInterfaceNameWithoutIOKeyword;

            // 設定インタフェースとの ItemEquals メソッドのコード
            var settingsInterfaceCompareCode =
                typeInfo.GetAttr<string>(PreComputedKeys.SettingsInterfaceItemEqualsBody)
                ?? $@"public bool ItemEquals({settingsInterfaceName}? other)
        {{
            throw new System.NotImplementedException();
        }}";

            return new ModelInformation(
                typeParamConstraints,
                description,
                accessibility,
                isExtendClass,
                isAbstract,
                new SettingsInterfaceInformation(
                    settingsInterfaceName,
                    settingsInterfaceNameWithoutIOKeyword,
                    extendsSettingsInterface
                ),
                new SettingsDtoInformation(
                    settingsDtoName,
                    extendsSettingsDto,
                    settingsInterfaceCompareCode
                ),
                new MutableInformation(
                    mutableModelClassName,
                    mutableModelClassName.Replace("in ", "").Replace("out ", "")
                ),
                new ImmutableInformation(
                    immutableModelClassName,
                    immutableModelClassName.Replace("in ", "").Replace("out ", "")
                )
            );
        }

        private static string? GetBaseModelClassName(string? originalValue)
        {
            if (originalValue is null)
            {
                return null;
            }

            if (originalValue.IndexOf('<') == -1)
            {
                // 総称型を使わない場合
                //      名前空間を除去
                return originalValue.Split('.').Last();
            }

            // 総称型を使う場合
            //      クラス名部分と総称型部分に分割
            //      クラス名部分は名前空間を除去
            //      総称型部分はそのまま
            var regex = new Regex("^([^<]*)(<.+)?");
            var matchGroups = regex.Matches(originalValue)[0].Groups;
            return $"{matchGroups[1].Value.Split('.').Last()}{matchGroups[2].Value}";
        }

        /// <summary>
        ///     設定インタフェースと比較するItemEqualsメソッドの実装ソースコードを文字列として取得する。
        ///     取得できない場合は <see cref="NotImplementedException"/> をスローするソースコードを返す。
        /// </summary>
        /// <param name="source"></param>
        /// <param name="settingsInterfaceName"></param>
        /// <returns></returns>
        private static string GetSettingsInterfaceItemEqualsMethodBody(
            INamedTypeSymbol source,
            string settingsInterfaceName
        )
        {
            var targetMethod = source
                .GetMembers()
                .OfType<IMethodSymbol>()
                .FirstOrDefault(m =>
                    m.Name == "ItemEquals"
                    && m.Parameters.Length == 1
                    && m.Parameters[0].Type.ToDisplayString().EndsWith($"{settingsInterfaceName}?") // nullable
                    && m.ReturnType.SpecialType == SpecialType.System_Boolean
                );

            var syntaxReference = targetMethod?.DeclaringSyntaxReferences.FirstOrDefault();
            var syntaxNode = syntaxReference?.GetSyntax();

            if (syntaxNode is MethodDeclarationSyntax methodNode)
            {
                return methodNode.ToString();
            }

            return @$"public bool ItemEquals({settingsInterfaceName}? other)
        {{
            throw new System.NotImplementedException();
        }}";
        }

        /// <summary>
        ///     モデルを宣言しているソースファイル（partial の全ファイル）の using ディレクティブを取得する。
        /// </summary>
        /// <remarks>
        ///     ファイル先頭の using と、宣言を囲む名前空間内の using を対象とする。重複は除く。
        /// </remarks>
        /// <param name="source">モデルの型</param>
        /// <returns>using ディレクティブを改行で連結した文字列</returns>
        private static string GetSourceUsings(INamedTypeSymbol source)
        {
            var usings = source.DeclaringSyntaxReferences
                .Select(reference => reference.GetSyntax())
                .SelectMany(node =>
                    ((CompilationUnitSyntax)node.SyntaxTree.GetRoot()).Usings
                    .Concat(
                        node.Ancestors()
                            .OfType<BaseNamespaceDeclarationSyntax>()
                            .SelectMany(namespaceNode => namespaceNode.Usings)
                    )
                )
                .Select(directive => directive.ToString())
                .Distinct();

            return string.Join("\n", usings);
        }

        /// <summary>
        ///     属性を文字列表現に変換する（PreComputedFlag 内で使用）
        /// </summary>
        private static string ConvertAttributeToString(AttributeData attr)
        {
            var attrName = attr.AttributeClass?.Name;

            switch (attrName)
            {
                case "EditorBrowsableAttribute":
                    return ConvertEditorBrowsableAttribute(attr);

                case "PureAttribute":
                    return "[System.Diagnostics.Contracts.Pure]";

                default:
                    return "";
            }
        }

        /// <summary>
        ///     EditorBrowsable属性を文字列表現に変換する
        /// </summary>
        private static string ConvertEditorBrowsableAttribute(AttributeData attr)
        {
            if (attr.ConstructorArguments.Length == 0) return "";

            var typedConstant = attr.ConstructorArguments[0];
            var enumValue = typedConstant.Value;
            var enumType = typedConstant.Type as INamedTypeSymbol;

            var enumMemberName = enumType.GetEnumMemberName(enumValue);
            if (string.IsNullOrEmpty(enumMemberName)) return "";

            return
                $"[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.{enumMemberName})]";
        }

        private ModelGenerator()
        {
        }

        public static ModelGenerator Instance { get; } = new();

        #region PreComputedKeys

        private static class PreComputedKeys
        {
            public const string TypeParamConstraints = "Model_TypeParamConstraints";
            public const string BaseSettingsParameterTypes = "Model_BaseSettingsParameterTypes";
            public const string ImmutablePropertyDataList = "Model_ImmutablePropertyDataList";
            public const string SettingsPropertyDataList = "Model_SettingsPropertyDataList";
            public const string ImmutableMethodDataList = "Model_ImmutableMethodDataList";
            public const string SettingsInterfaceItemEqualsBody = "Model_SettingsInterfaceItemEqualsBody";
            public const string SourceUsings = "Model_SourceUsings";
        }

        #endregion

        #region PreComputed Data Classes

        /// <summary>
        ///     ImmutablePropertyAttribute が付与されたプロパティの事前計算データ
        /// </summary>
        public class ImmutablePropertyData
        {
            public string Name { get; }
            public string Accessibility { get; }
            public string ReturnTypeFullName { get; }
            public string[] PreservedAttributes { get; }
            public string MutableClassName { get; }

            public ImmutablePropertyData(
                string name,
                string accessibility,
                string returnTypeFullName,
                string[] preservedAttributes,
                string mutableClassName
            )
            {
                Name = name;
                Accessibility = accessibility;
                ReturnTypeFullName = returnTypeFullName;
                PreservedAttributes = preservedAttributes;
                MutableClassName = mutableClassName;
            }
        }

        /// <summary>
        ///     SettingsPropertyAttribute が付与されたプロパティの事前計算データ
        /// </summary>
        public class SettingsPropertyData
        {
            public string Name { get; }
            public string ReturnTypeFullName { get; }
            public bool IsOverrideReturnType { get; }
            public bool IsNullable { get; }
            public bool IsAbstract { get; }
            public bool IsVirtual { get; }
            public bool IsOverride { get; }
            public string DefaultValue { get; }
            public bool ForceAbstract { get; }
            public bool ForceVirtual { get; }
            public string SetterAccessibility { get; }
            public string[] PreservedAttributes { get; }

            public SettingsPropertyData(
                string name,
                string returnTypeFullName,
                bool isOverrideReturnType,
                bool isNullable,
                bool isAbstract,
                bool isVirtual,
                bool isOverride,
                string defaultValue,
                bool forceAbstract,
                bool forceVirtual,
                string setterAccessibility,
                string[] preservedAttributes
            )
            {
                Name = name;
                ReturnTypeFullName = returnTypeFullName;
                IsOverrideReturnType = isOverrideReturnType;
                IsNullable = isNullable;
                IsAbstract = isAbstract;
                IsVirtual = isVirtual;
                IsOverride = isOverride;
                DefaultValue = defaultValue;
                ForceAbstract = forceAbstract;
                ForceVirtual = forceVirtual;
                SetterAccessibility = setterAccessibility;
                PreservedAttributes = preservedAttributes;
            }
        }

        /// <summary>
        ///     ImmutableMethodAttribute が付与されたメソッドの事前計算データ
        /// </summary>
        public class ImmutableMethodData
        {
            public string Name { get; }
            public string Accessibility { get; }
            public string ReturnTypeFullName { get; }
            public bool IsNullableReturn { get; }
            public bool IsAbstract { get; }
            public string[] TypeParams { get; }
            public MethodParamData[] Params { get; }
            public string[] PreservedAttributes { get; }

            public ImmutableMethodData(
                string name,
                string accessibility,
                string returnTypeFullName,
                bool isNullableReturn,
                bool isAbstract,
                string[] typeParams,
                MethodParamData[] paramInfos,
                string[] preservedAttributes
            )
            {
                Name = name;
                Accessibility = accessibility;
                ReturnTypeFullName = returnTypeFullName;
                IsNullableReturn = isNullableReturn;
                IsAbstract = isAbstract;
                TypeParams = typeParams;
                Params = paramInfos;
                PreservedAttributes = preservedAttributes;
            }
        }

        /// <summary>
        ///     メソッドパラメータの事前計算データ
        /// </summary>
        public class MethodParamData
        {
            public string Name { get; }
            public string TypeName { get; }
            public string RefKindPrefix { get; }

            public MethodParamData(string name, string typeName, string refKindPrefix)
            {
                Name = name;
                TypeName = typeName;
                RefKindPrefix = refKindPrefix;
            }
        }

        #endregion

        private record ModelInformation(
            string[]? TypeParamConstraints,
            string Description,
            string Accessibility,
            bool IsExtendClass,
            bool IsAbstract,
            SettingsInterfaceInformation SettingsInterfaceInfo,
            SettingsDtoInformation SettingsDtoInfo,
            MutableInformation MutableInfo,
            ImmutableInformation ImmutableInfo
        )
        {
            public readonly string AbstractKeyword = IsAbstract
                ? "abstract "
                : "";

            public ModelMembers Members { get; } = new();
        }

        private record SettingsInterfaceInformation(
            string SettingsInterfaceName,
            string SettingsInterfaceNameWithoutIOKeyword,
            string ExtendsSettingsInterface
        );

        private record SettingsDtoInformation(
            string SettingsDtoName,
            string ExtendsSettingsDto,
            string SettingsInterfaceCompareCode
        );

        private record MutableInformation(
            string MutableModelClassName,
            string MutableModelClassNameWithoutInOutKeyword
        );

        private record ImmutableInformation(
            string ImmutableModelClassName,
            string ImmutableModelClassNameWithoutInOutKeyword
        );

        private class ModelMembers
        {
            public readonly List<MethodDefinition> PureMethods = new();
            public readonly List<ImmutableModelPropertyDefinition> ImmutableModelProperties = new();
            public readonly List<ModelSettingsPropertyDefinition> SettingsProperties = new();
        }
    }
}
