using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using rd_132211.level;
using rd_132211.phys;

namespace rd_132211
{
    public class Player
    {
        private Level level;
        public float xo;
        public float yo;
        public float zo;
        public float x;
        public float y;
        public float z;
        public float xd;
        public float yd;
        public float zd;
        public float yRot;
        public float xRot;
        public AABB bb;
        public bool onGround;

        public Player(Level level)
        {
            this.level = level;
            ResetPos();
        }

        private void ResetPos()
        {
            Random random = new Random();
            float x = (float)random.NextDouble() * this.level.width;
            float y = this.level.depth + 10;
            float z = (float)random.NextDouble() * this.level.height;
            SetPos(x, y, z);
#if DEBUG
            Console.WriteLine($"Player at: {x}, {y}, {z}");
#endif
        }

        private void SetPos(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.bb = new AABB(x - 0.3f, y - 0.9f, z - 0.3f, x + 0.3f, y + 0.9f, z + 0.3f);
        }

        public void Turn(float xo, float yo)
        {
            this.yRot += xo * 0.15f;
            this.xRot += yo * 0.15f;

            if (this.xRot < -89.9f) this.xRot = -89.9f;
            if (this.xRot > 89.9f) this.xRot = 89.9f;
        }

        public void Tick(GameWindow gameWindow)
        {
            this.xo = this.x;
            this.yo = this.y;
            this.zo = this.z;

            var keyboardState = gameWindow.KeyboardState;
            float xa = 0.0f;
            float ya = 0.0f;

            // R — сброс позиции
            if (keyboardState.IsKeyDown(Keys.R))
                ResetPos();

            // Вперёд/назад
            if (keyboardState.IsKeyDown(Keys.Up) || keyboardState.IsKeyDown(Keys.W))
                ya = -1.0f;
            if (keyboardState.IsKeyDown(Keys.Down) || keyboardState.IsKeyDown(Keys.S))
                ya += 1.0f;

            // Влево/вправо
            if (keyboardState.IsKeyDown(Keys.Left) || keyboardState.IsKeyDown(Keys.A))
                xa = -1.0f;
            if (keyboardState.IsKeyDown(Keys.Right) || keyboardState.IsKeyDown(Keys.D))
                xa += 1.0f;
            
            // Прыжок
            if ((keyboardState.IsKeyDown(Keys.Space) || keyboardState.IsKeyDown(Keys.LeftBracket)) && this.onGround)
                this.yd = 0.12f;

            //mods
            // Бег на Shift
            /*float speed = this.onGround ? 0.04f : 0.015f;
            if (keyboardState.IsKeyDown(Keys.LeftShift))
            {
                speed *= 2.5f;
                MoveRelative(xa, ya, speed);
            }
            else
            {
                
            }*/

            MoveRelative(xa, ya, this.onGround ? 0.02f : 0.005f);
            this.yd = (float)(this.yd - 0.005);

            Move(this.xd, this.yd, this.zd);

            this.xd *= 0.91f;
            this.yd *= 0.98f;
            this.zd *= 0.91f;

            if (this.onGround)
            {
                this.xd *= 0.8f;
                this.zd *= 0.8f;
            }
        }

        public void Move(float xa, float ya, float za)
        {
            float originalYa = ya;

            List<AABB> aABBs = this.level.GetCubes(this.bb.Expand(xa, ya, za));

            for (int i = 0; i < aABBs.Count; i++)
                ya = aABBs[i].ClipYCollide(this.bb, ya);
            this.bb.Move(0.0f, ya, 0.0f);

            for (int i = 0; i < aABBs.Count; i++)
                xa = aABBs[i].ClipXCollide(this.bb, xa);
            this.bb.Move(xa, 0.0f, 0.0f);

            for (int i = 0; i < aABBs.Count; i++)
                za = aABBs[i].ClipZCollide(this.bb, za);
            this.bb.Move(0.0f, 0.0f, za);

            //this.onGround = ya != ya && ya < 0.0f;
            this.onGround = originalYa < 0.0f && ya != originalYa;

            if (xa != xa) this.xd = 0.0f;
            if (ya != ya) this.yd = 0.0f;
            if (za != za) this.zd = 0.0f;

            this.x = (this.bb.x0 + this.bb.x1) / 2.0f;
            this.y = this.bb.y0 + 1.62f;
            this.z = (this.bb.z0 + this.bb.z1) / 2.0f;
        }

        public void MoveRelative(float xa, float za, float speed)
        {
            float dist = (xa * xa) + (za * za);
            if (dist < 0.01f) return;

            float dist2 = speed / (float)Math.Sqrt(dist);
            float xa2 = xa * dist2;
            float za2 = za * dist2;
            float sin = (float)Math.Sin(this.yRot * Math.PI / 180.0);
            float cos = (float)Math.Cos(this.yRot * Math.PI / 180.0);

            this.xd += (xa2 * cos) - (za2 * sin);
            this.zd += (za2 * cos) + (xa2 * sin);
        }
    }
}
