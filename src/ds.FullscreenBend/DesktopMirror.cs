// Captures the virtual display with DXGI desktop duplication and draws it into the mirror window
// through a flip-model swap chain. The frame stays on the GPU; only changed frames are presented. The buffers keep the
// size the area had at start; a window resized meanwhile gets the picture stretched until the new size is applied.
// The pointer is drawn as a separate alpha-blended quad. At most one picture waits for the screen (frame latency 1, two
// buffers). The delay from the picture on the virtual display to its hand-over to the real monitor is measured: shown as
// average per second (Stats, title bar of the movable window) and written into the log once a minute.
// Depends on: Vortice.Direct3D11 / DXGI / D3DCompiler, DisplayLayout, PointerShape.

using System.Runtime.InteropServices;
using Vortice.D3DCompiler;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;

namespace ds.FullscreenBend;

internal sealed class DesktopMirror : IDisposable
{
    private const string ShaderSource = """
        cbuffer Quad : register(b0) { float4 Rect; };
        Texture2D Source : register(t0);
        SamplerState Linear : register(s0);

        struct VsOut { float4 Pos : SV_POSITION; float2 Uv : TEXCOORD0; };

        VsOut VsMain(uint id : SV_VertexID)
        {
            float2 uv = float2(id & 1, id >> 1);
            VsOut o;
            o.Pos = float4(lerp(Rect.x, Rect.z, uv.x), lerp(Rect.y, Rect.w, uv.y), 0, 1);
            o.Uv = uv;
            return o;
        }

        float4 PsDesktop(VsOut i) : SV_TARGET { return float4(Source.Sample(Linear, i.Uv).rgb, 1); }

        float4 PsPointer(VsOut i) : SV_TARGET { return Source.Sample(Linear, i.Uv); }
        """;

    private readonly DisplayLayout _layout;
    private readonly IntPtr _windowHandle;
    private readonly Thread _thread;
    private volatile bool _running;

    private long _framePresented;
    private long _secondStart = System.Diagnostics.Stopwatch.GetTimestamp();
    private double _secondDelay;
    private int _secondFrames;
    private long _minuteStart = System.Diagnostics.Stopwatch.GetTimestamp();
    private double _minuteDelay;
    private double _minuteMax;
    private int _minuteFrames;

    private IDXGIFactory2? _factory;
    private IDXGIOutput1? _output;
    private ID3D11Device? _device;
    private ID3D11DeviceContext? _context;
    private IDXGIOutputDuplication? _duplication;
    private IDXGISwapChain1? _swapChain;
    private ID3D11RenderTargetView? _backBufferView;
    private Size _bufferSize;

    private ID3D11VertexShader? _vertexShader;
    private ID3D11PixelShader? _desktopShader;
    private ID3D11PixelShader? _pointerShader;
    private ID3D11Buffer? _quadBuffer;
    private ID3D11SamplerState? _sampler;
    private ID3D11BlendState? _alphaBlend;

    private ID3D11Texture2D? _desktopTexture;
    private ID3D11ShaderResourceView? _desktopView;
    private ID3D11Texture2D? _pointerTexture;
    private ID3D11ShaderResourceView? _pointerView;

    private int _pointerX;
    private int _pointerY;
    private int _pointerWidth;
    private int _pointerHeight;
    private bool _pointerVisible;
    private byte[] _pointerBuffer = new byte[64 * 64 * 4];

    public DesktopMirror(DisplayLayout layout, IntPtr windowHandle)
    {
        _layout = layout;
        _windowHandle = windowHandle;
        _thread = new Thread(Run) { IsBackground = true, Name = "FullscreenBend capture", Priority = ThreadPriority.AboveNormal };
    }

    // Average delay in ms and pictures per second over the last second; 0 while nothing changes.
    public (double DelayMs, int Fps) Stats { get; private set; }

    public void Start()
    {
        _running = true;
        _thread.Start();
    }

    public void Dispose()
    {
        _running = false;

        if (_thread.IsAlive)
            _thread.Join(2000);
    }


    // --- Setup

