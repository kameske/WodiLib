// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : TwoDListGeneratorBase.cs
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

namespace WodiLib.SourceGenerator.Domain.Collection.Generation.Main.Common
{
    internal abstract partial class TwoDListGeneratorBase : MainSourceAddableTemplate
    {
        private protected abstract bool IsRestrictedCapacityList { get; }

        public override InitializeAttributeSourceAddable TargetAttribute =>
            IsRestrictedCapacityList
                ? RestrictedCapacity2DListImplementTemplateAttribute.Instance
                : FixedLength2DListImplementTemplateAttribute.Instance;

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
                    RestrictedCapacity2DListImplementTemplateAttribute.MaxRowCapacity.Name
                ),
                AttributePropertySpec.Recursive<object>(
                    RestrictedCapacity2DListImplementTemplateAttribute.MinRowCapacity.Name
                ),
                AttributePropertySpec.Recursive<object>(
                    RestrictedCapacity2DListImplementTemplateAttribute.MaxColumnCapacity.Name
                ),
                AttributePropertySpec.Recursive<object>(
                    RestrictedCapacity2DListImplementTemplateAttribute.MinColumnCapacity.Name
                ),
                AttributePropertySpec.RecursiveTypeSymbol(
                    RestrictedCapacity2DListImplementTemplateAttribute.RowElementType.Name
                ),
                AttributePropertySpec.RecursiveTypeSymbol(
                    RestrictedCapacity2DListImplementTemplateAttribute.FixedRowElementType.Name
                ),
                AttributePropertySpec.RecursiveTypeSymbol(
                    RestrictedCapacity2DListImplementTemplateAttribute.ReadOnlyRowElementType.Name
                ),
                AttributePropertySpec.RecursiveTypeSymbol(
                    RestrictedCapacity2DListImplementTemplateAttribute.CellElementType.Name
                ),
                AttributePropertySpec.RecursiveTypeSymbol(
                    RestrictedCapacity2DListImplementTemplateAttribute.ReadOnlyCellElementType.Name
                ),
                AttributePropertySpec.RecursiveTypeSymbol(
                    RestrictedCapacity2DListImplementTemplateAttribute.RowSettingsType.Name
                ),
                AttributePropertySpec.RecursiveTypeSymbol(
                    RestrictedCapacity2DListImplementTemplateAttribute.CellSettingsType.Name
                ),
                AttributePropertySpec.RecursiveTypeSymbol(
                    RestrictedCapacity2DListImplementTemplateAttribute.BaseModelClass.Name
                ),
                AttributePropertySpec.Recursive<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.RowPhysicalName.Name
                ),
                AttributePropertySpec.Recursive<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.RowLogicalName.Name
                ),
                AttributePropertySpec.Recursive<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.ColumnPhysicalName.Name
                ),
                AttributePropertySpec.Recursive<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.ColumnLogicalName.Name
                ),
                AttributePropertySpec.Recursive<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.CellPhysicalName.Name
                ),
                AttributePropertySpec.Recursive<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.CellLogicalName.Name
                ),
                AttributePropertySpec.Recursive<bool>(
                    RestrictedCapacity2DListImplementTemplateAttribute.UseConstructorExpansion.Name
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
                    (typeSymbol, _) => ListGeneratorBase.CollectListMemberDataStatic(typeSymbol)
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
                "using System.ComponentModel;", // PropertyChangedEventHandler のため
                "using System.Diagnostics.Contracts;", // PureAttribute 使用のため
                "using System.Linq;", // IEnumerable<T> 拡張メソッド使用のため
                "using WodiLib.Sys;", // EqualityComparerFactory 使用のため
                "using WodiLib.Sys.Collections;", // TwoDimensionalList 使用のため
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

            var maxRowCapacity = typeInfo
                .GetAttr<object>(
                    RestrictedCapacity2DListImplementTemplateAttribute.MaxRowCapacity.Name
                )
                ?.ToString()!;
            var minRowCapacity = typeInfo
                .GetAttr<object>(
                    RestrictedCapacity2DListImplementTemplateAttribute.MinRowCapacity.Name
                )
                ?.ToString()!;
            var maxColumnCapacity = typeInfo
                .GetAttr<object>(
                    RestrictedCapacity2DListImplementTemplateAttribute.MaxColumnCapacity.Name
                )
                ?.ToString()!;
            var minColumnCapacity = typeInfo
                .GetAttr<object>(
                    RestrictedCapacity2DListImplementTemplateAttribute.MinColumnCapacity.Name
                )
                ?.ToString()!;

            var rowType = typeInfo
                .GetAttr<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.RowElementType.Name
                )!;
            var fixedLengthRowType =
                typeInfo.GetAttr<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.FixedRowElementType.Name
                )
                ?? rowType;
            var readOnlyRowType =
                typeInfo.GetAttr<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.ReadOnlyRowElementType.Name
                )
                ?? rowType;
            var rowSettingsType =
                typeInfo.GetAttr<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.RowSettingsType.Name
                )
                ?? rowType;
            var elementType = typeInfo
                .GetAttr<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.CellElementType.Name
                )!;
            var readOnlyElementType =
                typeInfo.GetAttr<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.ReadOnlyCellElementType.Name
                )
                ?? elementType;
            var elementSettingsType =
                typeInfo.GetAttr<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.CellSettingsType.Name
                )
                ?? elementType;

            var rowPhysicalName =
                typeInfo
                    .GetAttr<string>(
                        RestrictedCapacity2DListImplementTemplateAttribute.RowPhysicalName.Name
                    )
                ?? "Row";
            var rowLogicalName = typeInfo
                                     .GetAttr<string>(
                                         RestrictedCapacity2DListImplementTemplateAttribute.RowLogicalName.Name
                                     )
                                 ?? "行";
            var columnPhysicalName =
                typeInfo.GetAttr<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.ColumnPhysicalName.Name
                )
                ?? "Column";
            var columnLogicalName =
                typeInfo.GetAttr<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.ColumnLogicalName.Name
                )
                ?? "列";
            var cellPhysicalName =
                typeInfo
                    .GetAttr<string>(
                        RestrictedCapacity2DListImplementTemplateAttribute.CellPhysicalName.Name
                    )
                ?? "Cell";
            var cellLogicalName =
                typeInfo
                    .GetAttr<string>(
                        RestrictedCapacity2DListImplementTemplateAttribute.CellLogicalName.Name
                    )
                ?? "セル";

            var baseModelClass = typeInfo
                .GetAttr<string>(
                    RestrictedCapacity2DListImplementTemplateAttribute.BaseModelClass.Name
                );

            var useConstructorExpansion = typeInfo
                .GetAttr<bool>(
                    RestrictedCapacity2DListImplementTemplateAttribute.UseConstructorExpansion.Name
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
                $" : WodiLib.Sys.IEqualityComparable<{settingsInterfaceNameWithoutIOKeyword}>, IListSettings<{rowSettingsType}>"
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
                rowType,
                fixedLengthRowType,
                readOnlyRowType,
                rowSettingsType,
                elementType,
                readOnlyElementType,
                elementSettingsType,
                description,
                classRemarks,
                dtoRemarks,
                accessibility,
                isExtendClass,
                isAbstract,
                maxRowCapacity,
                minRowCapacity,
                maxColumnCapacity,
                minColumnCapacity,
                rowPhysicalName,
                rowLogicalName,
                columnPhysicalName,
                columnLogicalName,
                cellPhysicalName,
                cellLogicalName,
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

        #region PreComputedKeys

        private static class PreComputedKeys
        {
            public const string BaseSettingsParameterTypes = "TwoDList_BaseSettingsParameterTypes";
            public const string SettingsInterfaceItemEqualsBody = "TwoDList_SettingsInterfaceItemEqualsBody";
            public const string ListMemberDataList = "TwoDList_ListMemberDataList";
        }

        #endregion

        private record ModelInformation(
            bool IsFixed,
            string RowType,
            string FixedLengthRowType,
            string ReadOnlyRowType,
            string RowSettingsType,
            string ElementType,
            string ReadOnlyElementType,
            string ElementSettingsType,
            string Description,
            string ClassRemarks,
            string DtoRemarks,
            string Accessibility,
            bool IsExtendClass,
            bool IsAbstract,
            string MaxRowCapacity,
            string MinRowCapacity,
            string MaxColumnCapacity,
            string MinColumnCapacity,
            string RowPhysicalName,
            string RowLogicalName,
            string ColumnPhysicalName,
            string ColumnLogicalName,
            string CellPhysicalName,
            string CellLogicalName,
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
