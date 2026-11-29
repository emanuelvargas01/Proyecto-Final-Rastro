namespace Entidades
{
    public class E_Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string passhash { get; set; }
        public string NombreCompleto { get; set; }
        public string Rol { get; set; }
        public bool Estado { get; set; }
    }
}
