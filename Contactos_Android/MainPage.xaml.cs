using System.Collections.ObjectModel;
using System.Text;

namespace Contactos_Android
{
    public partial class MainPage : ContentPage
    {
        private ObservableCollection<Contacto> contactos = new ObservableCollection<Contacto>();
        private Contacto selectedContact;

        public MainPage()
        {
            InitializeComponent();
            ContactListView.ItemsSource = contactos;
            ContactListView.ItemSelected += onContactSelected;
        }

        private void OnAddorUpdateContactClicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NameEntry.Text))
            {
                if (selectedContact == null)
                {
                    contactos.Add(new Contacto(NameEntry.Text, PhoneEntry.Text, EmailEntry.Text, AddressEntry.Text));
                }
                else
                {
                    selectedContact.Nombre = NameEntry.Text;
                    selectedContact.Telefono = PhoneEntry.Text;
                    selectedContact.Correo = EmailEntry.Text;
                    selectedContact.Direccion = AddressEntry.Text;

                    var index = contactos.IndexOf(selectedContact);
                    contactos[index] = selectedContact;
                }
                Limpiar();
            }
        }

        private void OnSortContactClicked(object sender, EventArgs e)
        {
            // 2. Ordenar por nombre
            var listaOrdenada = contactos.OrderBy(c => c.Nombre).ToList();
            contactos.Clear();
            foreach (var c in listaOrdenada) contactos.Add(c);
        }

        private async void OnExportContactClicked(object sender, EventArgs e)
        {
            // 3. Exportar a archivo TXT
            StringBuilder sb = new StringBuilder();
            foreach (var c in contactos)
            {
                sb.AppendLine($"{c.Nombre}, {c.Telefono}, {c.Correo}, {c.Direccion}");
            }

            string ruta = Path.Combine(FileSystem.AppDataDirectory, "contactos.txt");
            File.WriteAllText(ruta, sb.ToString());

            await DisplayAlert("Exportado", $"Guardado en: {ruta}", "OK");
        }

        private void OnDeleteContactClicked(object sender, EventArgs e)
        {
            if (selectedContact != null)
            {
                contactos.Remove(selectedContact);
                Limpiar();
            }
        }

        private void onContactSelected(object sender, SelectedItemChangedEventArgs e)
        {
            selectedContact = (Contacto)e.SelectedItem;
            if (selectedContact != null)
            {
                NameEntry.Text = selectedContact.Nombre;
                PhoneEntry.Text = selectedContact.Telefono;
                EmailEntry.Text = selectedContact.Correo;
                AddressEntry.Text = selectedContact.Direccion;
                DeleteButton.IsEnabled = true;
            }
        }

        private void Limpiar()
        {
            NameEntry.Text = PhoneEntry.Text = EmailEntry.Text = AddressEntry.Text = string.Empty;
            selectedContact = null;
            DeleteButton.IsEnabled = false;
        }
    }
}