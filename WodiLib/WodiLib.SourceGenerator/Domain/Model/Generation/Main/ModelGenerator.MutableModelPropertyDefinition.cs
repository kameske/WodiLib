// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : ImmutableModelGenerator.MutableModelPropertyDefinition.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

namespace WodiLib.SourceGenerator.Domain.Model.Generation.Main
{
    internal partial class ModelGenerator
    {
        /// <summary>
        ///     プロパティ定義情報クラス
        /// </summary>
        public class ImmutableModelPropertyDefinition
        {
            public string[] ImplementationCode => new StringList()
                .AppendLine(DocComment)
                .AppendLine(PreservedAttributes)
                .Append($"{accessibility} {returnTypeFullName} {Name}")
                .Append(PropertyBody)
                .ToArray();

            private readonly string accessibility;
            private readonly string returnTypeFullName;
            private readonly string mutableClassName;

            private string Name { get; }

            private string DocComment
                => $"/// <inheritdoc cref=\"{mutableClassName}.{Name}\" path=\"summary|remarks\" />";

            /// <summary>元のメソッドから保持する属性の配列</summary>
            private string[] PreservedAttributes { get; }

            private string[] PropertyBody => new[]
            {
                $" => MutableInstance.{Name};",
            };

            public ImmutableModelPropertyDefinition(
                ImmutablePropertyData data
            )
            {
                Name = data.Name;
                accessibility = data.Accessibility;
                returnTypeFullName = data.ReturnTypeFullName;
                PreservedAttributes = data.PreservedAttributes;
                mutableClassName = data.MutableClassName;
            }
        }
    }
}
