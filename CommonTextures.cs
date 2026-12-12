using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;

namespace InputVisualizer
{
    public class CommonTextures
    {
        public Texture2D Pixel {  get; set; }
        public Texture2D RoundCap { get; set; }
        public Texture2D IllegalInput { get; set; }

        public Dictionary<string, Texture2D> ButtonImages = new Dictionary<string, Texture2D>();
        public SpriteFontBase Font18;
        public FontSystem FontSystem;

        private GraphicsDevice _graphicsDevice;

        public void Init( GraphicsDevice graphicsDevice, ContentManager content )
        {
            _graphicsDevice = graphicsDevice;

            Pixel = new Texture2D(graphicsDevice, 1, 1, false, SurfaceFormat.Color);
            Pixel.SetData(new Color[] { Color.White });

            RegenerateRoundCap(2.0f);

            ButtonImages.Add(ButtonType.UP.ToString(), content.Load<Texture2D>("up_button"));
            ButtonImages.Add(ButtonType.DOWN.ToString(), content.Load<Texture2D>("down_button"));
            ButtonImages.Add(ButtonType.LEFT.ToString(), content.Load<Texture2D>("left_button"));
            ButtonImages.Add(ButtonType.RIGHT.ToString(), content.Load<Texture2D>("right_button"));
            ButtonImages.Add(ButtonType.A.ToString(), content.Load<Texture2D>("a_button"));
            ButtonImages.Add(ButtonType.B.ToString(), content.Load<Texture2D>("b_button"));
            ButtonImages.Add(ButtonType.C.ToString(), content.Load<Texture2D>("c_button"));
            ButtonImages.Add(ButtonType.D.ToString(), content.Load<Texture2D>("d_button"));
            ButtonImages.Add(ButtonType.X.ToString(), content.Load<Texture2D>("x_button"));
            ButtonImages.Add(ButtonType.Y.ToString(), content.Load<Texture2D>("y_button"));
            ButtonImages.Add(ButtonType.Z.ToString(), content.Load<Texture2D>("z_button"));
            ButtonImages.Add(ButtonType.SELECT.ToString(), content.Load<Texture2D>("select_button"));
            ButtonImages.Add(ButtonType.START.ToString(), content.Load<Texture2D>("start_button"));
            ButtonImages.Add(ButtonType.L.ToString(), content.Load<Texture2D>("left_shoulder_button"));
            ButtonImages.Add(ButtonType.R.ToString(), content.Load<Texture2D>("right_shoulder_button"));
            ButtonImages.Add(ButtonType.LT.ToString(), content.Load<Texture2D>("lt_button"));
            ButtonImages.Add(ButtonType.RT.ToString(), content.Load<Texture2D>("rt_button"));
            ButtonImages.Add(ButtonType.MODE.ToString(), content.Load<Texture2D>("mode_button"));
            ButtonImages.Add(ButtonType.CROSS.ToString(), content.Load<Texture2D>("cross_button"));
            ButtonImages.Add(ButtonType.CIRCLE.ToString(), content.Load<Texture2D>("circle_button"));
            ButtonImages.Add(ButtonType.TRIANGLE.ToString(), content.Load<Texture2D>("triangle_button"));
            ButtonImages.Add(ButtonType.SQUARE.ToString(), content.Load<Texture2D>("square_button"));
            ButtonImages.Add(ButtonType.L1.ToString(), content.Load<Texture2D>("l1_button"));
            ButtonImages.Add(ButtonType.L2.ToString(), content.Load<Texture2D>("l2_button"));
            ButtonImages.Add(ButtonType.R1.ToString(), content.Load<Texture2D>("r1_button"));
            ButtonImages.Add(ButtonType.R2.ToString(), content.Load<Texture2D>("r2_button"));
            ButtonImages.Add(ButtonType.NONE.ToString(), content.Load<Texture2D>("empty_button"));

            IllegalInput = content.Load<Texture2D>("illegal_input");
            
            FontSystem = new FontSystem();
            FontSystem.AddFont(File.ReadAllBytes(@"Fonts\DroidSans.ttf"));
            Font18 = FontSystem.GetFont(18);
        }

//very poor attempt at trying to make a rounded visual :/

        public void RegenerateRoundCap(float radius)
        {
            if (_graphicsDevice == null)
            {
                return;
            }

            var diameter = Math.Max(1, (int)Math.Ceiling(radius * 2f));
            var newCap = new Texture2D(_graphicsDevice, diameter, diameter, false, SurfaceFormat.Color);
            var capData = new Color[diameter * diameter];
            var rad = diameter / 2f;
            var center = new Vector2(rad, rad);
            for (var y = 0; y < diameter; y++)
            {
                for (var x = 0; x < diameter; x++)
                {
                    var dist = Vector2.Distance(new Vector2(x, y), center);
                    capData[y * diameter + x] = dist <= rad ? Color.White : Color.Transparent;
                }
            }
            newCap.SetData(capData);
            RoundCap?.Dispose();
            RoundCap = newCap;
        }
    }
}
