using System.Diagnostics.CodeAnalysis;

namespace WodiLib.Event
{
    public partial class CharaMoveCommand
    {
        /// <summary>
        ///     <see cref="AddValue"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            AddValue? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ApproachEvent"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ApproachEvent? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ApproachPosition"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ApproachPosition? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="AssignValue"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            AssignValue? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ChangeGraphic"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ChangeGraphic? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ChangeHeight"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ChangeHeight? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ChangePatternFifth"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ChangePatternFifth? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ChangePatternFirst"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ChangePatternFirst? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ChangePatternFourth"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ChangePatternFourth? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ChangePatternSecond"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ChangePatternSecond? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ChangePatternThird"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ChangePatternThird? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ChangePenetration"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ChangePenetration? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="InvalidDrawForefront"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            InvalidDrawForefront? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="InvalidFixDirection"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            InvalidFixDirection? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="InvalidMoveAnimation"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            InvalidMoveAnimation? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="InvalidReadinessAnimation"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            InvalidReadinessAnimation? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="InvalidSnake"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            InvalidSnake? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="Jump"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            Jump? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="LookDown"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            LookDown? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="LookLeft"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            LookLeft? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="LookLeftDown"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            LookLeftDown? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="LookLeftUp"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            LookLeftUp? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="LookRight"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            LookRight? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="LookRightDown"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            LookRightDown? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="LookRightUp"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            LookRightUp? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="LookUp"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            LookUp? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="MoveAwayFromHero"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            MoveAwayFromHero? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="MoveDown"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            MoveDown? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="MoveLeft"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            MoveLeft? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="MoveLeftDown"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            MoveLeftDown? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="MoveLeftUp"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            MoveLeftUp? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="MoveRandom"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            MoveRandom? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="MoveRight"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            MoveRight? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="MoveRightDown"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            MoveRightDown? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="MoveRightUp"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            MoveRightUp? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="MoveTowardHero"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            MoveTowardHero? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="MoveUp"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            MoveUp? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="PlaySE"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            PlaySE? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="SetAnimateSpeed"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            SetAnimateSpeed? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="SetMoveFrequency"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            SetMoveFrequency? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="SetMoveSpeed"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            SetMoveSpeed? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="SetStepFull"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            SetStepFull? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="SetStepHalf"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            SetStepHalf? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="StepBackward"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            StepBackward? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="StepForward"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            StepForward? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="TurnLeft"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            TurnLeft? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="TurnLorR"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            TurnLorR? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="TurnRandom"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            TurnRandom? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="TurnRight"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            TurnRight? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="TurnRound"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            TurnRound? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="TurnTail"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            TurnTail? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ValidDrawForefront"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ValidDrawForefront? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ValidFixDirection"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ValidFixDirection? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ValidMoveAnimation"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ValidMoveAnimation? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ValidReadinessAnimation"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ValidReadinessAnimation? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="ValidSnake"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            ValidSnake? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

        /// <summary>
        ///     <see cref="WaitMoveCommand"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommand?(
            WaitMoveCommand? src
        )
            => src is null
                ? null
                : new CharaMoveCommand((ICharaMoveCommand)src);

    }
}