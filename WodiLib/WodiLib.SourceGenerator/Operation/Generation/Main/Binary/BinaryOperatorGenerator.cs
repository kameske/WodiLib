// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : BinaryOperatorGenerator.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WodiLib.SourceGenerator.Core;
using WodiLib.SourceGenerator.Core.Dtos;
using WodiLib.SourceGenerator.Core.Extensions;
using WodiLib.SourceGenerator.Core.SourceAddables.PostInitialize;
using WodiLib.SourceGenerator.Core.SourceBuilder;
using WodiLib.SourceGenerator.Core.Templates.FromAttribute;
using WodiLib.SourceGenerator.Operation.Generation.PostInitAction.Enums;
using MyAttr =
    WodiLib.SourceGenerator.Operation.Generation.PostInitAction.Attributes.BinaryOperateAttribute;

namespace WodiLib.SourceGenerator.Operation.Generation.Main.Binary
{
    internal class BinaryOperatorGenerator : MainSourceAddableTemplate
    {
        public override InitializeAttributeSourceAddable TargetAttribute => MyAttr.Instance;

        public override IReadOnlyList<AttributePropertySpec> AttributePropertySpecs { get; } =
            new[]
            {
                AttributePropertySpec.Array(MyAttr.OtherTypes.Name),
                AttributePropertySpec.Simple<int>(MyAttr.Operation.Name),
                AttributePropertySpec.Simple<int>(MyAttr.OtherPosition.Name),
                AttributePropertySpec.TypeSymbol(MyAttr.InnerCastType.Name),
                AttributePropertySpec.TypeSymbol(MyAttr.ReturnType.Name),
                AttributePropertySpec.Simple<int>(MyAttr.ReturnCodeType.Name),
            };

        private protected override string HintName(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            var otherTypesChars = typeInfo.GetAttrArray(MyAttr.OtherTypes.Name)
                                      ?
                                      .SelectMany(type => type.ToArray())
                                  ?? Array.Empty<char>();
            var operation = typeInfo.GetAttr<int?>(MyAttr.Operation.Name);
            var isLeft = typeInfo.GetAttr<int?>(MyAttr.OtherPosition.Name)
                         == BinaryOperateOtherPosition.Code_Left;

            var bytes = new byte[4];
            var idx = 0;
            foreach (var c in otherTypesChars)
            {
                bytes[idx % 4] ^= (byte)c;
                idx++;
            }

            var otherTypesCode = BitConverter.ToInt32(bytes, 0);

            var operationCodeHex = $"{operation:X}";

            var toFrom = isLeft
                ? "to"
                : "from";

            return
                $"{typeInfo.FullName.CompressNameSpace()}.BinaryOperation0x{operationCodeHex}_{toFrom}_{otherTypesCode}";
        }

        private protected override SourceFormatTargetBlock GenerateTypeDefinitionSource(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            var thisTypeName = typeInfo.ClassName;

            var operation = typeInfo.GetAttr<int?>(MyAttr.Operation.Name).ToString();
            var otherTypes = typeInfo.GetAttrArray(MyAttr.OtherTypes.Name)!;
            var innerCastType = typeInfo.GetAttr<string>(MyAttr.InnerCastType.Name)!;
            var returnType = typeInfo.GetAttr<string>(MyAttr.ReturnType.Name)!;
            var targetClassIsLeft = typeInfo.GetAttr<int?>(MyAttr.OtherPosition.Name)
                                    == BinaryOperateOtherPosition.Code_Right;
            var returnTypeCode = typeInfo.GetAttr<int?>(MyAttr.ReturnCodeType.Name) ?? 0;

            var codeMaker =
                new OperationCodeMaker(
                    thisTypeName,
                    otherTypes,
                    innerCastType,
                    returnType,
                    targetClassIsLeft,
                    returnTypeCode
                );
            return SourceTextFormatter.Format(
                new SourceFormatTarget[]
                {
                    $"{DefinitionSource(typeInfo)} {thisTypeName}",
                    $"{{",
                },
                SourceTextFormatter.Format(SourceConstants.IndentSpace, OperationBlock(codeMaker, operation)),
                new SourceFormatTarget[]
                {
                    $"}}",
                }
            );
        }

        /// <summary>
        ///     定義宣言部のソースを生成する。
        /// </summary>
        /// <param name="typeInfo">型定義情報</param>
        /// <returns>ソースコード文字列</returns>
        private static string DefinitionSource(ExtractedTypeInfo typeInfo)
        {
            var resultBuilder = new StringBuilder();

            resultBuilder.Append(typeInfo.AccessibilityText);
            resultBuilder.Append(" partial ");

            if (typeInfo.IsRecord)
            {
                resultBuilder.Append("record");
            }
            else if (typeInfo.TypeKind == TypeKindValue.Class)
            {
                resultBuilder.Append("class");
            }
            else
            {
                resultBuilder.Append("struct");
            }

            return resultBuilder.ToString();
        }

        /// <summary>
        ///     演算子オーバーロードソースコードブロックを生成する。
        /// </summary>
        /// <param name="codeMaker">演算子オーバーロードコード生成処理</param>
        /// <param name="operationCode">オーバーロードする演算子フラグ文字列</param>
        /// <returns></returns>
        private static SourceFormatTargetBlock OperationBlock(OperationCodeMaker codeMaker, string operationCode)
            => SourceFormatTargetBlock.Merge(
                    new (string ope, Func<string, bool> determineMake)[]
                        {
                            ("+", BinaryOperationType.CanAdd),
                            ("-", BinaryOperationType.CanSubtract),
                            ("*", BinaryOperationType.CanMultiple),
                            ("/", BinaryOperationType.CanDivide),
                            ("%", BinaryOperationType.CanModulo),
                            ("&", BinaryOperationType.CanAnd),
                            ("|", BinaryOperationType.CanOr),
                            ("^", BinaryOperationType.CanXor),
                        }.Where(param => param.determineMake(operationCode))
                        .Select(param => codeMaker.MakeSourceFormatTargetBinaryOperator(param.ope))
                        .ToArray()
                )
                .TrimLastEmptyLine();

        private BinaryOperatorGenerator()
        {
        }

        public static BinaryOperatorGenerator Instance { get; } = new();
    }
}
