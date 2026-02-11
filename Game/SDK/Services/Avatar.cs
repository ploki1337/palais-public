using palais.Game.SDK.Entities;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using static palais.Core.Renderer.GL;

namespace palais.Game.SDK.Services;

public static class Avatars
{
    private static readonly Dictionary<uint, int> _textureCache = new();
    private static readonly HashSet<uint> _failedCache = new();

    public static int GetAvatarTexture(Player player)
    {
        if (!player.IsValid) return 0;

        uint photon = player.Photon.BaseAddress;
        if (photon == 0) return 0;

        if (_textureCache.TryGetValue(photon, out int texId)) return texId;

        if (_failedCache.Contains(photon)) return 0;

        byte[]? bytes = player.Photon.GetByteArrayProperty("avatar");

        if (bytes != null && bytes.Length > 0)
        {
            int newId = Load(bytes);
            if (newId != 0)
            {   
                _textureCache[photon] = newId;
                return newId;
            }
        }

        _failedCache.Add(photon);
        return 0;
    }

    public static int Load(byte[] imageBytes)
    {
        if (imageBytes == null || imageBytes.Length == 0) return 0;

        try
        {
            using var ms = new MemoryStream(imageBytes);
            using var originalBmp = new Bitmap(ms);

            Bitmap bmpToUpload = originalBmp;
            Bitmap? roundedBmp = null;
            roundedBmp = new Bitmap(originalBmp.Width, originalBmp.Height);
            using (Graphics g = Graphics.FromImage(roundedBmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                int radius = originalBmp.Width / 5;
                using (GraphicsPath gp = new GraphicsPath())
                {
                    Rectangle rect = new Rectangle(0, 0, originalBmp.Width, originalBmp.Height);
                    int d = radius * 2;

                    gp.AddArc(rect.X, rect.Y, d, d, 180, 90);
                    gp.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                    gp.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                    gp.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                    gp.CloseFigure();

                    using (TextureBrush tb = new TextureBrush(originalBmp))
                    {
                        g.FillPath(tb, gp);
                    }
                }
            }
            bmpToUpload = roundedBmp;

            GenTextures(1, out uint id);
            int texId = (int)id;

            BindTexture(GL_TEXTURE_2D, texId);
            TexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MIN_FILTER, GL_LINEAR);
            TexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MAG_FILTER, GL_LINEAR);

            BitmapData data = bmpToUpload.LockBits(
                new Rectangle(0, 0, bmpToUpload.Width, bmpToUpload.Height),
                ImageLockMode.ReadOnly,
                PixelFormat.Format32bppArgb);

            TexImage2D(GL_TEXTURE_2D, 0, GL_RGBA, bmpToUpload.Width, bmpToUpload.Height, 0, 0x80E1, GL_UNSIGNED_BYTE, data.Scan0);

            bmpToUpload.UnlockBits(data);
            BindTexture(GL_TEXTURE_2D, 0);

            if (roundedBmp != null) roundedBmp.Dispose();

            return texId;
        }
        catch
        {
            return 0;
        }
    }
}