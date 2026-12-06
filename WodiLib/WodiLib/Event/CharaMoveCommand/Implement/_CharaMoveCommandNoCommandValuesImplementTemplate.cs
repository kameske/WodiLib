using System;
using System.Collections.Generic;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial class ChangePatternFifth
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public ChangePatternFifth(IChangePatternFifthSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ChangePatternFifth() : this(new ChangePatternFifthSettings())
        {
        }
    }

    public partial record ChangePatternFifthSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class ChangePatternFirst
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public ChangePatternFirst(IChangePatternFirstSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ChangePatternFirst() : this(new ChangePatternFirstSettings())
        {
        }
    }

    public partial record ChangePatternFirstSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class ChangePatternFourth
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public ChangePatternFourth(IChangePatternFourthSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ChangePatternFourth() : this(new ChangePatternFourthSettings())
        {
        }
    }

    public partial record ChangePatternFourthSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class ChangePatternSecond
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public ChangePatternSecond(IChangePatternSecondSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ChangePatternSecond() : this(new ChangePatternSecondSettings())
        {
        }
    }

    public partial record ChangePatternSecondSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class ChangePatternThird
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public ChangePatternThird(IChangePatternThirdSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ChangePatternThird() : this(new ChangePatternThirdSettings())
        {
        }
    }

    public partial record ChangePatternThirdSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class InvalidDrawForefront
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public InvalidDrawForefront(IInvalidDrawForefrontSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public InvalidDrawForefront() : this(new InvalidDrawForefrontSettings())
        {
        }
    }

    public partial record InvalidDrawForefrontSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class InvalidFixDirection
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public InvalidFixDirection(IInvalidFixDirectionSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public InvalidFixDirection() : this(new InvalidFixDirectionSettings())
        {
        }
    }

    public partial record InvalidFixDirectionSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class InvalidMoveAnimation
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public InvalidMoveAnimation(IInvalidMoveAnimationSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public InvalidMoveAnimation() : this(new InvalidMoveAnimationSettings())
        {
        }
    }

    public partial record InvalidMoveAnimationSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class InvalidReadinessAnimation
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public InvalidReadinessAnimation(IInvalidReadinessAnimationSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public InvalidReadinessAnimation() : this(new InvalidReadinessAnimationSettings())
        {
        }
    }

    public partial record InvalidReadinessAnimationSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class InvalidSnake
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public InvalidSnake(IInvalidSnakeSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public InvalidSnake() : this(new InvalidSnakeSettings())
        {
        }
    }

    public partial record InvalidSnakeSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class LookDown
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public LookDown(ILookDownSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public LookDown() : this(new LookDownSettings())
        {
        }
    }

    public partial record LookDownSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class LookLeft
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public LookLeft(ILookLeftSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public LookLeft() : this(new LookLeftSettings())
        {
        }
    }

    public partial record LookLeftSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class LookLeftDown
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public LookLeftDown(ILookLeftDownSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public LookLeftDown() : this(new LookLeftDownSettings())
        {
        }
    }

    public partial record LookLeftDownSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class LookLeftUp
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public LookLeftUp(ILookLeftUpSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public LookLeftUp() : this(new LookLeftUpSettings())
        {
        }
    }

    public partial record LookLeftUpSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class LookRight
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public LookRight(ILookRightSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public LookRight() : this(new LookRightSettings())
        {
        }
    }

    public partial record LookRightSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class LookRightDown
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public LookRightDown(ILookRightDownSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public LookRightDown() : this(new LookRightDownSettings())
        {
        }
    }

    public partial record LookRightDownSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class LookRightUp
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public LookRightUp(ILookRightUpSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public LookRightUp() : this(new LookRightUpSettings())
        {
        }
    }

    public partial record LookRightUpSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class LookUp
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public LookUp(ILookUpSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public LookUp() : this(new LookUpSettings())
        {
        }
    }

    public partial record LookUpSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class MoveAwayFromHero
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public MoveAwayFromHero(IMoveAwayFromHeroSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public MoveAwayFromHero() : this(new MoveAwayFromHeroSettings())
        {
        }
    }

    public partial record MoveAwayFromHeroSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class MoveDown
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public MoveDown(IMoveDownSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public MoveDown() : this(new MoveDownSettings())
        {
        }
    }

    public partial record MoveDownSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class MoveLeft
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public MoveLeft(IMoveLeftSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public MoveLeft() : this(new MoveLeftSettings())
        {
        }
    }

    public partial record MoveLeftSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class MoveLeftDown
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public MoveLeftDown(IMoveLeftDownSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public MoveLeftDown() : this(new MoveLeftDownSettings())
        {
        }
    }

    public partial record MoveLeftDownSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class MoveLeftUp
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public MoveLeftUp(IMoveLeftUpSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public MoveLeftUp() : this(new MoveLeftUpSettings())
        {
        }
    }

    public partial record MoveLeftUpSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class MoveRandom
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public MoveRandom(IMoveRandomSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public MoveRandom() : this(new MoveRandomSettings())
        {
        }
    }

    public partial record MoveRandomSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class MoveRight
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public MoveRight(IMoveRightSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public MoveRight() : this(new MoveRightSettings())
        {
        }
    }

    public partial record MoveRightSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class MoveRightDown
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public MoveRightDown(IMoveRightDownSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public MoveRightDown() : this(new MoveRightDownSettings())
        {
        }
    }

    public partial record MoveRightDownSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class MoveRightUp
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public MoveRightUp(IMoveRightUpSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public MoveRightUp() : this(new MoveRightUpSettings())
        {
        }
    }

    public partial record MoveRightUpSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class MoveTowardHero
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public MoveTowardHero(IMoveTowardHeroSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public MoveTowardHero() : this(new MoveTowardHeroSettings())
        {
        }
    }

    public partial record MoveTowardHeroSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class MoveUp
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public MoveUp(IMoveUpSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public MoveUp() : this(new MoveUpSettings())
        {
        }
    }

    public partial record MoveUpSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class SetStepFull
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public SetStepFull(ISetStepFullSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public SetStepFull() : this(new SetStepFullSettings())
        {
        }
    }

    public partial record SetStepFullSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class SetStepHalf
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public SetStepHalf(ISetStepHalfSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public SetStepHalf() : this(new SetStepHalfSettings())
        {
        }
    }

    public partial record SetStepHalfSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class StepBackward
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public StepBackward(IStepBackwardSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public StepBackward() : this(new StepBackwardSettings())
        {
        }
    }

    public partial record StepBackwardSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class StepForward
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public StepForward(IStepForwardSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public StepForward() : this(new StepForwardSettings())
        {
        }
    }

    public partial record StepForwardSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class TurnLeft
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public TurnLeft(ITurnLeftSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public TurnLeft() : this(new TurnLeftSettings())
        {
        }
    }

    public partial record TurnLeftSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class TurnLorR
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public TurnLorR(ITurnLorRSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public TurnLorR() : this(new TurnLorRSettings())
        {
        }
    }

    public partial record TurnLorRSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class TurnRandom
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public TurnRandom(ITurnRandomSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public TurnRandom() : this(new TurnRandomSettings())
        {
        }
    }

    public partial record TurnRandomSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class TurnRight
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public TurnRight(ITurnRightSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public TurnRight() : this(new TurnRightSettings())
        {
        }
    }

    public partial record TurnRightSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class TurnRound
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public TurnRound(ITurnRoundSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public TurnRound() : this(new TurnRoundSettings())
        {
        }
    }

    public partial record TurnRoundSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class TurnTail
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public TurnTail(ITurnTailSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public TurnTail() : this(new TurnTailSettings())
        {
        }
    }

    public partial record TurnTailSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class ValidDrawForefront
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public ValidDrawForefront(IValidDrawForefrontSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ValidDrawForefront() : this(new ValidDrawForefrontSettings())
        {
        }
    }

    public partial record ValidDrawForefrontSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class ValidFixDirection
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public ValidFixDirection(IValidFixDirectionSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ValidFixDirection() : this(new ValidFixDirectionSettings())
        {
        }
    }

    public partial record ValidFixDirectionSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class ValidMoveAnimation
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public ValidMoveAnimation(IValidMoveAnimationSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ValidMoveAnimation() : this(new ValidMoveAnimationSettings())
        {
        }
    }

    public partial record ValidMoveAnimationSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class ValidReadinessAnimation
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public ValidReadinessAnimation(IValidReadinessAnimationSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ValidReadinessAnimation() : this(new ValidReadinessAnimationSettings())
        {
        }
    }

    public partial record ValidReadinessAnimationSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

    public partial class ValidSnake
    {
        private const int VALUE_LENGHT = 0;

        private readonly CharaMoveCommandInternal impl;

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        public ValidSnake(IValidSnakeSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: (_, _2, _3) => {}
            );
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ValidSnake() : this(new ValidSnakeSettings())
        {
        }
    }

    public partial record ValidSnakeSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues
            => Array.Empty<CharaMoveCommandValue>();
    }

}