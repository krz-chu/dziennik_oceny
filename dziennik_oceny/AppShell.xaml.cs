namespace dziennik_oceny
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            //Linki pomiędzy stronami aplikacji, umożliwiające nawigację w obrębie Shell
            Routing.RegisterRoute(nameof(opis_przedmiotu_MainPage), typeof(opis_przedmiotu_MainPage));
            Routing.RegisterRoute(nameof(dodaj_ocene), typeof(dodaj_ocene));
            Routing.RegisterRoute(nameof(historia_ocen), typeof(historia_ocen));
            Routing.RegisterRoute(nameof(dodaj_przedmiot), typeof(dodaj_przedmiot));
        }
    }
}
