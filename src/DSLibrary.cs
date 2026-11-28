using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PortableDS {
    sealed class Game {
        public string Path, Title, Series, Region;
        public long Bytes;
        public override string ToString() { return Title; }
    }
    static class Program {
        [STAThread] static void Main(string[] args) {
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            try { if(args.Contains("--install")||System.IO.Path.GetFileName(Application.ExecutablePath).StartsWith("Install ",StringComparison.OrdinalIgnoreCase))Application.Run(new InstallForm(AppDomain.CurrentDomain.BaseDirectory));else Application.Run(new Library()); }
            catch (Exception e) { MessageBox.Show(e.Message, "Shmee's DS Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
    sealed class Library : Form {
        readonly Color bg=Color.FromArgb(15,20,29), panel=Color.FromArgb(22,29,40), ink=Color.FromArgb(235,241,246), muted=Color.FromArgb(151,167,184), teal=Color.FromArgb(148,230,46);
        readonly Font badgeFont=new Font("Segoe UI",12,FontStyle.Bold),cardFont=new Font("Segoe UI",10,FontStyle.Bold),smallFont=new Font("Segoe UI",9),artFont=new Font("Segoe UI",8,FontStyle.Bold);
        readonly string home=AppDomain.CurrentDomain.BaseDirectory;
        string RomDir { get { return System.IO.Path.Combine(home,"Games","ROMs","NintendoDS"); } }
        string EmuDir { get { return System.IO.Path.Combine(home,"Windows","melonDS"); } }
        string FavoriteFile { get { return System.IO.Path.Combine(home,"Windows","DSLibrary","favorites.txt"); } }
        List<Game> games=new List<Game>(); HashSet<string> favorites=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        FlowLayoutPanel gallery=new FlowLayoutPanel(); TextBox search=new TextBox(); ComboBox series=new ComboBox();
        Game current; readonly Dictionary<string,Image> images=new Dictionary<string,Image>();
        Label count=new Label(), title=new Label(), details=new Label(), status=new Label();
        Button play, favorite, allButton, favoriteButton;
        Panel art=new Panel(); bool onlyFavorites;
        Game selected { get { return current; } }
        public Library() {
            Text="Shmee's DS Launcher"; Size=new Size(Math.Min(1280,Screen.PrimaryScreen.WorkingArea.Width-40),Math.Min(820,Screen.PrimaryScreen.WorkingArea.Height-40)); MinimumSize=new Size(980,680); StartPosition=FormStartPosition.CenterScreen;
            Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            BackColor=bg; ForeColor=ink; Font=new Font("Segoe UI",10); AutoScaleMode=AutoScaleMode.Dpi;
            var sidebar=new Panel {Dock=DockStyle.Left, Width=214, BackColor=panel, Padding=new Padding(22)};
            Controls.Add(sidebar);
            var brand=new PictureBox {Left=43,Top=18,Width=128,Height=128,SizeMode=PictureBoxSizeMode.Zoom};
            using(var stream=System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("ShmeesLogo"))
            using(var image=Image.FromStream(stream)) brand.Image=new Bitmap(image);
            sidebar.Controls.Add(brand);
            var brandTitle=LabelAt("BY SHMEES",22,154,170,26,11,ink,FontStyle.Bold);brandTitle.TextAlign=ContentAlignment.MiddleCenter;sidebar.Controls.Add(brandTitle);
            allButton=ButtonAt("All games",22,202,170,43); sidebar.Controls.Add(allButton);
            allButton.Click+=(s,e)=>{onlyFavorites=false; Filter();};
            favoriteButton=ButtonAt("Favorites",22,255,170,43); sidebar.Controls.Add(favoriteButton);
            favoriteButton.Click+=(s,e)=>{onlyFavorites=true; Filter();};
            var rescan=ButtonAt("Refresh library",22,330,170,38); sidebar.Controls.Add(rescan); rescan.Click+=(s,e)=>Scan();
            var folder=ButtonAt("Open games folder",22,378,170,38); sidebar.Controls.Add(folder); folder.Click+=(s,e)=>OpenFolder(RomDir);
            var shortcut=ButtonAt("Desktop shortcut",22,426,170,38); sidebar.Controls.Add(shortcut); shortcut.Click+=(s,e)=>CreateShortcut();
            var install=ButtonAt("Install on this PC",22,474,170,38);sidebar.Controls.Add(install);install.Click+=(s,e)=>{using(var f=new InstallForm(home))f.ShowDialog(this);};
            var lower=new Label {Text="YOUR COLLECTION\nGames, artwork and saves\nkept together.", ForeColor=muted, Font=new Font("Segoe UI",9), AutoSize=false, Size=new Size(175,64), Left=22, Top=Height-150, Anchor=AnchorStyles.Bottom|AnchorStyles.Left}; sidebar.Controls.Add(lower);
            var content=new Panel {Dock=DockStyle.Fill, Padding=new Padding(28,22,28,20)}; Controls.Add(content); content.BringToFront();
            var header=new Panel {Dock=DockStyle.Top,Height=128}; content.Controls.Add(header);
            header.Controls.Add(LabelAt("Pick your next adventure.",0,0,750,45,23,ink,FontStyle.Bold));
            count=LabelAt("",2,49,690,25,10,muted,FontStyle.Regular); header.Controls.Add(count);
            search=new TextBox {Left=2,Top=86,Width=410,Height=30,BackColor=panel,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle,Font=new Font("Segoe UI",12)};
            search.AccessibleName="Search games";
            header.Controls.Add(search); search.TextChanged+=(s,e)=>Filter();
            series=new ComboBox {Left=428,Top=86,Width=244,DropDownStyle=ComboBoxStyle.DropDownList,BackColor=panel,ForeColor=ink,FlatStyle=FlatStyle.Flat};
            series.Items.AddRange(new object[]{"All series","Pokémon","Star Wars","Call of Duty","Mario","Other"}); series.SelectedIndex=0; header.Controls.Add(series); series.SelectedIndexChanged+=(s,e)=>Filter();
            series.AccessibleName="Filter by series";
            header.Resize+=(s,e)=>{series.Width=164;series.Left=Math.Max(160,header.ClientSize.Width-166);search.Width=Math.Max(140,series.Left-18);};
            var foot=new Panel{Dock=DockStyle.Bottom,Height=34}; content.Controls.Add(foot);
            status=new Label{Dock=DockStyle.Fill,ForeColor=muted,Text="Click a cover to play · Save normally inside your game",TextAlign=ContentAlignment.MiddleLeft,Font=new Font("Segoe UI",9)}; foot.Controls.Add(status);
            var detailPanel=new Panel {Dock=DockStyle.Right,Width=288,BackColor=panel,Padding=new Padding(18)}; content.Controls.Add(detailPanel);
            art=new Panel{Left=18,Top=18,Width=252,Height=148,BackColor=Color.FromArgb(29,46,54)}; detailPanel.Controls.Add(art); art.Paint+=DrawArt;
            title=LabelAt("Choose a game",18,184,252,96,17,ink,FontStyle.Bold); detailPanel.Controls.Add(title);
            details=LabelAt("",18,286,252,85,10,muted,FontStyle.Regular); detailPanel.Controls.Add(details);
            play=ButtonAt("PLAY GAME   →",18,388,252,52); play.BackColor=teal; play.ForeColor=bg; play.Font=new Font("Segoe UI",12,FontStyle.Bold); detailPanel.Controls.Add(play); play.Click+=(s,e)=>Launch();
            favorite=ButtonAt("Add to favorites",18,451,252,38); detailPanel.Controls.Add(favorite); favorite.Click+=(s,e)=>ToggleFavorite();
            var saves=ButtonAt("Open saves",18,502,122,35); detailPanel.Controls.Add(saves); saves.Click+=(s,e)=>OpenFolder(System.IO.Path.Combine(EmuDir,"portable","saves"));
            var help=ButtonAt("Controls",148,502,122,35); detailPanel.Controls.Add(help); help.Click+=(s,e)=>MessageBox.Show("D-pad: Arrow keys\nA: X     B: Z     X: S     Y: A\nL: Q     R: W\nStart: Enter     Select: Backspace\nTouch screen: Click the lower screen\n\nSet up a controller in melonDS under Config > Input and hotkeys.\n\nSave normally inside your game. Close melonDS before ejecting the USB.","DS controls");
            gallery=new FlowLayoutPanel {Dock=DockStyle.Fill,BackColor=bg,AutoScroll=true,WrapContents=true,Padding=new Padding(0,0,8,0)};
            var listWrap=new Panel {Dock=DockStyle.Fill,Padding=new Padding(0,0,18,0)}; content.Controls.Add(listWrap); listWrap.BringToFront(); listWrap.Controls.Add(gallery);
            if(File.Exists(FavoriteFile)) favorites=new HashSet<string>(File.ReadAllLines(FavoriteFile),StringComparer.OrdinalIgnoreCase);
            Shown+=(s,e)=>{Scan();search.Focus();BeginInvoke((Action)(()=>gallery.AutoScrollPosition=new Point(0,0)));};
        }
        Label LabelAt(string text,int x,int y,int w,int h,int size,Color color,FontStyle style) {return new Label{Text=text,Left=x,Top=y,Width=w,Height=h,ForeColor=color,Font=new Font("Segoe UI",size,style)};}
        Button ButtonAt(string text,int x,int y,int w,int h) {
            var b=new Button {Text=text,Left=x,Top=y,Width=w,Height=h,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(32,42,56),ForeColor=ink,Cursor=Cursors.Hand,TextAlign=ContentAlignment.MiddleCenter};
            b.FlatAppearance.BorderSize=0; return b;
        }
        static string Category(string title) {
            if(title.IndexOf("Pokemon",StringComparison.OrdinalIgnoreCase)>=0)return "Pokémon";
            if(title.IndexOf("Star Wars",StringComparison.OrdinalIgnoreCase)>=0)return "Star Wars";
            if(title.StartsWith("Call of Duty",StringComparison.OrdinalIgnoreCase))return "Call of Duty";
            if(title.IndexOf("Mario",StringComparison.OrdinalIgnoreCase)>=0)return "Mario";
            return "Other";
        }
        void Scan() {
            try {
                Directory.CreateDirectory(RomDir);
                games=Directory.EnumerateFiles(RomDir,"*.nds",SearchOption.AllDirectories).Select(p=>{
                    string raw=System.IO.Path.GetFileNameWithoutExtension(p);
                    string name=Regex.Replace(raw,@"\s*\([^)]*\)","").Trim().Replace("Pokemon","Pokémon");
                    string cat=Category(raw);
                    return new Game{Path=p,Title=name,Series=cat,Region=raw.Contains("(USA")?"USA":raw.Contains("(Europe")?"Europe":"Nintendo DS",Bytes=new FileInfo(p).Length};
                }).OrderBy(g=>g.Title,StringComparer.CurrentCultureIgnoreCase).ToList(); Filter();
            } catch(Exception e) {MessageBox.Show(e.Message,"Cannot read library");}
        }
        string Key(Game g) {return g.Path.Substring(RomDir.Length).TrimStart('\\','/');}
        void Filter() {
            if(gallery==null||series==null)return;
            string previous=selected==null?null:selected.Path;
            string query=(search.Text??"").Trim(); string cat=series.SelectedItem as string??"All series";
            string[] terms=query.Replace("é","e").Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
            var visible=games.Where(g=>(!onlyFavorites||favorites.Contains(Key(g)))&&(cat=="All series"||cat==g.Series)&&terms.All(term=>g.Title.Replace("é","e").IndexOf(term,StringComparison.OrdinalIgnoreCase)>=0)).ToList();
            gallery.SuspendLayout();while(gallery.Controls.Count>0)gallery.Controls[0].Dispose();
            foreach(var g in visible){var game=g;var tile=new CoverTile(g.Title,Cover(g),ink,teal);tile.Margin=new Padding(0,0,14,18);tile.MouseEnter+=(s,e)=>{current=game;ShowGame();};tile.Enter+=(s,e)=>{current=game;ShowGame();};tile.Click+=(s,e)=>{current=game;ShowGame();Launch();};gallery.Controls.Add(tile);}gallery.ResumeLayout();
            count.Text=visible.Count+" of "+games.Count+" games · Nintendo DS · Click a cover to play";
            allButton.BackColor=onlyFavorites?panel:Color.FromArgb(37,69,70);favoriteButton.BackColor=onlyFavorites?Color.FromArgb(37,69,70):panel;
            current=visible.Find(g=>g.Path==previous)??visible.FirstOrDefault();ShowGame();gallery.AutoScrollPosition=new Point(0,0);
        }
        void ShowGame() {
            var g=selected; play.Enabled=favorite.Enabled=g!=null;
            title.Text=g==null?"No matching games":g.Title;
            details.Text=g==null?"Try another search or add .nds files to the games folder.":g.Series+"\n"+g.Region+" · "+(g.Bytes/1048576)+" MiB\nSaves stay with your collection";
            favorite.Text=g!=null&&favorites.Contains(Key(g))?"★  Favorited":"☆  Add to favorites"; art.Invalidate();
        }
        Color Accent(Game g) {if(g==null)return teal; switch(g.Series){case "Pokémon":return Color.FromArgb(245,201,100);case "Star Wars":return Color.FromArgb(141,169,255);case "Call of Duty":return Color.FromArgb(147,203,161);case "Mario":return Color.FromArgb(255,143,133);default:return teal;}}
        string Initials(Game g) {if(g==null)return "DS";switch(g.Series){case "Pokémon":return "PK";case "Star Wars":return "SW";case "Call of Duty":return "CD";case "Mario":return "M";default:return "DS";}}
        Image Cover(Game g){if(g==null)return null;Image im;if(images.TryGetValue(g.Path,out im))return im;string p=System.IO.Path.Combine(home,"Windows","DSLibrary","covers",System.IO.Path.GetFileNameWithoutExtension(g.Path)+".png");if(File.Exists(p)){using(var source=Image.FromFile(p))im=new Bitmap(source);}images[g.Path]=im;return im;}
        void DrawArt(object sender,PaintEventArgs e) {
            var g=selected;Color c=Accent(g);e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
            Image cover=Cover(g);if(cover!=null){float scale=Math.Min((art.Width-12f)/cover.Width,(art.Height-8f)/cover.Height);float w=cover.Width*scale,h=cover.Height*scale;e.Graphics.InterpolationMode=InterpolationMode.HighQualityBicubic;e.Graphics.DrawImage(cover,(art.Width-w)/2,(art.Height-h)/2,w,h);return;}
            using(var p=new Pen(Color.FromArgb(70,c),1))for(int x=-130;x<350;x+=28)e.Graphics.DrawLine(p,x,0,x+148,148);
            using(var b=new SolidBrush(Color.FromArgb(220,panel)))e.Graphics.FillRectangle(b,86,26,80,96);
            using(var p=new Pen(c,2)){e.Graphics.DrawRectangle(p,86,26,80,96);e.Graphics.DrawRectangle(p,96,36,60,31);e.Graphics.DrawRectangle(p,96,78,60,31);}
            TextRenderer.DrawText(e.Graphics,"NINTENDO DS",artFont,new Rectangle(0,126,252,20),c,TextFormatFlags.HorizontalCenter);
        }
        void ToggleFavorite(){var g=selected;if(g==null)return;try{string key=Key(g);if(!favorites.Add(key))favorites.Remove(key);Directory.CreateDirectory(System.IO.Path.GetDirectoryName(FavoriteFile));File.WriteAllLines(FavoriteFile,favorites.OrderBy(x=>x));Filter();}catch(Exception e){MessageBox.Show(e.Message,"Cannot save favorites");}}
        void Launch(){var g=selected;if(g==null)return;try{
            string exe=System.IO.Path.Combine(EmuDir,"melonDS.exe");if(!File.Exists(exe))throw new FileNotFoundException("melonDS is missing. Keep the full Windows folder beside Shmee's DS Launcher.exe.");
            if(!File.Exists(g.Path))throw new FileNotFoundException("This ROM is missing. Refresh the library.");
            if(Process.GetProcessesByName("melonDS").Length>0){MessageBox.Show("A game is already open. Close its melonDS window, then choose your next game.","Your game is open");return;}
            var process=Process.Start(new ProcessStartInfo(exe,"\""+g.Path+"\""){WorkingDirectory=EmuDir,UseShellExecute=false});status.Text="Playing "+g.Title;MinimizeBox=true;WindowState=FormWindowState.Minimized;
            process.EnableRaisingEvents=true;process.Exited+=(s,e)=>{if(!IsDisposed)try{BeginInvoke((Action)(()=>{WindowState=FormWindowState.Normal;Activate();status.Text="Ready for your next game · Click a cover to play";}));}catch(InvalidOperationException){}};
        }catch(Exception e){MessageBox.Show(e.Message,"Cannot launch game",MessageBoxButtons.OK,MessageBoxIcon.Error);}}
        void OpenFolder(string p){try{Directory.CreateDirectory(p);Process.Start(new ProcessStartInfo(p){UseShellExecute=true});}catch(Exception e){MessageBox.Show(e.Message,"Cannot open folder");}}
        void CreateShortcut(){try{
            Type t=Type.GetTypeFromProgID("WScript.Shell");dynamic shell=Activator.CreateInstance(t);
            dynamic link=shell.CreateShortcut(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Shmee's DS Launcher.lnk"));
            link.TargetPath=Application.ExecutablePath;link.WorkingDirectory=home;link.IconLocation=System.IO.Path.Combine(home,"Windows","DSLibrary","DSLauncherLogo.ico");link.Description="Your portable Nintendo DS game library";link.Save();
            status.Text="Desktop shortcut created. Keep the USB connected to use it.";
        }catch(Exception e){MessageBox.Show(e.Message,"Cannot create shortcut");}}
    }
}
