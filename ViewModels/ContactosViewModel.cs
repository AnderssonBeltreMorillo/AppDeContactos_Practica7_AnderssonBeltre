using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Practica7_Contactos_AnderssonBeltre.Models;

namespace Practica7_Contactos_AnderssonBeltre.ViewModels
{
    public class ContactosViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private bool mostrandoDetalles = false;

        // Lista completa de contactos
        private ObservableCollection<Contacto> todosLosContactos;

        // Lista filtrada (visible en UI)
        private ObservableCollection<Contacto> contactos;
        public ObservableCollection<Contacto> Contactos
        {
            get => contactos;
            set
            {
                contactos = value;
                OnPropertyChanged();
            }
        }

        // Texto de búsqueda
        private string textoBusqueda;
        public string TextoBusqueda
        {
            get => textoBusqueda;
            set
            {
                textoBusqueda = value;
                OnPropertyChanged();
                FiltrarContactos();
            }
        }

        // Contacto seleccionado
        private Contacto contactoSeleccionado;
        public Contacto ContactoSeleccionado
        {
            get => contactoSeleccionado;
            set
            {
                contactoSeleccionado = value;
                OnPropertyChanged();
                if (value != null)
                {
                    MostrarDetalles(value);
                }
            }
        }

        // Comandos
        public ICommand SeleccionarContactoCommand { get; set; }
        public ICommand AgregarContactoCommand { get; set; }

        public ContactosViewModel()
        {
            CargarContactos();
            Contactos = new ObservableCollection<Contacto>(todosLosContactos);

            SeleccionarContactoCommand = new Command<Contacto>((contacto) =>
            {
                ContactoSeleccionado = contacto;
            });

            // Comando BONUS
            AgregarContactoCommand = new Command(async () => await AgregarContacto());
        }

        private Page ObtenerPaginaActual()
        {
            return Application.Current?.MainPage ?? Application.Current?.Windows.FirstOrDefault()?.Page;
        }

        private void CargarContactos()
        {
            todosLosContactos = new ObservableCollection<Contacto>
            {
                new Contacto { Id = 1, Nombre = "Ana García", Telefono = "809-555-0101", Email = "ana.garcia@correo.com", Avatar = "👩" },
                new Contacto { Id = 2, Nombre = "Carlos Pérez", Telefono = "809-555-0102", Email = "carlos.perez@correo.com", Avatar = "👨" },
                new Contacto { Id = 3, Nombre = "María Rodríguez", Telefono = "809-555-0103", Email = "maria.rodriguez@correo.com", Avatar = "👩‍💼" },
                new Contacto { Id = 4, Nombre = "Juan López", Telefono = "809-555-0104", Email = "juan.lopez@correo.com", Avatar = "👨‍💻" },
                new Contacto { Id = 5, Nombre = "Laura Martínez", Telefono = "809-555-0105", Email = "laura.martinez@correo.com", Avatar = "👩‍🎓" }
            };
        }

        private void FiltrarContactos()
        {
            if (string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                Contactos = new ObservableCollection<Contacto>(todosLosContactos);
            }
            else
            {
                var criterio = TextoBusqueda.Trim();
                var filtrados = todosLosContactos.Where(c =>
                    c.Nombre.Contains(criterio, StringComparison.OrdinalIgnoreCase) ||
                    c.Telefono.Contains(criterio, StringComparison.OrdinalIgnoreCase) ||
                    c.Email.Contains(criterio, StringComparison.OrdinalIgnoreCase)
                );
                Contactos = new ObservableCollection<Contacto>(filtrados);
            }
        }

        private async void MostrarDetalles(Contacto contacto)
        {
            if (mostrandoDetalles || contacto == null) return;
            mostrandoDetalles = true;

            var pagina = ObtenerPaginaActual();
            if (pagina != null)
            {
                await pagina.DisplayAlert(
                    "Detalles del Contacto",
                    $"Nombre: {contacto.Nombre}\nTeléfono: {contacto.Telefono}\nEmail: {contacto.Email}",
                    "OK"
                );
            }

            // Limpiar selección
            ContactoSeleccionado = null;
            mostrandoDetalles = false;
        }

        // BONUS: Agregar nuevos contactos
        private async Task AgregarContacto()
        {
            var pagina = ObtenerPaginaActual();
            if (pagina == null) return;

            string nombre = await pagina.DisplayPromptAsync("Nuevo Contacto", "Nombre:");
            if (string.IsNullOrWhiteSpace(nombre)) return;

            string telefono = await pagina.DisplayPromptAsync("Nuevo Contacto", "Teléfono:");
            string email = await pagina.DisplayPromptAsync("Nuevo Contacto", "Email:");

            var nuevoContacto = new Contacto
            {
                Id = todosLosContactos.Count + 1,
                Nombre = nombre,
                Telefono = telefono ?? "",
                Email = email ?? "",
                Avatar = "👤"
            };

            todosLosContactos.Add(nuevoContacto);
            FiltrarContactos();
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}