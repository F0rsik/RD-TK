using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace rd_132211.level
{
    public class Tile
    {
        public static Tile rock = new Tile(0);
        public static Tile grass = new Tile(1);
        public static Tile grass2 = new Tile(2);
        private int tex;

        private Tile(int tex)
        {
            this.tex = 0;
            this.tex = tex;
        }

        public void Render(Tesselator t, Level level, int layer, int x, int y, int z)
        {
            float u0 = this.tex / 16.0f;
            float u1 = u0 + 0.0624375f;
            float v1 = 0.0f + 0.0624375f;
            float x0 = x + 0.0f;
            float x1 = x + 1.0f;
            float y0 = y + 0.0f;
            float y1 = y + 1.0f;
            float z0 = z + 0.0f;
            float z1 = z + 1.0f;

            // Низ
            if (!level.IsSolidTile(x, y - 1, z))
            {
                float br = level.GetBrightness(x, y - 1, z) * 1.0f;
                if ((br == 1.0f) ^ (layer == 1))
                {
                    t.Color(br, br, br);
                    t.Tex(u0, v1); t.Vertex(x0, y0, z1);
                    t.Tex(u0, 0.0f); t.Vertex(x0, y0, z0);
                    t.Tex(u1, 0.0f); t.Vertex(x1, y0, z0);
                    t.Tex(u1, v1); t.Vertex(x1, y0, z1);
                }
            }

            // Верх
            if (!level.IsSolidTile(x, y + 1, z))
            {
                float br = level.GetBrightness(x, y, z) * 1.0f;
                if ((br == 1.0f) ^ (layer == 1))
                {
                    t.Color(br, br, br);
                    t.Tex(u1, v1); t.Vertex(x1, y1, z1);
                    t.Tex(u1, 0.0f); t.Vertex(x1, y1, z0);
                    t.Tex(u0, 0.0f); t.Vertex(x0, y1, z0);
                    t.Tex(u0, v1); t.Vertex(x0, y1, z1);
                }
            }

            // Север (-Z)
            if (!level.IsSolidTile(x, y, z - 1))
            {
                float br = level.GetBrightness(x, y, z - 1) * 0.8f;
                if ((br == 0.8f) ^ (layer == 1))
                {
                    t.Color(br, br, br);
                    t.Tex(u1, 0.0f); t.Vertex(x0, y1, z0);
                    t.Tex(u0, 0.0f); t.Vertex(x1, y1, z0);
                    t.Tex(u0, v1); t.Vertex(x1, y0, z0);
                    t.Tex(u1, v1); t.Vertex(x0, y0, z0);
                }
            }

            // Юг (+Z)
            if (!level.IsSolidTile(x, y, z + 1))
            {
                float br = level.GetBrightness(x, y, z + 1) * 0.8f;
                if ((br == 0.8f) ^ (layer == 1))
                {
                    t.Color(br, br, br);
                    t.Tex(u0, 0.0f); t.Vertex(x0, y1, z1);
                    t.Tex(u0, v1); t.Vertex(x0, y0, z1);
                    t.Tex(u1, v1); t.Vertex(x1, y0, z1);
                    t.Tex(u1, 0.0f); t.Vertex(x1, y1, z1);
                }
            }

            // Запад (-X)
            if (!level.IsSolidTile(x - 1, y, z))
            {
                float br = level.GetBrightness(x - 1, y, z) * 0.6f;
                if ((br == 0.6f) ^ (layer == 1))
                {
                    t.Color(br, br, br);
                    t.Tex(u1, 0.0f); t.Vertex(x0, y1, z1);
                    t.Tex(u0, 0.0f); t.Vertex(x0, y1, z0);
                    t.Tex(u0, v1); t.Vertex(x0, y0, z0);
                    t.Tex(u1, v1); t.Vertex(x0, y0, z1);
                }
            }

            // Восток (+X)
            if (!level.IsSolidTile(x + 1, y, z))
            {
                float br = level.GetBrightness(x + 1, y, z) * 0.6f;
                if ((br == 0.6f) ^ (layer == 1))
                {
                    t.Color(br, br, br);
                    t.Tex(u0, v1); t.Vertex(x1, y0, z1);
                    t.Tex(u1, v1); t.Vertex(x1, y0, z0);
                    t.Tex(u1, 0.0f); t.Vertex(x1, y1, z0);
                    t.Tex(u0, 0.0f); t.Vertex(x1, y1, z1);
                }
            }
        }

        public void RenderFace(Tesselator t, int x, int y, int z, int face)
        {
            float x0 = x + 0.0f;
            float x1 = x + 1.0f;
            float y0 = y + 0.0f;
            float y1 = y + 1.0f;
            float z0 = z + 0.0f;
            float z1 = z + 1.0f;

            switch (face)
            {
                case 0: // Низ
                    t.Vertex(x0, y0, z1);
                    t.Vertex(x0, y0, z0);
                    t.Vertex(x1, y0, z0);
                    t.Vertex(x1, y0, z1);
                    break;
                case 1: // Верх
                    t.Vertex(x1, y1, z1);
                    t.Vertex(x1, y1, z0);
                    t.Vertex(x0, y1, z0);
                    t.Vertex(x0, y1, z1);
                    break;
                case 2: // Север (-Z)
                    t.Vertex(x0, y1, z0);
                    t.Vertex(x1, y1, z0);
                    t.Vertex(x1, y0, z0);
                    t.Vertex(x0, y0, z0);
                    break;
                case 3: // Юг (+Z)
                    t.Vertex(x0, y1, z1);
                    t.Vertex(x0, y0, z1);
                    t.Vertex(x1, y0, z1);
                    t.Vertex(x1, y1, z1);
                    break;
                case 4: // Запад (-X)
                    t.Vertex(x0, y1, z1);
                    t.Vertex(x0, y1, z0);
                    t.Vertex(x0, y0, z0);
                    t.Vertex(x0, y0, z1);
                    break;
                case 5: // Восток (+X)
                    t.Vertex(x1, y0, z1);
                    t.Vertex(x1, y0, z0);
                    t.Vertex(x1, y1, z0);
                    t.Vertex(x1, y1, z1);
                    break;
            }
        }
    }
}
