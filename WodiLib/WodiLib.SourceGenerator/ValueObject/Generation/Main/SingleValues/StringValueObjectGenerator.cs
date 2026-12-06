// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : StringValueObjectGenerator.cs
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
using WodiLib.SourceGenerator.Core.SourceAddables.PostInitialize;
using WodiLib.SourceGenerator.Core.SourceBuilder;
using WodiLib.SourceGenerator.Core.Templates.FromAttribute;
using WodiLib.SourceGenerator.ValueObject.Extensions;
using WodiLib.SourceGenerator.ValueObject.Generation.Helper;
using WodiLib.SourceGenerator.ValueObject.Generation.Main.SingleValues.Abstract;
using WodiLib.SourceGenerator.ValueObject.Generation.PostInitAction.Attributes.Abstract;
using MyAttr = WodiLib.SourceGenerator.ValueObject.Generation.PostInitAction.Attributes.StringValueObjectAttribute;
using static WodiLib.SourceGenerator.Core.SourceBuilder.SourceConstants;

namespace WodiLib.SourceGenerator.ValueObject.Generation.Main.SingleValues
{
    /// <summary>
    ///     単一 <see cref="string"/> 値を持つ値オブジェクトジェネレータ
    /// </summary>
    internal class StringValueObjectGenerator : SingleValueObjectGeneratorTemplate
    {
        /// <inheritdoc/>
        public override InitializeAttributeSourceAddable TargetAttribute => MyAttr.Instance;

        /// <inheritdoc/>
        private protected sealed override Type WrapType => typeof(string);

        /// <inheritdoc/>
        public override IReadOnlyList<AttributePropertySpec> AttributePropertySpecs { get; }
            = new[]
            {
                // from SingleValueObjectGeneratorTemplate
                AttributePropertySpec.Recursive<string>(
                    SingleValueObjectAttribute.PropertyName.Name
                ),
                AttributePropertySpec.Recursive<int?>(
                    BasicObjectAttribute.CastType.Name
                ),
                AttributePropertySpec.Recursive<bool?>(
                    BasicObjectAttribute.ImplementEquatable.Name
                ),
                AttributePropertySpec.Recursive<bool?>(
                    BasicObjectAttribute.OverrideBasicMethods.Name
                ),
                AttributePropertySpec.Recursive<bool?>(
                    SingleValueObjectAttribute.IsComparable.Name
                ),
                // StringValueObject specific
                AttributePropertySpec.Recursive<string?>(MyAttr.Pattern.Name),
                AttributePropertySpec.Recursive<string?>(MyAttr.SafetyPattern.Name),
                AttributePropertySpec.Recursive<int?>(MyAttr.PatternOption.Name),
                AttributePropertySpec.Recursive<int?>(MyAttr.ByteMaxLength.Name),
                AttributePropertySpec.Recursive<int?>(MyAttr.ByteMinLength.Name),
                AttributePropertySpec.Recursive<string>(MyAttr.ByteLengthEncoding.Name),
                AttributePropertySpec.Recursive<int?>(MyAttr.MaxLength.Name),
                AttributePropertySpec.Recursive<int?>(MyAttr.MinLength.Name),
                AttributePropertySpec.Recursive<bool?>(MyAttr.IsAllowEmpty.Name),
                AttributePropertySpec.Recursive<bool?>(MyAttr.IsAllowNewLine.Name),
            };