    private void Initialize()
    {
        IDXGIAdapter1? adapter = null;

        for (var attempt = 0; adapter == null; attempt++)
        {
            _factory?.Dispose();
            _factory = DXGI.CreateDXGIFactory1<IDXGIFactory2>();
            adapter = TryFindOutput(out _output);

            if (adapter == null)
            {
                if (attempt >= 20 || !_running)
                    throw new InvalidOperationException($"No DXGI output found for {_layout.VirtualDeviceName}.");

                Thread.Sleep(250);
            }
        }

        D3D11.D3D11CreateDevice(adapter, DriverType.Unknown, DeviceCreationFlags.BgraSupport,
            [FeatureLevel.Level_11_0], out _device, out _context).CheckError();
        adapter.Dispose();

        using (var dxgiDevice = _device!.QueryInterface<IDXGIDevice1>())
            dxgiDevice.MaximumFrameLatency = 1;

        // Full size of the virtual display: a smaller window (smaller monitor, resizing) only scales the picture down.
        _bufferSize = _layout.VirtualBounds.Size;
        _swapChain = _factory!.CreateSwapChainForHwnd(_device, _windowHandle, new SwapChainDescription1
        {
            Width = (uint)_bufferSize.Width,
            Height = (uint)_bufferSize.Height,
            Format = Format.B8G8R8A8_UNorm,
            BufferCount = 2,
            BufferUsage = Usage.RenderTargetOutput,
            SampleDescription = new SampleDescription(1, 0),
            SwapEffect = SwapEffect.FlipDiscard,
            Scaling = Scaling.Stretch,
            AlphaMode = AlphaMode.Ignore
        });
        _factory.MakeWindowAssociation(_windowHandle, WindowAssociationFlags.IgnoreAll);

        using (var backBuffer = _swapChain.GetBuffer<ID3D11Texture2D>(0))
            _backBufferView = _device.CreateRenderTargetView(backBuffer);

        CreatePipeline();
        CreateDuplication();
    }

    private IDXGIAdapter1? TryFindOutput(out IDXGIOutput1? output)
    {
        var deviceName = _layout.VirtualDeviceName;

        for (uint a = 0; _factory!.EnumAdapters1(a, out var adapter).Success; a++)
        {
            for (uint o = 0; adapter.EnumOutputs(o, out var candidate).Success; o++)
            {
                if (string.Equals(candidate.Description.DeviceName, deviceName, StringComparison.OrdinalIgnoreCase))
                {
                    output = candidate.QueryInterface<IDXGIOutput1>();
                    candidate.Dispose();
                    return adapter;
                }

                candidate.Dispose();
            }

            adapter.Dispose();
        }

        output = null;
        return null;
    }

    private void CreatePipeline()
    {
        var vertexCode = Compiler.Compile(ShaderSource, "VsMain", "mirror.hlsl", "vs_5_0");
        var desktopCode = Compiler.Compile(ShaderSource, "PsDesktop", "mirror.hlsl", "ps_5_0");
        var pointerCode = Compiler.Compile(ShaderSource, "PsPointer", "mirror.hlsl", "ps_5_0");

        _vertexShader = _device!.CreateVertexShader(vertexCode.Span);
        _desktopShader = _device.CreatePixelShader(desktopCode.Span);
        _pointerShader = _device.CreatePixelShader(pointerCode.Span);

        _quadBuffer = _device.CreateBuffer(new BufferDescription(16, BindFlags.ConstantBuffer, ResourceUsage.Dynamic, CpuAccessFlags.Write));
        _sampler = _device.CreateSamplerState(SamplerDescription.LinearClamp);

        var blend = new BlendDescription();
        blend.RenderTarget[0] = new RenderTargetBlendDescription
        {
            BlendEnable = true,
            SourceBlend = Blend.SourceAlpha,
            DestinationBlend = Blend.InverseSourceAlpha,
            BlendOperation = BlendOperation.Add,
            SourceBlendAlpha = Blend.One,
            DestinationBlendAlpha = Blend.Zero,
            BlendOperationAlpha = BlendOperation.Add,
            RenderTargetWriteMask = ColorWriteEnable.All
        };
        _alphaBlend = _device.CreateBlendState(blend);
    }

