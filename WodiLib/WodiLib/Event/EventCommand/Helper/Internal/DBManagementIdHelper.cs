// ========================================
// Project Name : WodiLib
// File Name    : DBManagementIdHelper.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     DB操作系イベントコマンドの ID（タイプID・データID・項目ID）を、文字列指定フラグに従って扱うための処理定義クラス
    /// </summary>
    /// <remarks>
    ///     ID を番号指定とするか名前指定とするかは文字列指定フラグだけで決まる（ID の値の型は見ない）。<br/>
    ///     番号指定（文字列指定フラグが <see langword="false"/>）の ID は数値のみを持つ。<br/>
    ///     名前指定（文字列指定フラグが <see langword="true"/>）の ID は文字列（名前）に加えて数値を持つ。名前には空文字も認める。
    /// </remarks>
    internal static class DBManagementIdHelper
    {
        #region Constants

        #region private

        /// <summary>名前指定の ID が数値を含まない場合の数値</summary>
        private const int DefaultNumber = 0;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     設定DTOの ID を文字列指定フラグに従って正規化する。
        /// </summary>
        /// <param name="id">設定DTOの ID</param>
        /// <param name="isUseStr">文字列指定フラグ</param>
        /// <param name="paramName">例外メッセージに使用する設定DTOのプロパティ名</param>
        /// <returns>正規化した ID</returns>
        /// <exception cref="System.ArgumentException">
        ///     <paramref name="isUseStr"/> が <see langword="false"/> で <paramref name="id"/> が数値を含まない場合、
        ///     または <paramref name="isUseStr"/> が <see langword="true"/> で <paramref name="id"/> が文字列を含まない場合。
        /// </exception>
        [Pure]
        public static IntOrStr NormalizeForConstruct(IntOrStr id, bool isUseStr, string paramName)
        {
            if (!isUseStr)
            {
                // 番号指定：数値のみ保持する（文字列は捨てる）
                ThrowHelper.ValidateArgumentUnsuitable(!id.HasInt, paramName, id);
                return new IntOrStr(id.ToInt());
            }

            // 名前指定：文字列に加えて数値を保持する（数値がなければ既定値）
            ThrowHelper.ValidateArgumentUnsuitable(!id.HasStr, paramName, id);
            return new IntOrStr(GetNumberOrDefault(id), id.ToStr());
        }

        /// <summary>
        ///     現在の ID に設定値を反映した値を返す。
        /// </summary>
        /// <param name="current">現在の ID</param>
        /// <param name="value">設定値</param>
        /// <param name="isUseStr">文字列指定フラグ</param>
        /// <param name="propertyName">例外メッセージに使用するプロパティ名</param>
        /// <returns>反映後の ID</returns>
        /// <exception cref="PropertyException">
        ///     <paramref name="isUseStr"/> が <see langword="false"/> で <paramref name="value"/> が数値を含まない場合。
        /// </exception>
        [Pure]
        public static IntOrStr Merge(IntOrStr current, IntOrStr value, bool isUseStr, string propertyName)
        {
            if (!isUseStr)
            {
                // 番号指定：数値のみ保持する（文字列は捨てる）
                if (!value.HasInt)
                {
                    throw new PropertyException(
                        ErrorMessage.Unsuitable(propertyName, value)
                    );
                }

                return new IntOrStr(value.ToInt());
            }

            // 名前指定：設定されなかった側は現在の値を維持する
            var number = value.HasInt
                ? value.ToInt()
                : GetNumberOrDefault(current);
            var name = value.HasStr
                ? value.ToStr()
                : GetNameOrNull(current);
            return name is null
                ? new IntOrStr(number)
                : new IntOrStr(number, name);
        }

        /// <summary>
        ///     文字列指定フラグを変更した後の ID を返す。
        /// </summary>
        /// <remarks>
        ///     名前指定から番号指定に変更した場合は文字列（名前）を捨てる。<br/>
        ///     番号指定から名前指定に変更した場合は、数値を維持して名前を空文字にする（名前指定の ID は必ず文字列を持つため）。
        /// </remarks>
        /// <param name="id">変更前の ID</param>
        /// <param name="isUseStr">変更後の文字列指定フラグ</param>
        /// <returns>変更後の ID</returns>
        [Pure]
        public static IntOrStr ChangeUseStr(IntOrStr id, bool isUseStr)
        {
            if (!isUseStr) return new IntOrStr(GetNumberOrDefault(id));

            return id.HasStr
                ? id
                : new IntOrStr(GetNumberOrDefault(id), "");
        }

        /// <summary>
        ///     2つの ID が等しいかどうかを返す。
        /// </summary>
        /// <remarks>
        ///     ID は <see cref="NormalizeForConstruct"/> と同じく文字列指定フラグに従って解釈する
        ///     （番号指定の場合は数値のみ、名前指定の場合は数値（ない場合は既定値）と文字列を比較する）。<br/>
        ///     文字列指定フラグ自体の比較は呼び出し元で行う。
        /// </remarks>
        /// <param name="id">ID</param>
        /// <param name="otherId">比較対象の ID</param>
        /// <param name="isUseStr">文字列指定フラグ</param>
        /// <returns>等しい場合 <see langword="true"/></returns>
        [Pure]
        public static bool ItemEquals(IntOrStr? id, IntOrStr? otherId, bool isUseStr)
        {
            if (id is null || otherId is null) return false;

            if (!isUseStr)
            {
                return id.HasInt && otherId.HasInt && id.ToInt() == otherId.ToInt();
            }

            return GetNumberOrDefault(id) == GetNumberOrDefault(otherId)
                   && GetNameOrNull(id) == GetNameOrNull(otherId);
        }

        #endregion

        #region private

        /// <summary>
        ///     ID の数値を返す。数値を含まない場合は既定値を返す。
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns>数値</returns>
        private static int GetNumberOrDefault(IntOrStr id)
            => id.HasInt
                ? id.ToInt()
                : DefaultNumber;

        /// <summary>
        ///     ID の文字列（名前）を返す。文字列を含まない場合は <see langword="null"/> を返す。
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns>文字列または <see langword="null"/></returns>
        private static string? GetNameOrNull(IntOrStr id)
            => id.HasStr
                ? id.ToStr()
                : null;

        #endregion

        #endregion
    }
}
