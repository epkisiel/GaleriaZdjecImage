namespace GaleriaZdjecImage
{
    public partial class MainPage : ContentPage
    {
        string[] tabURL = ["https://aka.ms/campus.jpg", "https://aka.ms/campus.jpg", "https://aka.ms/campus.jpg", "https://aka.ms/campus.jpg", "https://aka.ms/campus.jpg"];

        Image[] image=[new Image(), new Image(), new Image(), new Image(), new Image()];
        Frame[] myFrame=[new Frame(),new Frame(), new Frame(), new Frame(), new Frame()];
        Label[] label=[new Label(), new Label(), new Label(), new Label(), new Label()];

        public MainPage()
        {
            /**********************************
            nazwa funkcji: MainPage
            opis funkcji: tworzy ScrollView i VerticalStackLayout i dodaje do nich obrazy z tekstami
            parametry: brak
            zwracany typ i opis: brak
            autor: E.P.
            ***********************************/

            var myScrollView = new ScrollView();

            var myStackLayout = new VerticalStackLayout() { Spacing = 25 };
            myStackLayout.Padding += new Thickness(30, 0);
            myScrollView.Content = myStackLayout;

            TapGestureRecognizer myTapGestureReginizer=new TapGestureRecognizer();
            myTapGestureReginizer.Tapped += (s, e) =>
            {
                var element = (Image)s;
                var id = element.AutomationId;
                DisplayAlert("Kliknięto na obraz "+id.ToString(), "", "Zamknij");
            };

            int tabLength = tabURL.Length;


            for (int x = 0; x < tabLength; x++)
            {
                myFrame[x] = new Frame
                {
                    CornerRadius = 15,
                    Padding = new Thickness(0, 0, 0, 0),
                    Margin = new Thickness(0, 0, 0, 0),
                };

                image[x] = new Image
                {
                    AutomationId=(x+1).ToString(),

                    Source = new UriImageSource
                    {
                        Uri = new Uri(tabURL[x]),
                        CacheValidity = new TimeSpan(3, 0, 0, 0)
                    },

                    Aspect = Aspect.AspectFill,
                    HeightRequest=200
                };

                image[x].GestureRecognizers.Add(myTapGestureReginizer);

                myFrame[x].Content = image[x];

                label[x] = new Label
                {
                    Text = "Opis zdjęcia: zdjęcie " + (x + 1)
                };

                myStackLayout.Children.Add(myFrame[x]);
                myStackLayout.Children.Add(label[x]);
            }


            this.Content = myScrollView;
        }

    }
}
