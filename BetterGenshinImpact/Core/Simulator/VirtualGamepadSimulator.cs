using BetterGenshinImpact.Core.Simulator.Extensions;
using BetterGenshinImpact.Core.Config;
using BetterGenshinImpact.GameTask;
using Microsoft.Extensions.Logging;
using Nefarius.ViGEm.Client;
using Nefarius.ViGEm.Client.Targets;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System;
using System.Threading;

namespace BetterGenshinImpact.Core.Simulator;

public sealed class VirtualGamepadSimulator : IDisposable
{
    private const int PressMilliseconds = 160;
    private readonly object _lock = new();
    private readonly ILogger<VirtualGamepadSimulator> _logger = App.GetLogger<VirtualGamepadSimulator>();
    private ViGEmClient? _client;
    private IXbox360Controller? _controller;
    private bool _disabled;

    public bool TrySimulateAction(GIActions action, KeyType type = KeyType.KeyPress)
    {
        var gamepadKey = TaskContext.Instance().Config.KeyBindingsConfig.GetGamepadActionBinding(action);
        if (gamepadKey == GamepadKeyId.None)
        {
            return false;
        }

        if (!EnsureConnected())
        {
            return false;
        }

        SimulateGamepadKey(gamepadKey, type);
        return true;
    }

    public bool TrySimulateKey(GamepadKeyId gamepadKey, KeyType type = KeyType.KeyPress)
    {
        if (gamepadKey == GamepadKeyId.None || !EnsureConnected())
        {
            return false;
        }

        SimulateGamepadKey(gamepadKey, type);
        return true;
    }

    public void ReleaseAll()
    {
        if (_controller == null)
        {
            return;
        }

        lock (_lock)
        {
            _controller.ResetReport();
            _controller.SubmitReport();
        }
    }

    private bool EnsureConnected()
    {
        if (_disabled)
        {
            return false;
        }

        if (_controller != null)
        {
            return true;
        }

        lock (_lock)
        {
            if (_controller != null)
            {
                return true;
            }

            try
            {
                _client = new ViGEmClient();
                _controller = _client.CreateXbox360Controller();
                _controller.AutoSubmitReport = true;
                _controller.Connect();
                _logger.LogInformation("虚拟Xbox 360手柄已连接");
                return true;
            }
            catch (Exception e)
            {
                _controller = null;
                _client?.Dispose();
                _client = null;
                _disabled = true;
                _logger.LogWarning(e, "虚拟手柄连接失败，已回退到键鼠输入。请确认已安装 ViGEmBus 驱动");
                return false;
            }
        }
    }

    private void SimulateButton(Xbox360Button button, KeyType type)
    {
        switch (type)
        {
            case KeyType.KeyDown:
                SetButton(button, true);
                break;
            case KeyType.KeyUp:
                SetButton(button, false);
                break;
            case KeyType.Hold:
                SetButton(button, true);
                Thread.Sleep(1000);
                SetButton(button, false);
                break;
            default:
                SetButton(button, true);
                Thread.Sleep(PressMilliseconds);
                SetButton(button, false);
                break;
        }
    }

