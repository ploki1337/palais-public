using System.Runtime.InteropServices;

namespace palais.Core.Renderer;

public static unsafe partial class GL
{
    private const string Lib = "opengl32.dll";

    public const int GL_TRIANGLES = 0x0004;
    public const int GL_LINES = 0x0001;
    public const int GL_DEPTH_TEST = 0x0B71;
    public const int GL_BLEND = 0x0BE2;
    public const int GL_ALWAYS = 0x0207;
    public const int GL_LEQUAL = 0x0203;
    public const int GL_LESS = 0x0201;
    public const int GL_CURRENT_PROGRAM = 0x8B8D;
    public const int GL_ZERO = 0;
    public const int GL_ONE = 1;
    public const int GL_CONSTANT_COLOR = 0x8001;
    public const int GL_SRC_ALPHA = 0x0302;
    public const int GL_ONE_MINUS_SRC_ALPHA = 0x0303;
    public const int GL_DRAW_BUFFER = 0x0C01;
    public const int GL_ACTIVE_TEXTURE = 0x84E0;
    public const int GL_TEXTURE0 = 0x84C0;
    public const int GL_TEXTURE_BINDING_2D = 0x8069;
    public const int GL_ARRAY_BUFFER_BINDING = 0x8894;
    public const int GL_ELEMENT_ARRAY_BUFFER_BINDING = 0x8895;
    public const int GL_VERTEX_ARRAY_BINDING = 0x85B5;
    public const int GL_FUNC_ADD = 0x8006;
    public const int GL_CULL_FACE = 0x0B44;
    public const int GL_SCISSOR_TEST = 0x0C11;
    public const int GL_ARRAY_BUFFER = 0x8892;
    public const int GL_STREAM_DRAW = 0x88E0;
    public const int GL_ELEMENT_ARRAY_BUFFER = 0x8893;
    public const int GL_FLOAT = 0x1406;
    public const int GL_UNSIGNED_BYTE = 0x1401;
    public const int GL_TEXTURE_2D = 0x0DE1;
    public const int GL_UNSIGNED_SHORT = 0x1403;
    public const int GL_LINEAR = 0x2601;
    public const int GL_TEXTURE_MIN_FILTER = 0x2801;
    public const int GL_TEXTURE_MAG_FILTER = 0x2800;
    public const int GL_RGBA = 0x1908;
    public const int GL_VERTEX_SHADER = 0x8B31;
    public const int GL_FRAGMENT_SHADER = 0x8B30;

    [LibraryImport(Lib, EntryPoint = "glDepthFunc")]
    public static partial void DepthFunc(int func);

    [LibraryImport(Lib, EntryPoint = "glDisable")]
    public static partial void Disable(int cap);

    [LibraryImport(Lib, EntryPoint = "glEnable")]
    public static partial void Enable(int cap);

    [LibraryImport(Lib, EntryPoint = "glLineWidth")]
    public static partial void LineWidth(float width);

    [LibraryImport(Lib, EntryPoint = "glBlendFunc")]
    public static partial void BlendFunc(int sfactor, int dfactor);

    [LibraryImport(Lib, EntryPoint = "glGetIntegerv")]
    public static partial void GetInteger(int pname, out int paramsVal);

    [LibraryImport(Lib, EntryPoint = "glViewport")]
    public static partial void Viewport(int x, int y, int width, int height);

    [LibraryImport(Lib, EntryPoint = "glBindTexture")]
    public static partial void BindTexture(int target, int texture);

    [LibraryImport(Lib, EntryPoint = "glScissor")]
    public static partial void Scissor(int x, int y, int width, int height);

    [LibraryImport(Lib, EntryPoint = "glDrawElements")]
    public static partial void DrawElements(int mode, int count, int type, IntPtr indices);

    [LibraryImport(Lib, EntryPoint = "glTexParameteri")]
    public static partial void TexParameteri(int target, int pname, int param);

