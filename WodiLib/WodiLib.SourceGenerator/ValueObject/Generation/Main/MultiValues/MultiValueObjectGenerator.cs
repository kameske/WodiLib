// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : MultiValueObjectGenerator.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Collections.Generic;
using System.Linq;
using System.Text;
using WodiLib.SourceGenerator.Core;
using WodiLib.SourceGenerator.Core.Dtos;
using WodiLib.SourceGenerator.Core.SourceAddables.PostInitialize;
using WodiLib.SourceGenerator.Core.SourceBuilder;
using WodiLib.SourceGenerator.Core.Templates.FromAttribute;
using WodiLib.SourceGenerator.ValueObject.Extensions;
using MyAttr =
    WodiLib.SourceGenerator.ValueObject.Generation.PostInitAction.Attributes.MultiValueObjectAttribute;
using static WodiLib.SourceGenerator.Core.SourceBuilder.SourceConstants;

namespace WodiLib.SourceGenerator.ValueObject.Generation.Main.MultiValues
{
    internal class MultiValueObjectGenerator : MainSourceAddableTemplate
    {
        public override InitializeAttributeSourceAddable TargetAttribute => MyAttr.Instance;

        private protected override SourceFormatTargetBlock GenerateTypeDefinitionSource(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            var thisTypeName = typeInfo.ClassName;

            var properties = GetInitializeProperties(typeInfo)
                .ToList();

            return SourceTextFormatter.Format(
                "",
                new SourceFormatTarget[]
                {
                    $"{DefinitionSource(typeInfo)} {thisTypeName}",
                    $"{{",
                },
                SourceTextFormatter.Format(IndentSpace, ConstructorSource(properties, typeInfo)),
                new SourceFormatTarget[]
                {
                    $"}}",
                }
            );
        }

        /// <summary>
        ///     定義宣言部のソースを生成する。
        /// </summary>
        /// <returns>ソースコード文字列</returns>
        private static string DefinitionSource(ExtractedTypeInfo typeInfo)
        {
            var resultBuilder = new StringBuilder();

            var accessibility = typeInfo.AccessibilityText;
            resultBuilder.Append(accessibility);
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
        ///     初期化対象のプロパティ一覧を取得する。
        /// </summary>
        /// <returns></returns>
        private static IEnumerable<ExtractedPropertyInfo> GetInitializeProperties(ExtractedTypeInfo typeInfo)
        {
            // public なプロパティのうち init アクセサを持たないプロパティを対象とする。

            return typeInfo.Properties
                .Where(prop => prop.AccessibilityText == "public" && !prop.IsInitOnly);
        }

        /// <summary>
        ///     コンストラクタ部のソースブロックを生成する。
        /// </summary>
        /// <returns>ソースコード文字列ブロック</returns>
        private static SourceFormatTargetBlock ConstructorSource(
            IEnumerable<ExtractedPropertyInfo> properties,
            ExtractedTypeInfo typeInfo
        )
        {
            var propertyArray = properties.ToArray();

            var typeName = typeInfo.Name;
            var argsDocComments = propertyArray.Select(prop =>
                $"/// {Tag.Param(prop.Name.ToLowerFirstChar(), Tag.See.Cref(prop.Name))}"
            );
            var argsCode = string.Join(
                ",",
                propertyArray.Select(prop => $"{prop.TypeFullName} {prop.Name.ToLowerFirstChar()}")
            );
            var validateNullArgCodes = propertyArray.Where(prop => prop.IsTypeKindClass)
                .Select(prop =>
                    $"{__}WodiLib.Sys.ThrowHelper.ValidateArgumentNotNull({prop.Name.ToLowerFirstChar()} is null, nameof({prop.Name.ToLowerFirstChar()}));"
                );
            var propertySetCodes = propertyArray.Select(prop => $"{__}{prop.Name} = {prop.Name.ToLowerFirstChar()};");

            return SourceTextFormatter.Format(
                "",
                new SourceFormatTarget[]
                {
                    $"/// <summary>",
                    $"/// {__}コンストラクタ",
                    $"/// </summary>",
                },
                new SourceFormatTargetBlock(argsDocComments.ToArray()),
                new SourceFormatTarget[]
                {
                    $"public {typeName}({argsCode}) {{",
                },
                new SourceFormatTargetBlock(validateNullArgCodes.ToArray()),
                new SourceFormatTargetBlock(propertySetCodes.ToArray()),
                new SourceFormatTarget[]
                {
                    $"}}",
                }
            );
        }

        private MultiValueObjectGenerator()
        {
        }

        public static MultiValueObjectGenerator Instance { get; } = new();
    }
}
