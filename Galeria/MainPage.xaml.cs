namespace Galeria
{ 
    public partial class MainPage : ContentPage
    {
        int entry;
        int obraz=1;
        int tlo = 1;
        public MainPage()
        {
            InitializeComponent();
        }
        /**************************
        nazwa funkcji: OnNextClicked
        opis funkcji: funkcja używającinstrukcji warunkowej
        "if" sprawdza aktualną wartość zmiennej (int) obraz 
        (jeśli wartość zmiennej obraz to 2 , 3 ,4 zamiast "if" jest użyte "else if")
        i zmienia ją na kolejną np. 1 na 2 jeśli
        jest to 4 to zmienia wartość obraz na 1  

        parametry: Object sender = kontrolka obiekt któr wywołał funkcję
                    EventArgs e = szczegóły dotyczące wysyłania funkcji

        zwracany typ i opis: brak

        autor: Gabriel Szłoda
        **************************/
        private void OnNextClicked(object? sender, EventArgs e)
        {

            if (obraz == 1) { //jeśli 1 to 2obraz
                kotki.Source = "kot2.jpg";
                obraz++;
            }
            else if(obraz==2)
            {//jeśli 2 to 3obraz
                kotki.Source = "kot3.jpg";
                obraz++;
            }
            else if (obraz == 3)
            { //jeśli 3 to 4obraz
                kotki.Source = "kot4.jpg";
                obraz++;
            }
            else if (obraz == 4)
            {//jeśli 4 to 1 obraz
                kotki.Source = "kot1.jpg";
                obraz=1;
            } 
        }
        /**************************
        nazwa funkcji:OnPrevClicked
        opis funkcji: funkcja używając instrukcji warunkowej
        "if" sprawdza aktualną wartość zmiennej (int) obraz
        (jeśli wartość zmiennej obraz to 2 , 3 ,4 zamiast "if" jest użyte "else if")
        i zmienia ją na wcześniejszą np. 2 na 1, 1 na 4 jeśli
        jest to 1 to zmienia wartość obraz na 4 

        parametry:Object sender = kontrolka obiekt któr wywołał funkcję
                    EventArgs e = szczegóły dotyczące wysyłania funkcji
        zwracany typ i opis: brak
        autor: Gabriel Szłoda

        **************************/
        private void OnPrevClicked(object? sender, EventArgs e)
        {
            if (obraz == 1)
            {
                obraz = 4;
                kotki.Source = "kot4.jpg";
                
            }
            else if (obraz == 2)
            {
                obraz--;
                kotki.Source = "kot1.jpg";
                
            }
            else if (obraz == 3)
            {
                obraz--;
                kotki.Source = "kot2.jpg";
                
            }
            else if (obraz == 4)
            {
                obraz--;
                kotki.Source = "kot3.jpg";
                
            }
        }
        /**************************
        nazwa funkcji:BackgroundChange
        opis funkcji: sprawdza za pomocą instrukcji warunkowej if czy właściwość obiektu switch
        "isToggled" nie jest prawdą, to zmienia tło głównego VerticalStackLayout na niebieski 
        a jak jest prawdą to zielony

        parametry:Object sender = kontrolka obiekt któr wywołał funkcję
                    EventArgs e = szczegóły dotyczące wysyłania funkcji
        zwracany typ i opis: brak
        autor: Gabriel Szłoda

        **************************/
        private void BackgroundChange(object? sender, EventArgs e)
        {
            if (!colorSwitch.IsToggled)
                ApkBackground.Background = Color.FromHex("#00796B");
            else
            {
                ApkBackground.Background = Color.FromHex("#1565c0");
            }

        }
        /**************************
        nazwa funkcji:Entry_Completed
        opis funkcji: zmienna entry dostaje przekonwertowaną na int-a właściwość Text i
        w zależności od wpisanej liczby zmienia obraz i zmienną obraz na podaną przez
        użytkownika liczbę

        parametry:Object sender = kontrolka obiekt któr wywołał funkcję
                    EventArgs e = szczegóły dotyczące wysyłania funkcji
        zwracany typ i opis:
        autor: Gabriel Szłoda

        **************************/
        private void Entry_Completed(object sender, EventArgs e)
        {
             entry = int.Parse(wpisywacz.Text);
            if (entry == 1)
            {
                kotki.Source = "kot1.jpg";
                obraz = 1;

            }
            else if (entry == 2)
            {
                kotki.Source = "kot2.jpg";
                obraz = 2;
            }
            else if(entry == 3)
            {
                kotki.Source = "kot3.jpg";
                obraz = 3;

            }
            else if(entry == 4){
                kotki.Source = "kot4.jpg";
                obraz = 4;
            }
        }
    }
}