    [LibraryImport(Lib, EntryPoint = "glTexImage2D")]
    public static partial void TexImage2D(int target, int level, int internalformat, int width, int height, int border, int format, int type, IntPtr pixels);

    [LibraryImport(Lib, EntryPoint = "glGenTextures")]
    public static partial void GenTextures(int n, out uint textures);

    [LibraryImport(Lib, StringMarshalling = StringMarshalling.Utf8)]
    private static partial IntPtr wglGetProcAddress(string name);

    private delegate void glUseProgram_t(int program);
    private delegate void glUniform1i_t(int location, int v0);
    private delegate void glUniformMatrix4fv_t(int location, int count, bool transpose, float* value);
    private delegate void glBindVertexArray_t(uint array);
    private delegate void glBindBuffer_t(int target, uint buffer);
    private delegate void glBufferData_t(int target, IntPtr size, IntPtr data, int usage);
    private delegate void glEnableVertexAttribArray_t(int index);
    private delegate void glVertexAttribPointer_t(int index, int size, int type, bool normalized, int stride, IntPtr pointer);
    private delegate void glBlendEquation_t(int mode);
    private delegate void glActiveTexture_t(int texture);
    private delegate int glCreateProgram_t();
    private delegate int glCreateShader_t(int type);
    private delegate void glShaderSource_t(int shader, int count, byte** @string, int* length);
    private delegate void glCompileShader_t(int shader);
    private delegate void glAttachShader_t(int program, int shader);
    private delegate void glLinkProgram_t(int program);
    private delegate int glGetUniformLocation_t(int program, string name);
    private delegate int glGetAttribLocation_t(int program, string name);
    private delegate void glGenBuffers_t(int n, out uint buffers);

    private static glUseProgram_t? _UseProgram;
    private static glUniform1i_t? _Uniform1i;
    private static glUniformMatrix4fv_t? _UniformMatrix4fv;
    private static glBindVertexArray_t? _BindVertexArray;
    private static glBindBuffer_t? _BindBuffer;
    private static glBufferData_t? _BufferData;
    private static glEnableVertexAttribArray_t? _EnableVertexAttribArray;
    private static glVertexAttribPointer_t? _VertexAttribPointer;
    private static glBlendEquation_t? _BlendEquation;
    private static glActiveTexture_t? _ActiveTexture;
    private static glCreateProgram_t? _CreateProgram;
    private static glCreateShader_t? _CreateShader;
    private static glShaderSource_t? _ShaderSource;
    private static glCompileShader_t? _CompileShader;
    private static glAttachShader_t? _AttachShader;
    private static glLinkProgram_t? _LinkProgram;
    private static glGetUniformLocation_t? _GetUniformLocation;
    private static glGetAttribLocation_t? _GetAttribLocation;
    private static glGenBuffers_t? _GenBuffers;

