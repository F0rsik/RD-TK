using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rd_132211.phys
{
    public static class GluHelper
    {
        public static void Perspective(float fovy, float aspect, float zNear, float zFar)
        {
            float yMax = zNear * (float)Math.Tan(fovy * Math.PI / 360.0);
            float xMax = yMax * aspect;
            GL.Frustum(-xMax, xMax, -yMax, yMax, zNear, zFar);
        }

        public static void PickMatrix(float x, float y, float width, float height, int[] viewport)
        {
            GL.Translate(
                (viewport[2] - 2 * (x - viewport[0])) / width,
                (viewport[3] - 2 * (y - viewport[1])) / height,
                0.0f);
            GL.Scale(viewport[2] / width, viewport[3] / height, 1.0f);
        }
    }
}
