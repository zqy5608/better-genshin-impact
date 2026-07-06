using BetterGenshinImpact.Core.Simulator.Extensions;
using Microsoft.Extensions.Logging;
using Nefarius.ViGEm.Client;
using Nefarius.ViGEm.Client.Targets;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System;
using System.Threading;

namespace BetterGenshinImpact.Core.Simulator;

public sealed class VirtualGamepadSimulator : IDisposable
{
    private const int PressMilliseconds = 60;
    private readonly object _lock = new();
    private readonly ILogger<VirtualGamepadSimulator> _logger = App.GetLogger<VirtualGamepadSimulator>();
    private ViGEmClient? _client;
    private IXbox360Controller? _controller;
    private bool _disabled;

    public bool TrySimulateAction(GIActions action, KeyType type = KeyType.KeyPress)
    {
        if (!EnsureConnected())
        {
            return false;
        }

        switch (action)
        {
            case GIActions.PickUpOrInteract:
                SimulateButton(Xbox360Button.X, type);
                return true;
            case GIActions.MoveForward:
                SimulateAxis(Xbox360Axis.LeftThumbY, short.MaxValue, type);
                return true;
            case GIActions.MoveBackward:
                SimulateAxis(Xbox360Axis.LeftThumbY, short.MinValue, type);
                return true;
            default:
                return false;
        }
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

    private void SetButton(Xbox360Button button, bool pressed)
    {
        lock (_lock)
        {
            _controller?.SetButtonState(button, pressed);
        }
    }

    private void SetAxis(Xbox360Axis axis, short value)
    {
        lock (_lock)
        {
            _controller?.SetAxisValue(axis, value);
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
