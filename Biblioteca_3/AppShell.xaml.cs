using Microsoft.Maui.Graphics;

namespace Biblioteca_3

{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Shell.SetBackgroundColor (this, Color.FromArgb("D2B48C"));
            Shell.SetTabBarBackgroundColor (this, Colors.White);
            Shell.SetTitleColor (this, Colors.White);
        }
    }
}
