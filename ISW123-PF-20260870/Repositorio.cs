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

        public void Eliminar(T item)
        {
            _lista.Remove(item);
        }

        internal void Limpiar()
        {
            throw new NotImplementedException();
        }
    }
}