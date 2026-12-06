// ========================================
// Project Name : WodiLib
// File Name    : EventCommandInternal.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     <see cref="EventCommand"/> の実体。
    /// </summary>
    /// <remarks>
    ///     共通処理を移譲するためのクラス。
    /// </remarks>
    internal class EventCommandInternal : ModelBase
    {
        #region Constants

        #region private

        /// <summary>コマンドコードフォーマット</summary>
        protected readonly string CommandCodeFormat = "[{0}][{1},{2}]<{3}>({4})({5}){6}";

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Delegates

        public delegate byte GetNumberVariableCount();

        public delegate byte GetStringVariableCount();

        /// <summary>
        ///     指定した数値引数インデックスが通常使用の範囲であるか（拡張引数でないか）を返す。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>通常使用範囲の引数インデックスの場合true</returns>
        public delegate bool IsNormalNumberArgIndex(int index);

        /// <summary>
        ///     指定した文字列引数インデックスが通常使用の範囲であるか（拡張引数でないか）を返す。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>通常使用範囲の引数インデックスの場合true</returns>
        public delegate bool IsNormalStringArgIndex(int index);

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>数値変数</returns>
        public delegate int GetSafetyNumberVariable(int index);

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>設定値</returns>
        public delegate string GetSafetyStringVariable(int index);

        /// <summary>
        ///     インデックスを指定して数値変数を設定する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ設定可能。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <param name="value">設定値</param>
        public delegate void SetSafetyNumberVariable(int index, int value);

        /// <summary>
        ///     インデックスを指定して文字列変数を設定する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ設置可能。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <param name="value">設定値</param>
        public delegate void SetSafetyStringVariable(int index, string value);

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constants

        #region public

        /// <summary>数値引数最大数</summary>
        public static int NumberArgsLengthMax => 126;

        /// <summary>数値引数最小数</summary>
        public static int NumberArgsLengthMin => 0;

        /// <summary>文字列引数最大数</summary>
        public static int StringArgsLengthMax => 127;

        /// <summary>文字列引数最小数</summary>
        public static int StringArgsLengthMin => 0;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        /// <summary>数値変数個数</summary>
        [Pure]
        public byte NumberVariableCount => numberVariableCountGetter.Invoke();

        /// <summary>イベントコマンドコード</summary>
        [Pure]
        public EventCommandCode EventCommandCode { get; }

        /// <summary>実際のイベントコマンドコード</summary>
        /// <remarks>
        ///     コマンドコード種別が「未定義」の場合、実際に指定された値を返却する。
        /// </remarks>
        [Pure]
        public int RawEventCommandCode =>
            EventCommandCode != EventCommandCode.Unknown
                ? EventCommandCode.Code
                : unknownRowEventCommandCode;

        /// <summary>インデントの深さ</summary>
        public Indent Indent
        {
            [Pure] get => indent;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Indent));

                SetField(ref indent, value);
            }
        }

        /// <summary>文字列変数個数</summary>
        public byte StringVariableCount => stringVariableCountGetter.Invoke();

        /// <summary>動作指定ありフラグ</summary>
        public bool HasActionEntry => ActionEntry is not null;

        /// <summary>拡張数値引数リスト</summary>
        public EventCommandExpansionNumberArgList ExpansionNumberArgList { get; }
            = new();

        /// <summary>拡張文字列引数リスト</summary>
        public EventCommandExpansionStringArgList ExpansionStringArgList { get; }
            = new();

        /// <summary>すべての数値引数リスト</summary>
        public IEnumerable<int> AllNumberArgs
        {
            get
            {
                var args = new List<int>();

                // 通常数値引数
                for (var i = 0; i < NumberVariableCount; i++)
                {
                    args.Add(safetyNumberVariableGetter.Invoke(i));
                }

                // 拡張数値引数
                var maxExpansionLength = NumberArgsLengthMax - NumberVariableCount;
                args.AddRange(ExpansionNumberArgList.Where((_, idx) => idx <= maxExpansionLength));

                return args;
            }
        }

        /// <summary>すべての文字列引数リスト</summary>
        public IEnumerable<string> AllStringArgs
        {
            get
            {
                var args = new List<string>();

                // 通常数値引数
                for (var i = 0; i < StringVariableCount; i++)
                {
                    args.Add(safetyStringVariableGetter.Invoke(i));
                }

                // 拡張数値引数
                var maxExpansionLength = StringArgsLengthMax - StringVariableCount;
                args.AddRange(ExpansionStringArgList.Where((_, idx) => idx <= maxExpansionLength));

                return args;
            }
        }

        /// <summary>
        ///     キャラ動作指定
        ///     <para>動作指定を持たないコマンドの場合、<see langword="null"/></para>
        /// </summary>
        public ActionEntry? ActionEntry
        {
            [Pure] get => actionEntry;
            set => SetField(ref actionEntry, value);
        }

        /// <summary>拡張文字列</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> をセットした場合。
        /// </exception>
        public string ExpansionString
        {
            [Pure] get => expansionString;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(ExpansionString));

                SetField(ref expansionString, value);
            }
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private Indent indent;
        private string expansionString;
        private ActionEntry? actionEntry;
        private readonly int unknownRowEventCommandCode;

        private readonly GetNumberVariableCount numberVariableCountGetter;
        private readonly GetStringVariableCount stringVariableCountGetter;

        private readonly IsNormalNumberArgIndex isNormalNumberArgIndex;
        private readonly IsNormalStringArgIndex isNormalStringArgIndex;

        private readonly GetSafetyNumberVariable safetyNumberVariableGetter;
        private readonly GetSafetyStringVariable safetyStringVariableGetter;

        private readonly SetSafetyNumberVariable safetyNumberVariableSetter;
        private readonly SetSafetyStringVariable safetyStringVariableSetter;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructor

        public EventCommandInternal(
            EventCommandCode commandCode,
            Indent indent,
            string expansionString,
            GetNumberVariableCount numberVariableCountGetter,
            GetStringVariableCount stringVariableCountGetter,
            GetSafetyNumberVariable safetyNumberVariableGetter,
            GetSafetyStringVariable safetyStringVariableGetter,
            SetSafetyNumberVariable safetyNumberVariableSetter,
            SetSafetyStringVariable safetyStringVariableSetter,
            int unknownRowEventCommandCode = 0,
            ActionEntry? actionEntry = null,
            IsNormalNumberArgIndex? isNormalNumberArgIndex = null,
            IsNormalStringArgIndex? isNormalStringArgIndex = null
        )
        {
            EventCommandCode = commandCode;
            this.indent = indent;
            this.expansionString = expansionString;
            this.numberVariableCountGetter = numberVariableCountGetter;
            this.stringVariableCountGetter = stringVariableCountGetter;
            this.safetyNumberVariableGetter = safetyNumberVariableGetter;
            this.safetyStringVariableGetter = safetyStringVariableGetter;
            this.safetyNumberVariableSetter = safetyNumberVariableSetter;
            this.safetyStringVariableSetter = safetyStringVariableSetter;
            this.actionEntry = actionEntry;
            this.unknownRowEventCommandCode = unknownRowEventCommandCode;
            this.isNormalNumberArgIndex = isNormalNumberArgIndex ?? (index => index < NumberVariableCount);
            this.isNormalStringArgIndex = isNormalStringArgIndex ?? (index => index < StringVariableCount);
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        public int GetNumberVariable(int index)
        {
            var max = AllNumberArgs.Count();
            ThrowHelper.ValidateArgumentValueRange(
                index < 0 || max < index,
                nameof(index),
                index,
                0,
                max
            );

            if (index < NumberVariableCount) return safetyNumberVariableGetter.Invoke(index);
            return ExpansionNumberArgList[index - NumberVariableCount];
        }

        public string GetStringVariable(int index)
        {
            var max = AllStringArgs.Count();
            ThrowHelper.ValidateArgumentValueRange(
                index < 0 || max < index,
                nameof(index),
                index,
                0,
                max
            );

            if (index < StringVariableCount) return safetyStringVariableGetter.Invoke(index);
            return ExpansionStringArgList[index - StringVariableCount];
        }

        public void SetNumberVariable(int index, int value)
        {
            var max = AllNumberArgs.Count();
            ThrowHelper.ValidateArgumentValueRange(
                index < 0 || max < index,
                nameof(index),
                index,
                0,
                max
            );

            if (isNormalNumberArgIndex.Invoke(index))
            {
                safetyNumberVariableSetter.Invoke(index, value);
                return;
            }

            var expansionIndex = index - NumberVariableCount;
            ExpansionNumberArgList.AdjustLength(expansionIndex + 1);
            ExpansionNumberArgList[expansionIndex] = value;
        }

        public void SetStringVariable(int index, string value)
        {
            var max = AllStringArgs.Count();
            ThrowHelper.ValidateArgumentValueRange(
                index < 0 || max < index,
                nameof(index),
                index,
                0,
                max
            );

            if (isNormalStringArgIndex.Invoke(index))
            {
                safetyStringVariableSetter.Invoke(index, value);
                return;
            }

            var expansionIndex = index - StringVariableCount;
            ExpansionStringArgList.AdjustLength(expansionIndex + 1);
            ExpansionStringArgList[expansionIndex] = value;
        }

        public string ToEventCodeString()
        {
            var numArgs = AllNumberArgs.Where((_, idx) => idx != 0)
                .Select(x => x.ToString())
                .ToList();
            var strArgs = AllStringArgs.Select(x =>
                    // 改行コードは除去する。除去しない場合は各自このメソッドをオーバーライドして調整
                    $"\"{x}\"".Replace("\r", "").Replace("\n", "")
                )
                .ToList();

            return string.Format(
                CommandCodeFormat,
                RawEventCommandCode,
                numArgs.Count,
                strArgs.Count,
                Indent,
                string.Join(",", numArgs),
                string.Join(",", strArgs),
                ExpansionString
            );
        }

        /// <summary>
        ///     指定した数値引数インデックスが通常使用の範囲であるか（拡張引数でないか）を返す。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>通常使用範囲の引数インデックスの場合true</returns>
        [Pure]
        public bool CheckIsNormalNumberArgIndex(int index) => isNormalNumberArgIndex.Invoke(index);

        /// <summary>
        ///     指定した文字列引数インデックスが通常使用の範囲であるか（拡張引数でないか）を返す。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>通常使用範囲の引数インデックスの場合true</returns>
        [Pure]
        public bool CheckIsNormalStringArgIndex(int index) => isNormalStringArgIndex.Invoke(index);

        #endregion

        #endregion
    }
}
