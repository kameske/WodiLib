// ========================================
// Project Name : WodiLib
// File Name    : EventCommand.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using System.Linq;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial interface IEventCommandSettings
    {
        /// <inheritdoc cref="ReadOnlyEventCommand.EventCommandCode"/>
        EventCommandCode EventCommandCode { get; }

        /// <inheritdoc cref="ReadOnlyEventCommand.RawEventCommandCode"/>
        int RawEventCommandCode { get; }

        /// <inheritdoc cref="ReadOnlyEventCommand.Indent"/>
        Indent Indent { get; }

        /// <inheritdoc cref="ReadOnlyEventCommand.ExpansionString"/>
        string ExpansionString { get; }
    }

    /// <summary>
    ///     【編集可能】イベントコマンド_共通動作クラス設定インタフェース
    /// </summary>
    public interface IEventCommandSettingsWritable : IEventCommandSettings
    {
        /// <inheritdoc cref="ReadOnlyEventCommand.Indent"/>
        new Indent Indent { get; set; }

        /// <inheritdoc cref="ReadOnlyEventCommand.ExpansionString"/>
        new string ExpansionString { get; set; }
    }

    public partial record EventCommandSettings
    {
        [Pure] internal IEventCommandSettingsWritable Impl { get; }

        /// <inheritdoc cref="IEventCommandSettings.EventCommandCode" path="summary|remarks"/>
        [Pure]
        public EventCommandCode EventCommandCode => Impl.EventCommandCode;

        /// <inheritdoc cref="IEventCommandSettings.RawEventCommandCode" path="summary|remarks"/>
        [Pure]
        public virtual int RawEventCommandCode => Impl.RawEventCommandCode;

        /// <inheritdoc cref="IEventCommandSettings.Indent" path="summary|remarks"/>
        public Indent Indent
        {
            [Pure] get => Impl.Indent;
            set => Impl.Indent = value;
        }

        /// <inheritdoc cref="IEventCommandSettings.ExpansionString" path="summary|remarks"/>
        public string ExpansionString
        {
            [Pure] get => Impl.ExpansionString;
            set => Impl.ExpansionString = value;
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="impl">設定DTO実体</param>
        public EventCommandSettings(
            IEventCommandSettingsWritable impl
        )
        {
            Impl = impl;
        }
    }

    [Model(Description = "イベントコマンド_共通動作クラス")]
    public partial class EventCommand : IEventCommandInternal
    {
        #region Constants

        #region public

        /// <summary>数値引数最大数</summary>
        public static int NumberArgsLengthMax => EventCommandInternal.NumberArgsLengthMax;

        /// <summary>数値引数最小数</summary>
        public static int NumberArgsLengthMin => EventCommandInternal.NumberArgsLengthMin;

        /// <summary>文字列引数最大数</summary>
        public static int StringArgsLengthMax => EventCommandInternal.StringArgsLengthMax;

        /// <summary>文字列引数最小数</summary>
        public static int StringArgsLengthMin => EventCommandInternal.StringArgsLengthMin;

        /// <summary>コマンドコードのフォーマット</summary>
        public static string CommandCodeFormat => "[{0}][{1},{2}]<{3}>({4})({5}){6}";

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>数値変数個数</summary>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => Impl.NumberVariableCount;

        /// <summary>数値変数最小個数</summary>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => Impl.NumberVariableCountMin;

        /// <summary>イベントコマンドコード</summary>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => Impl.EventCommandCode;

        /// <summary>実際のイベントコマンドコード</summary>
        /// <remarks>
        ///     コマンドコード種別が「未定義」の場合、実際に指定された値が格納される。
        /// </remarks>
        [ImmutableProperty]
        [Pure]
        public virtual int RawEventCommandCode => Impl.RawEventCommandCode;

        /// <summary>インデントの深さ</summary>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => Impl.Indent;
            set => Impl.Indent = value;
        }

        /// <summary>文字列変数個数</summary>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => Impl.StringVariableCount;

        /// <summary>文字列変数最小個数</summary>
        [ImmutableProperty]
        public virtual byte StringVariableCountMin => Impl.StringVariableCountMin;

        /// <summary>拡張数値引数リスト</summary>
        [ImmutableProperty(
            ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList)
        )]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => Impl.ExpansionNumberArgList;

        /// <summary>拡張文字列引数リスト</summary>
        [ImmutableProperty(
            ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList)
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => Impl.ExpansionStringArgList;

        /// <summary>すべての数値引数リスト</summary>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => Impl.AllNumberArgs;

        /// <summary>すべての文字列引数リスト</summary>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => Impl.AllStringArgs;

        /// <summary>拡張文字列</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> をセットした場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableProperty]
        public string ExpansionString
        {
            [Pure] get => Impl.ExpansionString;
            set => Impl.ExpansionString = value;
        }

        #endregion

        #region Interface Implements

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        #endregion

        #region private

        private IEventCommandInternal Impl { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        #region Required

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <remarks>
        ///     委譲先となる具象クラス（<see cref="IEventCommandInternal"/> 実装）を直接ラップする。<br/>
        ///     テスト（委譲確認）で任意の委譲先を注入できるよう <see langword="internal"/> とする。
        /// </remarks>
        /// <param name="impl">委譲先</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="impl"/> が <see langword="null"/> の場合。
        /// </exception>
        internal EventCommand(IEventCommandInternal impl)
        {
            ThrowHelper.ValidateArgumentNotNull(impl is null, nameof(impl));

            Impl = impl;
            PropagatePropertyChangeEvent(Impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="settings"/> に <see langword="null"/> 要素が含まれる場合、
        ///     または引数で指定された条件に合致するイベントコマンドが存在しない場合。
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     範囲に制限のある項目に対して制限外の値を指定した場合。
        /// </exception>
        internal EventCommand(IEventCommandSettings settings) : this(
            EventCommandFactory.CreateFromSettings(settings).Impl
        )
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>数値変数</returns>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index) => Impl.GetSafetyNumberVariable(index);

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     拡張引数にも対応する。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>数値変数</returns>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => Impl.GetNumberVariable(index);

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>設定値</returns>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index) => Impl.GetSafetyStringVariable(index);

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     拡張引数にも対応する。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>設定値</returns>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => Impl.GetStringVariable(index);

        /// <summary>
        ///     インデックスを指定して数値変数を設定する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ設定可能。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <param name="value">設定値</param>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value) => Impl.SetSafetyNumberVariable(index, value);

        /// <summary>
        ///     インデックスを指定して数値変数を設定する。
        ///     拡張引数にも対応する。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <param name="value">設定値</param>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetNumberVariable(int index, int value) => Impl.SetNumberVariable(index, value);

        /// <summary>
        ///     インデックスを指定して文字列変数を設定する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ設置可能。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <param name="value">設定値</param>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyStringVariable(int index, string value) => Impl.SetSafetyStringVariable(index, value);

        /// <summary>
        ///     インデックスを指定して数値変数を設定する。
        ///     拡張引数にも対応する。
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <param name="value">設定値</param>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public virtual void SetStringVariable(int index, string value) => Impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(this, other)) return true;
            if (ReferenceEquals(null, other)) return false;

            return Impl.ItemEquals(other);
        }

        /// <inheritdoc/>
        public bool ItemEquals(IEventCommand? other)
            => ItemEquals(other as IEventCommandSettings);

        /// <inheritdoc/>
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => ItemEquals(other as IEventCommandSettings);

        /// <summary>
        ///     イベントコードに変換する。
        /// </summary>
        /// <returns>イベントコード文字列</returns>
        [ImmutableMethod]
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

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed() => Impl.OutputVersionWarningLogIfNeed();

        /// <inheritdoc/>
        [ImmutableMethod]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool IsNormalNumberArgIndex(int index) => Impl.IsNormalNumberArgIndex(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool IsNormalStringArgIndex(int index) => Impl.IsNormalStringArgIndex(index);

        #endregion

        #endregion
    }

    public partial class ReadOnlyEventCommand : IReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => MutableInstance.ItemEquals(other);
    }
}
