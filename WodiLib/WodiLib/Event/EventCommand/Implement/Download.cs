// ========================================
// Project Name : WodiLib
// File Name    : Download.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Cmn;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・ダウンロード")]
    public partial class Download
    {
        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <summary>URL</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string DownloadUrl
        {
            [Pure] get => downloadUrl;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(DownloadUrl));

                SetField(ref downloadUrl, value);
            }
        }

        /// <summary>保存フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsOutputFile
        {
            [Pure] get => isOutputFile;
            set => SetField(ref isOutputFile, value);
        }

        /// <summary>保存フォルダ</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string StorageFolder
        {
            [Pure] get => storageFolder;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(StorageFolder));

                SetField(ref storageFolder, value);
            }
        }

        /// <summary>格納先の文字列変数</summary>
        /// <remarks>
        ///     0 を指定したとき、「変数に格納しない」
        /// </remarks>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PathStringVar
        {
            [Pure] get => pathStringVar;
            set => SetField(ref pathStringVar, value);
        }

        /// <summary>ダウンロード完了までウェイト</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsWaitForComplete
        {
            [Pure] get => isWaitForComplete;
            set => SetField(ref isWaitForComplete, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private string downloadUrl;
        private bool isOutputFile;
        private string storageFolder;
        private int pathStringVar;
        private bool isWaitForComplete;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        #region Required

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="settings"/> に <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        public Download(IDownloadSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.EventCommandCode is null,
                nameof(settings),
                nameof(settings.EventCommandCode)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Indent is null,
                nameof(settings),
                nameof(settings.Indent)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.ExpansionString is null,
                nameof(settings),
                nameof(settings.ExpansionString)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.DownloadUrl is null,
                nameof(settings),
                nameof(settings.DownloadUrl)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.StorageFolder is null,
                nameof(settings),
                nameof(settings.StorageFolder)
            );

            downloadUrl = settings.DownloadUrl;
            isOutputFile = settings.IsOutputFile;
            storageFolder = settings.StorageFolder;
            pathStringVar = settings.PathStringVar;
            isWaitForComplete = settings.IsWaitForComplete;

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => 0x03,
                stringVariableCountGetter: () => 0x02,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: SetSafetyStringVariable
            );

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public Download() : this(new DownloadSettings())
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
        /// <param name="index">[Range(0, 2)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
        {
            switch (index)
            {
                case 0:
                    return EventCommandCode.Code;

                case 1:
                {
                    var result = 0;
                    if (!IsOutputFile) result += 1;
                    if (IsWaitForComplete) result += 2;
                    return result;
                }

                case 2:
                    return PathStringVar;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 2, index)
                    );
            }
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
        {
            switch (index)
            {
                case 0:
                    return DownloadUrl;

                case 1:
                    return IsOutputFile
                        ? StorageFolder
                        : "";

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 1, index)
                    );
            }
        }

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 2)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
        {
            switch (index)
            {
                case 1:
                    IsOutputFile = (value & 0x01) == 0;
                    IsWaitForComplete = (value & 0x02) != 0;
                    return;

                case 2:
                    PathStringVar = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 2, index)
                    );
            }
        }

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, 1)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyStringVariable(int index, string value)
        {
            ThrowHelper.ValidateArgumentNotNull(value is null, nameof(value));

            switch (index)
            {
                case 0:
                    DownloadUrl = value;
                    return;

                case 1:
                    StorageFolder = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 1, index)
                    );
            }
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver2_10))
            {
                OutputVersionWarningLogIfNeed_UnderVer2_10();
            }
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IDownloadSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && DownloadUrl == other.DownloadUrl
                   && IsOutputFile == other.IsOutputFile
                   && StorageFolder == other.StorageFolder
                   && PathStringVar == other.PathStringVar
                   && IsWaitForComplete == other.IsWaitForComplete
                ;
        }

        #endregion

        #region private

        /// <summary>
        ///     設定バージョン = 2.10未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_10()
        {
            WodiLibLogger.GetInstance()
                .Warning(
                    VersionWarningMessage.NotUnderInCommand(
                        $"{nameof(Download)}",
                        VersionConfig.GetConfigWoditorVersion(),
                        WoditorVersion.Ver2_10
                    )
                );
        }

        #endregion

        #endregion
    }
}
