// ========================================
// Project Name : WodiLib
// File Name    : FilePath.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.ComponentModel;
using System.Linq;
using WodiLib.SourceGenerator.JsonConverter.Attributes;
using WodiLib.Sys;

namespace WodiLib.Cmn
{
    /// <summary>
    ///     [NotNewLine] ファイルパス
    /// </summary>
    /// <remarks>
    ///     実行環境の OS に関係なく、Windows のファイルパスの規則で検証する。<br/>
    ///     ディレクトリの区切り文字は「\」と「/」のどちらも使用できる。先頭のドライブ（例：「C:」）以外の部分には、
    ///     ファイル名に使用できない文字や名前を含められない。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [FilePathStringObjectValue]
    [StringValueObjectJsonConvert]
    public partial record FilePath
    {
        #region Constants

        #region private

        /// <summary>ディレクトリの区切り文字</summary>
        private static readonly char[] DirectorySeparators = { '\\', '/' };

        /// <summary>ドライブの文字とパスとの区切り文字</summary>
        private const char VolumeSeparator = ':';

        /// <summary>ドライブ（英字とコロン）の文字数</summary>
        private const int DriveLength = 2;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        #region InitializeMethods

        partial void DoConstructorExpansion(string value)
        {
            // 実行環境の OS に関係なく、Windows のファイルパスの規則で検証する
            var pathWithoutDrive = StartsWithDrive(value)
                ? value.Substring(DriveLength)
                : value;

            foreach (var part in pathWithoutDrive.Split(DirectorySeparators))
            {
                // 空の部分（ルートや UNC パスの先頭）と、「.」だけの部分（カレント・親ディレクトリ）は検証しない
                if (part.IsEmpty() || part.All(c => c.Equals('.'))) continue;

                if (part.HasInvalidFileNameChars())
                {
                    throw new ArgumentException(
                        ErrorMessage.Unsuitable(nameof(value), value)
                    );
                }
            }
        }

        #endregion

        #endregion

        #region Methods

        #region public

        #region ToString

        /// <inheritdoc/>
        /// <remarks>
        ///     派生した record でコンパイラが ToString を自動生成しないよう、sealed にしている。
        /// </remarks>
        public sealed override string ToString()
        {
            return RawValue;
        }

        #endregion

        #endregion

        #region private

        /// <summary>
        ///     先頭にドライブ（英字とコロン）を持つかどうかを返す。
        /// </summary>
        /// <param name="value">パス</param>
        /// <returns>先頭にドライブを持つ場合 <see langword="true"/></returns>
        private static bool StartsWithDrive(string value)
        {
            if (value.Length < DriveLength) return false;

            var letter = value[0];
            var isAsciiLetter = letter is >= 'A' and <= 'Z' or >= 'a' and <= 'z';
            return isAsciiLetter && value[1].Equals(VolumeSeparator);
        }

        #endregion

        #endregion
    }
}
