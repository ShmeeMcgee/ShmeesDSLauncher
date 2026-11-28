using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace PortableDS {
    sealed class CoverTile:Control {
        readonly Image cover;readonly Color ink,accent;bool hover;
        readonly Font titleFont=new Font("Segoe UI",9,FontStyle.Bold),actionFont=new Font("Segoe UI",8,FontStyle.Bold);
        public CoverTile(string title,Image image,Color textColor,Color highlight){Text=title;cover=image;ink=textColor;accent=highlight;Size=new Size(194,250);BackColor=Color.FromArgb(22,29,40);Cursor=Cursors.Hand;TabStop=true;AccessibleName="Play "+title;AccessibleRole=AccessibleRole.PushButton;SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.Selectable,true);}
        protected override void OnMouseEnter(EventArgs e){hover=true;Invalidate();base.OnMouseEnter(e);}
        protected override void OnMouseLeave(EventArgs e){hover=false;Invalidate();base.OnMouseLeave(e);}
        protected override void OnGotFocus(EventArgs e){Invalidate();base.OnGotFocus(e);}
        protected override void OnLostFocus(EventArgs e){Invalidate();base.OnLostFocus(e);}
        protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Enter||e.KeyCode==Keys.Space){OnClick(EventArgs.Empty);e.Handled=true;}base.OnKeyDown(e);}
        protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);var g=e.Graphics;g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            if(cover!=null){float scale=Math.Min(172f/cover.Width,172f/cover.Height),w=cover.Width*scale,h=cover.Height*scale;g.DrawImage(cover,11+(172-w)/2,11+(172-h)/2,w,h);}else TextRenderer.DrawText(g,"NINTENDO DS",titleFont,new Rectangle(12,11,170,172),accent,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g,Text,titleFont,new Rectangle(12,190,170,39),ink,TextFormatFlags.WordBreak|TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g,hover?"PLAY NOW  →":"NINTENDO DS",actionFont,new Rectangle(12,231,170,17),hover?accent:Color.FromArgb(151,167,184),TextFormatFlags.SingleLine);
            if(hover||Focused)using(var p=new Pen(accent,2))g.DrawRectangle(p,1,1,Width-3,Height-3);
        }
        protected override void Dispose(bool disposing){if(disposing){titleFont.Dispose();actionFont.Dispose();}base.Dispose(disposing);}
    }
}
