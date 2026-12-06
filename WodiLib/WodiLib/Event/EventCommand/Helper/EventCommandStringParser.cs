// ========================================
// Project Name : WodiLib
// File Name    : EventCommandStringParser.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Linq;
using WodiLib.Sys;
using WodiLib.Sys.Cmn;

namespace WodiLib.Event
{
    internal class EventCommandStringParser
    {
        #region Constants

        #region public

        /// <summary>
        ///     コマンドコードの正規表現
        /// </summary>
        public readonly string Regex = @"^\[(.*)\]\[(.*)\]<(.*)>\((.*)\)\((.*)\)(.*)$";

        /// <summary>
        ///     項目分割文字
        /// </summary>
        public static readonly char ItemSplitter = ',';

        #endregion

        #region private

        /// <summary>
        ///     内部使用の分割文字列
        /// </summary>
        private const string Splitter = "__";

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>
        ///     イベントコード
        /// </summary>
        public string EventCodeString { get; }

        /// <summary>
        ///     インデント<br/>
        ///     <see cref="Parse"/>実行完了までは値が正しく取得できない。
        /// </summary>
        public Indent Indent { get; private set; } = Indent.MinValue;

        /// <summary>
        ///     数値引数リスト<br/>
        ///     <see cref="Parse"/>実行完了までは空リストが返却される。
        /// </summary>
        public List<int> NumberArgList { get; private set; } = new();

        /// <summary>
        ///     文字列引数リスト<br/>
        ///     <see cref="Parse"/>実行完了までは空リストが返却される。
        /// </summary>
        public List<string> StrArgList { get; private set; } = new();

        /// <summary>
        ///     拡張文字列<br/>
        ///     <see cref="Parse"/>実行完了までは空文字が返却される。
        /// </summary>
        public string ExpansionString { get; private set; } = "";

        #endregion

        #region private

        /// <summary>
        ///     パース済みフラグ
        /// </summary>
        private bool IsParsed { get; set; }

