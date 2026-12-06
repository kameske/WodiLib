// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : ListGeneratorBase.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using WodiLib.SourceGenerator.Core;
using WodiLib.SourceGenerator.Core.Dtos;
using WodiLib.SourceGenerator.Core.Extensions;
using WodiLib.SourceGenerator.Core.SourceAddables.PostInitialize;
using WodiLib.SourceGenerator.Core.SourceBuilder;
using WodiLib.SourceGenerator.Core.Templates.FromAttribute;
using WodiLib.SourceGenerator.Domain.Collection.Generation.PostInitAction.Attributes;
using WodiLib.SourceGenerator.Domain.Model.Generation.PostInitAction.Attributes;

namespace WodiLib.SourceGenerator.Domain.Collection.Generation.Main.Common
{
    internal abstract partial class ListGeneratorBase : MainSourceAddableTemplate
    {
        private protected abstract bool IsRestrictedCapacityList { get; }

        public override InitializeAttributeSourceAddable TargetAttribute =>
            IsRestrictedCapacityList
                ? RestrictedCapacityListImplementTemplateAttribute.Instance
                : FixedLengthListImplementTemplateAttribute.Instance;

        /// <inheritdoc/>
        public override IReadOnlyList<AttributePropertySpec> AttributePropertySpecs { get; }
            = new[]
            {
                AttributePropertySpec.Recursive<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.Description.Name
                ),
                AttributePropertySpec.Recursive<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.ClassRemarks.Name
                ),
                AttributePropertySpec.Recursive<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.DtoRemarks.Name
                ),
                AttributePropertySpec.Recursive<object>(
                    RestrictedCapacityListImplementTemplateAttribute.MaxCapacity.Name
                ),
                AttributePropertySpec.Recursive<object>(
                    RestrictedCapacityListImplementTemplateAttribute.MinCapacity.Name
                ),
                AttributePropertySpec.RecursiveTypeSymbol(
                    RestrictedCapacityListImplementTemplateAttribute.ElementType.Name
                ),
                AttributePropertySpec.RecursiveTypeSymbol(
                    RestrictedCapacityListImplementTemplateAttribute.ReadOnlyElementType.Name
                ),
                AttributePropertySpec.RecursiveTypeSymbol(
                    RestrictedCapacityListImplementTemplateAttribute.SettingsType.Name
                ),
                AttributePropertySpec.RecursiveTypeSymbol(
                    RestrictedCapacityListImplementTemplateAttribute.BaseModelClass.Name
                ),
                AttributePropertySpec.Recursive<bool>(
                    RestrictedCapacityListImplementTemplateAttribute.UseConstructorExpansion.Name
                ),
            };

        /// <inheritdoc/>
        public override IReadOnlyList<PreComputedFlag> PreComputedFlags { get; }
            = new[]
            {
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
                // SettingsInterface の ItemEquals メソッド本体
                new PreComputedFlag(
                    PreComputedKeys.SettingsInterfaceItemEqualsBody,
                    (typeSymbol, _) =>
                    {
                        var className = typeSymbol.ClassName();
                        var dtoNameBase = $"{className.Split('<')[0]}Settings";
                        var settingsInterfaceName = $"I{dtoNameBase}";

                        return GetSettingsInterfaceItemEqualsMethodBody(typeSymbol, settingsInterfaceName);
                    }
                ),
                // ListMemberData の配列
                new PreComputedFlag(
                    PreComputedKeys.ListMemberDataList,
                    (typeSymbol, _) => CollectListMemberDataStatic(typeSymbol)
                ),
            };

        private protected override SourceFormatTargetBlock GenerateTImportUsingSource(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            return new[]
            {
                "using System;", // 例外のため
                "using System.Collections;", // IEnumerable のため
                "using System.Collections.Generic;", // IEnumerable<T> などのため
                "using System.Collections.Specialized;", // INotifyCollectionChanged のため
                "using System.Diagnostics.Contracts;", // PureAttribute 使用のため
                "using System.Linq;", // IEnumerable<T> 拡張メソッド使用のため
                "using WodiLib.Sys;", // EqualityComparerFactory 使用のため
                "using WodiLib.Sys.Collections;", // ExtendedList 使用のため
            };
        }

        private protected override SourceFormatTargetBlock GenerateTypeDefinitionSource(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            try
            {
                var modelInfo = BuildClassInformation(typeInfo);
                InitializeMembers(typeInfo, modelInfo);

                return SourceTextFormatter.Format(
                    "",
                    // 設定インタフェース
                    BuildSettingsInterfaceSource(modelInfo),
                    SourceFormatTargetBlock.Empty,
                    // 設定DTO
                    BuildSettingsDtoSource(modelInfo),
                    SourceFormatTargetBlock.Empty,
                    // リストクラス
                    SourceTextFormatter.If(
                        IsRestrictedCapacityList,
                        "",
                        BuildRestrictedClassSource(modelInfo),
                        SourceFormatTargetBlock.Empty
                    ),
                    // 容量固定リストクラス
                    BuildFixedLengthClassSource(modelInfo),
                    SourceFormatTargetBlock.Empty,
                    // 読取専用リストクラス
                    BuildReadOnlyClassSource(modelInfo)
                );
            }
            catch (Exception e)
            {
                return e.ToString();
            }
        }

        private static void InitializeMembers(ExtractedTypeInfo typeInfo, ModelInformation modelInfo)
        {
            var memberDataArray =
                typeInfo.GetAttr<ListMemberData[]>(PreComputedKeys.ListMemberDataList);
            if (memberDataArray is null) return;

            modelInfo.Members.InitializeFromData(
                memberDataArray,
                modelInfo.RestrictedCapacityListInfo.RestrictedCapacityListClassNameWithoutInOutKeyword,
                modelInfo.SettingsInterfaceInfo.SettingsInterfaceNameWithoutIOKeyword
            );
        }

        private ModelInformation BuildClassInformation(
            ExtractedTypeInfo typeInfo
        )
        {
            var restrictedCapacityListClassName = typeInfo.ClassName;
            var accessibility = typeInfo.AccessibilityText;
            var isAbstract = typeInfo.IsAbstract;

            var description = typeInfo.GetAttr<string>(
                                  RestrictedCapacity2DListImplementTemplateAttribute.Description.Name
                              )
                              ?? "";

            var classRemarks = typeInfo.GetAttr<string>(
                                   RestrictedCapacity2DListImplementTemplateAttribute.ClassRemarks.Name
                               )
                               ?? "";

            var dtoRemarks = typeInfo.GetAttr<string>(
                                 RestrictedCapacity2DListImplementTemplateAttribute.DtoRemarks.Name
                             )
                             ?? "";

            var maxCapacity = typeInfo
                .GetAttr<object>(RestrictedCapacityListImplementTemplateAttribute.MaxCapacity.Name)
                ?.ToString()!;
            var minCapacity = typeInfo
                .GetAttr<object>(RestrictedCapacityListImplementTemplateAttribute.MinCapacity.Name)
                ?.ToString()!;

            var elementType = typeInfo
                .GetAttr<string>(
                    RestrictedCapacityListImplementTemplateAttribute.ElementType.Name
                )!;
            var readOnlyElementType =
                typeInfo.GetAttr<string>(
                    RestrictedCapacityListImplementTemplateAttribute.ReadOnlyElementType.Name
                )
                ?? elementType;
            var settingsType =
                typeInfo
                    .GetAttr<string>(
                        RestrictedCapacityListImplementTemplateAttribute.SettingsType.Name
                    )
                ?? elementType;

            var baseModelClass = typeInfo
                .GetAttr<string>(
                    RestrictedCapacityListImplementTemplateAttribute.BaseModelClass.Name
                );

            var useConstructorExpansion = typeInfo
                .GetAttr<bool>(
                    RestrictedCapacityListImplementTemplateAttribute.UseConstructorExpansion.Name
                );

            var baseModelClassNoGeneric = baseModelClass?.Split('<')[0];

            var isExtendClass = baseModelClass is not null;

            var restrictedCapacityListClassNameWithoutInOutKeyword =
                restrictedCapacityListClassName.Replace("out ", "").Replace("in ", "");
            var fixedLengthListClassName = !IsRestrictedCapacityList
                ? restrictedCapacityListClassName
                : $"Fixed{restrictedCapacityListClassName}";
            var fixedLengthListClassNameWithoutInOutKeyword =
                fixedLengthListClassName.Replace("out ", "").Replace("in ", "");
            var readOnlyListClassName = $"ReadOnly{restrictedCapacityListClassName}";
            var readOnlyListClassNameWithoutInOutKeyword = readOnlyListClassName.Replace("out ", "").Replace("in ", "");

            var dtoNameBase = $"{restrictedCapacityListClassName.Split('<')[0]}Settings";

            var settingsInterfaceName = $"I{dtoNameBase}";
            var settingsInterfaceNameWithoutIOKeyword = settingsInterfaceName.Replace("out ", "").Replace("in ", "");

            var settingsDtoName = dtoNameBase;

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
                $" : WodiLib.Sys.IEqualityComparable<{settingsInterfaceNameWithoutIOKeyword}>, IListSettings<{settingsType}>"
                + (
                    baseModelClassNoGeneric is not null
                        ? $", I{baseModelClassNoGeneric}Settings{markedBaseSettingsParameterTypes}"
                        : ""
                );
            var extendsSettingsDto = baseModelClassNoGeneric is not null
                ? $"{baseModelClassNoGeneric}Settings{markedBaseSettingsParameterTypes}, {settingsInterfaceNameWithoutIOKeyword}"
                : settingsInterfaceNameWithoutIOKeyword;

            // クラス自身に実装されている設定インタフェースとのItemEqualsメソッドのコードを取得する。
            // 設定DTOに同じ内容で実装する。
            // ターゲットとなるItemEqualsメソッドが未実装の場合、NotImplementedException を投げるようにする
            var settingsInterfaceCompareCode =
                typeInfo.GetAttr<string>(PreComputedKeys.SettingsInterfaceItemEqualsBody)
                ?? @$"public bool ItemEquals({settingsInterfaceName}? other)
        {{
            throw new System.NotImplementedException();
        }}";

            return new ModelInformation(
                !IsRestrictedCapacityList,
                elementType,
                readOnlyElementType,
                settingsType,
                description,
                classRemarks,
                dtoRemarks,
                accessibility,
                isExtendClass,
                isAbstract,
                maxCapacity,
                minCapacity,
                useConstructorExpansion,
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
                new RestrictedCapacityListInformation(
                    restrictedCapacityListClassName,
                    restrictedCapacityListClassNameWithoutInOutKeyword
                ),
                new FixedLengthListInformation(
                    fixedLengthListClassName,
                    fixedLengthListClassNameWithoutInOutKeyword
                ),
                new ReadOnlyListInformation(
                    readOnlyListClassName,
                    readOnlyListClassNameWithoutInOutKeyword
                )
            );
        }

        /// <summary>
        ///     設定インタフェースと比較するItemEqualsメソッドの実装ソースコードを文字列として取得する。
        ///     取得できない場合は <see cref="NotImplementedException"/> をスローするソースコードを返す。
        /// </summary>
        /// <param name="currentSymbol"></param>
        /// <param name="settingsInterfaceName"></param>
        /// <returns></returns>
        private static string GetSettingsInterfaceItemEqualsMethodBody(
            INamedTypeSymbol currentSymbol,
            string settingsInterfaceName
        )
        {
            var targetMethod = currentSymbol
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
        ///     ListMemberData を収集する（PreComputedFlag 内で使用）
        /// </summary>
        internal static ListMemberData[] CollectListMemberDataStatic(INamedTypeSymbol currentSymbol)
            => CollectListMemberData(currentSymbol);

        private static ListMemberData[] CollectListMemberData(INamedTypeSymbol currentSymbol)
        {
            var result = new List<ListMemberData>();

            foreach (var member in currentSymbol.GetMembers())
            {
                if (member.IsStatic) continue;

                switch (member)
                {
                    case IMethodSymbol methodSymbol:
                    {
                        // ImmutableMethodAttribute 探索
                        var findMutableMethodAttrResult = methodSymbol.GetAttributes()
                            .FirstOrDefault(attr => attr.AttributeClass?.FullName()
                                                    == ImmutableMethodAttribute.Instance.TypeFullName
                            );
                        if (findMutableMethodAttrResult is not null)
                        {
                            var accessibility =
                                findMutableMethodAttrResult.GetPropertyData<string>(
                                    nameof(ImmutableMethodAttribute.Accessibility)
                                )!;

                            var returnTypeFullName = methodSymbol.ReturnType.FullName();
                            var isNullableReturn =
                                methodSymbol.ReturnType.NullableAnnotation == NullableAnnotation.Annotated;
                            var isAbstract = methodSymbol.IsAbstract;
                            var typeParams = methodSymbol.TypeParameters.Select(t => t.Name).ToArray();
                            var paramInfos = methodSymbol.Parameters.Select(p =>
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
                            var preservedAttributes = methodSymbol.GetAttributes()
                                .Select(a => a.ConvertAttributeToString())
                                .Where(s => !string.IsNullOrEmpty(s))
                                .ToArray();

                            result.Add(
                                new ListMemberData(
                                    ListMemberKind.ReadOnlyListMethod,
                                    new MethodData(
                                        methodSymbol.Name,
                                        accessibility,
                                        returnTypeFullName,
                                        isNullableReturn,
                                        isAbstract,
                                        typeParams,
                                        paramInfos,
                                        preservedAttributes
                                    ),
                                    null
                                )
                            );
                        }

                        // FixedLengthListMethodAttribute 探索
                        var findFixedMethodAttrResult = methodSymbol.GetAttributes()
                            .FirstOrDefault(attr => attr.AttributeClass?.FullName()
                                                    == FixedLengthListMethodAttribute.Instance.TypeFullName
                            );
                        if (findFixedMethodAttrResult is not null)
                        {
                            var accessibility =
                                findFixedMethodAttrResult.GetPropertyData<string>(
                                    nameof(FixedLengthListMethodAttribute.Accessibility)
                                )!;

                            var returnTypeFullName = methodSymbol.ReturnType.FullName();
                            var isNullableReturn =
                                methodSymbol.ReturnType.NullableAnnotation == NullableAnnotation.Annotated;
                            var isAbstract = methodSymbol.IsAbstract;
                            var typeParams = methodSymbol.TypeParameters.Select(t => t.Name).ToArray();
                            var paramInfos = methodSymbol.Parameters.Select(p =>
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
                            var preservedAttributes = methodSymbol.GetAttributes()
                                .Select(a => a.ConvertAttributeToString())
                                .Where(s => !string.IsNullOrEmpty(s))
                                .ToArray();

                            result.Add(
                                new ListMemberData(
                                    ListMemberKind.FixedLengthListMethod,
                                    new MethodData(
                                        methodSymbol.Name,
                                        accessibility,
                                        returnTypeFullName,
                                        isNullableReturn,
                                        isAbstract,
                                        typeParams,
                                        paramInfos,
                                        preservedAttributes
                                    ),
                                    null
                                )
                            );
                        }

                        break;
                    }
                    case IPropertySymbol propertySymbol:
                    {
                        // ImmutablePropertyAttribute 探索
                        var findImmutablePropertyAttrResult = propertySymbol.GetAttributes()
                            .FirstOrDefault(attr => attr.AttributeClass?.FullName()
                                                    == ImmutablePropertyAttribute.Instance.TypeFullName
                            );
                        if (findImmutablePropertyAttrResult is not null)
                        {
                            var returnType =
                                findImmutablePropertyAttrResult.GetPropertyData<INamedTypeSymbol?>(
                                    nameof(ImmutablePropertyAttribute.ReturnType)
                                );
                            var accessibility =
                                findImmutablePropertyAttrResult.GetPropertyData<string>(
                                    nameof(ImmutablePropertyAttribute.Accessibility)
                                )!;
                            var isNullableReturn =
                                (returnType ?? propertySymbol.Type).NullableAnnotation == NullableAnnotation.Annotated;
                            var returnTypeFullName = (returnType?.FullName() ?? propertySymbol.Type.FullName())
                                                     + (isNullableReturn
                                                         ? "?"
                                                         : "");
                            var preservedAttributes = propertySymbol.GetAttributes()
                                .Select(a => a.ConvertAttributeToString())
                                .Where(s => !string.IsNullOrEmpty(s))
                                .ToArray();

                            result.Add(
                                new ListMemberData(
                                    ListMemberKind.ReadOnlyListProperty,
                                    null,
                                    new PropertyData(
                                        propertySymbol.Name,
                                        accessibility,
                                        returnTypeFullName,
                                        "NONE",
                                        preservedAttributes,
                                        mutableClassName: currentSymbol.Name
                                    )
                                )
                            );
                        }

                        // FixedLengthListPropertyAttribute 探索
                        var findFixedPropertyAttrResult = propertySymbol.GetAttributes()
                            .FirstOrDefault(attr => attr.AttributeClass?.FullName()
                                                    == FixedLengthListPropertyAttribute.Instance.TypeFullName
                            );
                        if (findFixedPropertyAttrResult is not null)
                        {
                            var returnType =
                                findFixedPropertyAttrResult.GetPropertyData<INamedTypeSymbol?>(
                                    nameof(FixedLengthListPropertyAttribute.ReturnType)
                                );
                            var accessibility =
                                findFixedPropertyAttrResult.GetPropertyData<string>(
                                    nameof(FixedLengthListPropertyAttribute.Accessibility)
                                )!;
                            var setterAccessibility =
                                findFixedPropertyAttrResult.GetPropertyData<string>(
                                    nameof(FixedLengthListPropertyAttribute.SetterAccessibility)
                                )!;
                            var isNullableReturn =
                                (returnType ?? propertySymbol.Type).NullableAnnotation == NullableAnnotation.Annotated;
                            var returnTypeFullName = (returnType?.FullName() ?? propertySymbol.Type.FullName())
                                                     + (isNullableReturn
                                                         ? "?"
                                                         : "");
                            var preservedAttributes = propertySymbol.GetAttributes()
                                .Select(a => a.ConvertAttributeToString())
                                .Where(s => !string.IsNullOrEmpty(s))
                                .ToArray();

                            result.Add(
                                new ListMemberData(
                                    ListMemberKind.FixedLengthListProperty,
                                    null,
                                    new PropertyData(
                                        propertySymbol.Name,
                                        accessibility,
                                        returnTypeFullName,
                                        setterAccessibility,
                                        preservedAttributes,
                                        mutableClassName: currentSymbol.Name
                                    )
                                )
                            );
                        }

                        // SettingsPropertyAttribute 探索
                        var findModelCorePropertyAttrResult = propertySymbol.GetAttributes()
                            .FirstOrDefault(attr => attr.AttributeClass?.FullName()
                                                    == SettingsPropertyAttribute.Instance.TypeFullName
                            );
                        if (findModelCorePropertyAttrResult is not null)
                        {
                            var defaultValue =
                                findModelCorePropertyAttrResult.GetPropertyData<string?>(
                                    nameof(SettingsPropertyAttribute.DefaultValue)
                                )
                                ?? "default";
                            var forceAbstract =
                                findModelCorePropertyAttrResult.GetPropertyData<bool?>(
                                    nameof(SettingsPropertyAttribute.ForceAbstract)
                                )
                                ?? false;
                            var forceVirtual =
                                findModelCorePropertyAttrResult.GetPropertyData<bool?>(
                                    nameof(SettingsPropertyAttribute.ForceVirtual)
                                )
                                ?? false;
                            var setterAccessibility =
                                findModelCorePropertyAttrResult.GetPropertyData<string?>(
                                    nameof(SettingsPropertyAttribute.SetterAccessibility)
                                )
                                ?? "public";

                            var returnType =
                                findModelCorePropertyAttrResult.GetPropertyData<INamedTypeSymbol?>(
                                    nameof(SettingsPropertyAttribute.ReturnType)
                                );

                            var actualReturnType = returnType ?? propertySymbol.Type;
                            var returnTypeFullName = actualReturnType.FullName();
                            var isOverrideReturnType = returnType is not null;
                            var isNullable = actualReturnType.NullableAnnotation == NullableAnnotation.Annotated;

                            var preservedAttributes = propertySymbol.GetAttributes()
                                .Select(a => a.ConvertAttributeToString())
                                .Where(s => !string.IsNullOrEmpty(s))
                                .ToArray();

                            result.Add(
                                new ListMemberData(
                                    ListMemberKind.SettingsProperty,
                                    null,
                                    null,
                                    new SettingsPropertyData(
                                        propertySymbol.Name,
                                        returnTypeFullName,
                                        isOverrideReturnType,
                                        isNullable,
                                        propertySymbol.IsAbstract,
                                        propertySymbol.IsVirtual,
                                        propertySymbol.IsOverride,
                                        defaultValue,
                                        forceAbstract,
                                        forceVirtual,
                                        setterAccessibility,
                                        preservedAttributes
                                    )
                                )
                            );
                        }

                        break;
                    }
                }
            }

            return result.ToArray();
        }

        #region PreComputedKeys

        private static class PreComputedKeys
        {
            public const string BaseSettingsParameterTypes = "List_BaseSettingsParameterTypes";
            public const string SettingsInterfaceItemEqualsBody = "List_SettingsInterfaceItemEqualsBody";
            public const string ListMemberDataList = "List_ListMemberDataList";
        }

        #endregion

        private record ModelInformation(
            bool IsFixed,
            string ElementType,
            string ReadOnlyElementType,
            string ElementSettingsType,
            string Description,
            string ClassRemarks,
            string DtoRemarks,
            string Accessibility,
            bool IsExtendClass,
            bool IsAbstract,
            string MaxCapacity,
            string MinCapacity,
            bool UseConstructorExpansion,
            SettingsInterfaceInformation SettingsInterfaceInfo,
            SettingsDtoInformation SettingsDtoInfo,
            RestrictedCapacityListInformation RestrictedCapacityListInfo,
            FixedLengthListInformation FixedLengthListInfo,
            ReadOnlyListInformation ReadOnlyListInfo
        )
        {
            public readonly string AbstractKeyword = IsAbstract
                ? "abstract "
                : "";

            public ListMembers Members { get; } = new();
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

        private record RestrictedCapacityListInformation(
            string RestrictedCapacityListClassName,
            string RestrictedCapacityListClassNameWithoutInOutKeyword
        );

        private record FixedLengthListInformation(
            string FixedLengthListClassName,
            string FixedLengthListClassNameWithoutInOutKeyword
        );

        private record ReadOnlyListInformation(
            string ReadOnlyListClassName,
            string ReadOnlyListClassNameWithoutInOutKeyword
        );
    }
}
