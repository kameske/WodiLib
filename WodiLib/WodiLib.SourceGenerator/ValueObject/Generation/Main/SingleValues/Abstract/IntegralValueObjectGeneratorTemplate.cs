// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : IntegralValueObjectGeneratorTemplate.cs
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
using WodiLib.SourceGenerator.ValueObject.Generation.Helper;
using WodiLib.SourceGenerator.ValueObject.Generation.PostInitAction.Attributes.Abstract;
using WodiLib.SourceGenerator.ValueObject.Generation.PostInitAction.Enums;
using MyAttr =
    WodiLib.SourceGenerator.ValueObject.Generation.PostInitAction.Attributes.Abstract.
    IntegralNumericValueObjectAttribute;
using static WodiLib.SourceGenerator.Core.SourceBuilder.SourceConstants;

namespace WodiLib.SourceGenerator.ValueObject.Generation.Main.SingleValues.Abstract
{
    /// <summary>
    ///     数値単一値オブジェクトジェネレータのテンプレートクラス
    /// </summary>
    internal abstract class IntegralValueObjectGeneratorTemplate : SingleValueObjectGeneratorTemplate
    {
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
                // IntegralValueObject specific
                AttributePropertySpec.Recursive<bool?>(MyAttr.IsUseBasicFormattable.Name),
                AttributePropertySpec.Recursive<int?>(MyAttr.Operations.Name),
                AttributePropertySpec.Recursive<int?>(MyAttr.MaxValue.Name),
                AttributePropertySpec.Recursive<int?>(MyAttr.MinValue.Name),
                AttributePropertySpec.Recursive<int?>(MyAttr.SafetyMaxValue.Name),
                AttributePropertySpec.Recursive<int?>(MyAttr.SafetyMinValue.Name),
                AttributePropertySpec.RecursiveArray(MyAttr.AddAndSubtractTypes.Name),
                AttributePropertySpec.RecursiveArray(MyAttr.MultipleAndDivideOtherTypes.Name),
                AttributePropertySpec.RecursiveArray(MyAttr.CompareOtherTypes.Name),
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
                // IntegralValueObject specific
                new PreComputedFlag(
                    "IsParentImplements_MaxValue",
                    (typeSymbol, attrData) =>
                        typeSymbol.IsParentImplementsPropertyRecursive(MyAttr.MaxValue, attrData)
                ),
                new PreComputedFlag(
                    "IsParentImplements_MinValue",
                    (typeSymbol, attrData) =>
                        typeSymbol.IsParentImplementsPropertyRecursive(MyAttr.MinValue, attrData)
                ),
                new PreComputedFlag(
                    "IsParentImplements_SafetyMaxValue",
                    (typeSymbol, attrData) =>
                        typeSymbol.IsParentImplementsPropertyRecursive(MyAttr.SafetyMaxValue, attrData)
                ),
                new PreComputedFlag(
                    "IsParentImplements_SafetyMinValue",
                    (typeSymbol, attrData) =>
                        typeSymbol.IsParentImplementsPropertyRecursive(MyAttr.SafetyMinValue, attrData)
                ),
                new PreComputedFlag(
                    "Parent_Operations",
                    (_, attrData) =>
                        attrData.GetParentPropertyDataRecursive<int?>(MyAttr.Operations.Name)
                ),
            };

