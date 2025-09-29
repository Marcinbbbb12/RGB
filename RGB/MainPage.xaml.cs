namespace RGB
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        int R;
        int G;
        int B;
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            if (jeden == null) return;
            R = (int)jeden.Value;
            G = (int)dwa.Value;
            B = (int)trzeci.Value;
            rotatingLabel.BackgroundColor = Color.FromRgb(R, G, B);
        }

        private void ColorReturn_Clicked(object sender, EventArgs e)
        {
            Pobierz.Text = R + " " + G + " " + B;
        }
    }
}