    private void CreateDuplication()
    {
        _duplication?.Dispose();
        _duplication = null;

        while (_running)
        {
            try
            {
                _duplication = _output!.DuplicateOutput(_device!);
                return;
            }
            catch (SharpGen.Runtime.SharpGenException ex)
            {
                Log.Verbose($"Desktop duplication not available yet ({ex.ResultCode}), retrying.");
                Thread.Sleep(500);
            }
        }
    }


    // --- Capture loop

    private void Run()
    {
        try
        {
            Initialize();

            while (_running)
            {
                if (_duplication == null)
                    break;

                var result = _duplication.AcquireNextFrame(100, out var info, out var resource);

                if (result.Code == Vortice.DXGI.ResultCode.WaitTimeout.Code)
                    continue;

                if (result.Failure)
                {
                    Log.Warning($"Frame capture lost ({result.Code:X8}), reconnecting.");
                    CreateDuplication();
                    continue;
                }

                var changed = false;

                try
                {
                    if (info.LastPresentTime != 0)
                    {
                        using var frame = resource.QueryInterface<ID3D11Texture2D>();
                        CopyDesktop(frame);
                        _framePresented = info.LastPresentTime;
                        changed = true;
                    }

                    if (info.LastMouseUpdateTime != 0)
                    {
                        _pointerVisible = info.PointerPosition.Visible;
                        _pointerX = info.PointerPosition.Position.X;
                        _pointerY = info.PointerPosition.Position.Y;
                        changed = true;
                    }

                    if (info.PointerShapeBufferSize > 0)
                    {
                        UpdatePointerShape(info.PointerShapeBufferSize);
                        changed = true;
                    }
                }
                finally
                {
                    resource.Dispose();
                    _duplication.ReleaseFrame();
                }

                if (changed && _desktopView != null)
                    Render();
            }
        }
        catch (Exception ex)
        {
            Log.Error($"Capture stopped: {ex}");
        }
        finally
        {
            ReleaseAll();
        }
    }

    private void CopyDesktop(ID3D11Texture2D frame)
    {
        var description = frame.Description;

        if (_desktopTexture == null || _desktopTexture.Description.Width != description.Width || _desktopTexture.Description.Height != description.Height)
        {
            _desktopView?.Dispose();
            _desktopTexture?.Dispose();

            _desktopTexture = _device!.CreateTexture2D(new Texture2DDescription
            {
                Width = description.Width,
                Height = description.Height,
                MipLevels = 1,
                ArraySize = 1,
                Format = description.Format,
                SampleDescription = new SampleDescription(1, 0),
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.ShaderResource
            });
            _desktopView = _device.CreateShaderResourceView(_desktopTexture);
        }

        _context!.CopyResource(_desktopTexture, frame);
    }

    private void UpdatePointerShape(uint size)
    {
        if (_pointerBuffer.Length < size)
            _pointerBuffer = new byte[size];

        var handle = GCHandle.Alloc(_pointerBuffer, GCHandleType.Pinned);

        try
        {
            _duplication!.GetFramePointerShape(size, handle.AddrOfPinnedObject(), out _, out var shapeInfo);

            var pixels = PointerShape.ToBgra(_pointerBuffer, shapeInfo, out var width, out var height);
            CreatePointerTexture(pixels, width, height);
        }
        finally
        {
            handle.Free();
        }
    }

    private void CreatePointerTexture(byte[] pixels, int width, int height)
    {
        _pointerView?.Dispose();
        _pointerTexture?.Dispose();

        var handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);

        try
        {
            _pointerTexture = _device!.CreateTexture2D(new Texture2DDescription
            {
                Width = (uint)width,
                Height = (uint)height,
                MipLevels = 1,
                ArraySize = 1,
                Format = Format.B8G8R8A8_UNorm,
                SampleDescription = new SampleDescription(1, 0),
                Usage = ResourceUsage.Immutable,
                BindFlags = BindFlags.ShaderResource
            }, new SubresourceData(handle.AddrOfPinnedObject(), (uint)width * 4));
            _pointerView = _device.CreateShaderResourceView(_pointerTexture);
        }
        finally
        {
            handle.Free();
        }

