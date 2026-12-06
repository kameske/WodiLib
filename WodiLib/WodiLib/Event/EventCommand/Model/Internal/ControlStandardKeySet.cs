// ========================================
// Project Name : WodiLib
// File Name    : ControlStandardKeySet.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    [Model(Description = "基本キーセット")]
    internal partial class ControlStandardKeySet
    {
        #region Constants

        #region private

        internal static byte FlgOk => 0x01;
        internal static byte FlgCancel => 0x02;
        internal static byte FlgSub => 0x04;
        internal static byte FlgDown => 0x10;
        internal static byte FlgLeft => 0x20;
        internal static byte FlgRight => 0x40;
        internal static byte FlgUp => 0x80;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        [ImmutableProperty]
        [SettingsProperty]
        public bool Ok
        {
            [Pure] get => ok;
            set => SetField(ref ok, value);
        }

        [ImmutableProperty]
        [SettingsProperty]
        public bool Cancel
        {
            [Pure] get => cancel;
            set => SetField(ref cancel, value);
        }

        [ImmutableProperty]
        [SettingsProperty]
        public bool Sub
        {
            [Pure] get => sub;
            set => SetField(ref sub, value);
        }

        [ImmutableProperty]
        [SettingsProperty]
        public bool Down
        {
            [Pure] get => down;
            set => SetField(ref down, value);
        }

        [ImmutableProperty]
        [SettingsProperty]
        public bool Left
        {
            [Pure] get => left;
            set => SetField(ref left, value);
        }

        [ImmutableProperty]
        [SettingsProperty]
        public bool Right
        {
            [Pure] get => right;
            set => SetField(ref right, value);
        }

        [ImmutableProperty]
        [SettingsProperty]
        public bool Up
        {
            [Pure] get => up;
            set => SetField(ref up, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private bool ok;
        private bool cancel;
        private bool sub;

        private bool down;
        private bool left;
        private bool right;
        private bool up;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        #region Required

        public ControlStandardKeySet(IControlStandardKeySetSettings src)
        {
            ThrowHelper.ValidateArgumentNotNull(src is null, nameof(src));

            Ok = src.Ok;
            Cancel = src.Cancel;
            Sub = src.Sub;
            Down = src.Down;
            Left = src.Left;
            Right = src.Right;
            Up = src.Up;
        }

        #endregion

        #region Convenience

        public ControlStandardKeySet() : this(new ControlStandardKeySetSettings())
        {
        }

        public ControlStandardKeySet(byte src) : this(
            new ControlStandardKeySetSettings
            {
                Ok = (src & FlgOk) != 0,
                Cancel = (src & FlgCancel) != 0,
                Sub = (src & FlgSub) != 0,
                Down = (src & FlgDown) != 0,
                Left = (src & FlgLeft) != 0,
                Right = (src & FlgRight) != 0,
                Up = (src & FlgUp) != 0,
            }
        )
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        public void Reset(IControlStandardKeySetSettings src)
        {
            ThrowHelper.ValidateArgumentNotNull(src is null, nameof(src));

            Ok = src.Ok;
            Cancel = src.Cancel;
            Sub = src.Sub;
            Down = src.Down;
            Left = src.Left;
            Right = src.Right;
            Up = src.Up;
        }

        public void Reset(byte src)
            => Reset(new ControlStandardKeySet(src));

        public bool ItemEquals(IControlStandardKeySetSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return Ok == other.Ok
                   && Cancel == other.Cancel
                   && Sub == other.Sub
                   && Down == other.Down
                   && Left == other.Left
                   && Right == other.Right
                   && Up == other.Up;
        }

        public byte Serialize()
        {
            byte result = 0x00;
            if (Ok) result += FlgOk;
            if (Cancel) result += FlgCancel;
            if (Sub) result += FlgSub;
            if (Down) result += FlgDown;
            if (Left) result += FlgLeft;
            if (Right) result += FlgRight;
            if (Up) result += FlgUp;
            return result;
        }

        #endregion

        #endregion
    }
}
