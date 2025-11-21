using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoDataM.MVM.Model
{
    public class CategoriaReporte
    {
        public string Nombre { get; set; } = string.Empty;
        public ObservableCollection<Subcategoria> Subcategorias { get; set; } = new ObservableCollection<Subcategoria>();
        public bool IsExpanded { get; set; }
    }
}
