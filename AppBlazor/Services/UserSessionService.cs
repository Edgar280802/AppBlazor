namespace AppBlazor.Services
{
    public class UserSessionService
    {
        public string NombreUsuario { get; set; }
        public string Correo { get; set; }

        public List<int> EventosRegistrados { get; set; } = new();

        public void RegistrarEvento(int eventId)
        {
            if (!EventosRegistrados.Contains(eventId))
                EventosRegistrados.Add(eventId);
        }
    }
}