        /// <inheritdoc/>
        private protected override bool IsImplementEquatable(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
            => !typeInfo.IsRecord;

        /// <inheritdoc/>
        private protected sealed override bool IsImplementFormattable(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
            => typeInfo.GetAttr<bool?>(MyAttr.IsUseBasicFormattable.Name) ?? false;

        private protected sealed override bool ParentIsImplementFormattable(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
            => typeInfo.IsExtended;

        /// <inheritdoc/>
        private protected sealed override bool ParentIsImplementComparable(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
            => IntegralNumericOperation.CanCompare(
                typeInfo.GetAttr<int?>("Parent_Operations")?.ToString()
            );

        /// <inheritdoc/>
        private protected override SourceFormatTargetBlock SourceFormatTargetsPublicStaticProperties(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            var isValidateRange = IsValidateRange(typeInfo);
            var isValidateSafetyRange = IsValidateSafetyRange(
                typeInfo
            );

            if (!isValidateRange && !isValidateSafetyRange) return Array.Empty<SourceFormatTarget>();

            var isNewMaxMinValue = (typeInfo.GetAttr<bool>("IsParentImplements_MaxValue"))
                                   || (typeInfo.GetAttr<bool>("IsParentImplements_MinValue"));
            var isNewSafetyMaxMinValue =
                (typeInfo.GetAttr<bool>("IsParentImplements_SafetyMaxValue"))
                || (typeInfo.GetAttr<bool>("IsParentImplements_SafetyMinValue"));

            return SourceTextFormatter.Format(
                "",
                SourceTextFormatter.If(
                    isValidateRange,
                    SourceFormatTargetHelper.SourceFormatTargetsClassConstant_Numeric(
                        MyAttr.MaxValue,
                        typeInfo,
                        isOverwrittenProperty: isNewMaxMinValue
                    ),
                    SourceFormatTargetHelper.SourceFormatTargetsClassConstant_Numeric(
                        MyAttr.MinValue,
                        typeInfo,
                        isOverwrittenProperty: isNewMaxMinValue
                    )
                ),
                SourceTextFormatter.If(
                    isValidateSafetyRange,
                    SourceFormatTargetHelper.SourceFormatTargetsClassConstant_Numeric(
                        MyAttr.SafetyMaxValue,
                        typeInfo,
                        isOverwrittenProperty: isNewSafetyMaxMinValue
                    ),
                    SourceFormatTargetHelper.SourceFormatTargetsClassConstant_Numeric(
                        MyAttr.SafetyMinValue,
                        typeInfo,
                        isOverwrittenProperty: isNewSafetyMaxMinValue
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
            if (!IsValidateRange(typeInfo))
                return Array.Empty<SourceFormatTarget>();

            return SourceTextFormatter.Format(
                "",
                new SourceFormatTarget[]
                {
                    $@"/// <exception cref=""{typeof(ArgumentOutOfRangeException).FullName}"">",
                    $@"/// {__}<paramref name=""value""/> が <see cref=""{MyAttr.MinValue.Name}""/> 未満または <see cref=""{MyAttr.MaxValue.Name}""/> を超える場合。",
                    $"/// </exception>",
                }
            );
        }

        /// <inheritdoc/>
        private protected override SourceFormatTargetBlock SourceFormatTargetsConstructorBody(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
            => SourceTextFormatter.Format(
                "",
                SourceTextFormatter.If(
                    IsValidateRange(typeInfo),
                    new SourceFormatTarget[]
                    {
                        $"{{   // value range",
                        $"{__}WodiLib.Sys.ThrowHelper.ValidateArgumentValueRange(value < {MyAttr.MinValue.Name} || {MyAttr.MaxValue.Name} < value, nameof(value), value, {MyAttr.MinValue.Name}, {MyAttr.MaxValue.Name});",
                        $"}}",
                    }
                ),
                SourceTextFormatter.If(
                    IsValidateSafetyRange(typeInfo),
                    new SourceFormatTarget[]
                    {
                        $"{{   // safety value range",
                        $"{__}if (value < {MyAttr.SafetyMinValue.Name} || {MyAttr.SafetyMaxValue.Name} < value) WodiLib.Sys.Cmn.WodiLibLogger.GetInstance().Warning(WodiLib.Sys.WarningMessage.OutOfRange(nameof(value), {MyAttr.SafetyMinValue.Name}, {MyAttr.SafetyMaxValue.Name}, value));",
                        $"}}",
                    }
                ),
                SourceTextFormatter.If(
                    // Rootクラスのみ
                    !typeInfo.IsExtended,
                    new SourceFormatTarget[]
                    {
                        // DoConstructorExpansion メソッドで RawValue を更新する可能性があるので RawValue の初期化を先に行う
                        $"{typeInfo.GetAttr<string>(SingleValueObjectAttribute.PropertyName.Name)} = value;",
                    }
                ),
                new[]
                {
                    $"DoConstructorExpansion(value);",
                }
            );

        /// <inheritdoc/>
        private protected sealed override SourceFormatTargetBlock SourceFormatTargetsExtendBody(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            var fullName = typeInfo.FullName;

            var operations = typeInfo.GetAttr<int?>(MyAttr.Operations.Name).ToString();
            var canIncreaseAndDecrease = IntegralNumericOperation.CanIncreaseAndDecrease(operations);
            var addAndSubtractableTypes = AddAndSubtractableTypes(
                    typeInfo,
                    fullName
                )
                .ToArray();
            var multipleAndDividableTypes = MultipleAndDividableTypes(
                    typeInfo,
                    fullName
                )
                .ToArray();
            var canModulo = IntegralNumericOperation.CanModulo(operations);
            var canComplement = IntegralNumericOperation.CanComplement(operations);
            var canShift = IntegralNumericOperation.CanShift(operations);
            var canAnd = IntegralNumericOperation.CanAnd(operations);
            var canOr = IntegralNumericOperation.CanOr(operations);
            var canXor = IntegralNumericOperation.CanXor(operations);
            var comparableTypes = ComparableTypes(
                    typeInfo,
                    fullName
                )
                .ToArray();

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
                operationOverloadCodeMaker.UnaryOperatorIncrement(canIncreaseAndDecrease),
                operationOverloadCodeMaker.UnaryOperatorDecrement(canIncreaseAndDecrease),
                operationOverloadCodeMaker.BinaryOperatorNewInstance("+", addAndSubtractableTypes, true),
                operationOverloadCodeMaker.BinaryOperatorNewInstance("-", addAndSubtractableTypes, true),
                operationOverloadCodeMaker.BinaryOperatorNewInstance("*", multipleAndDividableTypes, true),
                operationOverloadCodeMaker.BinaryOperatorNewInstance("/", multipleAndDividableTypes, true),
                operationOverloadCodeMaker.BinaryOperatorNewInstance("%", new[] { "int" }, canModulo),
                operationOverloadCodeMaker.UnaryOperatorComplement(canComplement),
                operationOverloadCodeMaker.BinaryOperatorNewInstanceByInt("<<", canShift),
                operationOverloadCodeMaker.BinaryOperatorNewInstanceByInt(">>", canShift),
                operationOverloadCodeMaker.BinaryOperatorNewInstanceBySameClass("&", canAnd),
                operationOverloadCodeMaker.BinaryOperatorNewInstanceBySameClass("|", canOr),
                operationOverloadCodeMaker.BinaryOperatorNewInstanceBySameClass("^", canXor),
                operationOverloadCodeMaker.BinaryOperatorBool("<", comparableTypes, true),
                operationOverloadCodeMaker.BinaryOperatorBool("<=", comparableTypes, true),
                operationOverloadCodeMaker.BinaryOperatorBool(">=", comparableTypes, true),
                operationOverloadCodeMaker.BinaryOperatorBool(">", comparableTypes, true),
                new SourceFormatTarget[]
                {
                    $"partial void DoConstructorExpansion({WrapType} value);",
                }
            );
        }

        /// <returns>範囲チェックを行う場合 <see langword="true"/> </returns>
        private bool IsValidateRange(
            ExtractedTypeInfo typeInfo
        )
        {
            var settedMinValue = typeInfo.GetAttr<int?>(MyAttr.MinValue.Name).ToString();
            var settedMaxValue = typeInfo.GetAttr<int?>(MyAttr.MaxValue.Name).ToString();
            var defaultMinValue = ToInt32FromIntString(GetMinDefaultValue()).ToString();
            var defaultMaxValue = ToInt32FromIntString(GetMaxDefaultValue()).ToString();

            return settedMinValue != defaultMinValue
                   || settedMaxValue != defaultMaxValue;
        }

        private protected abstract string GetMinDefaultValue();
        private protected abstract string GetMaxDefaultValue();

        /// <returns>安全範囲チェックを行う場合 <see langword="true"/> </returns>
        private bool IsValidateSafetyRange(
            ExtractedTypeInfo typeInfo
        )
        {
            var settedMinValue =
                typeInfo.GetAttr<int?>(MyAttr.SafetyMinValue.Name).ToString();
            var settedMaxValue =
                typeInfo.GetAttr<int?>(MyAttr.SafetyMaxValue.Name).ToString();
            var defaultMinValue = ToInt32FromIntString(GetSafetyMinDefaultValue()).ToString();
            var defaultMaxValue = ToInt32FromIntString(GetSafetyMaxDefaultValue()).ToString();

            return settedMinValue != defaultMinValue
                   || settedMaxValue != defaultMaxValue;
        }

        private protected abstract string GetSafetyMinDefaultValue();
        private protected abstract string GetSafetyMaxDefaultValue();

        /// <returns>加減算可能な右項型の一覧</returns>
        private static IEnumerable<string> AddAndSubtractableTypes(
            ExtractedTypeInfo typeInfo,
            string fullName
        )
            => OperationRightTypes(
                typeInfo,
                fullName,
                IntegralNumericOperation.CanAddAndSubtract,
                MyAttr.AddAndSubtractTypes.Name
            );

        /// <returns>乗除算可能な右項型の一覧</returns>
        private static IEnumerable<string> MultipleAndDividableTypes(
            ExtractedTypeInfo typeInfo,
            string fullName
        )
            => OperationRightTypes(
                typeInfo,
                fullName,
                IntegralNumericOperation.CanMultipleAndDivide,
                MyAttr.MultipleAndDivideOtherTypes.Name
            );

        /// <returns>比較可能な右項型の一覧</returns>
        private static IEnumerable<string> ComparableTypes(
            ExtractedTypeInfo typeInfo,
            string fullName
        )
            => OperationRightTypes(
                typeInfo,
                fullName,
                IntegralNumericOperation.CanCompare,
                MyAttr.CompareOtherTypes.Name
            );

        /// <returns>演算可能な右項型の一覧</returns>
        private static IEnumerable<string> OperationRightTypes(
            ExtractedTypeInfo typeInfo,
            string fullName,
            Func<string, bool> funcOperateSameType,
            string getTypesPropertyName
        )
        {
            var operateSameType = funcOperateSameType(
                (typeInfo.GetAttr<int?>(MyAttr.Operations.Name) ?? 0).ToString()
            );
            var typedConstantList = typeInfo.GetAttrArray(getTypesPropertyName);
            if (!operateSameType && (typedConstantList is null || typedConstantList.Length == 0))
                return Array.Empty<string>();

            var result = new List<string>();
            if (typedConstantList is not null)
            {
                result.AddRange(typedConstantList);
            }

            if (operateSameType && !result.Contains(fullName))
            {
                result = new[] { fullName }.Concat(result).ToList();
            }

            return result;
        }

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
                "byte.MaxValue" => byte.MaxValue,
                "byte.MinValue" => byte.MinValue,
                _ => int.Parse(src),
            };
        }
    }
}
