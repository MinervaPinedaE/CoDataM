using CoDataM.MVM.View;

namespace CoDataM
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MenuPage());
        }
    }
}