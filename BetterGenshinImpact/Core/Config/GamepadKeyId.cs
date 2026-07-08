using System.Collections.Generic;

namespace BetterGenshinImpact.Core.Config;

public enum GamepadKeyId
{
    None,
    A,
    B,
    X,
    Y,
    LeftShoulder,
    RightShoulder,
    LeftTrigger,
    RightTrigger,
    Back,
    Start,
    LeftThumb,
    RightThumb,
    DPadUp,
    DPadDown,
    DPadLeft,
    DPadRight,
    LeftStickUp,
    LeftStickDown,
    LeftStickLeft,
    LeftStickRight,
    RightStickUp,
    RightStickDown,
    RightStickLeft,
    RightStickRight,
}

public static class GamepadKeyIdConverter
{
    public static IReadOnlyList<KeyValuePair<GamepadKeyId, string>> Options { get; } =
    [
        new(GamepadKeyId.None, "<未指定>"),
        new(GamepadKeyId.A, "A"),
        new(GamepadKeyId.B, "B"),
        new(GamepadKeyId.X, "X"),
        new(GamepadKeyId.Y, "Y"),
        new(GamepadKeyId.LeftShoulder, "LB"),
        new(GamepadKeyId.RightShoulder, "RB"),
        new(GamepadKeyId.LeftTrigger, "LT"),
        new(GamepadKeyId.RightTrigger, "RT"),
        new(GamepadKeyId.Back, "Back"),
        new(GamepadKeyId.Start, "Start"),
        new(GamepadKeyId.LeftThumb, "左摇杆按下"),
        new(GamepadKeyId.RightThumb, "右摇杆按下"),
        new(GamepadKeyId.DPadUp, "十字键上"),
        new(GamepadKeyId.DPadDown, "十字键下"),
        new(GamepadKeyId.DPadLeft, "十字键左"),
        new(GamepadKeyId.DPadRight, "十字键右"),
        new(GamepadKeyId.LeftStickUp, "左摇杆上"),
        new(GamepadKeyId.LeftStickDown, "左摇杆下"),
        new(GamepadKeyId.LeftStickLeft, "左摇杆左"),
        new(GamepadKeyId.LeftStickRight, "左摇杆右"),
        new(GamepadKeyId.RightStickUp, "右摇杆上"),
        new(GamepadKeyId.RightStickDown, "右摇杆下"),
        new(GamepadKeyId.RightStickLeft, "右摇杆左"),
        new(GamepadKeyId.RightStickRight, "右摇杆右"),
    ];

    public static string ToName(this GamepadKeyId value)
    {
        foreach (var option in Options)
        {
            if (option.Key == value)
            {
                return option.Value;
            }
        }

        return value.ToString();
    }
}
