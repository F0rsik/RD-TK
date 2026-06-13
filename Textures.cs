using OpenTK.Graphics.OpenGL;
using StbImageSharp;

namespace rd_132211
{
    public class Textures
    {
        private static Dictionary<string, int> idMap = new Dictionary<string, int>();
        private static int lastId = -9999999;

        public static int LoadTexture(string resourceName, TextureMinFilter mode)
        {
            if (idMap.ContainsKey(resourceName))
                return idMap[resourceName];

            int id = GL.GenTexture();
            Bind(id);

            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)mode);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)mode);

            string cleanName = resourceName.TrimStart('/');
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", cleanName);
#if DEBUG
            Console.WriteLine($"Loading texture: {resourceName}");
#endif
            if (!File.Exists(fullPath))
            {
                Console.WriteLine($"WARNING: Texture not found, using placeholder: {fullPath}");
                CreatePlaceholderTexture(id);
                idMap[resourceName] = id;
                return id;
            }

            try
            {
                using (Stream stream = File.OpenRead(fullPath))
                {
                    ImageResult image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);

                    GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba,
                        image.Width, image.Height, 0,
                        OpenTK.Graphics.OpenGL.PixelFormat.Rgba,
                        PixelType.UnsignedByte, image.Data);
#if DEBUG
                    Console.WriteLine($"Texture loaded: {resourceName} ({image.Width}x{image.Height})");
#endif
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Failed to load texture {resourceName}: {e.Message}");
                CreatePlaceholderTexture(id);
            }

            idMap[resourceName] = id;
            return id;
        }

        private static void CreatePlaceholderTexture(int id)
        {
            byte[] pixels = new byte[16 * 16 * 4];
            for (int i = 0; i < pixels.Length; i += 4)
            {
                pixels[i + 0] = 255;  // R
                pixels[i + 1] = 255;  // G
                pixels[i + 2] = 255;  // B
                pixels[i + 3] = 255;  // A
            }

            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba,
                16, 16, 0, OpenTK.Graphics.OpenGL.PixelFormat.Rgba,
                PixelType.UnsignedByte, pixels);
        }

        public static void Bind(int id)
        {
            if (id != lastId)
            {
                GL.BindTexture(TextureTarget.Texture2D, id);
                lastId = id;
            }
        }
    }
}
