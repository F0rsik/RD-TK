using OpenTK.Graphics.OpenGL;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using rd_132211.level;
using rd_132211.phys;
using System;

namespace rd_132211
{
    public class RubyDung
    {
        private int width;
        private int height;
        private double fpsTimer;
        private int frames;
        private Level level;
        private LevelRenderer levelRenderer;
        private Player player;
        private float[] fogColor = new float[4];
        private Timer timer = new Timer(60.0f);
        private int[] viewportBuffer = new int[16];
        private int[] selectBuffer = new int[2000];
        private HitResult hitResult;
        private GameWindow gameWindow;


        public void Init()
        {
            // Цвет тумана (небесный)
            fogColor[0] = ((920330 >> 16) & 255) / 255.0f;
            fogColor[1] = ((920330 >> 8) & 255) / 255.0f;
            fogColor[2] = (920330 & 255) / 255.0f;
            fogColor[3] = 1.0f;

            var nativeSettings = new NativeWindowSettings
            {
                Size = new OpenTK.Mathematics.Vector2i(1024, 768),
                Title = "RubyDung",
                Vsync = VSyncMode.On,
                WindowState = WindowState.Normal,  // Начальное состояние
                Profile = OpenTK.Windowing.Common.ContextProfile.Compatability,  // ← ВАЖНО!
                APIVersion = new Version(3, 3)

            };

            this.gameWindow = new GameWindow(GameWindowSettings.Default, nativeSettings);           
            this.gameWindow.MakeCurrent();
            this.gameWindow.CursorState = CursorState.Grabbed;

            # if DEBUG
            Console.WriteLine($"OpenGL version: {GL.GetString(StringName.Version)}");
            Console.WriteLine($"Profile: Compatability");
            # endif

            this.width = this.gameWindow.ClientSize.X;
            this.height = this.gameWindow.ClientSize.Y;

            GL.Enable(EnableCap.Texture2D);
            GL.ShadeModel(ShadingModel.Smooth);
            GL.ClearColor(0.5f, 0.8f, 1.0f, 0.0f);
            GL.ClearDepth(1.0);
            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Lequal);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();
            GL.MatrixMode(MatrixMode.Modelview);

            this.level = new Level(256, 256, 64);
            this.levelRenderer = new LevelRenderer(this.level);
            this.player = new Player(this.level);
        }

        public void Destroy()
        {
            this.level.Save();
            this.gameWindow?.Dispose();
        }

        public void Run()
        {
            try
            {
                Init();

            }
            catch (Exception e)
            {
                Console.WriteLine("Failed to start RubyDung: " + e);
                Environment.Exit(0);
            }

            this.gameWindow.UpdateFrame += (FrameEventArgs args) =>
            {
                this.timer.AdvanceTime();
                for (int i = 0; i < this.timer.ticks; i++)
                    Tick();
            };

            this.gameWindow.RenderFrame += (FrameEventArgs args) =>
            {
                var keyboardState = this.gameWindow.KeyboardState;

                // F11 — Fullscreen
                if (keyboardState.IsKeyPressed(Keys.F11))
                {
                    bool isFullscreen = this.gameWindow.WindowState == WindowState.Fullscreen;
                    this.gameWindow.WindowState = isFullscreen ? WindowState.Normal : WindowState.Fullscreen;
                    this.width = this.gameWindow.ClientSize.X;
                    this.height = this.gameWindow.ClientSize.Y;
                    GL.Viewport(0, 0, this.width, this.height);
                    # if DEBUG
                    Console.WriteLine("Fullscreen: " + !isFullscreen);
                    #endif
                }

                Render(this.timer.partialTicks);
                frames++;
                fpsTimer += args.Time;

                if (fpsTimer >= 1.0)
                {
                    this.gameWindow.Title = $"RubyDung - {frames} fps";
                    Chunk.updates = 0;
                    fpsTimer = 0;
                    frames = 0;
                }
                //if (frames % 600 == 0)  // Раз в 10 секунд
                //    GC.Collect();
            };

            this.gameWindow.Closing += args =>
            {
                Destroy();
            };

            this.gameWindow.Run();
            this.gameWindow.Dispose();
        }


        public void Tick()
        {
            this.player.Tick(this.gameWindow);
        }

