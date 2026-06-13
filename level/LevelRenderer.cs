using OpenTK.Graphics.OpenGL;
using rd_132211.phys;

namespace rd_132211.level
{
    public class LevelRenderer : ILevelListener
    {
        private const int CHUNK_SIZE = 16;
        private Level level;
        public Chunk[] chunks;
        private int xChunks;
        private int yChunks;
        private int zChunks;
        private Tesselator t = new Tesselator();

        public LevelRenderer(Level level)
        {
            this.level = level;
            level.AddListener(this);

            this.xChunks = level.width / CHUNK_SIZE;
            this.yChunks = level.depth / CHUNK_SIZE;
            this.zChunks = level.height / CHUNK_SIZE;
            this.chunks = new Chunk[this.xChunks * this.yChunks * this.zChunks];

            //Console.WriteLine($"Chunks: {xChunks}x{yChunks}x{zChunks} = {chunks.Length}");

            for (int x = 0; x < this.xChunks; x++)
            {
                for (int y = 0; y < this.yChunks; y++)
                {
                    for (int z = 0; z < this.zChunks; z++)
                    {
                        int x0 = x * CHUNK_SIZE;
                        int y0 = y * CHUNK_SIZE;
                        int z0 = z * CHUNK_SIZE;
                        int x1 = (x + 1) * CHUNK_SIZE;
                        int y1 = (y + 1) * CHUNK_SIZE;
                        int z1 = (z + 1) * CHUNK_SIZE;

                        if (x1 > level.width) x1 = level.width;
                        if (y1 > level.depth) y1 = level.depth;
                        if (z1 > level.height) z1 = level.height;

                        //int index = ((x + (y * this.xChunks)) * this.zChunks) + z;

                        this.chunks[((x + (y * this.xChunks)) * this.zChunks) + z] =
                            new Chunk(level, x0, y0, z0, x1, y1, z1);

                        //Console.WriteLine($"Chunk[{index}]: ({x0},{y0},{z0}) -> ({x1},{y1},{z1})");
                    }
                }
            }
        }

       public void Render(Player player, int layer)
       {
            Chunk.rebuiltThisFrame = 0;
            Frustum frustum = Frustum.GetFrustum();

            for (int i = 0; i < this.chunks.Length; i++)
            {
                if (frustum.CubeInFrustum(this.chunks[i].aabb))
                {
                    this.chunks[i].Render(layer);
                }
            }
       }

        public void Pick(Player player)
        {
            AABB box = player.bb.Grow(3.0f, 3.0f, 3.0f);
            int x0 = (int)box.x0;
            int x1 = (int)(box.x1 + 1.0f);
            int y0 = (int)box.y0;
            int y1 = (int)(box.y1 + 1.0f);
            int z0 = (int)box.z0;
            int z1 = (int)(box.z1 + 1.0f);

            GL.InitNames();

            for (int x = x0; x < x1; x++)
            {
                GL.PushName(x);
                for (int y = y0; y < y1; y++)
                {
                    GL.PushName(y);
                    for (int z = z0; z < z1; z++)
                    {
                        GL.PushName(z);
                        if (this.level.IsSolidTile(x, y, z))
                        {
                            GL.PushName(0);
                            for (int i = 0; i < 6; i++)
                            {
                                GL.PushName(i);
                                this.t.Init();
                                Tile.rock.RenderFace(this.t, x, y, z, i);
                                this.t.Flush();
                                GL.PopName();
                            }
                            GL.PopName();
                        }
                        GL.PopName();
                    }
                    GL.PopName();
                }
                GL.PopName();
            }
        }

        public void RenderHit(HitResult h)
        {
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.One);
            GL.Color4(1.0f, 1.0f, 1.0f,
                ((float)Math.Sin(Environment.TickCount / 100.0)) * 0.2f + 0.4f);

            this.t.Init();
            Tile.rock.RenderFace(this.t, h.x, h.y, h.z, h.f);
            this.t.Flush();

            GL.Disable(EnableCap.Blend);
        }

        public void SetDirty(int x0, int y0, int z0, int x1, int y1, int z1)
        {
            int x02 = x0 / CHUNK_SIZE;
            int x12 = x1 / CHUNK_SIZE;
            int y02 = y0 / CHUNK_SIZE;
            int y12 = y1 / CHUNK_SIZE;
            int z02 = z0 / CHUNK_SIZE;
            int z12 = z1 / CHUNK_SIZE;

            if (x02 < 0) x02 = 0;
            if (y02 < 0) y02 = 0;
            if (z02 < 0) z02 = 0;
            if (x12 >= this.xChunks) x12 = this.xChunks - 1;
            if (y12 >= this.yChunks) y12 = this.yChunks - 1;
            if (z12 >= this.zChunks) z12 = this.zChunks - 1;

            for (int x = x02; x <= x12; x++)
            {
                for (int y = y02; y <= y12; y++)
                {
                    for (int z = z02; z <= z12; z++)
                    {
                        this.chunks[((x + (y * this.xChunks)) * this.zChunks) + z].SetDirty();
                    }
                }
            }
        }

        public void TileChanged(int x, int y, int z)
        {
            SetDirty(x - 1, y - 1, z - 1, x + 1, y + 1, z + 1);
        }

        public void LightColumnChanged(int x, int z, int y0, int y1)
        {
            SetDirty(x - 1, y0 - 1, z - 1, x + 1, y1 + 1, z + 1);
        }

        public void AllChanged()
        {
            SetDirty(0, 0, 0, this.level.width, this.level.depth, this.level.height);
        }
    }
}