        _pointerWidth = width;
        _pointerHeight = height;
    }


    // --- Rendering

    private void Render()
    {
        var context = _context!;
        context.OMSetRenderTargets(_backBufferView!);
        context.RSSetViewport(0, 0, _bufferSize.Width, _bufferSize.Height);
        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleStrip);
        context.VSSetShader(_vertexShader);
        context.VSSetConstantBuffer(0, _quadBuffer);
        context.PSSetSampler(0, _sampler);

        SetQuad(-1, 1, 1, -1);
        context.OMSetBlendState(null);
        context.PSSetShader(_desktopShader);
        context.PSSetShaderResource(0, _desktopView!);
        context.Draw(4, 0);

        if (_pointerVisible && _pointerView != null)
        {
            var source = _layout.VirtualBounds;
            var x0 = _pointerX / (float)source.Width * 2 - 1;
            var y0 = 1 - _pointerY / (float)source.Height * 2;
            var x1 = (_pointerX + _pointerWidth) / (float)source.Width * 2 - 1;
            var y1 = 1 - (_pointerY + _pointerHeight) / (float)source.Height * 2;

            SetQuad(x0, y0, x1, y1);
            context.OMSetBlendState(_alphaBlend);
            context.PSSetShader(_pointerShader);
            context.PSSetShaderResource(0, _pointerView);
            context.Draw(4, 0);
        }

        _swapChain!.Present(0, PresentFlags.None);
        Measure();
    }

    private void Measure()
    {
        var now = System.Diagnostics.Stopwatch.GetTimestamp();
        var frequency = (double)System.Diagnostics.Stopwatch.Frequency;

        if (_framePresented != 0)
        {
            var delay = (now - _framePresented) * 1000 / frequency;
            _framePresented = 0;

            if (delay is >= 0 and < 1000)
            {
                _secondDelay += delay;
                _secondFrames++;
                _minuteDelay += delay;
                _minuteFrames++;
                _minuteMax = Math.Max(_minuteMax, delay);
            }
        }

        if (now - _secondStart >= frequency)
        {
            Stats = _secondFrames > 0 ? (_secondDelay / _secondFrames, (int)Math.Round(_secondFrames * frequency / (now - _secondStart))) : (0, 0);
            _secondStart = now;
            _secondDelay = 0;
            _secondFrames = 0;
        }

        if (now - _minuteStart >= 60 * frequency)
        {
            if (_minuteFrames > 0)
                Log.Write($"Picture delay last minute: average {_minuteDelay / _minuteFrames:0.0} ms, max {_minuteMax:0.0} ms, {_minuteFrames * frequency / (now - _minuteStart):0} pictures/s (virtual display {_layout.VirtualDeviceName}).");

            _minuteStart = now;
            _minuteDelay = 0;
            _minuteMax = 0;
            _minuteFrames = 0;
        }
    }

    private unsafe void SetQuad(float left, float top, float right, float bottom)
    {
        var mapped = _context!.Map(_quadBuffer!, 0, MapMode.WriteDiscard, Vortice.Direct3D11.MapFlags.None);
        var target = (float*)mapped.DataPointer;
        target[0] = left;
        target[1] = top;
        target[2] = right;
        target[3] = bottom;
        _context.Unmap(_quadBuffer!, 0);
    }

    private void ReleaseAll()
    {
        _pointerView?.Dispose();
        _pointerTexture?.Dispose();
        _desktopView?.Dispose();
        _desktopTexture?.Dispose();
        _alphaBlend?.Dispose();
        _sampler?.Dispose();
        _quadBuffer?.Dispose();
        _pointerShader?.Dispose();
        _desktopShader?.Dispose();
        _vertexShader?.Dispose();
        _duplication?.Dispose();
        _backBufferView?.Dispose();
        _swapChain?.Dispose();
        _context?.Dispose();
        _device?.Dispose();
        _output?.Dispose();
        _factory?.Dispose();
    }
}