        private void MoveCameraToPlayer(float a)
        {
            GL.Translate(0.0f, 0.0f, -0.3f);
            GL.Rotate(this.player.xRot, 1.0f, 0.0f, 0.0f);
            GL.Rotate(this.player.yRot, 0.0f, 1.0f, 0.0f);

            float x = this.player.xo + (this.player.x - this.player.xo) * a;
            float y = this.player.yo + (this.player.y - this.player.yo) * a;
            float z = this.player.zo + (this.player.z - this.player.zo) * a;

            GL.Translate(-x, -y, -z);
        }

        private void SetupCamera(float a)
        {
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();
            GluHelper.Perspective(70.0f, (float)this.width / this.height, 0.05f, 1000.0f);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();
            MoveCameraToPlayer(a);
        }

        private void SetupPickCamera(float a, int x, int y)
        {
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();
            GL.GetInteger(GetPName.Viewport, viewportBuffer);
            GluHelper.PickMatrix(x, y, 5.0f, 5.0f, viewportBuffer);
            GluHelper.Perspective(70.0f, (float)this.width / this.height, 0.05f, 1000.0f);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();
            MoveCameraToPlayer(a);
        }

        private void Pick(float a)
        {
            GL.SelectBuffer(2000, selectBuffer);
            GL.RenderMode(RenderingMode.Select);
            SetupPickCamera(a, this.width / 2, this.height / 2);
            this.levelRenderer.Pick(this.player);
            int hits = GL.RenderMode(RenderingMode.Render);

            long closest = 0;
            int[] names = new int[10];
            int hitNameCount = 0;
            int bufIndex = 0;

            for (int i = 0; i < hits; i++)
            {
                int nameCount = selectBuffer[bufIndex++];
                long minZ = selectBuffer[bufIndex++];
                bufIndex++; // maxZ

                if (minZ < closest || i == 0)
                {
                    closest = minZ;
                    hitNameCount = nameCount;
                    for (int j = 0; j < nameCount; j++)
                        names[j] = selectBuffer[bufIndex++];
                }
                else
                {
                    bufIndex += nameCount;
                }
            }

            if (hitNameCount > 0)
                this.hitResult = new HitResult(names[0], names[1], names[2], names[3], names[4]);
            else
                this.hitResult = null;
        }

        public void Render(float a)
        {
            var mouseState = this.gameWindow.MouseState;
            var keyboardState = this.gameWindow.KeyboardState;

            float xo = mouseState.Delta.X;
            float yo = mouseState.Delta.Y;

            this.player.Turn(xo, yo);

            Pick(a);

            // Обработка кликов мыши
            if (mouseState.IsButtonPressed(MouseButton.Right) && this.hitResult != null)
            {
                this.level.SetTile(this.hitResult.x, this.hitResult.y, this.hitResult.z, 0);
            }
            if (mouseState.IsButtonPressed(MouseButton.Left) && this.hitResult != null)
            {
                int x = this.hitResult.x;
                int y = this.hitResult.y;
                int z = this.hitResult.z;
                switch (this.hitResult.f)
                {
                    case 0: y--; break;
                    case 1: y++; break;
                    case 2: z--; break;
                    case 3: z++; break;
                    case 4: x--; break;
                    case 5: x++; break;
                }
                this.level.SetTile(x, y, z, 1);
            }

            // Сохранение по Enter
            if (keyboardState.IsKeyPressed(Keys.Enter))
            {
                this.level.Save();
            }

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            SetupCamera(a);

            GL.Enable(EnableCap.CullFace);
            GL.Enable(EnableCap.Fog);
            GL.Fog(FogParameter.FogMode, (int)FogMode.Exp2);
            GL.Fog(FogParameter.FogDensity, 0.2f);
            GL.Fog(FogParameter.FogColor, fogColor);
            GL.Disable(EnableCap.Fog);

            this.levelRenderer.Render(this.player, 0);

            GL.Enable(EnableCap.Fog);
            this.levelRenderer.Render(this.player, 1);
            GL.Disable(EnableCap.Texture2D);

            if (this.hitResult != null)
                this.levelRenderer.RenderHit(this.hitResult);

            GL.Disable(EnableCap.Fog);
            GL.Finish();
            this.gameWindow.SwapBuffers();

        }

        public static void CheckError()
        {
            OpenTK.Graphics.OpenGL.ErrorCode e = GL.GetError();
            if (e != OpenTK.Graphics.OpenGL.ErrorCode.NoError)
            {
                throw new Exception("OpenGL Error: " + e);
            }
        }

        public static void Main(string[] args)
        {
            new RubyDung().Run();
        }
    }
}
