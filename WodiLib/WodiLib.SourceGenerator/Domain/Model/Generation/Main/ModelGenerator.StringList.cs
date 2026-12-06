// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : ImmutableModelGenerator.StringList.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Collections.Generic;
using System.Text;
using WodiLib.SourceGenerator.Core.Constants;

namespace WodiLib.SourceGenerator.Domain.Model.Generation.Main
{
    internal partial class ModelGenerator
    {
        public class StringList
        {
            private readonly StringBuilder stringBuilder = new();

            public StringList AppendLine(string str)
            {
                stringBuilder.AppendLine(str);
                return this;
            }

            public StringList AppendLine(IEnumerable<string> lines)
            {
                foreach (var line in lines)
                {
                    stringBuilder.AppendLine(line);
                }

                return this;
            }

            public StringList Append(string str)
            {
                stringBuilder.Append(str);
                return this;
            }

            public StringList Append(IEnumerable<string> str)
            {
                stringBuilder.Append(string.Join(StringConstants.NewLine, str));
                return this;
            }

            public string[] ToArray()
            {
                return stringBuilder.ToString().Replace("\r\n", "\n").Split('\n');
            }
        }
    }
}