    public static void LoadProcs()
    {
        if (_UseProgram != null) return;

        _UseProgram = Marshal.GetDelegateForFunctionPointer<glUseProgram_t>(wglGetProcAddress("glUseProgram"));
        _Uniform1i = Marshal.GetDelegateForFunctionPointer<glUniform1i_t>(wglGetProcAddress("glUniform1i"));
        _UniformMatrix4fv = Marshal.GetDelegateForFunctionPointer<glUniformMatrix4fv_t>(wglGetProcAddress("glUniformMatrix4fv"));
        _BindBuffer = Marshal.GetDelegateForFunctionPointer<glBindBuffer_t>(wglGetProcAddress("glBindBuffer"));
        _BufferData = Marshal.GetDelegateForFunctionPointer<glBufferData_t>(wglGetProcAddress("glBufferData"));
        _EnableVertexAttribArray = Marshal.GetDelegateForFunctionPointer<glEnableVertexAttribArray_t>(wglGetProcAddress("glEnableVertexAttribArray"));
        _VertexAttribPointer = Marshal.GetDelegateForFunctionPointer<glVertexAttribPointer_t>(wglGetProcAddress("glVertexAttribPointer"));
        _BlendEquation = Marshal.GetDelegateForFunctionPointer<glBlendEquation_t>(wglGetProcAddress("glBlendEquation"));
        _ActiveTexture = Marshal.GetDelegateForFunctionPointer<glActiveTexture_t>(wglGetProcAddress("glActiveTexture"));
        _CreateProgram = Marshal.GetDelegateForFunctionPointer<glCreateProgram_t>(wglGetProcAddress("glCreateProgram"));
        _CreateShader = Marshal.GetDelegateForFunctionPointer<glCreateShader_t>(wglGetProcAddress("glCreateShader"));
        _ShaderSource = Marshal.GetDelegateForFunctionPointer<glShaderSource_t>(wglGetProcAddress("glShaderSource"));
        _CompileShader = Marshal.GetDelegateForFunctionPointer<glCompileShader_t>(wglGetProcAddress("glCompileShader"));
        _AttachShader = Marshal.GetDelegateForFunctionPointer<glAttachShader_t>(wglGetProcAddress("glAttachShader"));
        _LinkProgram = Marshal.GetDelegateForFunctionPointer<glLinkProgram_t>(wglGetProcAddress("glLinkProgram"));
        _GetUniformLocation = Marshal.GetDelegateForFunctionPointer<glGetUniformLocation_t>(wglGetProcAddress("glGetUniformLocation"));
        _GetAttribLocation = Marshal.GetDelegateForFunctionPointer<glGetAttribLocation_t>(wglGetProcAddress("glGetAttribLocation"));
        _GenBuffers = Marshal.GetDelegateForFunctionPointer<glGenBuffers_t>(wglGetProcAddress("glGenBuffers"));

        var vaoAddr = wglGetProcAddress("glBindVertexArray");
        if (vaoAddr != IntPtr.Zero) _BindVertexArray = Marshal.GetDelegateForFunctionPointer<glBindVertexArray_t>(vaoAddr);
    }

    public static void UseProgram(int p) => _UseProgram?.Invoke(p);
    public static void Uniform1i(int l, int v) => _Uniform1i?.Invoke(l, v);
    public static void UniformMatrix4fv(int l, int c, bool t, Span<float> v) { fixed (float* p = v) _UniformMatrix4fv?.Invoke(l, c, t, p); }
    public static void BindBuffer(int t, uint b) => _BindBuffer?.Invoke(t, b);
    public static void BufferData(int t, IntPtr s, IntPtr d, int u) => _BufferData?.Invoke(t, s, d, u);
    public static void EnableVertexAttribArray(int i) => _EnableVertexAttribArray?.Invoke(i);
    public static void VertexAttribPointer(int i, int s, int t, bool n, int st, IntPtr p) => _VertexAttribPointer?.Invoke(i, s, t, n, st, p);
    public static void BlendEquation(int m) => _BlendEquation?.Invoke(m);
    public static void ActiveTexture(int t) => _ActiveTexture?.Invoke(t);
    public static int CreateProgram() => _CreateProgram?.Invoke() ?? 0;
    public static int CreateShader(int t) => _CreateShader?.Invoke(t) ?? 0;
    public static void CompileShader(int s) => _CompileShader?.Invoke(s);
    public static void AttachShader(int p, int s) => _AttachShader?.Invoke(p, s);
    public static void LinkProgram(int p) => _LinkProgram?.Invoke(p);
    public static int GetUniformLocation(int p, string n) => _GetUniformLocation?.Invoke(p, n) ?? -1;
    public static int GetAttribLocation(int p, string n) => _GetAttribLocation?.Invoke(p, n) ?? -1;
    public static void GenBuffers(int n, out uint b) { _GenBuffers!.Invoke(n, out b); }

    public static void ShaderSource(int shader, string source)
    {
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(source);
        int length = bytes.Length;
        fixed (byte* p = bytes)
        {
            byte** pp = &p;
            _ShaderSource?.Invoke(shader, 1, pp, &length);
        }
    }
}