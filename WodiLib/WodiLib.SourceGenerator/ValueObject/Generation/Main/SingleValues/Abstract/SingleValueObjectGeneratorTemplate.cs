// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : SingleValueObjectGeneratorTemplate.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Linq;
using WodiLib.SourceGenerator.Core;
using WodiLib.SourceGenerator.Core.Dtos;
using WodiLib.SourceGenerator.Core.Extensions;
using WodiLib.SourceGenerator.Core.SourceBuilder;
using WodiLib.SourceGenerator.Core.Templates.FromAttribute;
using WodiLib.SourceGenerator.ValueObject.Extensions;
using WodiLib.SourceGenerator.ValueObject.Generation.PostInitAction.Enums;
using MyAttr =
    WodiLib.SourceGenerator.ValueObject.Generation.PostInitAction.Attributes.Abstract.SingleValueObjectAttribute;
using static WodiLib.SourceGenerator.Core.SourceBuilder.SourceConstants;

namespace WodiLib.SourceGenerator.ValueObject.Generation.Main.SingleValues.Abstract
{
    /// <summary>
    ///     単一値オブジェクトジェネレータのテンプレートクラス
    /// </summary>
    internal abstract partial class SingleValueObjectGeneratorTemplate : MainSourceAddableTemplate
    {
        /// <summary>
        ///     内部に保持する値の型
        /// </summary>
        private protected abstract Type WrapType { get; }

        /// <inheritdoc/>
        public override IReadOnlyList<AttributePropertySpec> AttributePropertySpecs { get; }
            = new[]
            {
                AttributePropertySpec.Recursive<string>(MyAttr.PropertyName.Name),
                AttributePropertySpec.Recursive<int?>(MyAttr.CastType.Name),
                AttributePropertySpec.Recursive<bool?>(MyAttr.ImplementEquatable.Name),
                AttributePropertySpec.Recursive<bool?>(MyAttr.OverrideBasicMethods.Name),
                AttributePropertySpec.Recursive<bool?>(MyAttr.IsComparable.Name),
            };

        /// <inheritdoc/>
        public override IReadOnlyList<PreComputedFlag> PreComputedFlags { get; }
            = new[]
            {
                new PreComputedFlag(
                    "Parent_PropertyName",
                    (_, attrData) =>
                        attrData.GetParentPropertyDataRecursive<string?>(MyAttr.PropertyName.Name)
                ),
                new PreComputedFlag(
                    "ParentIsImplementComparable",
                    (typeSymbol, _) =>
                    {
                        if (!typeSymbol.IsExtended()) return false;
                        var baseType = typeSymbol.BaseType!;
                        return baseType.AllInterfaces.Any(x =>
                            x.ToDisplayString() == "System.IComparable"
                            || x.OriginalDefinition.ToDisplayString() == "System.IComparable<T>"
                        );
                    }
                ),
            };

