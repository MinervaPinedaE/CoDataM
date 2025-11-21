using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CoDataM.MVM.Model;

namespace CoDataM.MVM.ViewModel
{
    public class MenuViewModel
    {
        public ObservableCollection<CategoriaReporte> Categorias { get; set; }

        // Comando para manejar el tap en las categorías
        public ICommand CategoriaTappedCommand { get; }

        public MenuViewModel()
        {
            Categorias = new ObservableCollection<CategoriaReporte>();
            CategoriaTappedCommand = new Command<CategoriaReporte>(OnCategoriaTapped);
            CargarCategorias();
        }

        private void CargarCategorias()
        {
            
            Categorias.Add(new CategoriaReporte
            {
                Nombre = "Problemas con el agua",
                IsExpanded = false,
                Subcategorias = new ObservableCollection<Subcategoria>
                {
                    new Subcategoria { Nombre = "No sale agua" },
                    new Subcategoria { Nombre = "Sale poca" },
                    new Subcategoria { Nombre = "Sale sucia" }
                }
            });

            
            Categorias.Add(new CategoriaReporte
            {
                Nombre = "Fugas",
                IsExpanded = false,
                Subcategorias = new ObservableCollection<Subcategoria>
                {
                    new Subcategoria { Nombre = "Fuga en la calle" },
                    new Subcategoria { Nombre = "Fuga afuera de una casa" },
                    new Subcategoria { Nombre = "Tubería rota" }
                }
            });

           
            Categorias.Add(new CategoriaReporte
            {
                Nombre = "Drenaje",
                IsExpanded = false,
                Subcategorias = new ObservableCollection<Subcategoria>
                {
                    new Subcategoria { Nombre = "Coladera tapada" },
                    new Subcategoria { Nombre = "Aguas negras" },
                    new Subcategoria { Nombre = "Apeste a fundillo" }
                }
            });

           
            Categorias.Add(new CategoriaReporte
            {
                Nombre = "Medidor",
                IsExpanded = false,
                Subcategorias = new ObservableCollection<Subcategoria>
                {
                    new Subcategoria { Nombre = "Roto" },
                    new Subcategoria { Nombre = "Robado" },
                    new Subcategoria { Nombre = "Sin tapa" }
                }
            });

         
            Categorias.Add(new CategoriaReporte
            {
                Nombre = "Problemas en la calle",
                IsExpanded = false,
                Subcategorias = new ObservableCollection<Subcategoria>
                {
                    new Subcategoria { Nombre = "Tapa de drenaje dañada" },
                    new Subcategoria { Nombre = "Obra sin terminar" }
                }
            });

            
            Categorias.Add(new CategoriaReporte
            {
                Nombre = "Emergencias",
                IsExpanded = false,
                Subcategorias = new ObservableCollection<Subcategoria>
                {
                    new Subcategoria { Nombre = "Inundación" },
                    new Subcategoria { Nombre = "Fuga grande" }
                }
            });
        }

        // Método que se ejecuta cuando tocas una categoría perritas
        private void OnCategoriaTapped(CategoriaReporte categoria)
        {
            // Cambia el estado de expandido/contraído
            categoria.IsExpanded = !categoria.IsExpanded;
        }
    }
}
