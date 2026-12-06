// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : MainSourceAddableTemplate.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using WodiLib.SourceGenerator.Core.Constants;
using WodiLib.SourceGenerator.Core.Dtos;
using WodiLib.SourceGenerator.Core.Extensions;
using WodiLib.SourceGenerator.Core.SourceAddables.PostInitialize;
using WodiLib.SourceGenerator.Core.SourceBuilder;

namespace WodiLib.SourceGenerator.Core.Templates.FromAttribute
{
    internal abstract class MainSourceAddableTemplate : IMainSourceAddable
    {
        public string TargetAttributeFullName => TargetAttribute.TypeFullName;

        public abstract InitializeAttributeSourceAddable TargetAttribute { get; }

        public virtual IReadOnlyList<AttributePropertySpec> AttributePropertySpecs { get; }
            = Array.Empty<AttributePropertySpec>();

        public virtual IReadOnlyList<PreComputedFlag> PreComputedFlags { get; }
            = Array.Empty<PreComputedFlag>();

        private int cnt = 0;

        public void EmitGeneratedSource(
            SourceProductionContext context,
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            try
            {
                var hintName = HintName(typeInfo, logger);
                try
                {
                    var codeBlock = GenerateSourceCode(typeInfo, logger);
                    if (hintName == "") hintName = $"ERROR_{GetHashCode()}_{cnt++}_EmptyHintName";
                    if (codeBlock == "") codeBlock = "empty codeBlock";
                    context.AddSource(hintName, codeBlock);
                }
                catch (Exception ex)
                {
                    if (hintName == "") hintName = $"ERROR_{GetHashCode()}_{cnt++}_CodeBlockError";
                    context.AddSource(hintName, ex.ToString());
                }
            }
            catch (Exception ex)
            {
                context.AddSource($"ERROR_{GetHashCode()}_{cnt++}_HintNameError", ex.ToString());
                logger.AppendLine(ex.ToString());
            }
        }

        private protected virtual string HintName(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
            => typeInfo.FullName.ReplaceAngleBracketsToUnderscore();

        #region SourceCode

        private protected string GenerateSourceCode(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            try
            {
                return SourceTextFormatter.Format(
                    GenerateTImportUsingSource(typeInfo, logger),
                    $"namespace {typeInfo.Namespace}",
                    $"{{",
                    SourceTextFormatter.Format(
                        SourceConstants.IndentSpace,
                        GenerateBodyWithPartialOuter(typeInfo, logger)
                    ),
                    $"}}"
                );
            }
            catch (Exception ex)
            {
                return string.Join(StringConstants.NewLine, ex.Message, ex.StackTrace);
            }
        }

        /// <summary>
        ///     外部クラスの定義で包んだ対象クラス本体のソースコードを生成する。
        /// </summary>
        /// <returns>ソース文字列</returns>
        private SourceFormatTargetBlock GenerateBodyWithPartialOuter(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            var nextIndentSpaces = "";

            if (typeInfo.OuterTypes.IsDefaultOrEmpty)
            {
                return GenerateTypeDefinitionSource(
                    typeInfo,
                    nextIndentSpaces,
                    logger
                );
            }

            // Outer Class あり
            var forwardLines = new List<List<string>>();
            var backLines = new List<List<string>>();

            foreach (var outerType in typeInfo.OuterTypes)
            {
                forwardLines.ForEach(line => line.Insert(0, SourceConstants.IndentSpace));
                backLines.ForEach(line => line.Insert(0, SourceConstants.IndentSpace));
                nextIndentSpaces += SourceConstants.IndentSpace;

                var outerTypeDefinitionPart = GeneratePartialOuterTypeDefinitionPart(outerType);

                forwardLines.Insert(0, new List<string> { $"{outerTypeDefinitionPart} {{" });
                backLines.Insert(0, new List<string> { $"}}" });
            }

            var myTypeDefinitionSource = GenerateTypeDefinitionSource(
                typeInfo,
                nextIndentSpaces,
                logger
            );

            var forwardCode = string.Join(StringConstants.NewLine, forwardLines.Select(line => string.Join("", line)));
            var backCode = string.Join(StringConstants.NewLine, backLines.Select(line => string.Join("", line)));

            return new SourceFormatTargetBlock(
                new SourceFormatTargetBlock(forwardCode).Concat(myTypeDefinitionSource)
                    .Concat(new SourceFormatTargetBlock(backCode))
            );
        }

        /// <summary>
        ///     外部クラスの partial 定義ソース部分を生成する。
        /// </summary>
        /// <returns>クラス定義開部</returns>
        private static string GeneratePartialOuterTypeDefinitionPart(
            ExtractedOuterTypeInfo outerType
        )
        {
            var resultBuilder = new StringBuilder();

            resultBuilder.Append(outerType.AccessibilityText);

            if (outerType.IsAbstract)
            {
                resultBuilder.Append(" abstract");
            }

            resultBuilder.Append(" partial ");

            var objTypeText = outerType.TypeKind switch
            {
                TypeKindValue.Class => outerType.IsRecord
                    ? "record "
                    : "class ",
                TypeKindValue.Struct => "struct ",
                TypeKindValue.Interface => "interface ",
                _ => throw new InvalidOperationException($"Unknown TypeKind. typeKind: ({outerType.TypeKind})"),
            };
            resultBuilder.Append(objTypeText);

            resultBuilder.Append(outerType.Name);

            return resultBuilder.ToString();
        }

        /// <summary>
        ///     タイプ定義宣言部のソースコード出力
        /// </summary>
        /// <param name="typeInfo">型情報</param>
        /// <param name="indentSpaces">インデント用スペース文字列</param>
        /// <param name="logger">ロガー</param>
        /// <returns>ソースコード文字列情報</returns>
        private SourceFormatTargetBlock GenerateTypeDefinitionSource(
            ExtractedTypeInfo typeInfo,
            string indentSpaces,
            ILogger logger
        )
            => SourceTextFormatter.Format(
                indentSpaces,
                GenerateTypeDefinitionSource(typeInfo, logger)
            );

        /// <summary>
        ///     using 部分のソースコード出力
        /// </summary>
        /// <param name="typeInfo">型情報</param>
        /// <param name="logger">ロガー</param>
        /// <returns>ソースコード文字列情報</returns>
        private protected virtual SourceFormatTargetBlock GenerateTImportUsingSource(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        ) => SourceFormatTargetBlock.Empty;

        /// <summary>
        ///     タイプ定義宣言部のソースコード出力
        /// </summary>
        /// <param name="typeInfo">型情報</param>
        /// <param name="logger">ロガー</param>
        /// <returns>ソースコード文字列情報</returns>
        private protected abstract SourceFormatTargetBlock GenerateTypeDefinitionSource(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        );

        #endregion
    }
}