    private void SimulateGamepadKey(GamepadKeyId gamepadKey, KeyType type)
    {
        switch (gamepadKey)
        {
            case GamepadKeyId.A:
                SimulateButton(Xbox360Button.A, type);
                break;
            case GamepadKeyId.B:
                SimulateButton(Xbox360Button.B, type);
                break;
            case GamepadKeyId.X:
                SimulateButton(Xbox360Button.X, type);
                break;
            case GamepadKeyId.Y:
                SimulateButton(Xbox360Button.Y, type);
                break;
            case GamepadKeyId.LeftShoulder:
                SimulateButton(Xbox360Button.LeftShoulder, type);
                break;
            case GamepadKeyId.RightShoulder:
                SimulateButton(Xbox360Button.RightShoulder, type);
                break;
            case GamepadKeyId.LeftTrigger:
                SimulateSlider(Xbox360Slider.LeftTrigger, type);
                break;
            case GamepadKeyId.RightTrigger:
                SimulateSlider(Xbox360Slider.RightTrigger, type);
                break;
            case GamepadKeyId.Back:
                SimulateButton(Xbox360Button.Back, type);
                break;
            case GamepadKeyId.Start:
                SimulateButton(Xbox360Button.Start, type);
                break;
            case GamepadKeyId.LeftThumb:
                SimulateButton(Xbox360Button.LeftThumb, type);
                break;
            case GamepadKeyId.RightThumb:
                SimulateButton(Xbox360Button.RightThumb, type);
                break;
            case GamepadKeyId.DPadUp:
                SimulateButton(Xbox360Button.Up, type);
                break;
            case GamepadKeyId.DPadDown:
                SimulateButton(Xbox360Button.Down, type);
                break;
            case GamepadKeyId.DPadLeft:
                SimulateButton(Xbox360Button.Left, type);
                break;
            case GamepadKeyId.DPadRight:
                SimulateButton(Xbox360Button.Right, type);
                break;
            case GamepadKeyId.LeftStickUp:
                SimulateAxis(Xbox360Axis.LeftThumbY, short.MaxValue, type);
                break;
            case GamepadKeyId.LeftStickDown:
                SimulateAxis(Xbox360Axis.LeftThumbY, short.MinValue, type);
                break;
            case GamepadKeyId.LeftStickLeft:
                SimulateAxis(Xbox360Axis.LeftThumbX, short.MinValue, type);
                break;
            case GamepadKeyId.LeftStickRight:
                SimulateAxis(Xbox360Axis.LeftThumbX, short.MaxValue, type);
                break;
            case GamepadKeyId.RightStickUp:
                SimulateAxis(Xbox360Axis.RightThumbY, short.MaxValue, type);
                break;
            case GamepadKeyId.RightStickDown:
                SimulateAxis(Xbox360Axis.RightThumbY, short.MinValue, type);
                break;
            case GamepadKeyId.RightStickLeft:
                SimulateAxis(Xbox360Axis.RightThumbX, short.MinValue, type);
                break;
            case GamepadKeyId.RightStickRight:
                SimulateAxis(Xbox360Axis.RightThumbX, short.MaxValue, type);
                break;
        }
    }

    private void SimulateAxis(Xbox360Axis axis, short value, KeyType type)
    {
        switch (type)
        {
            case KeyType.KeyDown:
                SetAxis(axis, value);
                break;
            case KeyType.KeyUp:
                SetAxis(axis, 0);
                break;
            case KeyType.Hold:
                SetAxis(axis, value);
                Thread.Sleep(1000);
                SetAxis(axis, 0);
                break;
            default:
                SetAxis(axis, value);
                Thread.Sleep(PressMilliseconds);
                SetAxis(axis, 0);
                break;
        }
    }

    private void SimulateSlider(Xbox360Slider slider, KeyType type)
    {
        switch (type)
        {
            case KeyType.KeyDown:
                SetSlider(slider, byte.MaxValue);
                break;
            case KeyType.KeyUp:
                SetSlider(slider, 0);
                break;
            case KeyType.Hold:
                SetSlider(slider, byte.MaxValue);
                Thread.Sleep(1000);
                SetSlider(slider, 0);
                break;
            default:
                SetSlider(slider, byte.MaxValue);
                Thread.Sleep(PressMilliseconds);
                SetSlider(slider, 0);
                break;
        }
    }

    private void SetButton(Xbox360Button button, bool pressed)
    {
        lock (_lock)
        {
            _controller?.SetButtonState(button, pressed);
            _controller?.SubmitReport();
        }
    }

    private void SetAxis(Xbox360Axis axis, short value)
    {
        lock (_lock)
        {
            _controller?.SetAxisValue(axis, value);
            _controller?.SubmitReport();
        }
    }

    private void SetSlider(Xbox360Slider slider, byte value)
    {
        lock (_lock)
        {
            _controller?.SetSliderValue(slider, value);
            _controller?.SubmitReport();
        }
    }

    public void Dispose()
    {
        lock (_lock)
        {
            _controller?.Disconnect();
            _controller = null;
            _client?.Dispose();
            _client = null;
        }
    }
}
