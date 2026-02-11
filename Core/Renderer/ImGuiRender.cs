using ImGuiNET;
using System.Numerics;
using static palais.Core.Renderer.GL;

namespace palais.Core.Renderer;

public unsafe class ImGuiRender : IDisposable
{
    private bool _initialized;
    private int _shaderHandle, _vertHandle, _fragHandle;
    private int _attribLocationTex, _attribLocationProjMtx;
    private int _attribLocationVtxPos, _attribLocationVtxUV, _attribLocationVtxColor;
    private uint _vboHandle, _elementsHandle;
    private uint _fontTexture;

    public IntPtr Context { get; private set; }

    public static ImFontPtr FontRegular;
    public static ImFontPtr FontBold;
    public static ImFontPtr FontPixel;

    public ImGuiRender()
    {
        Context = ImGui.CreateContext();
        ImGui.SetCurrentContext(Context);

        ImGui.StyleColorsDark();

        var io = ImGui.GetIO();
        io.BackendFlags |= ImGuiBackendFlags.RendererHasVtxOffset;
        io.BackendFlags |= ImGuiBackendFlags.HasMouseCursors;
        io.BackendFlags |= ImGuiBackendFlags.HasSetMousePos;
        io.ConfigFlags |= ImGuiConfigFlags.NavEnableKeyboard;

        IntPtr ranges = io.Fonts.GetGlyphRangesCyrillic();

        string fontsPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string verdanaPath = Path.Combine(fontsPath, "verdana.ttf");
        string verdanaBoldPath = Path.Combine(fontsPath, "verdanab.ttf");

        if (File.Exists(verdanaPath))
            FontRegular = io.Fonts.AddFontFromFileTTF(verdanaPath, 14.0f, null, ranges);
        else
            FontRegular = io.Fonts.AddFontDefault();

        if (File.Exists(verdanaBoldPath))
            FontBold = io.Fonts.AddFontFromFileTTF(verdanaBoldPath, 14.0f, null, ranges);
        else
            FontBold = FontRegular;

        try
        {
            byte[] fontData = PixelFont.Data;

            if (fontData != null && fontData.Length > 0)
            {
                fixed (byte* pFont = fontData)
                {
                    var nativeConfig = ImGuiNative.ImFontConfig_ImFontConfig();
                    var fontConfig = new ImFontConfigPtr(nativeConfig);

                    fontConfig.FontData = IntPtr.Zero;

                    fontConfig.FontDataOwnedByAtlas = true;

                    fontConfig.PixelSnapH = true;
                    fontConfig.OversampleH = 1;
                    fontConfig.OversampleV = 1;
                    fontConfig.RasterizerMultiply = 1.0f;

                    FontPixel = io.Fonts.AddFontFromMemoryTTF((IntPtr)pFont, fontData.Length, 10.0f, fontConfig, ranges);
                }
            }
            else
            {
                FontPixel = io.Fonts.AddFontDefault();
            }
        }
        catch
        {
            FontPixel = io.Fonts.AddFontDefault();
        }

        BuildFontAtlas();
        InitGl();
        _initialized = true;
    }

    public void Render(Vector2 displaySize, Action onUIRender)
    {
        if (!_initialized) return;

        ImGui.SetCurrentContext(Context);

        var io = ImGui.GetIO();
        io.DisplaySize = displaySize;
        io.DeltaTime = 1f / 60f;

        ImGui.NewFrame();
        onUIRender?.Invoke();
        ImGui.Render();
        RenderDrawData(ImGui.GetDrawData());
    }

