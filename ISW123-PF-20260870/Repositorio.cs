using System;
using System.Collections.Generic;
using System.Linq;

namespace BibliotecaEscolar
{
    public class Repositorio<T>
    {
        private readonly List<T> _lista = new List<T>();

        public void Agregar(T item) => _lista.Add(item);

        public List<T> Todos() => _lista;

        // Filtro usando lambda (Func<T, bool>)
        public List<T> Filtrar(Func<T, bool> condicion) => _lista.Where(condicion).ToList();

        internal void Eliminar(Material mat)
        {
            throw new NotImplementedException();
        }
    }
}