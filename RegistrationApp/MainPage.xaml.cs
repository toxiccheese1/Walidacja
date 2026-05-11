

namespace RegistrationApp;



public partial class MainPage : ContentPage

{

    public MainPage()

    {

        InitializeComponent();

    }



    private List<string> ValidateRegistrationForm()

    {

        List<string> errors = new List<string>();



        string email = EmailEntry.Text ?? string.Empty;

        string password = PasswordEntry.Text ?? string.Empty;

        string confirmPassword = ConfirmPasswordEntry.Text ?? string.Empty;

        string ageText = AgeEntry.Text ?? string.Empty;

        bool termsAccepted = TermsCheckBox.IsChecked;
        int age;

        bool isAgeNumber = int.TryParse(ageText, out age);

        if (string.IsNullOrEmpty(email))
        {
            errors.Add("Email powinien być wypełniony");
        }
        else if (!email.Contains("@") || !email.Contains("."))
        {
            errors.Add("Email powinien zawierać @ i .");
        }

        if (string.IsNullOrEmpty(password))
        {
            errors.Add("Należy wpisać Hasło");
        }
        else if (!IsPasswordStrong(password))
        {
            errors.Add("Hasło Powinno mieć 8 znaków , mieć cyfrę oraz wielką literę");
        }

        if (string.IsNullOrEmpty(confirmPassword))
        {
            errors.Add("Należy potwierdzić hasło");
        }
        else if (confirmPassword != password)
        {
            errors.Add("Hasła muszą się zgadzać");
        }

        if (string.IsNullOrEmpty(ageText))
        {
            errors.Add("Należy wpisać wiek");
        }
        else if (!isAgeNumber)
        {
            errors.Add("Wiek powinien być liczbą");
        }
        else if (age > 120 || age < 13)
        {
            errors.Add("Wiek powinien być w przedziale 13-120");
        }
        // TODO: Implementujcie wszystkie walidacje 

        // Email: nie pusty, zawiera @ i . 

        // Hasło: nie puste, min 8 znaków, cyfra, wielka litera 

        // Potwierdzenie: nie puste, zgadza się z hasłem 

        // Wiek: liczba, między 13 a 120 

        // Regulamin: musi być zaznaczony 



        return errors;

    }



    private bool IsPasswordStrong(string password)

    {
        if(PasswordEntry.Text.Length >= 8 && PasswordEntry.Text.Any(c => char.IsDigit(c)) && PasswordEntry.Text.Any(c => char.IsUpper(c)))
        {
            return true;
        }
        // TODO: Sprawdzić, czy hasło ma: 

        // – co najmniej 8 znaków 

        // – co najmniej 1 cyfrę 

        // – co najmniej 1 wielką literę
        return false;

    }



    private void OnRegisterClicked(object sender, EventArgs e)

    {

        List<string> errors = ValidateRegistrationForm();



        if (errors.Count > 0)

        {

            string errorMessage = string.Join("\n• ", errors);

            DisplayAlert("Błędy walidacji", "• " + errorMessage, "OK");

        }

        else

        {

            DisplayAlert("Sukces", "Rejestracja zakończona pomyślnie!", "OK");



            // Czyszczenie pól 

            EmailEntry.Text = string.Empty;

            PasswordEntry.Text = string.Empty;

            ConfirmPasswordEntry.Text = string.Empty;

            AgeEntry.Text = string.Empty;

            TermsCheckBox.IsChecked = false;

        }

    }

}