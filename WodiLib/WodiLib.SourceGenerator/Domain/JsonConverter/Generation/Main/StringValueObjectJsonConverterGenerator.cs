// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : StringValueObjectJsonConverterGenerator.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using WodiLib.SourceGenerator.Core;
using WodiLib.SourceGenerator.Core.Dtos;
using WodiLib.SourceGenerator.Core.SourceAddables.PostInitialize;
using WodiLib.SourceGenerator.Core.SourceBuilder;
using WodiLib.SourceGenerator.Core.Templates.FromAttribute;
using WodiLib.SourceGenerator.Domain.JsonConverter.Generation.PostInitAction.Attributes;
using static WodiLib.SourceGenerator.Core.SourceBuilder.SourceConstants;

namespace WodiLib.SourceGenerator.Domain.JsonConverter.Generation.Main
{
    internal class StringValueObjectJsonConverterGenerator : MainSourceAddableTemplate
    {
        public override InitializeAttributeSourceAddable TargetAttribute
            => StringValueObjectJsonConvertAttribute.Instance;

        private protected override SourceFormatTargetBlock GenerateTImportUsingSource(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            return SourceTextFormatter.Format(
                "",
                new[]
                {
                    "using System;",
                    "using System.Linq;",
                    "using System.Text.Json;",
                    "using System.Text.Json.Serialization;",
                }
            );
        }

        private protected override SourceFormatTargetBlock GenerateTypeDefinitionSource(
            ExtractedTypeInfo typeInfo,
            ILogger logger
        )
        {
            var accessibility = typeInfo.AccessibilityText;
            var stringValueObjectClassName = typeInfo.Name;
            var converterClassName = $"{stringValueObjectClassName}JsonConverter";
            var classOrRecordOrStruct = typeInfo.ClassOrRecordOrStruct;

            return SourceTextFormatter.Format(
                "",
                new[]
                {
                    $"[JsonConverter(typeof({converterClassName}))]",
                    $"{accessibility} partial {classOrRecordOrStruct} {stringValueObjectClassName}{{}}",
                    $"/// <summary>",
                    $"/// {__}<see cref=\"{stringValueObjectClassName}\"/> インスタンスのJSONシリアライズ/デシリアライズクラス",
                    $"/// </summary>",
                    $"{accessibility} class {converterClassName} : JsonConverter<{stringValueObjectClassName}>{{",
                },
                SourceTextFormatter.Format(
                    __,
                    new[]
                    {
                        $"/// <inheritdoc/>",
                        $"public override {stringValueObjectClassName}? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)",
                        $"{{",
                        $"{__}var rawValue = reader.GetString();",
                        $"{__}if (rawValue is null) return null;",
                        $"{__}return new {stringValueObjectClassName}(rawValue);",
                        $"}}",
                        $"/// <inheritdoc/>",
                        $"public override void Write(Utf8JsonWriter writer, {stringValueObjectClassName}? value, JsonSerializerOptions options)",
                        $"{{",
                        $"{__}if (value is null) {{",
                        $"{__}{__}writer.WriteNullValue();",
                        $"{__}{__}return;",
                        $"{__}}}",
                        $"{__}writer.WriteStringValue(value.RawValue);",
                        $"}}",
                    }
                ),
                new[]
                {
                    $"}}",
                }
            );
        }

        private StringValueObjectJsonConverterGenerator()
        {
        }

        public static StringValueObjectJsonConverterGenerator Instance { get; } = new();
    }
}