        /// <inheritdoc/>
        private protected sealed override SourceFormatTargetBlock GenerateTypeDefinitionSource(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            var thisTypeName = typeInfo.ClassName;
            var accessibility = typeInfo.AccessibilityText;
            var isExtended = typeInfo.IsExtended;

            var propertyName = typeInfo.GetAttr<string>(MyAttr.PropertyName.Name);
            var castType = typeInfo.GetAttr<int?>(MyAttr.CastType.Name).ToString();

            var implInterfaces = GetImplementInterfaceSentence(
                thisTypeName,
                typeInfo,
                logger
            );
            var canOperation = CastType.CanOperation(castType);
            var castOperation = CastType.ToSourceText(castType);

            var classOrRecordOrStruct = typeInfo.ClassOrRecordOrStruct;

            var sourceCustomizer = GetSourceCustomizer(typeInfo);

            var parentPropertyName =
                typeInfo.GetAttr<string?>("Parent_PropertyName");
            var newModifierRawValue = isExtended
                ? "new "
                : "";
            var rawValueBody = isExtended
                ? $"=> base.{parentPropertyName};"
                : "{ get; }";

            var wrapTypeIsClass = WrapType.IsClass;

            return SourceTextFormatter.Format(
                "",
                new SourceFormatTarget[]
                {
                    $"{accessibility} partial {classOrRecordOrStruct} {thisTypeName} {implInterfaces.PrefixIfNotEmpty(" : ")}",
                    $"{{",
                },
                SourceTextFormatter.Format(
                        IndentSpace,
                        SourceFormatTargetsPublicStaticProperties(
                            typeInfo,
                            logger
                        ),
                        new[]
                        {
                            $"/// <summary>{WrapType}値</summary>",
                            $"public {newModifierRawValue}{WrapType} {propertyName} {rawValueBody}",
                            SourceFormatTarget.Empty,
                            $"/// <summary>",
                            $"/// {__}コンストラクタ",
                            $"/// </summary>",
                            $"/// {Tag.Param("value", "設定値")}",
                        },
                        SourceFormatTargetsConstructorException(
                            typeInfo,
                            logger
                        ),
                        new SourceFormatTarget[]
                        {
                            ($"public {thisTypeName}({WrapType} value)", !isExtended),
                            ($"public {thisTypeName}({WrapType} value) : base(value)", isExtended),
                            $"{{",
                        },
                        SourceTextFormatter.Format(
                            IndentSpace,
                            SourceFormatTargetsConstructorBody(
                                typeInfo,
                                logger
                            )
                        ),
                        new[]
                        {
                            $"}}",
                            SourceFormatTarget.Empty,
                        },
                        SourceTextFormatter.If(
                            IsOverrideBasicMethods(typeInfo, logger),
                            new[]
                            {
                                $"/// {Tag.InheritDoc()}",
                                $"public override string ToString() => {propertyName}.ToString();",
                                SourceFormatTarget.Empty,
                                $"/// {Tag.InheritDoc()}",
                                sourceCustomizer.SourceFormatTargetEqualsObject(
                                    typeInfo
                                ),
                                SourceFormatTarget.Empty,
                                $"/// {Tag.InheritDoc()}",
                                $"public override int GetHashCode() => {propertyName}.GetHashCode();",
                                SourceFormatTarget.Empty,
                            }
                        ),
                        SourceTextFormatter.If(
                            IsImplementEquatable(typeInfo, logger),
                            new[]
                            {
                                $"/// {Tag.InheritDoc("System.IEquatable{T}.Equals(T)")}",
                                sourceCustomizer.SourceFormatTargetEqualsOther(
                                    typeInfo
                                ),
                                SourceFormatTarget.Empty,
                                $"/// {Tag.Summary("== 演算子")}",
                                $"/// {Tag.Param("left", "左項")}",
                                $"/// {Tag.Param("right", "右項")}",
                                $"/// {Tag.Returns($"{Tag.ParamRef("left")} と {Tag.ParamRef("right")} が同一要素である場合 {Tag.See.Langword_True}")}",
                                $"public static bool operator ==({thisTypeName}? left, {thisTypeName}? right) => Equals(left, right);",
                                $"/// {Tag.Summary("!= 演算子")}",
                                $"/// {Tag.Param("left", "左項")}",
                                $"/// {Tag.Param("right", "右項")}",
                                $"/// {Tag.Returns($"{Tag.ParamRef("left")} と {Tag.ParamRef("right")} が同一要素ではない場合 {Tag.See.Langword_True}")}",
                                $"public static bool operator !=({thisTypeName}? left, {thisTypeName}? right) => !Equals(left, right);",
                                SourceFormatTarget.Empty,
                            }
                        ),
                        SourceTextFormatter.If(
                            IsImplementFormattable(typeInfo, logger),
                            () =>
                            {
                                var needNewModifier = ParentIsImplementFormattable(
                                    typeInfo,
                                    logger
                                );
                                var newModifierStr = needNewModifier
                                    ? "new "
                                    : "";

                                return new[]
                                {
                                    $"/// {Tag.InheritDoc("int.ToString(string)")}",
                                    $"public {newModifierStr}string ToString(string format) => {propertyName}.ToString(format);",
                                    SourceFormatTarget.Empty,
                                    $"/// {Tag.InheritDoc("int.ToString(System.IFormatProvider)")}",
                                    $"public {newModifierStr}string ToString(System.IFormatProvider formatProvider) => {propertyName}.ToString(formatProvider);",
                                    SourceFormatTarget.Empty,
                                    $"/// {Tag.InheritDoc("System.IFormattable.ToString(string?, System.IFormatProvider?)")}",
                                    $"public {newModifierStr}string ToString(string? format, System.IFormatProvider? formatProvider) => {propertyName}.ToString(format, formatProvider);",
                                    SourceFormatTarget.Empty,
                                };
                            }
                        ),
                        SourceTextFormatter.If(
                            IsImplementComparable(typeInfo, logger),
                            () =>
                            {
                                return new[]
                                {
                                    $"/// {Tag.InheritDoc($"System.IComparable{{T}}.CompareTo")}",
                                    $"public int CompareTo({thisTypeName}? other) => {propertyName}.CompareTo(other?.{propertyName});",
                                    SourceFormatTarget.Empty,
                                };
                            }
                        ),
                        SourceTextFormatter.If(
                            canOperation,
                            new[]
                            {
                                ($"/// {Tag.Summary($"{WrapType} から {thisTypeName} への {CastType.ToDocumentText(castType)}な型変換")}",
                                    !typeInfo.IsAbstract),
                                ($"/// {Tag.Param("value", "変換対象")}", !typeInfo.IsAbstract),
                                ($"/// {Tag.Returns("変換結果")}", !typeInfo.IsAbstract),
                                ($@"[return: System.Diagnostics.CodeAnalysis.NotNullIfNotNull(""value"")]",
                                    !typeInfo.IsAbstract),
                                ($"public static {castOperation} operator {thisTypeName}?({WrapType}? value) => value is null ? null : new {thisTypeName}(({WrapType}) value);",
                                    !typeInfo.IsAbstract),
                                ($"", !typeInfo.IsAbstract),
                                $"/// {Tag.Summary($"{thisTypeName} から {WrapType} への {CastType.ToDocumentText(castType)}な型変換")}",
                                $"/// {Tag.Param("value", "変換対象")}",
                                $"/// {Tag.Returns("変換結果")}",
                                $@"[return: System.Diagnostics.CodeAnalysis.NotNullIfNotNull(""value"")]",
                                $"public static {castOperation} operator {WrapType}?({thisTypeName}? value) => value?.{propertyName};",
                                SourceFormatTarget.Empty,
                            }
                        ),
                        SourceTextFormatter.If(
                            canOperation && !wrapTypeIsClass,
                            // 構造体の場合のみ、nullable ではいない場合のキャストを別途定義
                            new[]
                            {
                                ($"/// {Tag.Summary($"{WrapType} から {thisTypeName} への {CastType.ToDocumentText(castType)}な型変換")}",
                                    !typeInfo.IsAbstract),
                                ($"/// {Tag.Param("value", "変換対象")}", !typeInfo.IsAbstract),
                                ($"/// {Tag.Returns("変換結果")}", !typeInfo.IsAbstract),
                                ($"public static {castOperation} operator {thisTypeName}({WrapType} value) => new {thisTypeName}(value);",
                                    !typeInfo.IsAbstract),
                                ($"", !typeInfo.IsAbstract),
                                $"/// {Tag.Summary($"{thisTypeName} から {WrapType} への {CastType.ToDocumentText(castType)}な型変換")}",
                                $"/// {Tag.Param("value", "変換対象")}",
                                $"/// {Tag.Returns("変換結果")}",
                                $"public static {castOperation} operator {WrapType}({thisTypeName} value) => value.{propertyName};",
                                SourceFormatTarget.Empty,
                            }
                        ),
                        SourceFormatTargetsExtendBody(typeInfo, logger)
                    )
                    .TrimLastEmptyLine(),
                new SourceFormatTarget[]
                {
                    $"}}",
                }
            );
        }

