// ========================================
// Project Name : WodiLib
// File Name    : ErrorMessage.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace WodiLib.Sys
{
    /// <summary>
    ///     エラーメッセージ生成クラス
    /// </summary>
    internal static class ErrorMessage
    {
        /// <summary>
        ///     NotNullエラーメッセージ
        /// </summary>
        /// <param name="itemName">エラー項目名</param>
        /// <returns>エラーメッセージ</returns>
        public static string NotNull(string itemName)
        {
            return $"{itemName}にnullを設定できません。";
        }

        /// <summary>
        ///     List中にnull項目がある場合のエラーメッセージ
        /// </summary>
        /// <param name="listName">エラー項目名</param>
        /// <returns>エラーメッセージ</returns>
        public static string NotNullInList(string listName)
        {
            return $"{listName}中にnull項目が含まれているため、処理できません。";
        }

        /// <summary>
        ///     NotEmptyエラーメッセージ
        /// </summary>
        /// <param name="itemName">エラー項目名</param>
        /// <returns>エラーメッセージ</returns>
        public static string NotEmpty(string itemName)
        {
            return $"{itemName}にEmptyを設定できません。";
        }

        /// <summary>
        ///     Denyエラーメッセージ
        /// </summary>
        /// <param name="itemName">項目名</param>
        /// <param name="value">設定値</param>
        /// <returns>エラーメッセージ</returns>
        public static string Deny(string itemName, IntOrStr value)
        {
            return $"{itemName}に{value.ToValueString()}を設定できません。";
        }

        /// <summary>
        ///     NotEqualエラーメッセージ
        /// </summary>
        /// <param name="itemLeft">右辺項目名</param>
        /// <param name="itemRight">左辺項目名</param>
        /// <returns>エラーメッセージ</returns>
        public static string NotEqual(string itemLeft, string itemRight)
        {
            return $"{itemLeft}と{itemRight}が異なるため、処理できません。";
        }

        /// <summary>
        ///     NotMatchエラーメッセージ
        /// </summary>
        /// <param name="itemName">項目名</param>
        /// <param name="item">一致するべき値</param>
        /// <returns>エラーメッセージ</returns>
        public static string NotMatch(string itemName, IntOrStr item)
        {
            return $"{itemName}は {item.ToValueString()} と一致する必要があります。";
        }

        /// <summary>
        ///     NotMatchエラーメッセージ
        /// </summary>
        /// <param name="itemName">項目名</param>
        /// <param name="items">一致するべき値候補</param>
        /// <returns>エラーメッセージ</returns>
        public static string NotMatch(string itemName, IEnumerable<IntOrStr> items)
        {
            return $"{itemName}は [{string.Join(", ", items.Select(item => item.ToValueString()))}] のいずれかと一致する必要があります。";
        }

        /// <summary>
        ///     GreaterOrEqualエラーメッセージ
        /// </summary>
        /// <param name="itemName">項目名</param>
        /// <param name="limit">下限値</param>
        /// <param name="value">設定値</param>
        /// <returns>エラーメッセージ</returns>
        public static string GreaterOrEqual(string itemName, IntOrStr limit, int value)
        {
            return $"{itemName}は{limit.ToValueString()}以上である必要があります。" + $"(設定値：{value})";
        }

        /// <summary>
        ///     LessOrEqualエラーメッセージ
        /// </summary>
        /// <param name="itemName">項目名</param>
        /// <param name="limit">上限値</param>
        /// <param name="value">設定値</param>
        /// <returns>エラーメッセージ</returns>
        public static string LessOrEqual(string itemName, IntOrStr limit, int value)
        {
            return $"{itemName}は{limit.ToValueString()}以下である必要があります。" + $"(設定値：{value})";
        }

        /// <summary>
        ///     範囲エラーメッセージ
        /// </summary>
        /// <param name="itemName">エラー項目名</param>
        /// <param name="min">最小値</param>
        /// <param name="max">最大値</param>
        /// <param name="setValue">設定値</param>
        /// <returns>エラーメッセージ</returns>
        public static string OutOfRange(string itemName, IntOrStr min, IntOrStr max, int setValue)
        {
            return $"{itemName}は{min.ToValueString()}～{max.ToValueString()}のみ設定できます。(設定値：{setValue})";
        }

        /// <summary>
        ///     Enum不適切値エラーメッセージ
        /// </summary>
        /// <remarks>
        ///     文字列 "{enumName} として不適切な{searchValueType}です。" を返す。
        /// </remarks>
        /// <param name="enumName">Enum名</param>
        /// <param name="searchValueType">検索対象値名</param>
        /// <returns></returns>
        public static string InappropriateEnumSearchValue(string enumName, string searchValueType)
        {
            return $"{enumName} として不適切な{searchValueType}です。";
        }

        /// <summary>
        ///     リストの範囲取得メソッドでインデックスと取得数の相関チェックエラー時のメッセージ
        /// </summary>
        /// <param name="indexArgName">インデックス引数名</param>
        /// <param name="countArgName">取得数引数名</param>
        /// <returns>エラーメッセージ</returns>
        public static string ListRange(string indexArgName, string countArgName)
        {
            return $"{indexArgName}および{countArgName}が有効な範囲を示していません。";
        }

        /// <summary>
        ///     項目数エラーメッセージ
        /// </summary>
        /// <param name="itemName">エラー項目名</param>
        /// <param name="allowSize">許容サイズ</param>
        /// <param name="size">項目数</param>
        /// <returns>エラーメッセージ</returns>
        public static string LengthRange(string itemName, IntOrStr allowSize, int size)
        {
            return $"{itemName}のサイズは{allowSize.ToValueString()}にする必要があります。(サイズ：{size})";
        }

        /// <summary>
        ///     リスト要素数が不足する場合のエラーメッセージ
        /// </summary>
        /// <param name="limit">要素数下限</param>
        /// <param name="target">判定対象名</param>
        /// <returns>エラーメッセージ</returns>
        public static string UnderListLength(int limit, string target = "要素数")
        {
            return $"{target}が{limit}を下回るため、処理できません。";
        }

        /// <summary>
        ///     リスト要素数が不足する場合のエラーメッセージ
        /// </summary>
        /// <param name="itemName">要素名</param>
        /// <param name="limit">要素数下限</param>
        /// <returns>エラーメッセージ</returns>
        public static string UnderListLength(string itemName, int limit)
        {
            return $"{itemName}の要素数が{limit}を下回るため、処理できません。";
        }

        /// <summary>
        ///     リスト要素数が超過する場合のエラーメッセージ
        /// </summary>
        /// <param name="limit">要素数上限</param>
        /// <param name="target">判定対象名</param>
        /// <returns>エラーメッセージ</returns>
        public static string OverListLength(int limit, string target = "要素数")
        {
            return $"{target}が{limit}を上回るため、処理できません。";
        }

        /// <summary>
        ///     項目数エラーメッセージ
        /// </summary>
        /// <param name="itemName">エラー項目名</param>
        /// <param name="min">最小値</param>
        /// <param name="max">最大値</param>
        /// <param name="size">項目数</param>
        /// <returns>エラーメッセージ</returns>
        public static string LengthRange(string itemName, IntOrStr min, IntOrStr max, int size)
        {
            return $"{itemName}のサイズは{min.ToValueString()}～{max.ToValueString()}にする必要があります。(サイズ：{size})";
        }

        /// <summary>
        ///     バイト数エラーメッセージ
        /// </summary>
        /// <param name="itemName">エラー項目名</param>
        /// <param name="min">最小値</param>
        /// <param name="max">最大値</param>
        /// <param name="byteLength">バイト数</param>
        /// <returns>エラーメッセージ</returns>
        public static string ByteLengthRange(string itemName, IntOrStr min, IntOrStr max, int byteLength)
        {
            return $"{itemName}のバイト数は{min.ToValueString()}～{max.ToValueString()}にする必要があります。(バイト数：{byteLength})";
        }

        /// <summary>
        ///     2次元テーブルの行要素変更時の列数不正エラーメッセージ。
        /// </summary>
        /// <param name="rowNum">エラー行数</param>
        /// <returns>エラーメッセージ</returns>
        public static string TwoDimListInnerItemLength(int rowNum)
        {
            return $"{rowNum}行目の要素数が基準要素数と異なります。";
        }

        /// <summary>
        ///     オブジェクト不適切エラーメッセージ
        /// </summary>
        /// <param name="itemName">エラー項目名</param>
        /// <param name="item">エラーオブジェクト</param>
        /// <returns>エラーメッセージ</returns>
        public static string Unsuitable(string itemName, object item)
        {
            return $"{itemName}が不適切です。{{ {item} }}";
        }

        /// <summary>
        ///     不適切な文字列の場合のエラーメッセージ
        /// </summary>
        /// <param name="value">文字列</param>
        /// <param name="regex">適切な正規表現</param>
        /// <returns>メッセージ</returns>
        public static string StringNotMatchRegex(string value, Regex regex)
        {
            return $"\"{value}\"は正規表現\"{regex}\"に一致しません。";
        }

        /// <summary>
        ///     改行を含む場合のエラーメッセージ
        /// </summary>
        /// <param name="itemName">エラー項目名</param>
        /// <param name="value">エラー文字列</param>
        /// <returns>エラーメッセージ</returns>
        public static string NotNewLine(string itemName, string value)
        {
            return $"{itemName}に改行を含むことはできません。（設定値：{value}）";
        }

        /// <summary>
        ///     いずれの型にもキャスト不可能な場合のエラーメッセージ
        /// </summary>
        /// <param name="itemName">エラー項目名</param>
        /// <param name="needCastClassNameList">キャスト可能であるべき型名リスト</param>
        /// <returns>エラーメッセージ</returns>
        public static string InvalidAnyCast(string itemName, params string[] needCastClassNameList)
        {
            if (needCastClassNameList.Length == 1)
            {
                return $"{itemName}は{needCastClassNameList[0]}にキャスト可能である必要があります。";
            }

            return $"{itemName}は{string.Join(", ", needCastClassNameList)}のいずれかにキャスト可能である必要があります。";
        }

        /// <summary>
        ///     nullのためキャスト不可能な場合のエラーメッセージ
        /// </summary>
        /// <param name="itemName">エラー項目名</param>
        /// <param name="className">キャスト先型名</param>
        /// <returns>エラーメッセージ</returns>
        public static string InvalidCastFromNull(string itemName, string className)
        {
            return $"{itemName}はnullのため{className}にキャストできません。";
        }

        /// <summary>
        ///     アクセスできない場合のエラーメッセージ
        /// </summary>
        /// <param name="reason">アクセスできない理由</param>
        /// <returns>エラーメッセージ</returns>
        public static string NotAccess(string reason)
        {
            return $"{reason}アクセスできません。";
        }

        /// <summary>
        ///     キャスト不可能な場合のエラーメッセージ
        /// </summary>
        /// <param name="reason">キャストできない理由</param>
        /// <returns>エラーメッセージ</returns>
        public static string NotCast(string reason)
        {
            return $"{reason}変換できません。";
        }

        /// <summary>
        ///     処理不可能な場合のエラーメッセージ
        /// </summary>
        /// <param name="reason">処理できない理由</param>
        /// <returns>エラーメッセージ</returns>
        public static string NotExecute(string reason)
        {
            return $"{reason}処理できません。";
        }

        /// <summary>
        ///     データが存在しない場合のエラーメッセージ
        /// </summary>
        /// <param name="itemName">項目名</param>
        /// <returns>エラーメッセージ</returns>
        public static string NotFound(string itemName)
        {
            return $"{itemName}が見つかりません。";
        }

        /// <summary>
        ///     データサイズが超過する場合のエラーメッセージ
        /// </summary>
        /// <param name="maxByte">データ最大バイト数</param>
        /// <returns>エラーメッセージ</returns>
        public static string OverDataSize(int maxByte)
        {
            return $"{maxByte}byte を超えるため、処理できません。";
        }

        /// <summary>
        ///     コピー先の領域不足によるエラーの場合のエラー理由メッセージ
        /// </summary>
        /// <returns>エラーメッセージ</returns>
        public static string ReasonInsufficientSpaceCopyDest()
        {
            return "コピー先の領域が不足するため";
        }

        /// <summary>
        ///     指定値に対応する要素の取得に失敗した場合のエラーメッセージ
        /// </summary>
        /// <param name="itemName">取得対象名</param>
        /// <param name="conditionValue">条件値</param>
        /// <returns>エラーメッセージ</returns>
        public static string FailedToGet(string itemName, object conditionValue)
        {
            return $"{itemName}の取得に失敗しました。条件値：{conditionValue}";
        }

        /// <summary>
        ///     ファクトリメソッドが未実装の場合のエラーメッセージ
        /// </summary>
        /// <param name="target">対象</param>
        /// <returns>エラーメッセージ</returns>
        public static string NotImplementedFactory(object target)
        {
            return $"{target}のファクトリメソッドが未実装です。";
        }

        /// <summary>
        ///     JSON に予期しないプロパティが含まれる場合のエラーメッセージ
        /// </summary>
        /// <param name="propertyName">プロパティ名</param>
        /// <returns>エラーメッセージ</returns>
        public static string JsonUnexpectedProperty(string propertyName)
        {
            return $"予期しないプロパティです。(プロパティ名: {propertyName})";
        }

        /// <summary>
        ///     JSON の要素に null が含まれる場合のエラーメッセージ
        /// </summary>
        /// <returns>エラーメッセージ</returns>
        public static string JsonNullElementNotAllowed()
        {
            return "null 要素は許可されていません。";
        }

        /// <summary>
        ///     更新できない場合のエラーメッセージ
        /// </summary>
        /// <param name="reason">更新できない理由</param>
        /// <returns>エラーメッセージ</returns>
        public static string NotUpdate(string reason)
        {
            return $"{reason}更新できません。";
        }

        /// <summary>
        ///     取得できない場合のエラーメッセージ
        /// </summary>
        /// <param name="reason">取得できない理由</param>
        /// <returns>エラーメッセージ</returns>
        public static string NotGet(string reason)
        {
            return $"{reason}取得できません。";
        }

        /// <summary>
        ///     JSON の値が不正な場合のエラーメッセージ
        /// </summary>
        /// <param name="itemName">項目名</param>
        /// <param name="value">設定値</param>
        /// <returns>エラーメッセージ</returns>
        public static string JsonInvalidValue(string itemName, object value)
        {
            return $"{itemName} の値が不正です。(設定値:{value})";
        }

        /// <summary>
        ///     JSON シリアル化に対応していないオブジェクトの場合のエラーメッセージ
        /// </summary>
        /// <returns>エラーメッセージ</returns>
        public static string JsonUnsupportedObject()
        {
            return "JSONシリアル化に対応していないオブジェクトです。";
        }
    }
}
