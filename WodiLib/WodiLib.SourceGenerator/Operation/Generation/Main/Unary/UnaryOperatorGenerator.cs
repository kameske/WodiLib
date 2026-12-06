// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : UnaryOperatorGenerator.cs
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
    WodiLib.SourceGenerator.Operation.Generation.PostInitAction.Attributes.UnaryOperateAttribute;
using static WodiLib.SourceGenerator.Core.SourceBuilder.SourceConstants;

namespace WodiLib.SourceGenerator.Operation.Generation.Main.Unary
{
    internal class UnaryOperatorGenerator : MainSourceAddableTemplate
    {
        public override InitializeAttributeSourceAddable TargetAttribute => MyAttr.Instance;

        public override IReadOnlyList<AttributePropertySpec> AttributePropertySpecs { get; } =
            new[]
            {
                AttributePropertySpec.Simple<int>(MyAttr.Operation.Name),
                AttributePropertySpec.TypeSymbol(MyAttr.InnerCastType.Name),
                AttributePropertySpec.Simple<int>(MyAttr.ReturnCodeType.Name),
            };

        /// <inheritDoc/>
        private protected override string HintName(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            var operationCode = typeInfo.GetAttr<int?>(MyAttr.Operation.Name);

            var operationCodeHex = $"{operationCode:X}";

            return $"{typeInfo.FullName.CompressNameSpace()}.UnaryOperation0x{operationCodeHex}";
        }

        private protected override SourceFormatTargetBlock GenerateTypeDefinitionSource(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            var thisTypeName = typeInfo.ClassName;

            var operation = typeInfo.GetAttr<int?>(MyAttr.Operation.Name).ToString();
            var innerCastType = typeInfo.GetAttr<string>(MyAttr.InnerCastType.Name)!;
            var returnTypeCode = typeInfo.GetAttr<int?>(MyAttr.ReturnCodeType.Name) ?? 0;

            var codeMaker = new OperationCodeMaker(thisTypeName, innerCastType, returnTypeCode);

            return SourceTextFormatter.Format(
                "",
                new SourceFormatTarget[]
                {
                    $"{DefinitionSource(typeInfo)} {thisTypeName}",
                    $"{{",
                },
                SourceTextFormatter.Format(IndentSpace, OperationBlock(codeMaker, operation)),
                new SourceFormatTarget[]
                {
                    $"}}",
                }
            );
        }

        /// <summary>
        ///     定義宣言部のソースを生成する。
        /// </summary>
        /// <param name="typeInfo">型情報</param>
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
                            ("++", UnaryOperationType.CanIncrease),
                            ("--", UnaryOperationType.CanDecrease),
                            ("~", UnaryOperationType.CanComplement),
                        }.Where(param => param.determineMake(operationCode))
                        .Select(param => codeMaker.MakeSourceFormatTargetUnaryOperator(param.ope))
                        .ToArray()
                )
                .TrimLastEmptyLine();

        private UnaryOperatorGenerator()
        {
        }

        public static UnaryOperatorGenerator Instance { get; } = new();
    }
}