        /// <summary>
        ///     ロガー
        /// </summary>
        private WodiLibLogger WodiLibLogger { get; } = WodiLibLogger.GetInstance();

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        #region Required

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="eventCodeString">[NotEmpty] コマンドコード文字列</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="eventCodeString"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="eventCodeString"/> が空文字の場合。
        /// </exception>
        public EventCommandStringParser(string eventCodeString)
        {
            ThrowHelper.ValidateArgumentNotNull(eventCodeString is null, nameof(eventCodeString));
            ThrowHelper.ValidateArgumentNotEmpty(eventCodeString.IsEmpty(), nameof(eventCodeString));

            EventCodeString = eventCodeString;
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Static Methods

        #region private

        /// <summary>
        ///     <see cref="EventCodeString"/> を正規表現に従い分割した配列を返す。
        /// </summary>
        /// <returns>分割後の文字列配列</returns>
        /// <exception cref="InvalidOperationException">
        ///     <see cref="EventCodeString"/> がコマンドコードとして不適切な場合。
        /// </exception>
        private string[] GetSplitText()
        {
            var replaceDst = $"$1{Splitter}$2{Splitter}$3{Splitter}$4{Splitter}$5{Splitter}$6";

            var replaced = System.Text.RegularExpressions.Regex.Replace(EventCodeString, Regex, replaceDst);
            var split = System.Text.RegularExpressions.Regex.Split(replaced, Splitter);

            if (split.Length != 6)
                throw new InvalidOperationException(
                    ErrorMessage.Unsuitable(nameof(EventCodeString), EventCodeString)
                );

            return split;
        }

        /// <summary>
        ///     コマンドコード値を文字列から数値に変換する。
        /// </summary>
        /// <param name="codeStr">コマンドコード値文字列</param>
        /// <returns>コマンドコード数値</returns>
        /// <exception cref="InvalidCastException">
        ///     変換できない場合。
        /// </exception>
        private static int ConvertStringToEventCode(string codeStr)
        {
            ThrowHelper.InvalidCastIf(
                !int.TryParse(codeStr, out var eventCode),
                () => "イベントコードの取得に失敗したため"
            );

            return eventCode;
        }

        /// <summary>
        ///     引数の数の組を文字列から数値に変換する。
        /// </summary>
        /// <param name="argStr">引数の数文字列</param>
        /// <returns>引数の数</returns>
        /// <exception cref="InvalidOperationException">
        ///     <paramref name="argStr"/> が正しく分割できない場合、
        ///     または引数の数として不適切な値が指定されていた場合。
        /// </exception>
        /// <exception cref="InvalidCastException">
        ///     変換できない場合。
        /// </exception>
        private static (int, int) ConvertStringToArgLengths(string argStr)
        {
            var args = argStr.Split(ItemSplitter);

            ThrowHelper.InvalidOperationIf(args.Length != 2, () => $"{nameof(EventCodeString)}が不適切なため");
            ThrowHelper.InvalidCastIf(
                !int.TryParse(args[0].Trim(), out var numArgs),
                () => "数値引数の取得に失敗したため"
            );
            ThrowHelper.InvalidOperationIf(
                !numArgs.IsBetween(EventCommand.NumberArgsLengthMin, EventCommand.NumberArgsLengthMax),
                () => ErrorMessage.OutOfRange(
                    "数値引数の数",
                    EventCommand.NumberArgsLengthMin,
                    EventCommand.NumberArgsLengthMax,
                    numArgs
                )
            );
            ThrowHelper.InvalidCastIf(
                !int.TryParse(args[1].Trim(), out var strArgs),
                () => "文字列引数の取得に失敗したため"
            );
            ThrowHelper.InvalidOperationIf(
                !numArgs.IsBetween(EventCommand.StringArgsLengthMin, EventCommand.StringArgsLengthMax),
                () => ErrorMessage.OutOfRange(
                    "文字列引数の数",
                    EventCommand.StringArgsLengthMin,
                    EventCommand.StringArgsLengthMax,
                    numArgs
                )
            );

            return (numArgs, strArgs);
        }

        /// <summary>
        ///     インデントを文字列から数値に変換する。
        /// </summary>
        /// <param name="indentStr">インデント文字列</param>
        /// <returns>インデント値</returns>
        /// <exception cref="InvalidCastException">
        ///     変換できない場合。
        /// </exception>
        /// <exception cref="InvalidOperationException">
        ///     インデントの値として不適切な値が設定されていた場合。
        /// </exception>
        private static Indent ConvertStringToIndent(string indentStr)
        {
            ThrowHelper.InvalidCastIf(
                !sbyte.TryParse(indentStr, out var indent),
                () => "インデントの取得に失敗したため"
            );
            return indent;
        }

        /// <summary>
        ///     数値引数文字列を数値引数リストに変換する。
        /// </summary>
        /// <param name="numberArgsStr">数値引数文字列</param>
        /// <param name="hopeLength">希望する長さ</param>
        /// <param name="logger">ロガー</param>
        /// <returns>数値引数リスト</returns>
        /// <exception cref="InvalidCastException">
        ///     数値が正しく変化できなかった場合。
        /// </exception>
        private static List<int> ConvertStringToNumberList(string numberArgsStr, int hopeLength, WodiLibLogger logger)
        {
            var numArgList = numberArgsStr.IsEmpty()
                ? new List<int>()
                : numberArgsStr.Split(ItemSplitter)
                    .Select((s, i) =>
                        {
                            // ほしいのはint配列なので変換
                            ThrowHelper.InvalidCastIf(
                                !int.TryParse(s.Trim(), out var result),
                                () => $"数値引数{i}が数値に変換できなかったため"
                            );
                            return result;
                        }
                    )
                    .ToList();

            // 希望する引数の数と実際の数が異なる場合、希望する数を優先する
            if (numArgList.Count != hopeLength)
            {
                logger.Warning("指定された数値引数の数と実際の数が異なるため、自動補正します。");
                numArgList.AdjustLength(hopeLength, _ => 0);
            }

            return numArgList;
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        /// </summary>
        /// <exception cref="InvalidOperationException">
        ///     すでにパース実行済みの場合、
        ///     または <see cref="EventCodeString"/> がコマンドコードとして不適切な場合。
        /// </exception>
        /// <exception cref="InvalidCastException">
        ///     <see cref="EventCodeString"/> に含まれる文字列が適切に変換できなかった場合。
        /// </exception>
        public void Parse()
        {
            ThrowHelper.InvalidOperationIf(IsParsed, () => "すでにパース済みのため");

            WodiLibLogger.Debug("イベントコードのパースを開始します。");

            IsParsed = true;

            var splitText = GetSplitText();
            WodiLibLogger.Debug($"コマンドコード文字列の分割に成功しました。{splitText}");

            var code = ConvertStringToEventCode(splitText[0]);
            WodiLibLogger.Debug($"    イベントコード：{code}");

            var (intArgLength, strArgLength) = ConvertStringToArgLengths(splitText[1]);
            WodiLibLogger.Debug($"    数値引数の長さ：{intArgLength}");
            WodiLibLogger.Debug($"    文字列引数の長さ：{strArgLength}");

            Indent = ConvertStringToIndent(splitText[2]);
            WodiLibLogger.Debug($"    インデント：{Indent}");

            var numArgList = ConvertStringToNumberList(splitText[3], intArgLength, WodiLibLogger);

            // 数値引数リストの0番目はイベントコードである必要がある
            numArgList.Insert(0, code);

            NumberArgList = numArgList;
            WodiLibLogger.Debug($"    数値引数リスト：{NumberArgList}");

            StrArgList = ConvertStringToStringList(splitText[4], strArgLength);
            WodiLibLogger.Debug($"    文字列引数リスト：{StrArgList}");

            WodiLibLogger.Debug($"    拡張文字列：{splitText[5]}");
            ExpansionString = splitText[5];

            WodiLibLogger.Debug("イベントコードのパースが完了しました。");
        }

        #endregion

        #region private

        /// <summary>
        ///     数値引数文字列を数値引数リストに変換する。
        /// </summary>
        /// <param name="stringArgsStr">文字列引数文字列</param>
        /// <param name="hopeLength">希望する長さ</param>
        /// <returns>文字列引数リスト</returns>
        /// <exception cref="InvalidCastException"></exception>
        private List<string> ConvertStringToStringList(string stringArgsStr, int hopeLength)
        {
            const string encloseRegex = "^\"(.*)\"$";
            var strArgList = stringArgsStr.IsEmpty()
                ? new List<string>()
                : stringArgsStr.Split(ItemSplitter)
                    // 前後の "" をトリム
                    .Select(x => System.Text.RegularExpressions.Regex.Replace(x.Trim(), encloseRegex, "$1"))
                    .ToList();

            // 希望する引数の数と実際の数が異なる場合、希望する数を優先する
            if (strArgList.Count != hopeLength)
            {
                WodiLibLogger.GetInstance().Warning("指定された文字列引数の数と実際の数が異なるため、自動補正します。");
                strArgList.AdjustLength(hopeLength, _ => "");
            }

            return strArgList;
        }

        #endregion

        #endregion
    }
}
