// ========================================
// Project Name : WodiLib
// File Name    : CharaMoveCommandValue.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     [Range(-2000000000, 2000000000)]
    ///     [SafetyRange(0, 999999999)]
    ///     キャラ動作指定コマンド設定値
    /// </summary>
    [CommonIntValueObject(
        MaxValue = 2000000000,
        MinValue = -2000000000,
        SafetyMinValue = 0,
        SafetyMaxValue = 999999999
    )]
    public partial class CharaMoveCommandValue
    {
    }
}
