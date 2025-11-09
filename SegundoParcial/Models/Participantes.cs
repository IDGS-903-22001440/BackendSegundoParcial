namespace SegundoParcial.Models
{
    public class Participante
    {
        public int Id { get; set; } // Primary key

        public string Nombre { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string UsuarioTwitter { get; set; } = string.Empty;

        public string Ocupacion { get; set; } = string.Empty;

        // Guardaremos el avatar como un identificador tipo "avatar1", "avatar2", "avatar3"
        public string Avatar { get; set; } = "avatar1";
    }
}
