// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : PartialClassGenerator.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Linq;
using WodiLib.SourceGenerator.Core;
using WodiLib.SourceGenerator.Core.Dtos;
using WodiLib.SourceGenerator.Core.SourceAddables.PostInitialize;
using WodiLib.SourceGenerator.Core.SourceBuilder;
using WodiLib.SourceGenerator.Core.Templates.FromAttribute;
using WodiLib.SourceGenerator.TemplateEngine.Generation.PostInitAction.Attributes;
using static WodiLib.SourceGenerator.Core.SourceBuilder.SourceConstants;

namespace WodiLib.SourceGenerator.TemplateEngine.Generation.Main
{
    internal class PartialClassGenerator : MainSourceAddableTemplate
    {
        public override InitializeAttributeSourceAddable TargetAttribute => TemplateContextAttribute.Instance;

        public override IReadOnlyList<AttributePropertySpec> AttributePropertySpecs { get; } =
            new[]
            {
                AttributePropertySpec.Simple<string>(TemplateContextAttribute.ClassBodyTemplateLiteral.Name),
                AttributePropertySpec.Array(TemplateContextAttribute.Args.Name),
            };

        private protected override SourceFormatTargetBlock GenerateTypeDefinitionSource(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            var className = typeInfo.Name;
            var accessibility = typeInfo.AccessibilityText;

            return SourceTextFormatter.Format(
                "",
                new[]
                {
                    $"{accessibility} partial class {className} {{",
                },
                SourceTextFormatter.Format(
                    $"{__}",
                    ReplaceClassBodyTemplateLiteral(typeInfo)
                ),
                new[]
                {
                    $"}}",
                }
            );
        }

        private static string[] ReplaceClassBodyTemplateLiteral(ExtractedTypeInfo typeInfo)
        {
            var templateLiteral = typeInfo.GetAttr<string>(TemplateContextAttribute.ClassBodyTemplateLiteral.Name)!;
            var args = typeInfo.GetAttrArray(TemplateContextAttribute.Args.Name)
                       ?? Array.Empty<string>();

            var result = args.Aggregate(
                templateLiteral,
                (current, kv) =>
                {
                    var split = kv.Split('=');
                    var key = $"#{split[0]}#";
                    var value = split[1];

                    return current.Replace(key, value);
                }
            );

            return result.Split('\n');
        }

        private PartialClassGenerator()
        {
        }

        public static PartialClassGenerator Instance { get; } = new();
    }
}
