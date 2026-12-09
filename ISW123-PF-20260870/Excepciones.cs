using System;

namespace BibliotecaEscolar
{
    public class SinEjemplaresException : Exception
    {
        public SinEjemplaresException(string mensaje) : base(mensaje) { }
    }

    public class LimitePrestamosException : Exception
    {
        public LimitePrestamosException(string mensaje) : base(mensaje) { }
    }

    public class EstudianteConMoraException : Exception
    {
        public EstudianteConMoraException(string mensaje) : base(mensaje) { }
    }
}