    private void RenderDrawData(ImDrawDataPtr drawData)
    {
        GetInteger(GL_ACTIVE_TEXTURE, out int lastActiveTexture);
        ActiveTexture(GL_TEXTURE0);
        GetInteger(GL_CURRENT_PROGRAM, out int lastProgram);
        GetInteger(GL_TEXTURE_BINDING_2D, out int lastTexture);
        GetInteger(GL_ARRAY_BUFFER_BINDING, out int lastArrayBuffer);
        GetInteger(GL_ELEMENT_ARRAY_BUFFER_BINDING, out int lastElementArrayBuffer);

        Enable(GL_BLEND);
        BlendEquation(GL_FUNC_ADD);
        BlendFunc(GL_SRC_ALPHA, GL_ONE_MINUS_SRC_ALPHA);
        Disable(GL_CULL_FACE);
        Disable(GL_DEPTH_TEST);
        Enable(GL_SCISSOR_TEST);

        var io = ImGui.GetIO();
        Viewport(0, 0, (int)io.DisplaySize.X, (int)io.DisplaySize.Y);

        float L = 0; float R = io.DisplaySize.X;
        float T = 0; float B = io.DisplaySize.Y;
        Span<float> ortho = stackalloc float[16]
        {
            2.0f/(R-L), 0.0f, 0.0f, 0.0f,
            0.0f, 2.0f/(T-B), 0.0f, 0.0f,
            0.0f, 0.0f, -1.0f, 0.0f,
            (R+L)/(L-R), (T+B)/(B-T), 0.0f, 1.0f
        };

        UseProgram(_shaderHandle);
        Uniform1i(_attribLocationTex, 0);
        UniformMatrix4fv(_attribLocationProjMtx, 1, false, ortho);

        if (_vboHandle != 0) BindBuffer(GL_ARRAY_BUFFER, _vboHandle);

        IntPtr* cmdListsArray = (IntPtr*)drawData.CmdLists.Data;

        for (int n = 0; n < drawData.CmdListsCount; n++)
        {
            ImDrawListPtr cmdList = new ImDrawListPtr(cmdListsArray[n]);

            BindBuffer(GL_ARRAY_BUFFER, _vboHandle);
            BufferData(GL_ARRAY_BUFFER, (IntPtr)(cmdList.VtxBuffer.Size * sizeof(ImDrawVert)), cmdList.VtxBuffer.Data, GL_STREAM_DRAW);

            BindBuffer(GL_ELEMENT_ARRAY_BUFFER, _elementsHandle);
            BufferData(GL_ELEMENT_ARRAY_BUFFER, (IntPtr)(cmdList.IdxBuffer.Size * sizeof(ushort)), cmdList.IdxBuffer.Data, GL_STREAM_DRAW);

            EnableVertexAttribArray(_attribLocationVtxPos);
            EnableVertexAttribArray(_attribLocationVtxUV);
            EnableVertexAttribArray(_attribLocationVtxColor);

            VertexAttribPointer(_attribLocationVtxPos, 2, GL_FLOAT, false, sizeof(ImDrawVert), (IntPtr)0);
            VertexAttribPointer(_attribLocationVtxUV, 2, GL_FLOAT, false, sizeof(ImDrawVert), (IntPtr)8);
            VertexAttribPointer(_attribLocationVtxColor, 4, GL_UNSIGNED_BYTE, true, sizeof(ImDrawVert), (IntPtr)16);

            for (int cmd_i = 0; cmd_i < cmdList.CmdBuffer.Size; cmd_i++)
            {
                ImDrawCmdPtr pcmd = cmdList.CmdBuffer[cmd_i];
                if (pcmd.UserCallback != IntPtr.Zero) continue;

                BindTexture(GL_TEXTURE_2D, (int)pcmd.TextureId);

                int clipX = (int)pcmd.ClipRect.X;
                int clipY = (int)(io.DisplaySize.Y - pcmd.ClipRect.W);
                int clipW = (int)(pcmd.ClipRect.Z - pcmd.ClipRect.X);
                int clipH = (int)(pcmd.ClipRect.W - pcmd.ClipRect.Y);

                Scissor(clipX, clipY, clipW, clipH);

                DrawElements(GL_TRIANGLES, (int)pcmd.ElemCount, GL_UNSIGNED_SHORT, (IntPtr)(pcmd.IdxOffset * 2));
            }
        }

        UseProgram(lastProgram);
        BindTexture(GL_TEXTURE_2D, lastTexture);
        BindBuffer(GL_ARRAY_BUFFER, (uint)lastArrayBuffer);
        BindBuffer(GL_ELEMENT_ARRAY_BUFFER, (uint)lastElementArrayBuffer);
        Disable(GL_SCISSOR_TEST);
    }

    private void BuildFontAtlas()
    {
        var io = ImGui.GetIO();
        io.Fonts.GetTexDataAsRGBA32(out byte* pixels, out int width, out int height);
        GetInteger(GL_TEXTURE_BINDING_2D, out int lastTexture);
        GenTextures(1, out _fontTexture);
        BindTexture(GL_TEXTURE_2D, (int)_fontTexture);
        TexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MIN_FILTER, GL_LINEAR);
        TexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MAG_FILTER, GL_LINEAR);
        TexImage2D(GL_TEXTURE_2D, 0, GL_RGBA, width, height, 0, GL_RGBA, GL_UNSIGNED_BYTE, (IntPtr)pixels);
        io.Fonts.SetTexID((IntPtr)_fontTexture);
        BindTexture(GL_TEXTURE_2D, lastTexture);
    }

    private void InitGl()
    {
        LoadProcs();
        string vertexSource = "#version 130\nuniform mat4 ProjMtx;\nin vec2 Position;\nin vec2 UV;\nin vec4 Color;\nout vec2 Frag_UV;\nout vec4 Frag_Color;\nvoid main() {\n   Frag_UV = UV;\n   Frag_Color = Color;\n   gl_Position = ProjMtx * vec4(Position.xy,0,1);\n}";
        string fragmentSource = "#version 130\nuniform sampler2D Texture;\nin vec2 Frag_UV;\nin vec4 Frag_Color;\nout vec4 Out_Color;\nvoid main() {\n   Out_Color = Frag_Color * texture(Texture, Frag_UV.st);\n}";
        _shaderHandle = CreateProgram();
        _vertHandle = CreateShader(GL_VERTEX_SHADER);
        _fragHandle = CreateShader(GL_FRAGMENT_SHADER);
        ShaderSource(_vertHandle, vertexSource);
        CompileShader(_vertHandle);
        ShaderSource(_fragHandle, fragmentSource);
        CompileShader(_fragHandle);
        AttachShader(_shaderHandle, _vertHandle);
        AttachShader(_shaderHandle, _fragHandle);
        LinkProgram(_shaderHandle);
        _attribLocationTex = GetUniformLocation(_shaderHandle, "Texture");
        _attribLocationProjMtx = GetUniformLocation(_shaderHandle, "ProjMtx");
        _attribLocationVtxPos = GetAttribLocation(_shaderHandle, "Position");
        _attribLocationVtxUV = GetAttribLocation(_shaderHandle, "UV");
        _attribLocationVtxColor = GetAttribLocation(_shaderHandle, "Color");
        GenBuffers(1, out _vboHandle);
        GenBuffers(1, out _elementsHandle);
    }

    public void Dispose()
    {
        if (_initialized) ImGui.DestroyContext();
    }
}