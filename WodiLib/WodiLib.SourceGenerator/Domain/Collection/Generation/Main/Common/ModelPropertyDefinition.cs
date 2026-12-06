// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : PropertyDefinition.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using static WodiLib.SourceGenerator.Core.SourceBuilder.SourceConstants;

namespace WodiLib.SourceGenerator.Domain.Collection.Generation.Main.Common
{
    /// <summary>
    ///     プロパティ定義情報クラス
    /// </summary>
    internal class ModelPropertyDefinition
    {
        public string[] ImplementationCode => new StringList()
            .AppendLine(DocComment)
            .AppendLine(PreservedAttributes)
            .Append($"{accessibility} {returnTypeFullName} {Name}")
            .Append(PropertyBody)
            .ToArray();

        private readonly string returnTypeFullName;
        private readonly string accessibility;
        private readonly string setterAccessibility;
        private readonly string mutableClassName;

        private string Name { get; }

        private string DocComment
            => $"/// <inheritdoc cref=\"{mutableClassName}.{Name}\" path=\"summary|remarks\" />";

        /// <summary>元のメソッドから保持する属性の配列</summary>
        private string[] PreservedAttributes { get; }

        private string[] PropertyBody
        {
            get
            {
                if (setterAccessibility == "NONE")
                {
                    return new[]
                    {
                        $" => MutableInstance.{Name};",
                    };
                }

                return new StringList()
                    .AppendLine("")
                    .AppendLine("{")
                    .AppendLine($"{__}get => MutableInstance.{Name};")
                    .AppendLine(
                        $"{__}{(accessibility != "public" ? $"{accessibility} " : "")}set => MutableInstance.{Name} = value;"
                    )
                    .AppendLine("}")
                    .ToArray();
            }
        }

        public ModelPropertyDefinition(
            PropertyData data
        )
        {
            Name = data.Name;
            returnTypeFullName = data.ReturnTypeFullName;
            accessibility = data.Accessibility;
            setterAccessibility = data.SetterAccessibility;
            PreservedAttributes = data.PreservedAttributes;
            mutableClassName = data.MutableClassName;
        }
    }
}
