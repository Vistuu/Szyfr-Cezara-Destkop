using System;
using System.Windows;

namespace Cezar
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Encrypt_Click(object sender, RoutedEventArgs e)
        {
            
            string text = InputText.Text;
            if (!int.TryParse(KeyTextBox.Text, out int key))
            {
                MessageBox.Show("Podaj poprawną liczbę jako klucz!", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string encrypted = Encrypt(text, key);
            OutputText.Text = encrypted;
        }

        private string Encrypt(string text, int key)
        {
            string result = "";
            key = key % 26;

            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    char offset = char.IsUpper(c) ? 'A' : 'a';
                    char encryptedChar = (char)(((c - offset + key + 26) % 26) + offset);
                    result += encryptedChar;
                }
                else
                {
                    result += c; 
                }
            }

            return result;
        }

        private void InputText_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}
