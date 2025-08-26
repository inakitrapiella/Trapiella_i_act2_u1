using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Trapiella_ACT2_U1.Models;

namespace Trapiella_ACT2_U1.ViewModels
{
    public class ProfileViewModel : INotifyPropertyChanged
    {
        private UserProfile usuario = new UserProfile();

        private string error;
        public string Error
        {
            get => error;
            set
            {
                if (error != value)
                {
                    error = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Nombre
        {
            get => usuario.Nombre;

            set
            {
                if (usuario.Nombre != value)
                {
                    usuario.Nombre = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Edad
        {
            get => usuario.Edad;

            set
            {
                if (usuario.Edad != value)
                {
                    usuario.Edad = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Descripcion
        {
            get => usuario.Descripcion;

            set
            {
                if (usuario.Descripcion != value)
                {
                    usuario.Descripcion = value;
                    OnPropertyChanged();
                }
            }
        }

        public Command Guardar { get; }

        public ProfileViewModel()
        {
            Guardar = new Command(() =>
            {
                if (!string.IsNullOrEmpty(Nombre) && Edad != 0 && !string.IsNullOrEmpty(Descripcion))
                {
                    usuario.Nombre = Nombre;
                    usuario.Edad = Edad;
                    usuario.Descripcion = Descripcion;
                    Error = "";
                }
                else
                {
                    Error = "Hay inputs vacios";
                    }

            }
            );
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
