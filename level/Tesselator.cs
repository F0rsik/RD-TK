using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rd_132211.level
{
    public class Tesselator
    {
        private const int MAX_VERTICES = 100000;

        private float u;
        private float v;
        private float r;
        private float g;
        private float b;

        private float[] vertexBuffer = new float[MAX_VERTICES * 3];
        private float[] texCoordBuffer = new float[MAX_VERTICES * 2];
        private float[] colorBuffer = new float[MAX_VERTICES * 3];
        private int vertices;
        private bool hasColor;
        private bool hasTexture;

        public void Flush()
        {
            if (vertices == 0) return;

            GL.VertexPointer(3, VertexPointerType.Float, 0, vertexBuffer);

            if (hasTexture)
                GL.TexCoordPointer(2, TexCoordPointerType.Float, 0, texCoordBuffer);

            if (hasColor)
                GL.ColorPointer(3, ColorPointerType.Float, 0, colorBuffer);

            GL.EnableClientState(ArrayCap.VertexArray);

            if (hasTexture)
                GL.EnableClientState(ArrayCap.TextureCoordArray);

            if (hasColor)
                GL.EnableClientState(ArrayCap.ColorArray);

            GL.DrawArrays(PrimitiveType.Quads, 0, vertices);

            GL.DisableClientState(ArrayCap.VertexArray);

            if (hasTexture)
                GL.DisableClientState(ArrayCap.TextureCoordArray);

            if (hasColor)
                GL.DisableClientState(ArrayCap.ColorArray);

            vertices = 0;
        }

        public void Init()
        {
            vertices = 0;
            hasColor = false;
            hasTexture = false;
        }

        public void Tex(float u, float v)
        {
            hasTexture = true;
            this.u = u;
            this.v = v;
        }

        public void Color(float r, float g, float b)
        {
            hasColor = true;
            this.r = r;
            this.g = g;
            this.b = b;
        }

        public void Vertex(float x, float y, float z)
        {
            int vi = vertices * 3;
            vertexBuffer[vi + 0] = x;
            vertexBuffer[vi + 1] = y;
            vertexBuffer[vi + 2] = z;

            if (hasTexture)
            {
                int ti = vertices * 2;
                texCoordBuffer[ti + 0] = u;
                texCoordBuffer[ti + 1] = v;
            }

            if (hasColor)
            {
                int ci = vertices * 3;
                colorBuffer[ci + 0] = r;
                colorBuffer[ci + 1] = g;
                colorBuffer[ci + 2] = b;
            }

            vertices++;

            if (vertices == MAX_VERTICES)
                Flush();
        }
    }
}
