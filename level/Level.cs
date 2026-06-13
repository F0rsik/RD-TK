using rd_132211.phys;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rd_132211.level
{
    public class Level
    {
        public int width;
        public int height;
        public int depth;
        private byte[] blocks;
        private int[] lightDepths;
        private List<ILevelListener> levelListeners = new List<ILevelListener>();

        public Level(int w, int h, int d)
        {
            this.width = w;
            this.height = h;
            this.depth = d;
            this.blocks = new byte[w * h * d];
            this.lightDepths = new int[w * h];

            int threshold = (d * 2) / 3;

            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < d; y++)
                {
                    for (int z = 0; z < h; z++)
                    {
                        int i = (((y * this.height) + z) * this.width) + x;
                        this.blocks[i] = (byte)(y <= threshold ? 1 : 0);
                    }
                }
            }

            CalcLightDepths(0, 0, w, h);
            Load();
        }

        public void Load()
        {
            try
            {
                using (FileStream fs = new FileStream("level.dat", FileMode.Open))
                using (GZipStream gzip = new GZipStream(fs, CompressionMode.Decompress))
                {
                    gzip.Read(this.blocks, 0, this.blocks.Length);
                }

                CalcLightDepths(0, 0, this.width, this.height);

                foreach (ILevelListener listener in this.levelListeners)
                {
                    listener.AllChanged();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
            }
        }

        public void Save()
        {
            try
            {
                using (FileStream fs = new FileStream("level.dat", FileMode.Create))
                using (GZipStream gzip = new GZipStream(fs, CompressionMode.Compress))
                {
                    gzip.Write(this.blocks, 0, this.blocks.Length);
                }
#if DEBUG
                Console.WriteLine("Level Save");
#endif
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
            }
        }

        public void CalcLightDepths(int x0, int z0, int x1, int z1)
        {
            for (int x = x0; x < x0 + x1; x++)
            {
                for (int z = z0; z < z0 + z1; z++)
                {
                    int oldDepth = this.lightDepths[x + (z * this.width)];
                    int y = this.depth - 1;

                    while (y > 0 && !IsLightBlocker(x, y, z))
                    {
                        y--;
                    }

                    this.lightDepths[x + (z * this.width)] = y;

                    if (oldDepth != y)
                    {
                        int yl0 = oldDepth < y ? oldDepth : y;
                        int yl1 = oldDepth > y ? oldDepth : y;

                        foreach (ILevelListener listener in this.levelListeners)
                        {
                            listener.LightColumnChanged(x, z, yl0, yl1);
                        }
                    }
                }
            }
        }

        public void AddListener(ILevelListener listener)
        {
            this.levelListeners.Add(listener);
        }

        public void RemoveListener(ILevelListener listener)
        {
            this.levelListeners.Remove(listener);
        }

        public bool IsTile(int x, int y, int z)
        {
            return x >= 0 && y >= 0 && z >= 0 &&
                   x < this.width && y < this.depth && z < this.height &&
                   this.blocks[(((y * this.height) + z) * this.width) + x] == 1;
        }

        public bool IsSolidTile(int x, int y, int z)
        {
            return IsTile(x, y, z);
        }

        public bool IsLightBlocker(int x, int y, int z)
        {
            return IsSolidTile(x, y, z);
        }

        public List<AABB> GetCubes(AABB aabb)
        {
            List<AABB> cubes = new List<AABB>();

            int x0 = (int)aabb.x0;
            int x1 = (int)(aabb.x1 + 1.0f);
            int y0 = (int)aabb.y0;
            int y1 = (int)(aabb.y1 + 1.0f);
            int z0 = (int)aabb.z0;
            int z1 = (int)(aabb.z1 + 1.0f);

            if (x0 < 0) x0 = 0;
            if (y0 < 0) y0 = 0;
            if (z0 < 0) z0 = 0;
            if (x1 > this.width) x1 = this.width;
            if (y1 > this.depth) y1 = this.depth;
            if (z1 > this.height) z1 = this.height;

            for (int x = x0; x < x1; x++)
            {
                for (int y = y0; y < y1; y++)
                {
                    for (int z = z0; z < z1; z++)
                    {
                        if (IsSolidTile(x, y, z))
                        {
                            cubes.Add(new AABB(x, y, z, x + 1, y + 1, z + 1));
                        }
                    }
                }
            }

            return cubes;
        }

        public float GetBrightness(int x, int y, int z)
        {
            if (x < 0 || y < 0 || z < 0 || x >= this.width || y >= this.depth || z >= this.height)
                return 1.0f;

            if (y < this.lightDepths[x + (z * this.width)])
                return 0.8f;

            return 1.0f;
        }

        public void SetTile(int x, int y, int z, int type)
        {
            if (x < 0 || y < 0 || z < 0 || x >= this.width || y >= this.depth || z >= this.height)
                return;

            this.blocks[(((y * this.height) + z) * this.width) + x] = (byte)type;
            CalcLightDepths(x, z, 1, 1);

            foreach (ILevelListener listener in this.levelListeners)
            {
                listener.TileChanged(x, y, z);
            }
        }
    }
}
