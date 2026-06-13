using OpenTK.Graphics.OpenGL;
using rd_132211.phys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace rd_132211.level
{
    public class Chunk
    {
        public AABB aabb;
        public Level level;
        public int x0, y0, z0;
        public int x1, y1, z1;
        private bool dirty = true;
        private int lists;
        private static int texture = Textures.LoadTexture("terrain.png", TextureMinFilter.Nearest);
        private static Tesselator t = new Tesselator();
        public static int rebuiltThisFrame;
        public static int updates;

        public Chunk(Level level, int x0, int y0, int z0, int x1, int y1, int z1)
        {
            this.lists = -1;
            this.level = level;
            this.x0 = x0;
            this.y0 = y0;
            this.z0 = z0;
            this.x1 = x1;
            this.y1 = y1;
            this.z1 = z1;
            this.aabb = new AABB(x0, y0, z0, x1, y1, z1);
            this.lists = GL.GenLists(2);
        }

        private void Rebuild(int layer)
        {
            if (rebuiltThisFrame == 2)
                return;

            this.dirty = false;
            updates++;
            rebuiltThisFrame++;

            GL.NewList(this.lists + layer, ListMode.Compile);
            GL.Enable(EnableCap.Texture2D);
            GL.BindTexture(TextureTarget.Texture2D, texture);
            t.Init();

            int tiles = 0;
            int depthThreshold = (this.level.depth * 2) / 3;

            for (int x = this.x0; x < this.x1; x++)
            {
                for (int y = this.y0; y < this.y1; y++)
                {
                    for (int z = this.z0; z < this.z1; z++)
                    {
                        if (this.level.IsTile(x, y, z))
                        {
                            int tex = y == depthThreshold ? 0 : 1;
                            tiles++;

                            if (tex == 0)
                            {
                                Tile.rock.Render(t, this.level, layer, x, y, z);
                            }
                            if (tex == 1)
                            {
                                Tile.grass.Render(t, this.level, layer, x, y, z);
                            }
                            if(tex == 2)
                            {
                                Tile.grass2.Render(t, this.level, layer, x, y, z);
                            }
                            
                                
                        }
                    }
                }
            }

            t.Flush();
            GL.Disable(EnableCap.Texture2D);
            GL.EndList();
        }

        public void Render(int layer)
        {
            if (this.dirty)
            {
                Rebuild(0);
                Rebuild(1);
            }
            GL.CallList(this.lists + layer);
        }

        public void SetDirty()
        {
            this.dirty = true;
        }
    }
}