        /// <inheritdoc/>
        public override IReadOnlyList<PreComputedFlag> PreComputedFlags { get; }
            = new[]
            {
                // from SingleValueObjectGeneratorTemplate
                new PreComputedFlag(
                    "Parent_PropertyName",
                    (_, attrData) =>
                        attrData.GetParentPropertyDataRecursive<string?>(
                            SingleValueObjectAttribute.PropertyName.Name
                        )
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
                // StringValueObject specific
                new PreComputedFlag(
                    "IsParentImplements_MaxLength",
                    (typeSymbol, attrData) =>
                        typeSymbol.IsParentImplementsPropertyRecursive(MyAttr.MaxLength, attrData)
                ),
                new PreComputedFlag(
                    "IsParentImplements_MinLength",
                    (typeSymbol, attrData) =>
                        typeSymbol.IsParentImplementsPropertyRecursive(MyAttr.MinLength, attrData)
                ),
                new PreComputedFlag(
                    "IsParentImplements_ByteMaxLength",
                    (typeSymbol, attrData) =>
                        typeSymbol.IsParentImplementsPropertyRecursive(MyAttr.ByteMaxLength, attrData)
                ),
                new PreComputedFlag(
                    "IsParentImplements_ByteMinLength",
                    (typeSymbol, attrData) =>
                        typeSymbol.IsParentImplementsPropertyRecursive(MyAttr.ByteMinLength, attrData)
                ),
            };

        /// <inheritdoc/>
        private protected override bool IsImplementFormattable(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
            => false;

        /// <inheritdoc/>
        private protected override bool ParentIsImplementFormattable(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
            => false;

        private protected override SourceFormatTargetBlock SourceFormatTargetsPublicStaticProperties(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            var isValidatePattern = IsValidatePattern(typeInfo);
            var isValidateSafetyPattern = IsValidateSafetyPattern(typeInfo);
            var isValidateAnyPattern = isValidatePattern || isValidateSafetyPattern;
            var isValidateByteLength = IsValidateByteLength(typeInfo);
            var isValidateLength = IsValidateLength(typeInfo);

            if (new[]
                {
                    isValidateAnyPattern,
                    isValidateByteLength,
                    isValidateLength,
                }.All(b => !b)) return Array.Empty<SourceFormatTarget>();

            var isNewMaxMinLength =
                (typeInfo.GetAttr<bool>("IsParentImplements_MaxLength"))
                || (typeInfo.GetAttr<bool>("IsParentImplements_MinLength"));
            var isNewByteMaxMinLength =
                (typeInfo.GetAttr<bool>("IsParentImplements_ByteMaxLength"))
                || (typeInfo.GetAttr<bool>("IsParentImplements_ByteMinLength"));

            return SourceTextFormatter.Format(
                "",
                SourceTextFormatter.If(
                    isValidatePattern,
                    SourceFormatTargetHelper.SourceFormatTargetsClassConstant_String(
                        MyAttr.Pattern,
                        typeInfo,
                        isOverwrittenProperty: isNewMaxMinLength
                    )
                ),
                SourceTextFormatter.If(
                    isValidateSafetyPattern,
                    SourceFormatTargetHelper.SourceFormatTargetsClassConstant_String(
                        MyAttr.SafetyPattern,
                        typeInfo
                    )
                ),
                SourceTextFormatter.If(
                    isValidateAnyPattern,
                    SourceFormatTargetHelper.SourceFormatTargetsClassConstant_Enum(
                        MyAttr.PatternOption,
                        typeInfo
                    )
                ),
                SourceTextFormatter.If(
                    isValidateByteLength,
                    SourceFormatTargetHelper.SourceFormatTargetsClassConstant_Numeric(
                        MyAttr.ByteMaxLength,
                        typeInfo,
                        isOverwrittenProperty: isNewByteMaxMinLength
                    ),
                    SourceFormatTargetHelper.SourceFormatTargetsClassConstant_Numeric(
                        MyAttr.ByteMinLength,
                        typeInfo,
                        isOverwrittenProperty: isNewByteMaxMinLength
                    )
                ),
                SourceTextFormatter.If(
                    isValidateLength,
                    SourceFormatTargetHelper.SourceFormatTargetsClassConstant_Numeric(
                        MyAttr.MaxLength,
                        typeInfo,
                        isOverwrittenProperty: isNewMaxMinLength
                    ),
                    SourceFormatTargetHelper.SourceFormatTargetsClassConstant_Numeric(
                        MyAttr.MinLength,
                        typeInfo,
                        isOverwrittenProperty: isNewMaxMinLength
                    )
                )
            );
        }

        /// <inheritdoc/>
        private protected override SourceFormatTargetBlock SourceFormatTargetsConstructorException(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            return SourceTextFormatter.Format(
                "",
                SourceFormatTargetsConstructorArgumentNullException(),
                SourceFormatTargetsConstructorArgumentException(typeInfo)
            );
        }

        /// <inheritdoc/>
        private protected override SourceFormatTargetBlock SourceFormatTargetsConstructorBody(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            return SourceTextFormatter.Format(
                "",
                SourceFormatTargetsValidateNotNull(),
                SourceFormatTargetsValidateNotEmpty(typeInfo),
                SourceFormatTargetsValidatePattern(typeInfo),
                SourceFormatTargetsValidateNewLine(typeInfo),
                SourceFormatTargetsValidateByteLength(typeInfo),
                SourceFormatTargetsValidateLength(typeInfo),
                SourceTextFormatter.If(
                    // Rootクラスのみ
                    !typeInfo.IsExtended,
                    new SourceFormatTarget[]
                    {
                        // DoConstructorExpansion メソッドで RawValue を更新する可能性があるので RawValue の初期化を先に行う
                        $"{typeInfo.GetAttr<string>(SingleValueObjectAttribute.PropertyName.Name)} = value;",
                        $"DoConstructorExpansion(value);",
                    }
                )
            );
        }

        /// <inheritdoc/>
        private protected override SourceFormatTargetBlock SourceFormatTargetsExtendBody(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            var operationOverloadCodeMaker = new OperationOverloadCodeMaker(
                typeInfo.Name,
                typeInfo.Namespace,
                typeInfo.GetAttr<string>(
                    SingleValueObjectAttribute.PropertyName.Name
                )!,
                WrapType.FullName!
            );

            return SourceTextFormatter.Format(
                "",
                operationOverloadCodeMaker.BinaryOperatorNewInstance(
                    "+",
                    new[] { typeInfo.FullName },
                    !typeInfo.IsAbstract
                ),
                new SourceFormatTarget[]
                {
                    $"partial void DoConstructorExpansion(string value);",
                }
            );
        }

        /// <summary>インスタンス（シングルトン）</summary>
        public static StringValueObjectGenerator Instance { get; } = new();

        /// <returns>空文字チェックを行う場合<see langword="true"/></returns>
        private static bool IsValidateEmpty(
            ExtractedTypeInfo typeInfo
        )
        {
            return typeInfo.GetAttr<bool?>(MyAttr.IsAllowEmpty.Name) == false;
        }

        /// <returns>改行チェックを行う場合<see langword="true"/></returns>
        private static bool IsValidateNewLine(
            ExtractedTypeInfo typeInfo
        )
        {
            return typeInfo.GetAttr<bool?>(MyAttr.IsAllowNewLine.Name) == false;
        }

        /// <returns>正規表現による必須または安全パターチェックを行う場合<see langword="true"/></returns>
        private static bool IsValidateAnyPattern(
            ExtractedTypeInfo typeInfo
        )
        {
            return IsValidatePattern(typeInfo) || IsValidateSafetyPattern(typeInfo);
        }

        /// <returns>正規表現によるパターチェックを行う場合<see langword="true"/></returns>
        private static bool IsValidatePattern(
            ExtractedTypeInfo typeInfo
        )
        {
            return typeInfo.GetAttr<string?>(MyAttr.Pattern.Name) is not null;
        }

        /// <returns>正規表現による安全パターチェックを行う場合<see langword="true"/></returns>
        private static bool IsValidateSafetyPattern(
            ExtractedTypeInfo typeInfo
        )
        {
            return typeInfo.GetAttr<string?>(MyAttr.SafetyPattern.Name) is not null;
        }

        /// <returns>範囲チェックを行う場合 <see langword="true"/></returns>
        private static bool IsValidateOutOfRange(
            ExtractedTypeInfo typeInfo
        )
            => IsValidateByteLength(typeInfo) || IsValidateLength(typeInfo);

        /// <returns>バイトサイズの範囲チェックを行う場合 <see langword="true"/></returns>
        private static bool IsValidateByteLength(
            ExtractedTypeInfo typeInfo
        )
        {
            var isDefaultByteMax = ToInt32FromIntString((string)MyAttr.ByteMaxLength.DefaultValue!)
                .ToString()
                .Equals(
                    typeInfo.GetAttr<int?>(MyAttr.ByteMaxLength.Name).ToString()
                );
            var isDefaultByteMin = ((int)MyAttr.ByteMinLength.DefaultValue!).ToString()
                .Equals(typeInfo.GetAttr<int?>(MyAttr.ByteMinLength.Name).ToString());
            return !isDefaultByteMax || !isDefaultByteMin;
        }

        /// <returns>文字列長の範囲チェックを行う場合 <see langword="true"/></returns>
        private static bool IsValidateLength(
            ExtractedTypeInfo typeInfo
        )
        {
            var isDefaultMaxLength = ToInt32FromIntString((string)MyAttr.MaxLength.DefaultValue!)
                .ToString()
                .Equals(typeInfo.GetAttr<int?>(MyAttr.MaxLength.Name).ToString());
            var isDefaultMinLength = ((int)MyAttr.MinLength.DefaultValue!).ToString()
                .Equals(typeInfo.GetAttr<int?>(MyAttr.MinLength.Name).ToString());
            return !isDefaultMaxLength || !isDefaultMinLength;
        }

        /// <returns><see cref="ArgumentNullException"/> ドキュメントコメント文字列パート</returns>
        private static SourceFormatTargetBlock SourceFormatTargetsConstructorArgumentNullException()
        {
            return SourceTextFormatter.Format(
                "",
                new SourceFormatTarget[]
                {
                    $@"/// <exception cref=""{typeof(ArgumentNullException).FullName}"">",
                    $"///     {Sentence.ErrorDesc.Null(Tag.ParamRef("value"))}",
                    $"/// </exception>",
                }
            );
        }

        /// <returns><see cref="ArgumentException"/> ドキュメントコメント文字列パート</returns>
        private static SourceFormatTargetBlock SourceFormatTargetsConstructorArgumentException(
            ExtractedTypeInfo typeInfo
        )
        {
            return SourceTextFormatter.Format(
                    "",
                    SourceTextFormatter.ReduceMany(
                        $"/// {__}",
                        "、または",
                        SourceTextFormatter.If(
                            IsValidateEmpty(typeInfo),
                            new SourceFormatTarget[]
                            {
                                $"{Tag.ParamRef("value")} が 空文字 の場合",
                            }
                        ),
                        SourceTextFormatter.If(
                            IsValidateNewLine(typeInfo),
                            new SourceFormatTarget[]
                            {
                                $"{Tag.ParamRef("value")} に改行コードが含まれる場合",
                            }
                        ),
                        SourceTextFormatter.If(
                            IsValidatePattern(typeInfo),
                            new SourceFormatTarget[]
                            {
                                $"{Tag.ParamRef("value")} が {Tag.See.Cref(MyAttr.Pattern.Name)} を満たさない場合",
                            }
                        ),
                        SourceTextFormatter.If(
                            IsValidateByteLength(typeInfo),
                            new SourceFormatTarget[]
                            {
                                $"{Sentence.ErrorDesc.OutOfRange($"{Tag.ParamRef("value")} のデータサイズ", Tag.See.Cref(MyAttr.ByteMinLength.Name), Tag.See.Cref(MyAttr.ByteMaxLength.Name))}",
                            }
                        ),
                        SourceTextFormatter.If(
                            IsValidateOutOfRange(typeInfo),
                            new SourceFormatTarget[]
                            {
                                $"{Sentence.ErrorDesc.OutOfRange($"{Tag.ParamRef("value")} の文字列長", Tag.See.Cref(MyAttr.MinLength.Name), Tag.See.Cref(MyAttr.MaxLength.Name))}",
                            }
                        )
                    )
                )
                .AppendPrefixAndSuffixIfNotEmpty(
                    $@"/// <exception cref=""{typeof(ArgumentException).FullName}"">",
                    $"/// </exception>"
                );
        }

        /// <returns>非 <see langword="null"/> チェックソースコード文字列パート</returns>
        private static SourceFormatTargetBlock SourceFormatTargetsValidateNotNull()
            => SourceTextFormatter.Format(
                "",
                new SourceFormatTarget[]
                {
                    $"{{   // Validate NotNull",
                    $"    WodiLib.Sys.ThrowHelper.ValidateArgumentNotNull(value is null, nameof(value));",
                    $"}}",
                }
            );

        /// <returns>非空文字チェックソースコード文字列パート</returns>
        private static SourceFormatTargetBlock SourceFormatTargetsValidateNotEmpty(
            ExtractedTypeInfo typeInfo
        )
            => SourceTextFormatter.If(
                IsValidateEmpty(typeInfo),
                new SourceFormatTarget[]
                {
                    $"{{   // Validate NotEmpty",
                    $@"    if (value.Equals("""")) throw new System.ArgumentException(WodiLib.Sys.ErrorMessage.NotEmpty(nameof(value)));",
                    $"}}",
                }
            );

        /// <returns>文字列パターンチェックソースコード文字列パート</returns>
        private static SourceFormatTargetBlock SourceFormatTargetsValidatePattern(
            ExtractedTypeInfo typeInfo
        )
            => SourceTextFormatter.If(
                IsValidateAnyPattern(typeInfo),
                new SourceFormatTarget[]
                {
                    $"{{   // Validate for Pattern",
                    ($"    var requireRegex = new System.Text.RegularExpressions.Regex({MyAttr.Pattern.Name}, (System.Text.RegularExpressions.RegexOptions) {MyAttr.PatternOption.Name});",
                        IsValidatePattern(typeInfo)),
                    ($@"    if (!requireRegex.IsMatch(value)) throw new System.ArgumentException(WodiLib.Sys.ErrorMessage.StringNotMatchRegex(value, requireRegex));",
                        IsValidatePattern(typeInfo)),
                    ($"    var safetyRegex = new System.Text.RegularExpressions.Regex({MyAttr.SafetyPattern.Name}, (System.Text.RegularExpressions.RegexOptions) {MyAttr.PatternOption.Name});",
                        IsValidateSafetyPattern(typeInfo)),
                    ($"    if (!safetyRegex.IsMatch(value)) WodiLib.Sys.Cmn.WodiLibLogger.GetInstance().Warning(WodiLib.Sys.WarningMessage.NotMatchRegex(value, safetyRegex));",
                        IsValidateSafetyPattern(typeInfo)),
                    $"}}",
                }
            );

        /// <returns>改行チェックソースコード文字列パート</returns>
        private static SourceFormatTargetBlock SourceFormatTargetsValidateNewLine(
            ExtractedTypeInfo typeInfo
        )
            => SourceTextFormatter.If(
                IsValidateNewLine(typeInfo),
                new SourceFormatTarget[]
                {
                    $"{{   // Validate NewLine",
                    $@"    if ( value.Contains(""\n"") || value.Contains(""\r\n"") ) {{ throw new System.ArgumentException(WodiLib.Sys.ErrorMessage.NotNewLine(nameof(value), value)); }}",
                    $"}}",
                }
            );

        /// <returns>バイトサイズチェックソースコード文字列パート</returns>
        private static SourceFormatTargetBlock SourceFormatTargetsValidateByteLength(
            ExtractedTypeInfo typeInfo
        )
            => SourceTextFormatter.If(
                IsValidateByteLength(typeInfo),
                new SourceFormatTarget[]
                {
                    $"{{   // Validate for ByteLength",
                    $@"    var encoding = System.Text.Encoding.GetEncoding(""{typeInfo.GetAttr<string>(MyAttr.ByteLengthEncoding.Name)}"");",
                    $"    var byteLength = encoding.GetByteCount(value);",
                    $@"    if (byteLength < {MyAttr.ByteMinLength.Name} || {MyAttr.ByteMaxLength.Name} < byteLength) throw new System.ArgumentException(WodiLib.Sys.ErrorMessage.ByteLengthRange(nameof(value), {MyAttr.ByteMinLength.Name}, {MyAttr.ByteMaxLength.Name}, byteLength));",
                    $"}}",
                }
            );

        /// <returns>文字列長チェックソースコード文字列パート</returns>
        private static SourceFormatTargetBlock SourceFormatTargetsValidateLength(
            ExtractedTypeInfo typeInfo
        )
            => SourceTextFormatter.If(
                IsValidateLength(typeInfo),
                new SourceFormatTarget[]
                {
                    $"{{   // Validate for Length",
                    $"    var length = value.Length;",
                    $@"    if (length < {MyAttr.MinLength.Name} || {MyAttr.MaxLength.Name} < length) throw new System.ArgumentException(WodiLib.Sys.ErrorMessage.LengthRange(nameof(value), {MyAttr.MinLength.Name}, {MyAttr.MaxLength.Name}, length));",
                    $"}}",
                }
            );

        /// <summary>
        ///     int 文字列を int に変換する。
        /// </summary>
        /// <param name="src">変換対象</param>
        /// <returns>変換結果</returns>
        private static int ToInt32FromIntString(string src)
        {
            return src switch
            {
                "int.MaxValue" => int.MaxValue,
                "int.MinValue" => int.MinValue,
                _ => int.Parse(src),
            };
        }
    }
}
