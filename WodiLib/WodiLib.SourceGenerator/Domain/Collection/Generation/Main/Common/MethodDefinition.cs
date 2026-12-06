// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : MethodDefinition.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Linq;

namespace WodiLib.SourceGenerator.Domain.Collection.Generation.Main.Common
{
    /// <summary>
    ///     メソッド定義情報クラス
    /// </summary>
    internal class MethodDefinition
    {
        public string[] ImplementationCode => new StringList()
            .AppendLine(DocComment)
            .AppendLine(PreservedAttributes)
            .Append(
                $"{accessibility} {ReturnTypeName}{NullableMark} {Name}{TypeParamDefinition}({ArgTypeAndNamesDefinition})"
            )
            .Append(MethodBody)
            .ToArray();

        private readonly MethodData methodData;
        private readonly string accessibility;

        private string ReturnTypeName => methodData.ReturnTypeFullName;
        private string Name => methodData.Name;

        private string TypeParamDefinition => methodData.TypeParams.Length == 0
            ? ""
            : $"<{string.Join(", ", methodData.TypeParams)}>";

        private string ArgTypeAndNamesDefinition =>
            string.Join(", ", methodData.Params.Select(p => $"{p.RefKindPrefix}{p.TypeName} {p.Name}"));

        private string DocComment => $"/// <inheritdoc/>";

        /// <summary>元のメソッドから保持する属性の配列</summary>
        private string[] PreservedAttributes { get; }

        private string[] MethodBody
        {
            get
            {
                if (methodData.IsAbstract)
                {
                    return new[]
                    {
                        ";",
                    };
                }

                var bodyParam = string.Join(", ", methodData.Params.Select(p => p.Name));
                return new[]
                {
                    $" => MutableInstance.{Name}{TypeParamDefinition}({bodyParam});",
                };
            }
        }

        private string NullableMark => methodData.IsNullableReturn
            ? "?"
            : "";

        public MethodDefinition(
            MethodData data
        )
        {
            methodData = data;
            accessibility = data.Accessibility;
            PreservedAttributes = data.PreservedAttributes;
        }
    }
}