        /// <summary>
        ///     <see cref="IEquatable{T}"/> 実装可否
        /// </summary>
        /// <returns><see cref="IEquatable{T}"/> を実装する場合 <see langword="true"/></returns>
        private protected virtual bool IsImplementEquatable(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
            => !typeInfo.IsRecord
               && (typeInfo.GetAttr<bool?>(MyAttr.ImplementEquatable.Name)! ?? false);

        /// <summary>
        ///     <see cref="IFormattable"/> 実装可否
        /// </summary>
        /// <returns><see cref="IFormattable"/> を実装する場合 <see langword="true"/></returns>
        private protected abstract bool IsImplementFormattable(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        );

        /// <summary>
        ///     親クラスが <see cref="IFormattable"/> を継承しているかどうかを返す。
        /// </summary>
        private protected abstract bool ParentIsImplementFormattable(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        );

        /// <summary>
        ///     <see cref="IComparable{T}"/> 実装可否
        /// </summary>
        /// <returns><see cref="IComparable{T}"/> を実装する場合 <see langword="true"/></returns>
        private protected virtual bool IsImplementComparable(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
            => typeInfo.GetAttr<bool?>(MyAttr.IsComparable.Name) ?? false;

        /// <summary>
        ///     親クラスが <see cref="IComparable{T}"/> を継承しているかどうかを返す。
        /// </summary>
        private protected virtual bool ParentIsImplementComparable(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            return typeInfo.GetAttr<bool>("ParentIsImplementComparable");
        }

        /// <summary>
        ///     コンストラクタ XML ドキュメント例外説明
        /// </summary>
        /// <returns>コード文字列情報</returns>
        private protected abstract SourceFormatTargetBlock SourceFormatTargetsConstructorException(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        );

        /// <summary>
        ///     コンストラクタ本体ソースコード
        /// </summary>
        /// <returns>コード文字列情報</returns>
        private protected abstract SourceFormatTargetBlock SourceFormatTargetsConstructorBody(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        );

        /// <summary>
        ///     Object 基本メソッドオーバーライド要否
        /// </summary>
        /// <returns><see cref="object"/> の基本メソッドを継承する場合 <see langword="true"/></returns>
        private protected virtual bool IsOverrideBasicMethods(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
            => !typeInfo.IsRecord
               && (typeInfo.GetAttr<bool?>(MyAttr.OverrideBasicMethods.Name) ?? false);

        /// <summary>
        ///     public static property 定義コード
        /// </summary>
        /// <returns>ソースコード文字列情報</returns>
        private protected virtual SourceFormatTargetBlock SourceFormatTargetsPublicStaticProperties(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
            => Array.Empty<SourceFormatTarget>();

        /// <summary>
        ///     クラス定義本体拡張コード
        /// </summary>
        /// <returns>ソースコード文字列情報</returns>
        private protected virtual SourceFormatTargetBlock SourceFormatTargetsExtendBody(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
            => Array.Empty<SourceFormatTarget>();

        /// <summary>
        ///     ソースコードカスタマイズ用処理を取得する。
        /// </summary>
        /// <returns><see cref="ISourceCustomizer"/> インスタンス</returns>
        private static ISourceCustomizer GetSourceCustomizer(
            ExtractedTypeInfo typeInfo
        )
        {
            if (typeInfo.TypeKind == TypeKindValue.Struct)
            {
                return StructCustomize.Instance;
            }

            return ClassCustomize.Instance;
        }

        /// <summary>
        ///     実装インタフェース宣言ソース文字列を取得する。
        /// </summary>
        /// <returns>ソースコード文字列</returns>
        private string GetImplementInterfaceSentence(
            string className,
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            return new[]
            {
                IsImplementEquatable(typeInfo, logger)
                    ? $"System.IEquatable<{className}>"
                    : null,
                IsImplementFormattable(typeInfo, logger)
                    ? "System.IFormattable"
                    : null,
                IsImplementComparable(typeInfo, logger)
                    ? $"System.IComparable<{className}?>"
                    : null,
            }.JoinWithoutEmpty(",");
        }
    }
}
